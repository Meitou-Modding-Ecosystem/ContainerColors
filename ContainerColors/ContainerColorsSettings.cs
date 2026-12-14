using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The mod's settings on the Settings screen's Mods page (docs/container-colors.md "Settings"); the page sets them on the interface's thread and
/// the frame callback reads them.
/// </summary>
public sealed class ContainerColorsSettings
{
    /// <summary>
    /// Whether holding the Highlight key outlines containers, your storage buildings among them.
    /// </summary>
    [Setting("Outline containers", Hint = "Hold Alt to outline nearby containers: yours green, free to take blue, stealing red.")]
    public bool Shown { get; set; } = true;

    /// <summary>
    /// Whether your machines and furniture with jobs (crafting and research benches, farms, wells, worked machines) and the training dummies are
    /// outlined in gold.
    /// </summary>
    [Setting("Outline machines", Hint = "Hold Alt to outline your machines and furniture with jobs (crafting and research benches, farms, wells, machines someone works) and training dummies, in gold.")]
    public bool Furniture { get; set; } = true;

    /// <summary>
    /// Whether the beds you would pay rent to sleep in (an inn's or a bar's) are outlined in yellow. Shown only on a game that names them
    /// (<see cref="RentableBedHook"/>).
    /// </summary>
    [Setting("Outline rentable beds", Hint = "Hold Alt to outline the beds you can pay to sleep in, at inns and bars, in yellow.",
        VisibleWhen = nameof(RentableBedHook))]
    public bool RentableBeds { get; set; } = true;

    /// <summary>
    /// Whether holding the Highlight key outlines characters, as the game does; off leaves only the one under the pointer. Shown only on a game
    /// that lets mods change the character outlines (<see cref="CharacterHook"/>).
    /// </summary>
    [Setting("Outline characters", Hint = "Hold Alt to outline nearby characters, as the game does. Off outlines only the one under the pointer.",
        VisibleWhen = nameof(CharacterHook))]
    public bool Characters { get; set; } = true;

    /// <summary>
    /// How many times the game's Highlight range the Highlight key reaches, 1 to 5.
    /// </summary>
    [Setting("Highlight range", Hint = "Multiplies how far from the middle of the view Alt outlines things, up to five times the game's Highlight range. A long range can lower the frame rate in crowded towns.",
        Min = HighlightRange.MinScale, Max = HighlightRange.MaxScale, Step = 0.5)]
    public double RangeScale { get; set; } = HighlightRange.MinScale;

    /// <summary>
    /// Whether the game lets mods change the Highlight key's character outlines (ModContext.AddHighlightReachFilter); set by the mod, never shown.
    /// </summary>
    public bool CharacterHook { get; set; }

    /// <summary>
    /// Whether the game names the beds the player would rent and the object each bed is drawn as (WorldSnapshot.RentableBeds, BedSpot.Piece); set
    /// by the mod, never shown.
    /// </summary>
    public bool RentableBedHook { get; set; }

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
