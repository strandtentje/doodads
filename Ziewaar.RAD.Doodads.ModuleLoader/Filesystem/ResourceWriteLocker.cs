#nullable enable
namespace Ziewaar.RAD.Doodads.ModuleLoader.Filesystem;
#pragma warning disable CS0162
public class ResourceWriteLocker<TResource>(TResource blankCopy)
    where TResource : IDisposable
{
    private readonly ReverseSemaphore ReadWriteControl = new();
    private readonly TResource BlankCopy = blankCopy;
    private TResource WorkingCopy = blankCopy;

    public void SetReplacement(TResource newResource)
    {
        TResource oldCopy;
        ReadWriteControl.StartWriting();
        try
        {
            oldCopy = WorkingCopy;
            WorkingCopy = newResource;
        }
        finally
        {
            ReadWriteControl.EndWriting();
        }

        if (!ReferenceEquals(BlankCopy, oldCopy))
            oldCopy?.Dispose();
    }

    public ConsumedResource<TResource> Use() => new(ReadWriteControl.StartReading(), WorkingCopy);
}