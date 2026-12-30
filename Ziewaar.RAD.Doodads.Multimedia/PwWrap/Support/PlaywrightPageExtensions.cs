using Microsoft.Playwright;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public static class PlaywrightPageExtensions
{
    public static int GetWidth(this IPage page) => page.ViewportSize?.Width ?? 0;
    public static int GetHeight(this IPage page) => page.ViewportSize?.Height ?? 0;
}