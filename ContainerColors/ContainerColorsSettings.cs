using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The mod's settings on the Settings screen's Mods page (docs/container-colors.md "Settings"); the page sets them on the interface's thread and
/// the frame callback reads them.
/// </summary>
public sealed class ContainerColorsSettings
{
    /// <summary>
    /// Whether the Highlight key outlines your own containers and storage buildings.
    /// </summary>
    [Setting("Outline your containers", Hint = "Alt outlines your own containers and storage buildings.")]
    public bool Shown { get; set; } = true;

    /// <summary>
    /// Whether the Highlight key outlines the containers you can take from without stealing.
    /// </summary>
    [Setting("Outline free containers", Hint = "Alt outlines the containers you can take from without stealing (nobody's, a ruin's, a camp's).")]
    public bool FreeContainers { get; set; } = true;

    /// <summary>
    /// Whether the Highlight key outlines the containers a take from would be a theft.
    /// </summary>
    [Setting("Outline containers to steal from", Hint = "Alt outlines the containers where taking anything is a theft.")]
    public bool TheftContainers { get; set; } = true;

    /// <summary>
    /// Whether your machines and furniture with jobs (crafting and research benches, farms, wells, worked machines) and the training dummies are
    /// outlined.
    /// </summary>
    [Setting("Outline machines", Hint = "Alt outlines your machines and furniture with jobs (crafting and research benches, farms, wells, machines someone works) and training dummies.")]
    public bool Furniture { get; set; } = true;

    /// <summary>
    /// Whether the beds you would pay rent to sleep in (an inn's or a bar's) are outlined. Shown only on a game that names them
    /// (<see cref="RentableBedHook"/>).
    /// </summary>
    [Setting("Outline rentable beds", Hint = "Alt outlines the beds you can pay to sleep in at inns and bars.",
        VisibleWhen = nameof(RentableBedHook))]
    public bool RentableBeds { get; set; } = true;

    /// <summary>
    /// How many times the game's default Highlight range the Highlight key reaches for the mod's outlines, 1 to 5.
    /// </summary>
    [Setting("Highlight range", Hint = "Multiplies how far from the middle of the view Alt outlines things, up to five times the game's Highlight range. A long range can lower the frame rate in crowded towns.",
        Min = HighlightRange.MinScale, Max = HighlightRange.MaxScale, Step = 0.5)]
    public double RangeScale { get; set; } = HighlightRange.MinScale;

    /// <summary>
    /// Whether the visible insides of outlined characters, buildings and objects are tinted in the outline's colour (the game's look). Off keeps
    /// only the outline (<see cref="OutlineFill"/>). Shown only on a game where the mod can do it (<see cref="FillHook"/>).
    /// </summary>
    [Setting("Outline fill", Hint = "Tints the visible part of everything outlined, characters and buildings included, in the outline's colour. Off keeps only the outline.",
        VisibleWhen = nameof(FillHook))]
    public bool Fill { get; set; } = true;

    /// <summary>
    /// Whether the mod can turn the fill off on this game (OutlineFill.Available); set by the mod, never shown.
    /// </summary>
    public bool FillHook { get; set; }

    /// <summary>
    /// How strongly the outlines show, in percent: 100 is the game's strongest outline.
    /// </summary>
    [Setting("Outline strength", Hint = "How strongly the outlines show, from faint at 10 to the game's strongest at 100.",
        Min = OutlineColours.MinStrength, Max = OutlineColours.MaxStrength, Step = 5)]
    public int Strength { get; set; } = OutlineColours.MaxStrength;

    /// <summary>
    /// The outline colour of your containers: a named colour, or "Custom" for the sliders below it.
    /// </summary>
    [Setting("Your containers", Hint = "The colour Alt outlines them in. Custom mixes it from the red, green and blue sliders.", SubGroup = "Colours",
        Options = new[] { "Green", "Blue", "Red", "Gold", "Yellow", "White", "Orange", "Purple", "Pink", "Cyan", "Custom" })]
    public string OwnColour { get; set; } = "Green";

