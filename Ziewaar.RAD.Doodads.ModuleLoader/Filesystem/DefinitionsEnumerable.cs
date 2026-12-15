#nullable enable
using System.Collections;
using TtLog;

namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
#pragma warning disable CS0162
public class DefinitionsEnumerable(ProgramDefinition[] items, int count) : IDisposable, IEnumerable<ProgramDefinition>
{
    private long DisposalCount = 0;

    public IEnumerator<ProgramDefinition> GetEnumerator()
    {
        for (int i = 0; i < count; i++)
        {
            if (Interlocked.Read(ref DisposalCount) > 0) yield break;
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    private static readonly Log DisposeFail = Log.Warn("Disposal of {definition} failed due to {exception}");

    public void Dispose()
    {
        if (Interlocked.Increment(ref DisposalCount) != 1)
            return;
        for (int i = 0; i < count; i++)
        {
            try
            {
                items[i].Dispose();
            }
            catch (Exception ex)
            {
                Log.Post(DisposeFail, items[i].Name, ex);
            }
        }
    }
}