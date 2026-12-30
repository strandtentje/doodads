using Ziewaar.RAD.Doodads.CoreLibrary;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;

namespace Ziewaar.RAD.Doodads.BigBuffer;

public class HaveBigBuffer : BasicService
{
    public override event CallForInteraction? OnThen;
    public override void TryEnter(StampedMap constants, IInteraction interaction)
    {
        BasicException.ForNullOrEmpty(Named(constants, "maxsize"), "max buf size req'd", out var byteSizeString);
        BasicException.ForNullOrEmpty(PrimaryOrRegister(constants, interaction), "buffer name required", out var bufferNameString);
        var maxSize = byteSizeString.ParseByteSize();
        BasicException.ForConstraint(maxSize, 1L, int.MaxValue, "max buffer allocation out of range");
        using var bbi = new BigBufferInteraction(interaction, (int)maxSize);
        var nbbi = new NamedBigBufferInteraction(bufferNameString, bbi);
        OnThen?.Invoke(this, nbbi);
    }
}