using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageMouseAbs : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        var xyParts = PrimaryOrRegisterParts(constants, interaction, ',', ':', '-', 'x');
        var xPart = xyParts.ElementAtOrDefault(0);
        var yPart = xyParts.ElementAtOrDefault(1);
        BasicException.ForConstraint(xPart, 0, page.Width, "mouse horizontal out of bounds",
            out var xPos);
        BasicException.ForConstraint(yPart, 0, page.Height, "mouse vertical out of bounds",
            out var yPos);
        page.Page.Mouse.MoveAsync(page.MouseX = xPos, page.MouseY = yPos, new MouseMoveOptions() { Steps = 4, });
    }
}