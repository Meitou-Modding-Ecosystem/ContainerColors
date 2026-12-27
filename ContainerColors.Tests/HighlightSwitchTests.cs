namespace ContainerColors.Tests;

/// <summary>
/// When the outlines show (docs/container-colors.md "Settings"): while Alt is held, or with Alt toggles outlines from one press to the next.
/// </summary>
public sealed class HighlightSwitchTests
{
    /// <summary>
    /// Without toggle mode the outlines show exactly while the key is held, and only the first held frame is a press.
    /// </summary>
    [Fact]
    public void Held_mode_shows_while_held()
    {
        var s = new HighlightSwitch();

        Assert.False(s.Update(false, false));
        Assert.True(s.Update(true, false));
        Assert.True(s.Pressed);
        Assert.True(s.Update(true, false));
        Assert.False(s.Pressed);
        Assert.False(s.Update(false, false));
    }

    /// <summary>
    /// In toggle mode a press switches the outlines on, they stay on after release and while the key is held again, and the next press
    /// switches them off.
    /// </summary>
    [Fact]
    public void Toggle_mode_flips_on_each_press()
    {
        var s = new HighlightSwitch();

        Assert.True(s.Update(true, true));
        Assert.True(s.Update(true, true));
        Assert.True(s.Update(false, true));
        Assert.True(s.Update(false, true));
        Assert.False(s.Update(true, true));
        Assert.False(s.Update(false, true));
        Assert.True(s.Update(true, true));
    }

    /// <summary>
    /// Turning toggle mode off while the outlines are on hides them, and turning it on again starts with them off.
    /// </summary>
    [Fact]
    public void Leaving_toggle_mode_switches_off()
    {
        var s = new HighlightSwitch();
        s.Update(true, true);
        s.Update(false, true);

        Assert.False(s.Update(false, false));
        Assert.False(s.Update(false, true));
    }

    /// <summary>
    /// The mod's own toggle is offered only on a game without its own Highlight toggles setting.
    /// </summary>
    [Fact]
    public void The_own_toggle_hides_where_the_game_has_one()
    {
        Assert.True(new ContainerColorsSettings().OwnToggle);
        Assert.False(new ContainerColorsSettings { EngineToggleHook = true }.OwnToggle);
    }
}
