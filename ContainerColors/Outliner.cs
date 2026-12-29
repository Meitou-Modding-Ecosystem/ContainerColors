using System.Numerics;
using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The frame callback: while the game's Highlight view shows (Alt held, or toggled on with the game's Highlight toggles setting), outlines each
/// container and piece of furniture <see cref="Highlights"/> finds near the camera's focus in its kind's colour and the strength set (OutlineColours).
/// </summary>
public sealed class Outliner(ContainerColorsSettings settings, HighlightRange range, EngineHooks hooks, Action<string>? log = null)
{
    /// <summary>
    /// How many Highlight presses write a line to the log.
    /// </summary>
    const int LoggedPresses = 20;

    /// <summary>
    /// Whether the game's Highlight view showed last frame.
    /// </summary>
    bool _shown;

    /// <summary>
    /// The presses logged so far.
    /// </summary>
    int _logged;

    /// <summary>
    /// Once a frame: the outlines, while the game's Highlight view shows and containers, beds or machines are on.
    /// </summary>
    public void Frame(ModFrame frame)
    {
        bool shown = frame.Highlighting;
        bool pressed = shown && !_shown;
        _shown = shown;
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
            if (outline(frame, key, OutlineColours.Of(kind, settings))) accepted++;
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
}
