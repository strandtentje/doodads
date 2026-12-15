#nullable enable
using System.Collections.Concurrent;
using Ziewaar.RAD.Doodads.ModuleLoader.Bridge;
using Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
using Ziewaar.RAD.Doodads.ModuleLoader.RkopLanguage.Blocks;

namespace Ziewaar.RAD.Doodads.ModuleLoader;

public class ProgramRepository
{
    private static ProgramRepository? backing;
    public static ProgramRepository Instance
    {
        get => backing ??= new();
        private set => backing = value;
    }

    private readonly SortedList<string, ProgramFileLoader> Programs = new();
    private readonly ConcurrentDictionary<string, string> NameCompletions = new();
    public ProgramFileLoader GetForFile(string filePath, IInteraction? autoStartOnReloadParams = null)
    {
        if (Programs.TryGetValue(filePath, out var oneShot))
        {
            oneShot.Reload();
            return oneShot;
        } else if (!NameCompletions.TryGetValue(filePath, out var completedName))
        {
            if (!File.Exists(filePath) && File.Exists(Path.Combine(filePath, "main.rkop")))
                filePath = Path.Combine(filePath, "main.rkop");
            if (!File.Exists(filePath) && File.Exists($"{filePath}.rkop"))
                filePath += ".rkop";
            completedName = filePath;

            if (!Programs.TryGetValue(completedName, out var known))
                known = Programs[completedName] = ProgramFactory.Instance.CreateFor(completedName, autoStartOnReloadParams);
            else
                known.Reload();

            NameCompletions[filePath] = completedName;
            return known;
        }
        else
        {
            if (!Programs.TryGetValue(completedName, out var known))
                known = Programs[completedName] = ProgramFactory.Instance.CreateFor(completedName, autoStartOnReloadParams);
            else
                known.Reload();
            return known;
        }
    }
    public void DisposeFile(string filePath)
    {
        if (!File.Exists(filePath) && File.Exists($"{filePath}.rkop"))
            filePath += ".rkop";
        if (Programs.TryGetValue(filePath, out var known))
        {
            Programs.Remove(filePath);
            known.Dispose();
        }
    }
    public IEntryPoint? GetEntryPointForFile(string filePath) =>
        GetForFile(filePath).GetPrimaryEntryPoint();
    public ProgramFileLoader[] GetKnownPrograms() => Programs.Values.ToArray();
    /* public (string workingDirectory, string fileName) FindFileOf(IService service)
    {
        foreach (var programFileLoader in Programs)
        {
            foreach (var programDefinition in programFileLoader.Value.Definitions ?? [])
            {
                var potentialResult = programDefinition.CurrentSeries.Query<ServiceDescription<ServiceBuilder>>(x =>
                    x.ResultSink is ServiceBuilder sb &&
                    sb.CurrentService is DefinedServiceWrapper dsw &&
                    dsw.Instance == service).SingleOrDefault();

                var position = potentialResult?.TextScope;
                if (position != null)
                    return (position.WorkingDirectory.FullName, position.BareFile);
            }
        }
        throw new ArgumentOutOfRangeException($"service {service.GetType().Name} was provided but never found");
    }*/
}