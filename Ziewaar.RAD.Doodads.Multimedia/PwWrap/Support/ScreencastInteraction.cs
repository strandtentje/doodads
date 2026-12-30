using Microsoft.Playwright;
using Ziewaar.RAD.Doodads.BigBuffer;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

public class ScreencastInteraction(IInteraction interaction, BigBufferInteraction bbi) : IInteraction
{
    public Task NewFrame(ScreencastFrame arg)
    {
        bbi.Update(contentType: "image/jpeg", contentLength: arg.Data.Length, newData: arg.Data);
        return Task.CompletedTask;
    }

    public IInteraction Stack { get; } = interaction;
    public object Register { get; } = interaction.Register;
    public IReadOnlyDictionary<string, object> Memory { get; } = interaction.Memory;
}