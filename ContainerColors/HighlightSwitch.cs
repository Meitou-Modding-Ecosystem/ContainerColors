namespace ContainerColors;

/// <summary>
/// Whether the mod's outlines show this frame (docs/container-colors.md "Settings"): while the Highlight key is held, or with
/// <see cref="ContainerColorsSettings.AltToggles"/> from one press of it to the next.
/// </summary>
public sealed class HighlightSwitch
{
    /// <summary>
    /// Whether the Highlight key was held last frame.
    /// </summary>
    bool _held;

    /// <summary>
    /// Whether the outlines are switched on in toggle mode.
    /// </summary>
    bool _on;

    /// <summary>
    /// Whether the key went down this frame.
    /// </summary>
    public bool Pressed { get; private set; }

    /// <summary>
    /// Takes this frame's key state and answers whether the outlines show: in toggle mode each press flips them, otherwise they show while
    /// the key is held. Turning toggle mode off switches them off.
    /// </summary>
    public bool Update(bool held, bool toggles)
    {
        Pressed = held && !_held;
        _held = held;

        if (!toggles) _on = false;
        else if (Pressed) _on = !_on;
        return toggles ? _on : held;
    }
}
