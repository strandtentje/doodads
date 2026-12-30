using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageMouseClick : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        var mb = BoolConst(constants, "rmb") ? MouseButton.Right : MouseButton.Left;
        page.Page.Mouse.ClickAsync(page.MouseX, page.MouseY, new MouseClickOptions() { Button = mb, });
    }
}