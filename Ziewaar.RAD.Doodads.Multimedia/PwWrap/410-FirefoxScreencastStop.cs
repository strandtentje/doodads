using Ziewaar.RAD.Doodads.BigBuffer;
using Ziewaar.RAD.Doodads.CommonComponents.LiteralSource;
using Ziewaar.RAD.Doodads.CoreLibrary.Data;
using Ziewaar.RAD.Doodads.CoreLibrary.Interfaces;
using Ziewaar.RAD.Doodads.CoreLibrary.Predefined;
using Ziewaar.RAD.Doodads.Multimedia.PwWrap.Support;

namespace Ziewaar.RAD.Doodads.Multimedia.PwWrap;

public class FirefoxPageScreencastStop : FirefoxPageMutator
{
    public override void TryMutate(StampedMap constants, IInteraction interaction, PageWrapper page)
    {
        page.StopScreencast();
        var por = PrimaryOrRegister(constants, interaction);
        if (string.IsNullOrWhiteSpace(por) || !File.Exists(por))
            return;
        BasicException.ForInteraction(interaction, out BigBufferInteraction bbi);
        var finf = new FileInfo(por);
        var mime = MimeMapping.GetMimeInfo(finf);
        BasicException.ForConstraint(finf.Length, 0, int.MaxValue, "file too big as final file");
        bbi.Update(mime.MimeType, (int)finf.Length, File.ReadAllBytes(finf.FullName));
    }
}