using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.ExtensionMethods;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxInstance : BasicService
{
    public override event CallForInteraction? OnThen;
    public override void TryEnter(StampedMap constants, IInteraction interaction)
    {
        using var pw = Playwright.CreateAsync().Result;
        var brw = pw.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false, }).Result;
        var fic = new FirefoxInstanceContainer(brw);
        try
        {
            OnThen?.Invoke(this, interaction.AppendCustom(fic));
        }
        finally
        {
            brw.DisposeAsync();
        }
    }
}