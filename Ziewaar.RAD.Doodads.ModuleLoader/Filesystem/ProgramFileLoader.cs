#nullable enable
using Ziewaar.RAD.Doodads.CoreLibrary;
using Ziewaar.RAD.Doodads.ModuleLoader.Exceptions;
using Ziewaar.RAD.Doodads.ModuleLoader.RkopLanguage.Exceptions;
using Ziewaar.RAD.Doodads.ModuleLoader.RkopLanguage.Text;
using TtLog;

#pragma warning disable CS0162 // Unreachable code detected
namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;

public class ProgramFileLoader : IDisposable
{
    public IInteraction? AutoStartOnReloadParams;
    public List<ProgramDefinition>? Definitions;
    private readonly object DefinitionsLock = new();
    public readonly ResilientCursorTextEmitter Emitter;
    public ProgramFileLoader(ResilientCursorTextEmitter emitter)
    {
        this.Emitter = emitter;
        emitter.CursorTextAvailable += Emitter_HandleNewCursorText;
    }
    private static readonly Log DisposeFail = Log.Warn("Disposal of {definition} failed due to {exception}");
    private void CleanDefinitions()
    {
        lock (DefinitionsLock)
        {
            Definitions ??= new();
            foreach (var definition in Definitions)
            {
                try
                {
                    definition.Dispose();
                }
                catch (Exception ex)
                {
                    Log.Post(DisposeFail, definition.Name, ex);
                }
            }

            Definitions.Clear();
        }

        GC.Collect();
    }
    private static readonly Log
        FoundDefinitions = Log.Tech("Found {definitions} in {file}");
    private void Emitter_HandleNewCursorText(object sender, CursorText text)
    {
        CleanDefinitions();
        var seenTerminator = true;

        text = text.SkipWhitespace().TakeToken(TokenDescription.ShorthandPolicy, out var token);

        if (token.IsValid)
            text = text.IncludePolicy(
                "shorthand",
                Enum.TryParse<ShorthandNamePolicy>(
                    token.Text.Substring("shorthand is ".Length).Trim().TrimEnd(';').Trim(),
                    ignoreCase: true, out var snp)
                    ? snp
                    : ShorthandNamePolicy.Rejected);



        lock (DefinitionsLock)
        {
            while (seenTerminator && ProgramDefinition.TryCreate(ref text, out ProgramDefinition newDefinition))
            {
                Definitions!.Add(newDefinition);
                seenTerminator = false;
                Token terminator;
                do
                {
                    text = text.SkipWhitespace().TakeToken(TokenDescription.Terminator, out terminator);
                    seenTerminator |= terminator.IsValid;
                } while (terminator.IsValid);
            }

            Log.Post(FoundDefinitions,
                string.Join(", ",
                    Definitions.Select(x => string.IsNullOrWhiteSpace(x.Name) ? "(unnamed)" : x.Name).ToArray()),
                text.BareFile);
        }

        text = text.SkipWhile(char.IsWhiteSpace);
        if (text.Position != text.Text.Length)
            throw new SyntaxException(text, "parsing stopped unexpectedly");
    }
    public void Dispose() => CleanDefinitions();
    public void Reload()
    {
        Emitter.RequestLoad();
        Emitter.WorkingState.SloppilyWaitForWorkToCease();
        if (AutoStartOnReloadParams != null)
            GetPrimaryEntryPoint().Run(this, AutoStartOnReloadParams);
    }
    public IEntryPoint GetPrimaryEntryPoint()
    {
        if (TryFindEntryPoint(x => string.IsNullOrWhiteSpace(x.Name), out var entryPoint) is not int resultCount)
            throw new StructureException($"primary entry point was accessed before the file was fully ingested");
        if (resultCount != 1)
            throw new StructureException(
                $"primary entry point was defined {resultCount} times, while it MUST be defined exactly once.");
        return entryPoint!;
    }
    public int? TryFindEntryPoint(Func<ProgramDefinition, bool> predicate, out IEntryPoint? entryPoint)
    {
        lock (DefinitionsLock)
        {
            var countedEntryPoints = Definitions?.Where(predicate).Count();
            entryPoint = null;
            if (countedEntryPoints != 1)
                return countedEntryPoints;
            entryPoint = Definitions?.SingleOrDefault(predicate)?.EntryPoint ??
                         throw new StructureException("entry point declaration found but instance not assigned.");
            return 1;
        }
    }
}