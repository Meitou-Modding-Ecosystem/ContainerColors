using System.Numerics;
using Meitou.Simulation;
using Meitou.Simulation.Locks;

namespace ContainerColors;

/// <summary>
/// What one outline shows: whose container, or furniture to use.
/// </summary>
public enum HighlightKind
{
    /// <summary>
    /// A container of the player's faction.
    /// </summary>
    Own,
    /// <summary>
    /// A container taken from without stealing.
    /// </summary>
    Free,
    /// <summary>
    /// A container whose take would be a theft.
    /// </summary>
    Theft,
    /// <summary>
    /// Furniture to use.
    /// </summary>
    Furniture,
}

/// <summary>
/// The objects to outline near a point (docs/container-colors.md "What is outlined"), read from the snapshot on screen: each container, and with
/// furniture on, each machine and bed of the player's buildings and each training dummy, by the placement id the engine outlines it by.
/// </summary>
public static class Highlights
{
    /// <summary>
    /// The suffix of a bed fixture of a player-built bed (<c>&lt;site&gt;@bed0</c>).
    /// </summary>
    const string OwnBedSuffix = "@bed0";

    /// <summary>
    /// The player's faction: that of the first player character on screen; -1 with none.
    /// </summary>
    public static int PlayerFaction(WorldSnapshot snapshot)
    {
        foreach (var c in snapshot.Characters)
        {
            if (c.IsPlayer) return c.Faction;
        }

        return -1;
    }

    /// <summary>
    /// The objects within <paramref name="range"/> of <paramref name="centre"/> to outline, each once: the containers first (a storage box that
    /// is also a machine is a container), then, with <paramref name="furniture"/>, the furniture.
    /// </summary>
    public static List<(string Key, HighlightKind Kind)> Near(WorldSnapshot snapshot, int playerFaction, IReadOnlySet<string>? theft,
        Vector3 centre, float range, bool furniture)
    {
        var found = new List<(string Key, HighlightKind Kind)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        float reach = range * range;

        foreach (var c in snapshot.Containers)
        {
            if (Vector3.DistanceSquared(c.Position, centre) <= reach && seen.Add(c.Id)) found.Add((c.Id, Classify(c, playerFaction, theft)));
        }

        AddOwnStorage(snapshot, centre, reach, seen, found);
        if (furniture) AddFurniture(snapshot, centre, reach, seen, found);
        return found;
    }

    /// <summary>
    /// Whose container <paramref name="c"/> is: the player's own, a theft (one <paramref name="theft"/> names; without that list, any other
    /// faction's), else free to take.
    /// </summary>
    public static HighlightKind Classify(ContainerSpot c, int playerFaction, IReadOnlySet<string>? theft)
    {
        if (c.Owner == playerFaction && playerFaction >= 0) return HighlightKind.Own;

        bool steals = theft is null ? c.Owner >= 0 : theft.Contains(c.Id);
        return steals ? HighlightKind.Theft : HighlightKind.Free;
    }

    /// <summary>
    /// The player's storage buildings within reach (a storage box, a chest, a shelf): their items are the machine's storage, not a container
    /// fixture's, so WorldSnapshot.Containers leaves them out.
    /// </summary>
    static void AddOwnStorage(WorldSnapshot snapshot, Vector3 centre, float reach, HashSet<string> seen, List<(string Key, HighlightKind Kind)> found)
    {
        var storage = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in snapshot.Machines)
        {
            if (m.IsStorage && !m.IsContainer) storage.Add(m.Site);
        }

        foreach (var b in snapshot.Buildings)
        {
            bool near = b.Complete && storage.Contains(b.Id) && Vector3.DistanceSquared(b.Position, centre) <= reach;
            if (near && seen.Add(b.Id)) found.Add((b.Id, HighlightKind.Own));
        }
    }

    /// <summary>
    /// The furniture within reach: the player's complete buildings that are a machine or a bed, and the training dummies.
    /// </summary>
    static void AddFurniture(WorldSnapshot snapshot, Vector3 centre, float reach, HashSet<string> seen, List<(string Key, HighlightKind Kind)> found)
    {
        var usable = UsableSites(snapshot);
        foreach (var b in snapshot.Buildings)
        {
            // Player-built only: a repaired level building (a house) is no furniture.
            bool own = b.Complete && b.LevelPlacement is null && usable.Contains(b.Id);
            if (own && Vector3.DistanceSquared(b.Position, centre) <= reach && seen.Add(b.Id)) found.Add((b.Id, HighlightKind.Furniture));
        }

        foreach (var d in snapshot.Dummies)
        {
            if (Vector3.DistanceSquared(d.Position, centre) <= reach && seen.Add(d.Id)) found.Add((d.Id, HighlightKind.Furniture));
        }
    }

    /// <summary>
    /// The player's sites a character can use: each machine's site and each player-built bed's (its fixture <c>&lt;site&gt;@bed0</c>; a town bed
    /// names its house, which is no furniture, so it is left out).
    /// </summary>
    static HashSet<string> UsableSites(WorldSnapshot snapshot)
    {
        var sites = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in snapshot.Machines) sites.Add(m.Site);
        foreach (var bed in snapshot.Beds)
        {
            if (bed.Id.EndsWith(OwnBedSuffix, StringComparison.Ordinal)) sites.Add(bed.Id[..^OwnBedSuffix.Length]);
        }

        return sites;
    }
}
