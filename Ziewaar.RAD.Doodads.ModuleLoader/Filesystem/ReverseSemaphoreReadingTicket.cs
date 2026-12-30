#nullable enable
namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
#pragma warning disable CS0162
public class ReverseSemaphoreReadingTicket(ReverseSemaphore parent) : IDisposable
{
    private long IsExit = 0;
    public bool IsDisposed => Interlocked.Read(ref IsExit) != 0;

    public void Dispose()
    {
        if (Interlocked.Exchange(ref IsExit, 1) == 0)
            parent.EndReading();
    }
}