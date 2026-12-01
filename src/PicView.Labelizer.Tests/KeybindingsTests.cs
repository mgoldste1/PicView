using System.Text.Json;
using PicView.Core.WindowsNT;

namespace PicView.Labelizer.Tests;

public class KeybindingsTests
{
    [Fact]
    public void WindowsDefaults_F5_IsForceRefresh()
    {
        var options = new JsonSerializerOptions { AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip };
        var bindings = JsonSerializer.Deserialize<Dictionary<string, string>>(WindowsKeybindings.DefaultKeybindings, options);

        Assert.NotNull(bindings);
        Assert.Equal("ForceRefresh", bindings["F5"]);
    }
}
