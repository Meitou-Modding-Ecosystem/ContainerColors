namespace ContainerColors.Tests;

/// <summary>
/// The Highlight range slider and the characters switch (docs/container-colors.md "Settings"): the game's Highlight range times the scale, for
/// objects and characters alike.
/// </summary>
public sealed class HighlightRangeTests
{
    /// <summary>
    /// Before the engine hands a range, objects reach the game's default times the scale.
    /// </summary>
    [Fact]
    public void Objects_reach_the_default_range_times_the_scale()
    {
        var settings = new ContainerColorsSettings { RangeScale = 3 };

        Assert.Equal(3000f, new HighlightRange(settings).Objects);
    }

    /// <summary>
    /// The characters' range is the range the engine hands times the scale, and the objects follow that same setting.
    /// </summary>
    [Fact]
    public void Characters_and_objects_scale_the_games_setting()
    {
        var settings = new ContainerColorsSettings { RangeScale = 2.5 };
        var range = new HighlightRange(settings);

        Assert.Equal(5000f, range.Characters(2000));
        Assert.Equal(5000f, range.Objects);
    }

    /// <summary>
    /// With characters off the engine is told 0 (no character outlines), while objects keep their range.
    /// </summary>
    [Fact]
    public void Characters_off_answers_zero()
    {
        var settings = new ContainerColorsSettings { Characters = false, RangeScale = 2 };
        var range = new HighlightRange(settings);

        Assert.Equal(0f, range.Characters(1000));
        Assert.Equal(2000f, range.Objects);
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
