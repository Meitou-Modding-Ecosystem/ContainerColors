namespace ContainerColors;

/// <summary>
/// How far the Highlight key reaches for the objects the mod outlines (docs/container-colors.md "Settings"): the game's default Highlight range
/// times the mod's <see cref="ContainerColorsSettings.RangeScale"/>. Characters keep the game's own outlines and range.
/// </summary>
public sealed class HighlightRange(ContainerColorsSettings settings)
{
    /// <summary>
    /// The scale's range.
    /// </summary>
    public const double MinScale = 1, MaxScale = 5;

    /// <summary>
    /// The game's default Highlight range (PlayerSeat.DefaultHighlightReach), which the scale multiplies.
    /// </summary>
    public const float DefaultReach = 1000;

    /// <summary>
    /// The scale, kept within <see cref="MinScale"/> to <see cref="MaxScale"/>.
    /// </summary>
    public float Scale => (float)Math.Clamp(double.IsFinite(settings.RangeScale) ? settings.RangeScale : MinScale, MinScale, MaxScale);

    /// <summary>
    /// How far from the camera's focus the mod outlines containers, beds and machines.
    /// </summary>
    public float Objects => DefaultReach * Scale;
}
