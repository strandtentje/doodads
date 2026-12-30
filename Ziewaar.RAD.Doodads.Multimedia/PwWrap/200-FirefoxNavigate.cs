using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageNavigate : FirefoxPageMutator
{
    public override event CallForInteraction? OnThen;
    public override event CallForInteraction? OnElse;

    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        BasicException.ForNullOrEmpty(PrimaryOrRegister(constants, interaction), "URL for page req'd",
            out string pageUrl);
        var responseCandidate = page.Page.GotoAsync(pageUrl).Result;
        BasicException.ForNotNull(responseCandidate, out var response);
        IInteraction pwResponseInteraction = new PwResponseInteraction(interaction, response);
        if (response.Ok || BoolConst(constants, "alwaysok"))
            OnThen?.Invoke(this, pwResponseInteraction);
        else
            OnElse?.Invoke(this, pwResponseInteraction);
    }
}