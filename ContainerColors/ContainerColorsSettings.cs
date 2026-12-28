using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The mod's settings on the Settings screen's Mods page (docs/container-colors.md "Settings"); the page sets them on the interface's thread and
/// the frame callback reads them.
/// </summary>
public sealed class ContainerColorsSettings
{
    /// <summary>
    /// Whether the Highlight key outlines your own containers and storage buildings, in green.
    /// </summary>
    [Setting("Outline your containers", Hint = "Alt outlines your own containers and storage buildings in green.")]
    public bool Shown { get; set; } = true;

    /// <summary>
    /// Whether the Highlight key outlines the containers you can take from without stealing, in blue.
    /// </summary>
    [Setting("Outline free containers", Hint = "Alt outlines the containers you can take from without stealing (nobody's, a ruin's, a camp's) in blue.")]
    public bool FreeContainers { get; set; } = true;

    /// <summary>
    /// Whether the Highlight key outlines the containers a take from would be a theft, in red.
    /// </summary>
    [Setting("Outline containers to steal from", Hint = "Alt outlines the containers where taking anything is a theft in red.")]
    public bool TheftContainers { get; set; } = true;

    /// <summary>
    /// Whether your machines and furniture with jobs (crafting and research benches, farms, wells, worked machines) and the training dummies are
    /// outlined in gold.
    /// </summary>
    [Setting("Outline machines", Hint = "Alt outlines your machines and furniture with jobs (crafting and research benches, farms, wells, machines someone works) and training dummies in gold.")]
    public bool Furniture { get; set; } = true;

    /// <summary>
    /// Whether the beds you would pay rent to sleep in (an inn's or a bar's) are outlined in yellow. Shown only on a game that names them
    /// (<see cref="RentableBedHook"/>).
    /// </summary>
    [Setting("Outline rentable beds", Hint = "Alt outlines the beds you can pay to sleep in, at inns and bars, in yellow.",
        VisibleWhen = nameof(RentableBedHook))]
    public bool RentableBeds { get; set; } = true;

    /// <summary>
    /// How many times the game's default Highlight range the Highlight key reaches for the mod's outlines, 1 to 5.
    /// </summary>
    [Setting("Highlight range", Hint = "Multiplies how far from the middle of the view Alt outlines things, up to five times the game's Highlight range. A long range can lower the frame rate in crowded towns.",
        Min = HighlightRange.MinScale, Max = HighlightRange.MaxScale, Step = 0.5)]
    public double RangeScale { get; set; } = HighlightRange.MinScale;

    /// <summary>
    /// Whether a press of the Highlight key switches the mod's outlines on and the next switches them off, instead of showing them while it is
    /// held. Hidden on a game with its own Highlight toggles setting (<see cref="EngineToggleHook"/>), which the outlines then follow.
    /// </summary>
    [Setting("Alt toggles outlines", Hint = "Press Alt once to show the outlines of containers, beds and machines and again to hide them, instead of holding it. Characters are still outlined only while Alt is held.",
        VisibleWhen = nameof(OwnToggle))]
    public bool AltToggles { get; set; }

    /// <summary>
    /// Whether the game tells mods whether its Highlight view shows (ModFrame.Highlighting, its Highlight toggles setting); set by the mod,
    /// never shown.
    /// </summary>
    public bool EngineToggleHook { get; set; }

    /// <summary>
    /// Whether the mod's own Alt toggle is offered: only on a game without the Highlight toggles setting.
    /// </summary>
    public bool OwnToggle => !EngineToggleHook;

    /// <summary>
    /// Whether any kind of container is outlined.
    /// </summary>
    public bool AnyContainers => Shown || FreeContainers || TheftContainers;

    /// <summary>
    /// Whether outlines of <paramref name="kind"/> are switched on (whether the game can name rentable beds is the hooks' to say).
    /// </summary>
    public bool Shows(HighlightKind kind) => kind switch
    {
        HighlightKind.Own => Shown,
        HighlightKind.Free => FreeContainers,
        HighlightKind.Theft => TheftContainers,
        HighlightKind.RentableBed => RentableBeds,
        _ => Furniture,
    };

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
