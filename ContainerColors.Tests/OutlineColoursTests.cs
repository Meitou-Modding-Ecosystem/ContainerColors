using System.Numerics;
using System.Reflection;
using Meitou.Modding;

namespace ContainerColors.Tests;

/// <summary>
/// The outline colour and strength settings (docs/container-colors.md "Colours").
/// </summary>
public sealed class OutlineColoursTests
{
    /// <summary>
    /// Untouched settings keep the mod's original look: own green, free blue, theft red, furniture gold, rentable beds yellow, full strength.
    /// </summary>
    [Fact]
    public void The_defaults_are_the_original_colours_at_full_strength()
    {
        var settings = new ContainerColorsSettings();

        Assert.Equal(new Vector4(0.4f, 1f, 0.5f, 1), OutlineColours.Of(HighlightKind.Own, settings));
        Assert.Equal(new Vector4(0.45f, 0.75f, 1f, 1), OutlineColours.Of(HighlightKind.Free, settings));
        Assert.Equal(new Vector4(1f, 0.3f, 0.22f, 1), OutlineColours.Of(HighlightKind.Theft, settings));
        Assert.Equal(new Vector4(1f, 0.82f, 0.4f, 1), OutlineColours.Of(HighlightKind.Furniture, settings));
        Assert.Equal(new Vector4(1f, 1f, 0.2f, 1), OutlineColours.Of(HighlightKind.RentableBed, settings));
    }

    /// <summary>
    /// A named colour picked for one kind changes only that kind; the strength sets every kind's alpha.
    /// </summary>
    [Fact]
    public void A_picked_colour_and_the_strength_apply()
    {
        var settings = new ContainerColorsSettings { TheftColour = "Purple", Strength = 40 };

        Assert.Equal(new Vector4(0.7f, 0.4f, 1f, 0.4f), OutlineColours.Of(HighlightKind.Theft, settings));
        Assert.Equal(new Vector4(0.4f, 1f, 0.5f, 0.4f), OutlineColours.Of(HighlightKind.Own, settings));
    }

    /// <summary>
    /// Custom mixes the colour from the kind's sliders, which show only then; their defaults are the kind's default colour.
    /// </summary>
    [Fact]
    public void Custom_mixes_the_sliders()
    {
        var settings = new ContainerColorsSettings { FurnitureColour = OutlineColours.Custom, FurnitureRed = 255, FurnitureGreen = 0, FurnitureBlue = 51 };

        Assert.Equal(new Vector4(1f, 0f, 0.2f, 1), OutlineColours.Of(HighlightKind.Furniture, settings));
        Assert.True(settings.FurnitureCustom);
        Assert.False(settings.OwnCustom);

        var untouched = new ContainerColorsSettings { OwnColour = OutlineColours.Custom };
        var own = OutlineColours.Of(HighlightKind.Own, untouched);
        Assert.Equal(0.4f, own.X, 0.01f);
        Assert.Equal(1f, own.Y, 0.01f);
        Assert.Equal(0.5f, own.Z, 0.01f);
    }

    /// <summary>
    /// Values outside the sliders (a hand-edited settings file) stay inside what ModFrame.Outline accepts, and an unknown colour name falls back
    /// to the kind's default.
    /// </summary>
    [Fact]
    public void Out_of_range_values_stay_valid()
    {
        var settings = new ContainerColorsSettings { Strength = 500, FreeColour = "Mauve", OwnColour = OutlineColours.Custom, OwnRed = 999, OwnGreen = -4 };

        Assert.Equal(new Vector4(0.45f, 0.75f, 1f, 1), OutlineColours.Of(HighlightKind.Free, settings));
        var own = OutlineColours.Of(HighlightKind.Own, settings);
        Assert.Equal(1f, own.X);
        Assert.Equal(0f, own.Y);
        Assert.Equal(0.1f, OutlineColours.Of(HighlightKind.Own, new ContainerColorsSettings { Strength = 0 }).W);
    }

    /// <summary>
    /// Every colour setting lists the same choices, in the order <see cref="OutlineColours.Choices"/> names them, and the custom bed sliders show
    /// only on a game that names rentable beds.
    /// </summary>
    [Fact]
    public void Every_colour_setting_lists_the_same_choices()
    {
        var lists = typeof(ContainerColorsSettings).GetProperties()
            .Select(p => p.GetCustomAttribute<SettingAttribute>())
            .OfType<SettingAttribute>()
            .Where(s => s.Options.Length > 0)
            .ToList();

        Assert.Equal(5, lists.Count);
        Assert.All(lists, s => Assert.Equal(OutlineColours.Choices, s.Options));
        Assert.False(new ContainerColorsSettings { BedColour = OutlineColours.Custom }.BedCustom);
        Assert.True(new ContainerColorsSettings { BedColour = OutlineColours.Custom, RentableBedHook = true }.BedCustom);
    }
}
