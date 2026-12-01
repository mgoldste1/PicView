namespace PicView.Labelizer.Tests;

/// <summary>
/// Tests that touch the static <see cref="PicView.Core.Config.SettingsManager.Settings"/> must not run in parallel.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class SettingsCollection
{
    public const string Name = "Settings";
}
