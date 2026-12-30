using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;

namespace Ziewaar.RAD.Doodads.BigBuffer;

public class BigBufferInteraction(IInteraction interaction, int maxSize) : IInteraction, IDisposable
{
    private readonly EventWaitHandle ReadySignal = new(false, EventResetMode.AutoReset);
    private readonly Lock ExchangeLock = new();
    private byte[] Allocation = new byte[maxSize];
    private string CurrentPayloadMime = "application/octet-stream";
    private int CurrentPayloadSize;
    private long CurrentVersion;
    public IInteraction Stack { get; } = interaction;
    public object Register { get; } = interaction.Register;
    public IReadOnlyDictionary<string, object> Memory { get; } = interaction.Memory;

    public void Update(string contentType, int contentLength, byte[] newData)
    {
        lock (ExchangeLock)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(contentLength, Allocation.Length);
            this.CurrentPayloadMime = contentType;
            this.CurrentPayloadSize = contentLength;
            this.CurrentVersion++;
            Array.Copy(newData, 0, Allocation, 0, contentLength);
        }
        ReadySignal.Set();
    }

    public delegate void UpdateCallback(string contentType, int contentLength, byte[] data);

    public long TryWaitForUpdate(long currentVersion, UpdateCallback callback, int timeout = Timeout.Infinite)
    {
        lock (ExchangeLock)
        {
            if (this.CurrentVersion == -1)
                return -1;
            if (currentVersion != this.CurrentVersion)
            {
                callback(this.CurrentPayloadMime, this.CurrentPayloadSize, this.Allocation);
                return this.CurrentVersion;
            }
        }

        if (!ReadySignal.WaitOne(timeout))
            return this.CurrentVersion;

        lock (ExchangeLock)
        {
            callback(this.CurrentPayloadMime, this.CurrentPayloadSize, this.Allocation);
            return this.CurrentVersion;
        }
    }

    public void Dispose()
    {
        lock (ExchangeLock)
        {
            CurrentVersion = -1;
            CurrentPayloadSize = 0;
            Array.Resize(ref Allocation, 0);
        }

        ReadySignal.Dispose();
    }
}