using System.Text.Json;
using Meitou.Modding;

namespace ContainerColors.Tests;

/// <summary>
/// The manifest and the code agree: the loader refuses a mod whose entry is missing or whose id differs from what its code registers under.
/// </summary>
public sealed class ManifestTests
{
    [Fact]
    public void The_manifest_names_the_entry_and_its_id()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "meitou.json")));
        var root = manifest.RootElement;

        var entry = typeof(ContainerColorsMod).Assembly.GetType(root.GetProperty("entry").GetString()!);

        Assert.NotNull(entry);
        Assert.True(typeof(IMod).IsAssignableFrom(entry));
        Assert.Equal(ContainerColorsMod.Id, root.GetProperty("id").GetString());
    }

    /// <summary>
    /// The floor is Meitou 0.54.0 or newer, the first release with the Highlight toggles setting (ModFrame.Highlighting), which the outlines follow.
    /// </summary>
    [Fact]
    public void The_floor_has_the_games_highlight_toggle()
    {
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "meitou.json")));
        string range = manifest.RootElement.GetProperty("gameVersion").GetString()!;

        Assert.StartsWith(">=", range);
        Assert.True(Version.Parse(range[2..].Split(' ')[0]) >= new Version(0, 54, 0));
        Assert.NotNull(typeof(ModFrame).GetProperty("Highlighting"));
    }
}
