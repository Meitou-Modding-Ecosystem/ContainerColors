using System.Numerics;
using System.Reflection;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Locks;

namespace ContainerColors;

/// <summary>
/// The engine calls the mod needs that not every Meitou build has (docs/container-colors.md "Engine hooks"), found by reflection so the mod loads
/// on any game from its floor: <c>ModFrame.Outline(string, Vector4)</c> to outline an object, <c>WorldSnapshot.TheftContainers</c> to tell a
/// theft container from a free one, and <c>WorldSnapshot.RentableBeds</c> with <c>BedSpot.Piece</c> to outline the beds the player would rent. Without the first the mod outlines
/// nothing; without the second every other faction's container counts as theft; without the last no bed is outlined.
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
    /// The beds the player's faction would pay rent for, by bed id, with the rent; null without the hook.
    /// </summary>
    public Func<WorldSnapshot, IReadOnlyDictionary<string, int>>? RentableBeds { get; }

    /// <summary>
    /// The object a bed is drawn as, which outlines it; null without the hook.
    /// </summary>
    public Func<BedSpot, string>? BedPiece { get; }

    /// <summary>
    /// The hooks found on <paramref name="frame"/>, <paramref name="snapshot"/> and <paramref name="bed"/>.
    /// </summary>
    public EngineHooks(Type frame, Type snapshot, Type bed)
    {
        Outline = OutlineOf(frame);
        TheftContainers = TheftContainersOf(snapshot);
        var rentable = Getter<WorldSnapshot, IReadOnlyDictionary<string, int>>(snapshot, "RentableBeds");
        var piece = Getter<BedSpot, string>(bed, "Piece");
        if (rentable is null || piece is null) return;

        RentableBeds = rentable;
        BedPiece = piece;
    }

    /// <summary>
    /// The hooks of the running game.
    /// </summary>
    public static EngineHooks Find() => new(typeof(ModFrame), typeof(WorldSnapshot), typeof(BedSpot));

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

    /// <summary>
    /// The public getter <paramref name="name"/> of type <typeparamref name="TValue"/> that <paramref name="type"/> declares as
    /// <typeparamref name="TOwner"/>, as a delegate; null when it has none or the type is another.
    /// </summary>
    static Func<TOwner, TValue>? Getter<TOwner, TValue>(Type type, string name)
    {
        var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        if (property?.GetMethod is not { } getter || property.PropertyType != typeof(TValue)) return null;
        if (getter.DeclaringType != typeof(TOwner)) return null;

        return getter.CreateDelegate<Func<TOwner, TValue>>();
    }
}
