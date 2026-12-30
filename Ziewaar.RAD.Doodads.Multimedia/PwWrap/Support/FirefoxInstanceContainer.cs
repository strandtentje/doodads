using Microsoft.Playwright;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public class FirefoxInstanceContainer(IBrowser browser)
{
    public IBrowser Browser { get; } = browser;
    public readonly SortedList<string, PageWrapper> OpenPages = new();

}