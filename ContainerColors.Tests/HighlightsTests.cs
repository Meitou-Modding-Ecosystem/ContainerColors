using System.Numerics;
using Meitou.Simulation;
using Meitou.Simulation.Construction;
using Meitou.Simulation.Locks;
using Meitou.Simulation.Production;

namespace ContainerColors.Tests;

/// <summary>
/// What the mod outlines and in which colour (docs/container-colors.md "What is outlined", "Colours"), on hand-made snapshots.
/// </summary>
public sealed class HighlightsTests
{
    /// <summary>
    /// The player's faction in these snapshots.
    /// </summary>
    const int Player = 0;

    /// <summary>
    /// Another faction.
    /// </summary>
    const int Traders = 3;

    /// <summary>
    /// The viewer's own faction wins over the characters on screen (in a clans game another clan's are player characters too); with none known
    /// (-1, or no hook) the first player character's faction is used, -1 without one.
    /// </summary>
    [Fact]
    public void The_viewers_faction_names_the_player()
    {
        var snapshot = new WorldSnapshot(0, []);

        Assert.Equal(Traders, Highlights.PlayerFaction(snapshot, _ => Traders));
        Assert.Equal(-1, Highlights.PlayerFaction(snapshot, _ => -1));
        Assert.Equal(-1, Highlights.PlayerFaction(snapshot));
    }

    /// <summary>
    /// The player's own container is green; another faction's the engine names as theft red, one it does not (an ally's that sets no crime, a
    /// ruin's) blue, and nobody's blue. Without the engine's list every other faction's container counts as theft.
    /// </summary>
    [Fact]
    public void Containers_are_own_free_or_theft()
    {
        var own = Box("own", Player);
        var shop = Box("shop", Traders);
        var ally = Box("ally", Traders);
        var nobody = Box("nobody", -1);
        IReadOnlySet<string> theft = new HashSet<string> { "shop" };

        Assert.Equal(HighlightKind.Own, Highlights.Classify(own, Player, theft));
        Assert.Equal(HighlightKind.Theft, Highlights.Classify(shop, Player, theft));
        Assert.Equal(HighlightKind.Free, Highlights.Classify(ally, Player, theft));
        Assert.Equal(HighlightKind.Free, Highlights.Classify(nobody, Player, theft));

        Assert.Equal(HighlightKind.Theft, Highlights.Classify(ally, Player, null));
        Assert.Equal(HighlightKind.Free, Highlights.Classify(nobody, Player, null));
        Assert.Equal(HighlightKind.Free, Highlights.Classify(nobody, -1, null));   // no player on screen: nobody's is not "own"
    }

