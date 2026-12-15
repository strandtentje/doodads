#nullable enable
namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
#pragma warning disable CS0162
public class ConsumedResource<TResource>(ReverseSemaphoreReadingTicket ticket, TResource item)
    : IDisposable where TResource : IDisposable
{
    public TResource Payload =>
        ticket.IsDisposed ? throw new ObjectDisposedException(nameof(ConsumedResource<>)) : item;

    public void Dispose() => ticket.Dispose();
}