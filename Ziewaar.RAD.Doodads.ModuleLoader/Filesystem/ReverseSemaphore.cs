#nullable enable
namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
#pragma warning disable CS0162
public class ReverseSemaphore
{
    private long Count = 0;

    public ReverseSemaphoreReadingTicket StartReading()
    {
        var sw = new SpinWait();
        while (Interlocked.Increment(ref Count) <= 0)
        {
            Interlocked.Decrement(ref Count);
            sw.SpinOnce();
        }

        return new ReverseSemaphoreReadingTicket(this);
    }

    public void EndReading()
    {
        Interlocked.Decrement(ref Count);
    }

    public void StartWriting()
    {
        long ct;
        SpinWait sw = new SpinWait();
        for (ct = Interlocked.CompareExchange(ref Count, -1, 0);
             ct != 0;
             ct = Interlocked.CompareExchange(ref Count, -1, 0))
            sw.SpinOnce();
    }

    public void EndWriting()
    {
        if (Interlocked.CompareExchange(ref Count, 0, -1) != -1)
            throw new InvalidOperationException("Reverse semaphore wasn't in write mode.");
    }
}