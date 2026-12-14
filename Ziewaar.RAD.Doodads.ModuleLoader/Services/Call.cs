#nullable enable
using Ziewaar.RAD.Doodads.CoreLibrary;
using TtLog;

namespace Ziewaar.RAD.Doodads.ModuleLoader.Services;

[Category("Call Definition Return")]
[Title("Call to Definition in File")]
[Shorthand("<CONSTANTS>")]
[Description("""
             Configured Programs can be put into separate rkop files with separate Definition blocks.
             These Definition blocks can be given a name as their primary constant between the coconut operators 
             like `Definition("Bake Cookies")` - it is encouraged to make these definition names human readable 
             titles with spaces and such. Same for the filenames. Call can then recall them in a way that is understandable 
             like `Call(f"Oven.rkop @ Bake Cookies")` - the `f` before the quotes will make it look from the directory 
             of the current definition file. the @ means a definition name is coming.
             """)]
public class Call : IService, IDisposable
{
    [PrimarySetting("""
                    Name and Definition name separated by an @
                    At least one of those is required. If only a file is given, the first and only Definition
                    without a name in its primary setting will be invoked.
                    If only a Definition name after an @ is given, the current file will be looked at.
                    """)]
    private readonly UpdatingPrimaryValue ModuleNameConstant = new();

    private string? CurrentModuleName;
    private string? DefinitionFile;
    private bool IsDisposing;
    private bool IsWarned;

    protected virtual bool Destroyer => false;

    [EventOccasion("When the called configuration returns control using ReturnThen")]
    public event CallForInteraction? OnThen;

    [EventOccasion("When the called configuration returns control using ReturnElse")]
    public event CallForInteraction? OnElse;

    [EventOccasion("Likely when a module file or definition name wasn't given or wasn't found")]
    public event CallForInteraction? OnException;
    private static readonly Log
        EnterDisposed = Log.Oops("Request to enter disposed Call {file} @ {name}");
    public void Enter(StampedMap constants, IInteraction interaction)
    {
        if (IsDisposing)
        {
            if (!IsWarned)
                Log.Post(EnterDisposed, DefinitionFile, CurrentModuleName);
            IsWarned = true;
            return;
        }

        if ((constants, ModuleNameConstant).IsRereadRequired(out object? candidateModuleName))
        {
            if (candidateModuleName == null)
            {
                OnException?.Invoke(this, new CommonInteraction(interaction, "configure a file for a Call"));
                return;
            }

            if (string.IsNullOrWhiteSpace(candidateModuleName.ToString()))
            {
                OnException?.Invoke(this, new CommonInteraction(interaction, "no module name provided"));
                return;
            }

            this.CurrentModuleName = candidateModuleName.ToString();
        }

        var callComponents = CurrentModuleName?.Split('@') ?? [];
        var requestedFileComponent = callComponents.ElementAtOrDefault(0) ?? "";
        var requestedDefComponent = callComponents.ElementAtOrDefault(1);

        var combination = Path.Combine(requestedFileComponent, "main.rkop");

        if (string.IsNullOrWhiteSpace(requestedFileComponent) ||
            !File.Exists(requestedFileComponent) && Directory.Exists(requestedFileComponent) &&
            (!File.Exists(combination) || combination == constants.DefiningFile) &&
            requestedFileComponent.Trim() != "*")
        {
            if (string.IsNullOrWhiteSpace(requestedDefComponent))
            {
                OnException?.Invoke(this, new CommonInteraction(interaction, "cannot call self on main definition"));
                return;
            }

            this.DefinitionFile ??= constants.DefiningFile;

            requestedFileComponent = this.DefinitionFile;
            
            if (requestedFileComponent == null)
            {
                OnException?.Invoke(this, new CommonInteraction(interaction,
                    "no conf could be determined"));
                return;
            }
        }
        else
        {
            requestedDefComponent ??= "";
        }

        if (requestedFileComponent == "*" && requestedDefComponent == "*")
        {
            OnException?.Invoke(this,
                new CommonInteraction(interaction, "may only wildcard file XOR definition, not both"));
            return;
        }

        if (requestedFileComponent == "*")
        {
            if (interaction.Register.ToString() is not { } requestedExternalFile)
            {
                OnException?.Invoke(this,
                    new CommonInteraction(interaction, "wildcard call defined, but no text in register"));
                return;
            }
            else if (!File.Exists(requestedExternalFile))
            {
                OnException?.Invoke(this, interaction.AppendRegister("wildcard call defined, but register text wasn't an existing file"));
                return;
            }

            requestedFileComponent = requestedExternalFile;
        }
        else if (requestedDefComponent == "*")
        {
            if (interaction.Register is not string requestedExternalDef)
            {
                OnException?.Invoke(this,
                    new CommonInteraction(interaction, "wildcard call defined, but no text in register"));
                return;
            }

            requestedDefComponent = requestedExternalDef;
        }

        EnterDefinition(interaction, constants, requestedFileComponent.Trim(), requestedDefComponent.Trim());
    }

    private static readonly Log EntryPointBreaks = Log.Fail("Entry point for {file} and {definition} was empty.");
    
    private void EnterDefinition(IInteraction interaction, StampedMap constants, string file, string definition)
    {
        if (Destroyer)
        {
            ProgramRepository.Instance.DisposeFile(file);
            return;
        }

        var ci = new CallingInteraction(interaction, constants.NamedItems);
        ci.OnThen += (s, e) => { if (!IsDisposing) OnThen?.Invoke(s, e); };
        ci.OnElse += (s, e) => { if (!IsDisposing) OnElse?.Invoke(s, e); };
        var program = ProgramRepository.Instance.GetForFile(file);

        program.Emitter.WorkingState.SloppilyWaitForWorkToCease();

        var entryPointCount = program.TryFindEntryPoint(x => x.Name == definition, out var entryPoint);
        if (entryPointCount < 1 || entryPoint == null)
        {
            OnException?.Invoke(
                this, new CommonInteraction(interaction, $"Entry point not found: {file} @ {definition}"));
        }
        else if (entryPointCount > 1)
        {
            OnException?.Invoke(
                this, new CommonInteraction(interaction, $"Duplicate entry points found; cannot choose: {file} @ {definition}"));
        }
        else
        {
            try
            {
                entryPoint.Run(this, ci);
            }
            catch (ServiceBuilderEmptyException ex)
            {
                Log.Post(EntryPointBreaks, file, definition);
            }
        }
    }

    public void HandleFatal(IInteraction source, Exception ex) => OnException?.Invoke(this, source);

    public void Dispose()
    {
        this.IsDisposing = true;
    }
}
