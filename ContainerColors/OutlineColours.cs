using System.Numerics;

namespace ContainerColors;

/// <summary>
/// The colour and strength each kind's outlines are drawn in (docs/container-colors.md "Colours"): a named colour picked in the settings, or
/// the kind's red, green and blue sliders when <see cref="Custom"/> is picked; the strength from <see cref="ContainerColorsSettings.Strength"/>.
/// </summary>
public static class OutlineColours
{
    /// <summary>
    /// The choice that takes the colour from the kind's red, green and blue sliders.
    /// </summary>
    public const string Custom = "Custom";

    /// <summary>
    /// The strength's range in percent: 100 is the game's strongest outline (ModFrame.Outline's alpha 1).
    /// </summary>
    public const int MinStrength = 10, MaxStrength = 100;

    /// <summary>
    /// The named colours, in the order the settings list them; the first five are the kinds' defaults.
    /// </summary>
    public static readonly IReadOnlyList<(string Name, Vector3 Rgb)> Named =
    [
        ("Green", new(0.4f, 1f, 0.5f)),
        ("Blue", new(0.45f, 0.75f, 1f)),
        ("Red", new(1f, 0.3f, 0.22f)),
        ("Gold", new(1f, 0.82f, 0.4f)),
        ("Yellow", new(1f, 1f, 0.2f)),
        ("White", new(1f, 1f, 1f)),
        ("Orange", new(1f, 0.55f, 0.1f)),
        ("Purple", new(0.7f, 0.4f, 1f)),
        ("Pink", new(1f, 0.45f, 0.8f)),
        ("Cyan", new(0.2f, 1f, 1f)),
    ];

    /// <summary>
    /// The choices of each colour setting: the named colours, then <see cref="Custom"/>.
    /// </summary>
    public static IEnumerable<string> Choices => Named.Select(n => n.Name).Append(Custom);

    /// <summary>
    /// The outline colour of <paramref name="kind"/> under <paramref name="settings"/>, its alpha the strength.
    /// </summary>
    public static Vector4 Of(HighlightKind kind, ContainerColorsSettings settings)
    {
        var (choice, red, green, blue) = settings.ColourOf(kind);
        var rgb = choice == Custom ? new Vector3(Channel(red), Channel(green), Channel(blue)) : Rgb(choice, kind);
        return new Vector4(rgb, Strength(settings.Strength));
    }

    /// <summary>
    /// The colour named <paramref name="name"/>; the default of <paramref name="kind"/> for a name not in the list (a hand-edited settings file).
    /// </summary>
    static Vector3 Rgb(string name, HighlightKind kind)
    {
        foreach (var (n, rgb) in Named)
        {
            if (n == name) return rgb;
        }

        return Named[DefaultIndex(kind)].Rgb;
    }

    /// <summary>
    /// The index in <see cref="Named"/> of <paramref name="kind"/>'s default colour.
    /// </summary>
    static int DefaultIndex(HighlightKind kind) => kind switch
    {
        HighlightKind.Own => 0,
        HighlightKind.Free => 1,
        HighlightKind.Theft => 2,
        HighlightKind.RentableBed => 4,
        _ => 3,
    };

    /// <summary>
    /// A slider's 0 to 255 as a colour channel, 0 to 1.
    /// </summary>
    static float Channel(int value) => Math.Clamp(value, 0, 255) / 255f;

    /// <summary>
    /// The strength slider's percent as the outline's alpha, 0.1 to 1.
    /// </summary>
    static float Strength(int percent) => Math.Clamp(percent, MinStrength, MaxStrength) / 100f;
}
