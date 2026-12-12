using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The mod's settings on the Settings screen's Mods page (docs/container-colors.md "Settings"); the page sets them on the interface's thread and
/// the frame callback reads them.
/// </summary>
public sealed class ContainerColorsSettings
{
    /// <summary>
    /// Whether holding the Highlight key outlines containers at all.
    /// </summary>
    [Setting("Container colours", Hint = "Hold Alt to outline nearby containers: yours green, free to take blue, stealing red.")]
    public bool Shown { get; set; } = true;

    /// <summary>
    /// Whether your furniture with jobs (crafting and research benches, farms, wells, worked machines) and the training dummies are outlined in gold too.
    /// </summary>
    [Setting("Outline furniture", Hint = "Also outline your furniture with jobs (crafting and research benches, farms, wells, machines someone works) and training dummies, in gold.",
        VisibleWhen = nameof(Shown))]
    public bool Furniture { get; set; } = true;

    /// <summary>
    /// How far from the camera's focus objects are outlined, in world units.
    /// </summary>
    [Setting("Outline range", Hint = "How far from the middle of the view containers and furniture are outlined.", Min = 200, Max = 3000,
        Step = 100, VisibleWhen = nameof(Shown))]
    public double Range { get; set; } = 1000;

    /// <summary>
    /// The mod version whose What's new window the player closed ("" for none; GutenStructure docs/whats-new.md). Never shown in the menu.
    /// </summary>
    [Setting("What's new seen at", VisibleWhen = nameof(HideSeenVersion))]
    public string SeenVersion { get; set; } = "";

    /// <summary>
    /// Always false: hides <see cref="SeenVersion"/> from the settings page.
    /// </summary>
    public bool HideSeenVersion => false;
}
