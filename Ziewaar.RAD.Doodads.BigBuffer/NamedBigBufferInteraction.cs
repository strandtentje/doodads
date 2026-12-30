using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;

namespace Ziewaar.RAD.Doodads.BigBuffer;

public class NamedBigBufferInteraction(string bufferNameString, BigBufferInteraction bbi) : IInteraction
{
    public string BufferName { get; } = bufferNameString;
    public BigBufferInteraction Unnamed { get; } = bbi;
    public IInteraction Stack { get; } = bbi.Stack;
    public object Register { get; } = bbi.Register;
    public IReadOnlyDictionary<string, object> Memory { get; } = bbi.Memory;
}