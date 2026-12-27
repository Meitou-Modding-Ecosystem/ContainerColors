using System.Numerics;
using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The frame callback: while the Highlight key is held (or, in toggle mode, switched on by it), outlines each container and piece of furniture <see cref="Highlights"/> finds near the
/// camera's focus in its kind's colour (docs/container-colors.md "Colours").
/// </summary>
public sealed class Outliner(ContainerColorsSettings settings, HighlightRange range, EngineHooks hooks, Action<string>? log = null)
{
    /// <summary>
    /// How many Highlight presses write a line to the log.
    /// </summary>
    const int LoggedPresses = 20;

    /// <summary>
    /// Whether the outlines show, from the Highlight key and the toggle setting.
    /// </summary>
    readonly HighlightSwitch _switch = new();

    /// <summary>
    /// The presses logged so far.
    /// </summary>
    int _logged;

    /// <summary>
    /// A container of the player's faction: green.
    /// </summary>
    public static readonly Vector4 OwnColour = new(0.4f, 1f, 0.5f, 1);

    /// <summary>
    /// A container taken from without stealing (nobody's, a ruin's, a camp's, an ally's that sets no crime): blue.
    /// </summary>
    public static readonly Vector4 FreeColour = new(0.45f, 0.75f, 1f, 1);

    /// <summary>
    /// A container whose take would be a theft: red.
    /// </summary>
    public static readonly Vector4 TheftColour = new(1f, 0.3f, 0.22f, 1);

    /// <summary>
    /// Furniture to use (a crafting bench, a machine, a bed, a training dummy): gold.
    /// </summary>
    public static readonly Vector4 FurnitureColour = new(1f, 0.82f, 0.4f, 1);

    /// <summary>
    /// A bed the player would pay rent to sleep in: yellow.
    /// </summary>
    public static readonly Vector4 RentableBedColour = new(1f, 1f, 0.2f, 1);

    /// <summary>
    /// Once a frame: the outlines, while the Highlight key shows them and containers, beds or machines are on.
    /// </summary>
    public void Frame(ModFrame frame)
    {
        bool shown = Shown(frame);
        bool pressed = _switch.Pressed;
        if (!shown || hooks.Outline is not { } outline) return;
        bool beds = settings.RentableBeds && hooks.RentableBeds is not null;
        if (!settings.AnyContainers && !settings.Furniture && !beds) return;

        var snapshot = frame.Snapshot;
        var theft = hooks.TheftContainers?.Invoke(snapshot);
        int faction = Highlights.PlayerFaction(snapshot, hooks.ViewerFaction);
        var rentable = beds ? new RentableBeds(hooks.RentableBeds!(snapshot), hooks.BedPiece!) : null;
        bool containers = settings.AnyContainers;
        var near = Highlights.Near(snapshot, faction, theft, frame.CameraTarget, range.Objects, containers, settings.Furniture, rentable);
        var found = Shown(near, settings);
        int accepted = 0;
        foreach (var (key, kind) in found)
        {
            if (outline(frame, key, ColourOf(kind))) accepted++;
        }

        if (pressed && log is not null && _logged++ < LoggedPresses) log(Describe(frame, faction, found, accepted));
    }

    /// <summary>
    /// The objects of <paramref name="near"/> whose kind <paramref name="settings"/> switches on. A container of a kind switched off stays unlit,
    /// even when it is also a machine.
    /// </summary>
    public static List<(string Key, HighlightKind Kind)> Shown(List<(string Key, HighlightKind Kind)> near, ContainerColorsSettings settings) =>
        near.FindAll(f => settings.Shows(f.Kind));

    /// <summary>
    /// Whether the outlines show this frame: as the game's Highlight view does where the game says (its Highlight toggles setting), else from the
    /// key and the mod's own toggle. The key's press is tracked either way, for the log.
    /// </summary>
    bool Shown(ModFrame frame)
    {
        bool own = _switch.Update(frame.Highlight, settings.AltToggles && hooks.Highlighting is null);
        return hooks.Highlighting is { } engine ? engine(frame) : own;
    }

    /// <summary>
    /// One log line for a press: the focus, what the snapshot holds, what was found and outlined, and the first ids.
    /// </summary>
    static string Describe(ModFrame frame, int faction, List<(string Key, HighlightKind Kind)> found, int accepted)
    {
        var snapshot = frame.Snapshot;
        var focus = frame.CameraTarget;
        string first = string.Join(", ", found.Take(5).Select(f => $"{f.Key} {f.Kind}"));
        return $"alt: faction {faction}, focus ({focus.X:0}, {focus.Y:0}, {focus.Z:0}), {snapshot.Containers.Count} containers, " +
            $"{snapshot.Buildings.Count} buildings, {snapshot.Machines.Count} machines; {found.Count} found, {accepted} outlined: {first}";
    }

    /// <summary>
    /// The outline colour of <paramref name="kind"/>.
    /// </summary>
    public static Vector4 ColourOf(HighlightKind kind) => kind switch
    {
        HighlightKind.Own => OwnColour,
        HighlightKind.Free => FreeColour,
        HighlightKind.Theft => TheftColour,
        HighlightKind.RentableBed => RentableBedColour,
        _ => FurnitureColour,
    };
}
