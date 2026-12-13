namespace ContainerColors;

/// <summary>
/// How far the Highlight key reaches (docs/container-colors.md "Settings"): the game's Highlight range setting times the mod's
/// <see cref="ContainerColorsSettings.RangeScale"/>, for the objects the mod outlines and, through the engine's Highlight range filter, for the
/// characters the game outlines (0 with <see cref="ContainerColorsSettings.Characters"/> off).
/// </summary>
public sealed class HighlightRange(ContainerColorsSettings settings)
{
    /// <summary>
    /// The scale's range.
    /// </summary>
    public const double MinScale = 1, MaxScale = 5;

    /// <summary>
    /// The game's default Highlight range (PlayerSeat.DefaultHighlightReach): the base while the engine has handed none.
    /// </summary>
    public const float DefaultReach = 1000;

    /// <summary>
    /// The player's Highlight range setting, as the engine last handed it to <see cref="Characters"/>.
    /// </summary>
    float _setting = DefaultReach;

    /// <summary>
    /// The scale, kept within <see cref="MinScale"/> to <see cref="MaxScale"/>.
    /// </summary>
    public float Scale => (float)Math.Clamp(double.IsFinite(settings.RangeScale) ? settings.RangeScale : MinScale, MinScale, MaxScale);

    /// <summary>
    /// How far from the camera's focus the mod outlines containers and machines.
    /// </summary>
    public float Objects => _setting * Scale;

    /// <summary>
    /// The engine's Highlight range filter: takes the range so far (the player's setting, as earlier mods changed it) and returns the
    /// characters' range, 0 with character outlines off.
    /// </summary>
    public float Characters(float reach)
    {
        _setting = reach;
        return settings.Characters ? reach * Scale : 0;
    }
}
