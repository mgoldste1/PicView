using PicView.Avalonia.FileSystem;
using PicView.Core.Config;

namespace PicView.Labelizer.Tests;

public class LabelStemTests
{
    private static LabelSettings WithSeparator(string separator) => new() { LabelSeparator = separator };

    [Theory]
    [InlineData("_", "photo_red", "red")]
    [InlineData("_", "photo", null)]
    [InlineData("_({LABEL})", "photo_(red)", "red")]
    [InlineData("{LABEL}_{FILENAME}", "red_photo", "red")]
    public void GetCurrentLabel_ParsesLabel(string separator, string stem, string? expected)
    {
        Assert.Equal(expected, LabelHelper.GetCurrentLabel(stem, WithSeparator(separator)));
    }

    [Theory]
    [InlineData("_", "photo_red", "photo")]
    [InlineData("_", "photo", "photo")]
    [InlineData("_({LABEL})", "photo_(red)", "photo")]
    [InlineData("{LABEL}_{FILENAME}", "red_photo", "photo")]
    public void StripLabelFromStem_RemovesLabel(string separator, string stem, string expected)
    {
        Assert.Equal(expected, LabelHelper.StripLabelFromStem(stem, WithSeparator(separator)));
    }

    [Theory]
    [InlineData("_", "photo", "Red", "photo_red")]
    [InlineData("_({LABEL})", "photo", "red", "photo_(red)")]
    [InlineData("{LABEL}_{FILENAME}", "photo", "red", "red_photo")]
    public void BuildLabeledStem_RoundTrips(string separator, string clean, string label, string expected)
    {
        var settings = WithSeparator(separator);
        var built = LabelHelper.BuildLabeledStem(clean, label, settings);

        Assert.Equal(expected, built);
        Assert.Equal(clean, LabelHelper.StripLabelFromStem(built, settings));
        Assert.Equal(label.ToLowerInvariant(), LabelHelper.GetCurrentLabel(built, settings));
    }
}