    /// <summary>
    /// The red of the custom colour of your containers, 0 to 255.
    /// </summary>
    [Setting("Red amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(OwnCustom))]
    public int OwnRed { get; set; } = 102;

    /// <summary>
    /// The green of the custom colour of your containers, 0 to 255.
    /// </summary>
    [Setting("Green amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(OwnCustom))]
    public int OwnGreen { get; set; } = 255;

    /// <summary>
    /// The blue of the custom colour of your containers, 0 to 255.
    /// </summary>
    [Setting("Blue amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(OwnCustom))]
    public int OwnBlue { get; set; } = 128;

    /// <summary>
    /// Whether the colour of your containers is mixed from its sliders, which then show.
    /// </summary>
    public bool OwnCustom => OwnColour == OutlineColours.Custom;

    /// <summary>
    /// The outline colour of free containers: a named colour, or "Custom" for the sliders below it.
    /// </summary>
    [Setting("Free containers", Hint = "The colour Alt outlines them in. Custom mixes it from the red, green and blue sliders.", SubGroup = "Colours",
        Options = new[] { "Green", "Blue", "Red", "Gold", "Yellow", "White", "Orange", "Purple", "Pink", "Cyan", "Custom" })]
    public string FreeColour { get; set; } = "Blue";

    /// <summary>
    /// The red of the custom colour of free containers, 0 to 255.
    /// </summary>
    [Setting("Red amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FreeCustom))]
    public int FreeRed { get; set; } = 115;

    /// <summary>
    /// The green of the custom colour of free containers, 0 to 255.
    /// </summary>
    [Setting("Green amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FreeCustom))]
    public int FreeGreen { get; set; } = 191;

    /// <summary>
    /// The blue of the custom colour of free containers, 0 to 255.
    /// </summary>
    [Setting("Blue amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FreeCustom))]
    public int FreeBlue { get; set; } = 255;

    /// <summary>
    /// Whether the colour of free containers is mixed from its sliders, which then show.
    /// </summary>
    public bool FreeCustom => FreeColour == OutlineColours.Custom;

    /// <summary>
    /// The outline colour of containers to steal from: a named colour, or "Custom" for the sliders below it.
    /// </summary>
    [Setting("Containers to steal from", Hint = "The colour Alt outlines them in. Custom mixes it from the red, green and blue sliders.", SubGroup = "Colours",
        Options = new[] { "Green", "Blue", "Red", "Gold", "Yellow", "White", "Orange", "Purple", "Pink", "Cyan", "Custom" })]
    public string TheftColour { get; set; } = "Red";

    /// <summary>
    /// The red of the custom colour of containers to steal from, 0 to 255.
    /// </summary>
    [Setting("Red amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(TheftCustom))]
    public int TheftRed { get; set; } = 255;

    /// <summary>
    /// The green of the custom colour of containers to steal from, 0 to 255.
    /// </summary>
    [Setting("Green amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(TheftCustom))]
    public int TheftGreen { get; set; } = 77;

    /// <summary>
    /// The blue of the custom colour of containers to steal from, 0 to 255.
    /// </summary>
    [Setting("Blue amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(TheftCustom))]
    public int TheftBlue { get; set; } = 56;

    /// <summary>
    /// Whether the colour of containers to steal from is mixed from its sliders, which then show.
    /// </summary>
    public bool TheftCustom => TheftColour == OutlineColours.Custom;

    /// <summary>
    /// The outline colour of machines: a named colour, or "Custom" for the sliders below it.
    /// </summary>
    [Setting("Machines", Hint = "The colour Alt outlines them in. Custom mixes it from the red, green and blue sliders.", SubGroup = "Colours",
        Options = new[] { "Green", "Blue", "Red", "Gold", "Yellow", "White", "Orange", "Purple", "Pink", "Cyan", "Custom" })]
    public string FurnitureColour { get; set; } = "Gold";

    /// <summary>
    /// The red of the custom colour of machines, 0 to 255.
    /// </summary>
    [Setting("Red amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FurnitureCustom))]
    public int FurnitureRed { get; set; } = 255;

    /// <summary>
    /// The green of the custom colour of machines, 0 to 255.
    /// </summary>
    [Setting("Green amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FurnitureCustom))]
    public int FurnitureGreen { get; set; } = 209;

    /// <summary>
    /// The blue of the custom colour of machines, 0 to 255.
    /// </summary>
    [Setting("Blue amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(FurnitureCustom))]
    public int FurnitureBlue { get; set; } = 102;

    /// <summary>
    /// Whether the colour of machines is mixed from its sliders, which then show.
    /// </summary>
    public bool FurnitureCustom => FurnitureColour == OutlineColours.Custom;

    /// <summary>
    /// The outline colour of rentable beds: a named colour, or "Custom" for the sliders below it.
    /// </summary>
    [Setting("Rentable beds", Hint = "The colour Alt outlines them in. Custom mixes it from the red, green and blue sliders.", SubGroup = "Colours",
        Options = new[] { "Green", "Blue", "Red", "Gold", "Yellow", "White", "Orange", "Purple", "Pink", "Cyan", "Custom" },
        VisibleWhen = nameof(RentableBedHook))]
    public string BedColour { get; set; } = "Yellow";

    /// <summary>
    /// The red of the custom colour of rentable beds, 0 to 255.
    /// </summary>
    [Setting("Red amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(BedCustom))]
    public int BedRed { get; set; } = 255;

    /// <summary>
    /// The green of the custom colour of rentable beds, 0 to 255.
    /// </summary>
    [Setting("Green amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(BedCustom))]
    public int BedGreen { get; set; } = 255;

    /// <summary>
    /// The blue of the custom colour of rentable beds, 0 to 255.
    /// </summary>
    [Setting("Blue amount", Hint = "0 to 255.", SubGroup = "Colours", Min = 0, Max = 255, Step = 5, VisibleWhen = nameof(BedCustom))]
    public int BedBlue { get; set; } = 51;

    /// <summary>
    /// Whether the colour of rentable beds is mixed from its sliders, which then show.
    /// </summary>
    public bool BedCustom => BedColour == OutlineColours.Custom && RentableBedHook;

    /// <summary>
    /// The colour setting of <paramref name="kind"/>: its choice and its custom red, green and blue.
    /// </summary>
    public (string Choice, int Red, int Green, int Blue) ColourOf(HighlightKind kind) => kind switch
    {
        HighlightKind.Own => (OwnColour, OwnRed, OwnGreen, OwnBlue),
        HighlightKind.Free => (FreeColour, FreeRed, FreeGreen, FreeBlue),
        HighlightKind.Theft => (TheftColour, TheftRed, TheftGreen, TheftBlue),
        HighlightKind.RentableBed => (BedColour, BedRed, BedGreen, BedBlue),
        _ => (FurnitureColour, FurnitureRed, FurnitureGreen, FurnitureBlue),
    };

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
