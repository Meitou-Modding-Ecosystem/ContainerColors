using System.Numerics;
using Meitou.Simulation;
using Meitou.Simulation.Construction;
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
    /// <summary>
    /// A bed the player would pay rent to sleep in.
    /// </summary>
    RentableBed,
}

/// <summary>
/// The beds to outline as rentable (<see cref="Highlights.Near"/>): the engine's rents by bed id and how a bed names the object it is drawn as.
/// </summary>
public sealed record RentableBeds(IReadOnlyDictionary<string, int> Rents, Func<BedSpot, string> Piece);

/// <summary>
/// The objects to outline near a point (docs/container-colors.md "What is outlined"), read from the snapshot on screen: each container and the
/// player's storage buildings, and with furniture on, each of the player's buildings with a job to assign and each training dummy, by the
/// placement id the engine outlines it by.
/// </summary>
public static class Highlights
{

    /// <summary>
    /// The viewer's own faction: the snapshot's <c>Viewer.Faction</c> through <paramref name="viewer"/> (Meitou 0.28.0; in a clans game every
    /// clan's characters are player characters, so only this names yours), else that of the first player character on screen; -1 with none.
    /// </summary>
    public static int PlayerFaction(WorldSnapshot snapshot, Func<WorldSnapshot, int>? viewer = null)
    {
        int own = viewer?.Invoke(snapshot) ?? -1;
        if (own >= 0) return own;

        foreach (var c in snapshot.Characters)
        {
            if (c.IsPlayer) return c.Faction;
        }

        return -1;
    }

    /// <summary>
    /// The objects within <paramref name="range"/> of <paramref name="centre"/> to outline, each once: with <paramref name="containers"/> the
    /// containers and the player's storage buildings first (a storage box that is also a machine is a container), then the beds
    /// <paramref name="beds"/> names as rentable, then, with <paramref name="furniture"/>, the machines and furniture with jobs (never a container,
    /// even with <paramref name="containers"/> off).
    /// </summary>
    public static List<(string Key, HighlightKind Kind)> Near(WorldSnapshot snapshot, int playerFaction, IReadOnlySet<string>? theft,
        Vector3 centre, float range, bool containers, bool furniture, RentableBeds? beds = null)
    {
        var found = new List<(string Key, HighlightKind Kind)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        float reach = range * range;

        if (containers) AddContainers(snapshot, playerFaction, theft, centre, reach, seen, found);
        else seen.UnionWith(snapshot.Containers.Select(c => c.Id));   // a storage box that is also a machine stays a container, unlit
        if (beds is not null) AddRentableBeds(snapshot, beds, centre, reach, seen, found);
        if (furniture) AddFurniture(snapshot, playerFaction, centre, reach, seen, found);
        return found;
    }

    /// <summary>
    /// The containers within reach, then the player's storage buildings (<see cref="AddOwnStorage"/>).
    /// </summary>
    static void AddContainers(WorldSnapshot snapshot, int playerFaction, IReadOnlySet<string>? theft, Vector3 centre, float reach,
        HashSet<string> seen, List<(string Key, HighlightKind Kind)> found)
    {
        foreach (var c in snapshot.Containers)
        {
            if (Vector3.DistanceSquared(c.Position, centre) <= reach && seen.Add(c.Id)) found.Add((c.Id, Classify(c, playerFaction, theft)));
        }

        AddOwnStorage(snapshot, playerFaction, centre, reach, seen, found);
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
    /// The rentable beds within reach, each by the object it is drawn as (one with none is left out).
    /// </summary>
    static void AddRentableBeds(WorldSnapshot snapshot, RentableBeds beds, Vector3 centre, float reach, HashSet<string> seen,
        List<(string Key, HighlightKind Kind)> found)
    {
        if (beds.Rents.Count == 0) return;

        foreach (var b in snapshot.Beds)
        {
            if (!beds.Rents.ContainsKey(b.Id) || Vector3.DistanceSquared(b.Position, centre) > reach) continue;

            string piece = beds.Piece(b);
            if (piece.Length > 0 && seen.Add(piece)) found.Add((piece, HighlightKind.RentableBed));
        }
    }

    /// <summary>
    /// The player's storage buildings within reach (a storage box, a chest, a shelf): their items are the machine's storage, not a container
    /// fixture's, so WorldSnapshot.Containers leaves them out. Another faction's (another clan's) are not the player's.
    /// </summary>
    static void AddOwnStorage(WorldSnapshot snapshot, int playerFaction, Vector3 centre, float reach, HashSet<string> seen,
        List<(string Key, HighlightKind Kind)> found)
    {
        var storage = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in snapshot.Machines)
        {
            if (m.IsStorage && !m.IsContainer) storage.Add(m.Site);
        }

        foreach (var b in snapshot.Buildings)
        {
            bool near = b.Complete && Owned(b, playerFaction) && storage.Contains(b.Id) && Vector3.DistanceSquared(b.Position, centre) <= reach;
            if (near && seen.Add(b.Id)) found.Add((b.Id, HighlightKind.Own));
        }
    }

    /// <summary>
    /// The furniture within reach: the player's complete buildings with a job to assign (<see cref="JobSites"/>), and the training dummies
    /// (training is a job). Lamps, generators, batteries and beds have none, so they are left out, and so are another faction's buildings.
    /// </summary>
    static void AddFurniture(WorldSnapshot snapshot, int playerFaction, Vector3 centre, float reach, HashSet<string> seen,
        List<(string Key, HighlightKind Kind)> found)
    {
        var jobs = JobSites(snapshot);
        foreach (var b in snapshot.Buildings)
        {
            // Player-built only: a repaired level building (a house) is no furniture.
            bool own = b.Complete && b.LevelPlacement is null && Owned(b, playerFaction) && jobs.Contains(b.Id);
            if (own && Vector3.DistanceSquared(b.Position, centre) <= reach && seen.Add(b.Id)) found.Add((b.Id, HighlightKind.Furniture));
        }

        foreach (var d in snapshot.Dummies)
        {
            if (Vector3.DistanceSquared(d.Position, centre) <= reach && seen.Add(d.Id)) found.Add((d.Id, HighlightKind.Furniture));
        }
    }

    /// <summary>
    /// Whether <paramref name="b"/> belongs to the player's faction (none when it is not known).
    /// </summary>
    static bool Owned(BuildingSnapshot b, int playerFaction) => playerFaction >= 0 && b.Owner == playerFaction;

    /// <summary>
    /// The player's sites with a job to assign: each machine some character works (a crafting or research bench, a farm, a well, a manual
    /// refinery or loom), never a storage.
    /// </summary>
    static HashSet<string> JobSites(WorldSnapshot snapshot)
    {
        var sites = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in snapshot.Machines)
        {
            if (!m.IsStorage && (m.MaxOperators > 0 || m.Operable || m.Craft is not null)) sites.Add(m.Site);
        }

        return sites;
    }
}
