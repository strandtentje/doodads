using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageMouseRel : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        var xyParts = PrimaryOrRegisterParts(constants, interaction, ',', ':', '-', 'x');
        var xPart = xyParts.ElementAtOrDefault(0);
        var yPart = xyParts.ElementAtOrDefault(1);
        BasicException.ForConstraint(xPart, -page.Width, page.Width, "mouse horizontal out of bounds",
            out var xAdj);
        BasicException.ForConstraint(yPart, -page.Height, page.Height, "mouse vertical out of bounds",
            out var yAdj);
        page.MouseX = Math.Clamp(page.MouseX + xAdj, 0, page.Width);
        page.MouseY = Math.Clamp(page.MouseY + yAdj, 0, page.Height);
        page.Page.Mouse.MoveAsync(page.MouseX, page.MouseY, new MouseMoveOptions() { Steps = 4, });
    }
}