    /// <summary>
    /// Within range of the focus: each container once, then the player's complete storage buildings in green, then the player's complete machines
    /// with a job and the training dummies in gold; a storage box that is also a machine stays a container; a machine nobody works (a lamp), a
    /// bed, a site still being built, a repaired level building and anything out of range are left out.
    /// </summary>
    [Fact]
    public void Near_finds_containers_then_usable_furniture_in_range()
    {
        var snapshot = new WorldSnapshot(0, [])
        {
            Containers = [Box("1.1:house/2", Traders, new Vector3(100, 0, 0)), Box("chest", Player, new Vector3(0, 0, 50)),
                Box("far", Traders, new Vector3(2000, 0, 0))],
            Buildings = [Site("bench", new Vector3(30, 0, 0)), Site("chest", new Vector3(0, 0, 50)), Site("bed", new Vector3(-40, 0, 0)),
                Site("unbuilt", Vector3.Zero, complete: false), Site("repaired", Vector3.Zero, level: true),
                Site("far bench", new Vector3(0, 0, 3000)), Site("store", new Vector3(0, 0, -20)),
                Site("lamp", new Vector3(10, 0, 0))],
            Machines = [Machine("bench"), Machine("chest"), Machine("unbuilt"), Machine("repaired"), Machine("far bench"),
                Machine("store") with { IsStorage = true },
                new MachineSnapshot("lamp", "rec", [], null, null, null, 0, 0, 0)],
            Beds = [new BedSpot("bed@bed0", "bed-r", new Vector3(-40, 0, 0), Player), new BedSpot("1.1:house@bed0", "bed-r", Vector3.Zero, Traders)],
            Dummies = [new TrainingSpot("1.1:dummy", "dummy-r", new Vector3(0, 0, -60), Traders, 0)],
        };
        IReadOnlySet<string> theft = new HashSet<string> { "1.1:house/2" };

        var found = Highlights.Near(snapshot, Player, theft, Vector3.Zero, 1000, containers: true, furniture: true);

        Assert.Equal(
            [("1.1:house/2", HighlightKind.Theft), ("chest", HighlightKind.Own), ("store", HighlightKind.Own),
                ("bench", HighlightKind.Furniture), ("1.1:dummy", HighlightKind.Furniture)],
            found);
        Assert.Equal(3, Highlights.Near(snapshot, Player, theft, Vector3.Zero, 1000, containers: true, furniture: false).Count);
        Assert.Equal(
            [("bench", HighlightKind.Furniture), ("1.1:dummy", HighlightKind.Furniture)],
            Highlights.Near(snapshot, Player, theft, Vector3.Zero, 1000, containers: false, furniture: true));
        Assert.Empty(Highlights.Near(snapshot, Player, theft, Vector3.Zero, 1000, containers: false, furniture: false));
        Assert.Contains(("far", HighlightKind.Theft), Highlights.Near(snapshot, Player, null, Vector3.Zero, 2000, containers: true, furniture: false));
    }

    /// <summary>
    /// Another faction's player-built storage and machines (another clan's in a shared game) are neither the viewer's storage in green
    /// nor its furniture in gold; the viewer's own are.
    /// </summary>
    [Fact]
    public void Another_factions_storage_and_machines_are_not_outlined_as_the_viewers()
    {
        var snapshot = new WorldSnapshot(0, [])
        {
            Buildings = [Site("their store", new Vector3(0, 0, -20), owner: Traders), Site("their bench", new Vector3(30, 0, 0), owner: Traders),
                Site("my store", new Vector3(0, 0, 20)), Site("my bench", new Vector3(-30, 0, 0))],
            Machines = [Machine("their store") with { IsStorage = true }, Machine("their bench"),
                Machine("my store") with { IsStorage = true }, Machine("my bench")],
        };

        var found = Highlights.Near(snapshot, Player, null, Vector3.Zero, 1000, containers: true, furniture: true);

        Assert.Equal([("my store", HighlightKind.Own), ("my bench", HighlightKind.Furniture)], found);
        Assert.Empty(Highlights.Near(snapshot, -1, null, Vector3.Zero, 1000, containers: true, furniture: true));
    }

    /// <summary>
    /// Only the beds the engine names as rentable are outlined, in yellow, by the object each is drawn as, within range and each once; a bed whose
    /// object is not known is left out, and nothing is outlined without the engine's list.
    /// </summary>
    [Fact]
    public void Rentable_beds_are_outlined_by_their_drawn_object()
    {
        var snapshot = new WorldSnapshot(0, [])
        {
            Beds = [new BedSpot("inn@bed0", "bed-r", new Vector3(20, 0, 0), Traders), new BedSpot("inn@bed1", "bed-r", new Vector3(25, 0, 0), Traders),
                new BedSpot("home@bed0", "bed-r", Vector3.Zero, Traders), new BedSpot("far@bed0", "bed-r", new Vector3(3000, 0, 0), Traders),
                new BedSpot("odd@bed0", "bed-r", Vector3.Zero, Traders)],
        };
        var pieces = new Dictionary<string, string> { ["inn@bed0"] = "inn/3", ["inn@bed1"] = "inn/4", ["far@bed0"] = "far/1", ["odd@bed0"] = "" };
        var rents = new Dictionary<string, int> { ["inn@bed0"] = 25, ["inn@bed1"] = 25, ["far@bed0"] = 25, ["odd@bed0"] = 25 };
        var beds = new RentableBeds(rents, b => pieces.GetValueOrDefault(b.Id, ""));

        var found = Highlights.Near(snapshot, Player, null, Vector3.Zero, 1000, containers: false, furniture: false, beds);

        Assert.Equal([("inn/3", HighlightKind.RentableBed), ("inn/4", HighlightKind.RentableBed)], found);
        Assert.Empty(Highlights.Near(snapshot, Player, null, Vector3.Zero, 1000, containers: false, furniture: false));
        Assert.Equal(new Vector4(1f, 1f, 0.2f, 1), Outliner.ColourOf(HighlightKind.RentableBed));
    }

