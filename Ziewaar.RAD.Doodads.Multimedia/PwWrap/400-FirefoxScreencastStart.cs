using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.BigBuffer;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageScreencastStart : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        BasicException.ForInteraction(interaction, out BigBufferInteraction bbi);
        var sci = new ScreencastInteraction(interaction, bbi);
        page.StartScreencast(new ScreencastStartOptions() { Fps = 5, OnFrame = sci.NewFrame, Quality = 50, });
    }
}