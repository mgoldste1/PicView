using PicView.Avalonia.FileSystem;
using PicView.Core.Config;

namespace PicView.Labelizer.Tests;

[Collection(SettingsCollection.Name)]
public sealed class DeleteManagerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "PicViewLabelizerTests_" + Guid.NewGuid());

    public DeleteManagerTests()
    {
        Directory.CreateDirectory(_dir);
        SettingsManager.SetDefaults();
        SettingsManager.Settings!.Labeling = new LabelSettings();
    }

    [Fact]
    public void MoveCompanionVideo_SettingOff_LeavesVideoInPlace()
    {
        SettingsManager.Settings!.Labeling.MoveToDeletedFolderOnDelete = false;
        var (image, video) = CreateGridPair("clip");

        DeleteManager.MoveCompanionVideoAndRecord(image, recycle: true);

        Assert.True(File.Exists(video));
        Assert.False(Directory.Exists(Path.Combine(_dir, DeleteManager.DeletedFolderName)));
    }

    [Fact]
    public void MoveCompanionVideo_SettingOn_MovesVideoToDeletedFolder()
    {
        SettingsManager.Settings!.Labeling.MoveToDeletedFolderOnDelete = true;
        var (image, video) = CreateGridPair("clip");

        DeleteManager.MoveCompanionVideoAndRecord(image, recycle: true);

        Assert.False(File.Exists(video));
        Assert.True(File.Exists(Path.Combine(_dir, DeleteManager.DeletedFolderName, "clip.mp4")));
    }

    private (string Image, string Video) CreateGridPair(string name)
    {
        var video = Path.Combine(_dir, name + ".mp4");
        var image = Path.Combine(_dir, name + ".mp4.grid.jpg");
        File.WriteAllText(video, "video");
        File.WriteAllText(image, "image");
        return (image, video);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_dir, true);
        }
        catch
        {
            // Best effort cleanup
        }
    }
}