    /// <summary>
    /// Each kind has its own switch: one switched off drops only that kind's outlines, and a storage box that is also a machine stays an
    /// unlit container rather than turning gold. All five on keeps everything; any container switch on finds containers.
    /// </summary>
    [Fact]
    public void Each_kind_is_switched_on_or_off_by_its_own_setting()
    {
        var near = new List<(string Key, HighlightKind Kind)>
        {
            ("mine", HighlightKind.Own), ("ruin", HighlightKind.Free), ("shop", HighlightKind.Theft),
            ("inn/3", HighlightKind.RentableBed), ("bench", HighlightKind.Furniture),
        };
        var all = new ContainerColorsSettings();
        var noTheft = new ContainerColorsSettings { TheftContainers = false };
        var onlyFree = new ContainerColorsSettings { Shown = false, TheftContainers = false, Furniture = false, RentableBeds = false };
        var noContainers = new ContainerColorsSettings { Shown = false, FreeContainers = false, TheftContainers = false };

        Assert.Equal(near, Outliner.Shown(near, all));
        Assert.DoesNotContain(("shop", HighlightKind.Theft), Outliner.Shown(near, noTheft));
        Assert.Equal(4, Outliner.Shown(near, noTheft).Count);
        Assert.Equal([("ruin", HighlightKind.Free)], Outliner.Shown(near, onlyFree));
        Assert.Equal([("inn/3", HighlightKind.RentableBed), ("bench", HighlightKind.Furniture)], Outliner.Shown(near, noContainers));

        Assert.True(onlyFree.AnyContainers);
        Assert.False(noContainers.AnyContainers);
    }

    /// <summary>
    /// The colours: own green, free blue, theft red, furniture gold, each at full strength.
    /// </summary>
    [Fact]
    public void Each_kind_has_its_colour()
    {
        Assert.Equal(new Vector4(0.4f, 1f, 0.5f, 1), Outliner.ColourOf(HighlightKind.Own));
        Assert.Equal(new Vector4(0.45f, 0.75f, 1f, 1), Outliner.ColourOf(HighlightKind.Free));
        Assert.Equal(new Vector4(1f, 0.3f, 0.22f, 1), Outliner.ColourOf(HighlightKind.Theft));
        Assert.Equal(new Vector4(1f, 0.82f, 0.4f, 1), Outliner.ColourOf(HighlightKind.Furniture));
    }

    /// <summary>
    /// A container of <paramref name="owner"/> at <paramref name="at"/>.
    /// </summary>
    static ContainerSpot Box(string id, int owner, Vector3 at = default) => new(id, "box-r", at, owner);

    /// <summary>
    /// A site of id <paramref name="id"/> at <paramref name="at"/>, the player's unless <paramref name="owner"/> says otherwise.
    /// </summary>
    static BuildingSnapshot Site(string id, Vector3 at, bool complete = true, bool level = false, int owner = Player) =>
        new(id, "rec", at, Quaternion.Identity, 0, null, owner, 1, 1, [], complete, false)
        {
            LevelPlacement = level ? new Meitou.Data.World.BuildingPlacement(new(1, 1), "i", "rec", at, Quaternion.Identity, null, null) : null,
        };

    /// <summary>
    /// A machine of site <paramref name="site"/>.
    /// </summary>
    static MachineSnapshot Machine(string site) => new(site, "rec", [], null, null, null, 0, 0, 1);
}
