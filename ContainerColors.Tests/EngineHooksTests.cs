using Meitou.Modding;
using Meitou.Simulation;

namespace ContainerColors.Tests;

/// <summary>
/// The engine hooks are found on a game that has them, and their absence is told apart (docs/container-colors.md "Engine hooks").
/// </summary>
public sealed class EngineHooksTests
{
    /// <summary>
    /// An engine with the hooks (MeitouClientSandbox PR 202) has both found; skipped on one without them.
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
        var hooks = new EngineHooks(typeof(object), typeof(object));

        Assert.Null(hooks.Outline);
        Assert.Null(hooks.TheftContainers);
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
