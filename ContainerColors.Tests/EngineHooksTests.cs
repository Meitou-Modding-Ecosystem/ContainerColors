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
        var hooks = new EngineHooks(typeof(object), typeof(object), typeof(object), typeof(object));

        Assert.Null(hooks.Outline);
        Assert.Null(hooks.TheftContainers);
        Assert.Null(hooks.AddHighlightReachFilter);
        Assert.Null(hooks.RentableBeds);
        Assert.Null(hooks.BedPiece);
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
    /// An engine with the Highlight range filter (MeitouClientSandbox PR 254) has it found; skipped on one without it.
    /// </summary>
    [Fact]
    public void The_highlight_range_filter_is_found_where_the_engine_has_it()
    {
        bool has = typeof(ModContext).GetMethod("AddHighlightReachFilter", [typeof(Func<float, float>)]) is not null;
        Assert.SkipWhen(!has, "this engine has no ModContext.AddHighlightReachFilter yet (MeitouClientSandbox PR 254, not upstream)");

        Assert.NotNull(EngineHooks.Find().AddHighlightReachFilter);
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
