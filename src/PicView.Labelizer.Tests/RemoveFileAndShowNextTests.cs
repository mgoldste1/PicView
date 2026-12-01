using PicView.Core.Config;
using PicView.Core.Models;
using PicView.Core.Navigation.Interfaces;
using PicView.Core.Preloading;
using PicView.Core.ViewModels;
using R3;

namespace PicView.Labelizer.Tests;

[Collection(SettingsCollection.Name)]
public class RemoveFileAndShowNextTests
{
    public RemoveFileAndShowNextTests()
    {
        ObservableSystem.DefaultFrameProvider = new ImmediateFrameProvider();
        SettingsManager.SetDefaults();
    }

    [Theory]
    [InlineData(0, 0, "b.jpg")] // first removed -> next image takes position 0
    [InlineData(1, 1, "c.jpg")] // middle removed -> next image takes position 1
    [InlineData(2, 1, "b.jpg")] // last removed -> new last image
    public async Task RemovesFileAndTargetsSamePosition(int removeIndex, int expectedIndex, string expectedName)
    {
        var tab = CreateTab("a.jpg", "b.jpg", "c.jpg");
        var path = tab.ImageIterator.Files[removeIndex].FullName;
        tab.ImageIterator.SetCurrentIndex(removeIndex);

        var removed = await tab.ImageIterator.RemoveFileAndShowNextAsync(path, tab.GetTabCancellation());

        Assert.True(removed);
        Assert.Equal(2, tab.ImageIterator.Files.Count);
        Assert.Equal(expectedIndex, tab.ImageIterator.CurrentIndex);
        Assert.Equal(expectedName, tab.ImageIterator.Files[tab.ImageIterator.CurrentIndex].Name);
    }

    [Fact]
    public async Task UnknownFile_ReturnsFalseAndLeavesList()
    {
        var tab = CreateTab("a.jpg", "b.jpg");
        tab.ImageIterator.SetCurrentIndex(1);

        var removed = await tab.ImageIterator.RemoveFileAndShowNextAsync(@"C:\nope\x.jpg", tab.GetTabCancellation());

        Assert.False(removed);
        Assert.Equal(2, tab.ImageIterator.Files.Count);
        Assert.Equal(1, tab.ImageIterator.CurrentIndex);
    }

    [Fact]
    public async Task OnlyFile_EmptiesList()
    {
        var tab = CreateTab("a.jpg");
        tab.ImageIterator.SetCurrentIndex(0);

        var removed = await tab.ImageIterator.RemoveFileAndShowNextAsync(tab.ImageIterator.Files[0].FullName, tab.GetTabCancellation());

        Assert.True(removed);
        Assert.Empty(tab.ImageIterator.Files);
    }

    private static TabViewModel CreateTab(params string[] names)
    {
        var tab = new TabViewModel(_ => { }, null!);
        tab.Initialize(new StubImageCache(), new StubThumbnailCache(), new StubThumbnailLoader());
        var dir = Path.Combine(Path.GetTempPath(), "PicViewLabelizerIter");
        var files = names.Select(n => new FileInfo(Path.Combine(dir, n))).ToList();
        tab.ImageIterator.Initialize(files);
        return tab;
    }

    private sealed class ImmediateFrameProvider : FrameProvider
    {
        public override long GetFrameCount() => 0;
        public override void Register(IFrameRunnerWorkItem callback) => callback.MoveNext(0);
    }

    private sealed class StubImageCache : IImageCache
    {
        public Task<ImageModel?> LoadAsync(uint ownerId, int index, IReadOnlyList<FileInfo> list, CancellationToken ct = default) =>
            Task.FromResult<ImageModel?>(null);
        public bool TryGet(FileInfo f, out PreLoadValue? value) { value = null; return false; }
        public void Clear(uint ownerId) { }
        public void Add(uint ownerId, int index, PreLoadValue preLoadValue, int listCount, bool isReverse) { }
        public bool TryAdd(uint ownerId, int index, PreLoadValue preLoadValue, int listCount, bool isReverse, out PreLoadValue? value) { value = null; return false; }
        public void Preload(uint ownerId, int currentIndex, bool reversed, IReadOnlyList<FileInfo> files, CancellationToken token) { }
        public void RemoveOwner(uint ownerId) { }
        public void RegisterOwner(uint ownerId) { }
        public void Clear(TabViewModel tab, string directory) { }
        public void EvictPath(string fullPath) { }
        public void Resynchronize(uint ownerId, IReadOnlyList<FileInfo> files) { }
        public ValueTask<bool> WaitForLoadingCompleteAsync(uint ownerId, int index, IReadOnlyList<FileInfo> list, CancellationToken ct = default) =>
            ValueTask.FromResult(false);
    }

    private sealed class StubThumbnailCache : IThumbnailCache
    {
        public void Add(uint ownerId, string path, object thumbnail) { }
        public bool TryGet(string path, out object? thumbnail) { thumbnail = null; return false; }
        public void Remove(string path) { }
        public void RemoveOwner(uint ownerId) { }
        public void Clear() { }
        public bool IsEmpty() => true;
    }

    private sealed class StubThumbnailLoader : IThumbnailLoader
    {
        public ValueTask<object?> GetThumbnailAsync(FileInfo file) => ValueTask.FromResult<object?>(null);
        public ValueTask<object?> GetThumbnailAsync(FileInfo file, uint size) => ValueTask.FromResult<object?>(null);
        public object? GetExifThumbnail(FileInfo file) => null;
    }
}
