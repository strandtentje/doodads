using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.ExtensionMethods;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPage : BasicService
{
    public override event CallForInteraction? OnThen;
    public override void TryEnter(StampedMap constants, IInteraction interaction)
    {
        BasicException.ForNullOrEmpty(
            PrimaryOrRegister(constants, interaction),
            "Name for page req'd",
            out string pageName);
        BasicException.ForCustom(interaction, out FirefoxInstanceContainer fic);
        if (!fic.OpenPages.TryGetValue(pageName, out var openPage))
        {
            fic.OpenPages[pageName] = openPage = new PageWrapper(fic.Browser.NewPageAsync(
                new BrowserNewPageOptions() { ViewportSize = null, }).Result);
        }
        OnThen?.Invoke(this, interaction.AppendCustom(openPage));
    }
}