using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public abstract class FirefoxPageMutator : BasicService
{
    public override void TryEnter(StampedMap constants, IInteraction interaction)
    {
        BasicException.ForCustom(interaction, out PageWrapper page);
        TryMutate(constants, interaction, page);
    }

    // ReSharper disable once MemberCanBeProtected.Global fuck off rider
    public abstract void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page);
}