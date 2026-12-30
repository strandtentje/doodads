using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;

namespace Ziewaar.RAD.Doodads.BigBuffer;

public class RecallBigBuffer : BasicService
{
    public override event CallForInteraction? OnThen;
    public override void TryEnter(StampedMap constants, IInteraction interaction)
    {
        BasicException.ForNullOrEmpty(PrimaryOrRegister(constants, interaction), "buffer name required", out var bns);
        BasicException.ForInteraction(interaction, x => StringComparer.Ordinal.Equals(x.BufferName, bns),
            out NamedBigBufferInteraction nbbi);
        OnThen?.Invoke(this, nbbi.Unnamed);
    }
}