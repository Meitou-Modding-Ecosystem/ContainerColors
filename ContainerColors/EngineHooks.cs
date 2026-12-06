using System.Numerics;
using System.Reflection;
using Meitou.Modding;
using Meitou.Simulation;

namespace ContainerColors;

/// <summary>
/// The engine calls the mod needs that not every Meitou build has (docs/container-colors.md "Engine hooks"), found by reflection so the mod loads
/// on any game from its floor: <c>ModFrame.Outline(string, Vector4)</c> to outline an object, and <c>WorldSnapshot.TheftContainers</c> to tell a
/// theft container from a free one. Without the first the mod outlines nothing; without the second every other faction's container counts as
/// theft.
/// </summary>
public sealed class EngineHooks
{
    /// <summary>
    /// Outlines an object for this frame; null without the hook.
    /// </summary>
    public Func<ModFrame, string, Vector4, bool>? Outline { get; }

    /// <summary>
    /// The containers a take by the player's faction would steal from; null without the hook.
    /// </summary>
    public Func<WorldSnapshot, IReadOnlySet<string>>? TheftContainers { get; }

    /// <summary>
    /// The hooks found on <paramref name="frame"/> and <paramref name="snapshot"/>.
    /// </summary>
    public EngineHooks(Type frame, Type snapshot)
    {
        Outline = OutlineOf(frame);
        TheftContainers = TheftContainersOf(snapshot);
    }

    /// <summary>
    /// The hooks of the running game.
    /// </summary>
    public static EngineHooks Find() => new(typeof(ModFrame), typeof(WorldSnapshot));

    /// <summary>
    /// The public <c>bool Outline(string, Vector4)</c> of <paramref name="frame"/> as a delegate; null when it has none or the type is not
    /// <see cref="ModFrame"/> (a test's), whose methods cannot be bound to it.
    /// </summary>
    static Func<ModFrame, string, Vector4, bool>? OutlineOf(Type frame)
    {
        var method = frame.GetMethod("Outline", BindingFlags.Public | BindingFlags.Instance, [typeof(string), typeof(Vector4)]);
        if (method is null || method.ReturnType != typeof(bool) || method.DeclaringType != typeof(ModFrame)) return null;

        return method.CreateDelegate<Func<ModFrame, string, Vector4, bool>>();
    }

    /// <summary>
    /// The public <c>IReadOnlySet&lt;string&gt; TheftContainers</c> getter of <paramref name="snapshot"/> as a delegate; null when it has none or
    /// the type is not <see cref="WorldSnapshot"/>.
    /// </summary>
    static Func<WorldSnapshot, IReadOnlySet<string>>? TheftContainersOf(Type snapshot)
    {
        var property = snapshot.GetProperty("TheftContainers", BindingFlags.Public | BindingFlags.Instance);
        if (property?.GetMethod is not { } getter || property.PropertyType != typeof(IReadOnlySet<string>)) return null;
        if (getter.DeclaringType != typeof(WorldSnapshot)) return null;

        return getter.CreateDelegate<Func<WorldSnapshot, IReadOnlySet<string>>>();
    }
}
