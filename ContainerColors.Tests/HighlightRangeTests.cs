namespace ContainerColors.Tests;

/// <summary>
/// The Highlight range slider (docs/container-colors.md "Settings"): the game's default Highlight range times the scale, for the mod's outlines.
/// </summary>
public sealed class HighlightRangeTests
{
    /// <summary>
    /// Objects reach the game's default range times the scale.
    /// </summary>
    [Fact]
    public void Objects_reach_the_default_range_times_the_scale()
    {
        Assert.Equal(3000f, new HighlightRange(new ContainerColorsSettings { RangeScale = 3 }).Objects);
        Assert.Equal(2500f, new HighlightRange(new ContainerColorsSettings { RangeScale = 2.5 }).Objects);
    }

    /// <summary>
    /// A scale outside 1 to 5 (an edited settings file) is kept inside it; the default is 1, the game's own range.
    /// </summary>
    [Fact]
    public void The_scale_stays_within_one_to_five()
    {
        Assert.Equal(1f, new HighlightRange(new ContainerColorsSettings()).Scale);
        Assert.Equal(5f, new HighlightRange(new ContainerColorsSettings { RangeScale = 9 }).Scale);
        Assert.Equal(1f, new HighlightRange(new ContainerColorsSettings { RangeScale = 0 }).Scale);
        Assert.Equal(1f, new HighlightRange(new ContainerColorsSettings { RangeScale = double.NaN }).Scale);
    }
}
