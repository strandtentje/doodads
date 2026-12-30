using Microsoft.Playwright;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public class PageWrapper(IPage ipage) : IDisposable
{
    public readonly IPage Page = ipage;
    public int MouseX = ipage.GetWidth() / 2, MouseY = ipage.GetHeight() / 2;
    private IAsyncDisposable? ActiveScreencast;

    public int Width => this.Page.GetWidth();
    public int Height => this.Page.GetHeight();

    public void StartScreencast(ScreencastStartOptions options)
    {
        this.ActiveScreencast ??= Page.Screencast.StartAsync(options).Result;
    }

    public void StopScreencast()
    {
        if (this.ActiveScreencast != null)
        {
            this.ActiveScreencast.DisposeAsync();
            Page.Screencast.StopAsync();
        }
    }

    public void Dispose()
    {
        this.ActiveScreencast?.DisposeAsync();
        this.Page.CloseAsync(new PageCloseOptions() { RunBeforeUnload = false, });
        this.Page.DisposeAsync();
    }
}