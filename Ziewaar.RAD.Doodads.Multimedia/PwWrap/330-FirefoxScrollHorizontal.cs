using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageScrollHorizontal : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        BasicException.ForConstraint(PrimaryOrRegister(constants, interaction), -512, 512, "scroll out of range",
            out var sc);
        page.Page.Mouse.WheelAsync(0, sc);
    }
}