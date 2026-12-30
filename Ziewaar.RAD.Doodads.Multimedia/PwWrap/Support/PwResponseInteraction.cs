using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public class PwResponseInteraction(IInteraction interaction, IResponse response) : IInteraction
{
    public IInteraction Stack => interaction;
    public object Register => response.Status;
    public IReadOnlyDictionary<string, object> Memory { get; } = new FirefoxResponseDictionary(response);
}