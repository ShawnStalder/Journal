using Journal.Core.Models;
using Journal.Core.Rendering;

namespace Journal.Tests;

public sealed class AttachmentOpenPolicyTests
{
    [Theory]
    [InlineData("Deploy.ps1")]
    [InlineData("build.CMD")]
    [InlineData("setup.bat")]
    [InlineData("tweak.reg")]
    [InlineData("helper.vbs")]
    public void GetOpenAction_OpensScriptsAsText(string fileName)
    {
        Assert.Equal(AttachmentOpenAction.TextEditor, AttachmentOpenPolicy.GetOpenAction(fileName));
    }

    [Theory]
    [InlineData("tool.exe")]
    [InlineData("installer.MSI")]
    [InlineData("shortcut.lnk")]
    [InlineData("app.hta")]
    public void GetOpenAction_OnlyShowsProgramsInTheirFolder(string fileName)
    {
        Assert.Equal(AttachmentOpenAction.ShowInFolder, AttachmentOpenPolicy.GetOpenAction(fileName));
    }

    [Theory]
    [InlineData("report.pdf")]
    [InlineData("data.csv")]
    [InlineData("readme.txt")]
    [InlineData("Dockerfile")]
    public void GetOpenAction_OpensOtherFilesWithTheirDefaultApplication(string fileName)
    {
        Assert.Equal(AttachmentOpenAction.DefaultApplication, AttachmentOpenPolicy.GetOpenAction(fileName));
    }
}
