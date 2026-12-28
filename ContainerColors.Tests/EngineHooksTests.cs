using Meitou.Modding;
using Meitou.Simulation;

namespace ContainerColors.Tests;

/// <summary>
/// The engine hooks are found on a game that has them, and their absence is told apart (docs/container-colors.md "Engine hooks").
/// </summary>
public sealed class EngineHooksTests
{
    /// <summary>
    /// An engine with the hooks (upstream since Meitou 0.27) has both found; skipped on one without them.
    /// </summary>
    [Fact]
    public void The_pinned_engine_has_both_hooks()
    {
        Assert.SkipWhen(typeof(ModFrame).GetMethod("Outline", [typeof(string), typeof(System.Numerics.Vector4)]) is null, "this engine has no ModFrame.Outline yet (MeitouClientSandbox PR 202, not upstream)");
        var hooks = EngineHooks.Find();

        Assert.NotNull(hooks.Outline);
        Assert.NotNull(hooks.TheftContainers);
    }

    /// <summary>
    /// Types without the members give no hooks, so the mod outlines nothing rather than failing to load.
    /// </summary>
    [Fact]
    public void A_game_without_the_hooks_gives_none()
    {
        var hooks = new EngineHooks(typeof(object), typeof(object), typeof(object));

        Assert.Null(hooks.Outline);
        Assert.Null(hooks.TheftContainers);
        Assert.Null(hooks.Highlighting);
        Assert.Null(hooks.ViewerFaction);
        Assert.Null(hooks.RentableBeds);
        Assert.Null(hooks.BedPiece);
    }

    /// <summary>
    /// An engine with the snapshot's seat view (Meitou 0.28.0) has the viewer's faction found, read from the view; skipped on one without it.
    /// </summary>
    [Fact]
    public void The_viewer_faction_is_read_from_the_seat_view()
    {
        var viewer = typeof(WorldSnapshot).GetProperty("Viewer");
        Assert.SkipWhen(viewer is null, "this engine has no WorldSnapshot.Viewer (Meitou 0.28.0)");
        var view = Activator.CreateInstance(viewer.PropertyType)!;
        viewer.PropertyType.GetProperty("Faction")!.SetValue(view, 4);
        var snapshot = new WorldSnapshot(0, []);
        viewer.SetValue(snapshot, view);

        var hooks = EngineHooks.Find();

        Assert.NotNull(hooks.ViewerFaction);
        Assert.Equal(4, hooks.ViewerFaction!(snapshot));
        Assert.Equal(4, Highlights.PlayerFaction(snapshot, hooks.ViewerFaction));
        Assert.Equal(-1, hooks.ViewerFaction(new WorldSnapshot(0, [])));
    }

    /// <summary>
    /// An engine with the Highlight toggles setting (MeitouClientSandbox PR 341) has ModFrame.Highlighting found; skipped on one without it.
    /// </summary>
    [Fact]
    public void The_highlight_view_is_found_where_the_engine_has_it()
    {
        bool has = typeof(ModFrame).GetProperty("Highlighting") is not null;
        Assert.SkipWhen(!has, "this engine has no ModFrame.Highlighting (MeitouClientSandbox PR 341, not upstream)");

        Assert.NotNull(EngineHooks.Find().Highlighting);
    }

    /// <summary>
    /// An engine that names rentable beds and their drawn objects (MeitouClientSandbox PR 258) has both found, and the piece read is the bed's own;
    /// skipped on one without them.
    /// </summary>
    [Fact]
    public void The_rentable_bed_hooks_are_found_where_the_engine_has_them()
    {
        bool has = typeof(WorldSnapshot).GetProperty("RentableBeds") is not null
            && typeof(Meitou.Simulation.Locks.BedSpot).GetProperty("Piece") is not null;
        Assert.SkipWhen(!has, "this engine has no WorldSnapshot.RentableBeds or BedSpot.Piece yet (MeitouClientSandbox PR 258, not upstream)");
        var hooks = EngineHooks.Find();
        var bed = new Meitou.Simulation.Locks.BedSpot("house@bed0", "rec", System.Numerics.Vector3.Zero);
        object? own = typeof(Meitou.Simulation.Locks.BedSpot).GetProperty("Piece")!.GetValue(bed);

        Assert.NotNull(hooks.RentableBeds);
        Assert.Equal(own, hooks.BedPiece!(bed));
    }

    /// <summary>
    /// The theft list read through the hook is the snapshot's own; skipped on an engine without the hooks.
    /// </summary>
    [Fact]
    public void The_theft_hook_reads_the_snapshot()
    {
        Assert.SkipWhen(typeof(ModFrame).GetMethod("Outline", [typeof(string), typeof(System.Numerics.Vector4)]) is null, "this engine has no ModFrame.Outline yet (MeitouClientSandbox PR 202, not upstream)");
        var snapshot = new WorldSnapshot(0, []);
        object? own = typeof(WorldSnapshot).GetProperty("TheftContainers")?.GetValue(snapshot);

        Assert.Same(own, EngineHooks.Find().TheftContainers!(snapshot));
        Assert.NotNull(typeof(ModFrame).GetMethod("Outline"));
    }
}
