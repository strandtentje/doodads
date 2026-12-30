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
    public readonly ResilientCursorTextEmitter Emitter;
    private readonly ResourceWriteLocker<DefinitionsEnumerable> Locker = new(new DefinitionsEnumerable([], 0));

    public ProgramFileLoader(ResilientCursorTextEmitter emitter)
    {
        this.Emitter = emitter;
        emitter.CursorTextAvailable += Emitter_HandleNewCursorText;
    }

    private static readonly Log
        FoundDefinitions = Log.Tech("Found {definitions} in {file}");

    private void Emitter_HandleNewCursorText(object sender, CursorText text)
    {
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

        var replacementDefs = new ProgramDefinition[16];
        var replacementCount = 0;

        while (seenTerminator && ProgramDefinition.TryCreate(ref text, out ProgramDefinition newDefinition))
        {
            replacementDefs[replacementCount++] = newDefinition;
            if (replacementCount >= replacementDefs.Length)
                Array.Resize(ref replacementDefs, replacementDefs.Length + 8);
            seenTerminator = false;
            Token terminator;
            do
            {
                text = text.SkipWhitespace().TakeToken(TokenDescription.Terminator, out terminator);
                seenTerminator |= terminator.IsValid;
            } while (terminator.IsValid);
        }

        string[] names =
        [
            .. replacementDefs.Take(replacementCount)
                .Select(x => string.IsNullOrWhiteSpace(x.Name) ? "(unnamed)" : x.Name)
        ];

        Log.Post(FoundDefinitions, string.Join(", ", names), text.BareFile);

        Locker.SetReplacement(new DefinitionsEnumerable(replacementDefs, replacementCount));

        text = text.SkipWhile(char.IsWhiteSpace);
        if (text.Position != text.Text.Length)
            throw new SyntaxException(text, "parsing stopped unexpectedly");
    }

    public void Dispose() => Locker.SetReplacement(new DefinitionsEnumerable([], 0));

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

    public IEnumerable<ProgramDefinition> GetAllDefinitions()
    {
        using var safeCollection = Locker.Use();
        using var enumerator = safeCollection.Payload.GetEnumerator();
        while (enumerator.MoveNext() && enumerator.Current is { } item) yield return item;
    }

    public int? TryFindEntryPoint(Func<ProgramDefinition, bool> predicate, out IEntryPoint? entryPoint)
    {
        using var safeCollection = Locker.Use();

        var matches = safeCollection.Payload.Where(predicate).ToArray();

        entryPoint = matches.Length == 1
            ? matches[0].EntryPoint ??
              throw new StructureException("entry point declaration found but instance not assigned.")
            : null;

        return matches.Length;
    }
}