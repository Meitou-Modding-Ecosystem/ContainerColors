using System.Linq.Expressions;
using System.Numerics;
using System.Reflection;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Locks;

namespace ContainerColors;

/// <summary>
/// The engine calls the mod needs that not every Meitou build has (docs/container-colors.md "Engine hooks"), found by reflection so the mod loads
/// on any game from its floor: <c>ModFrame.Outline(string, Vector4)</c> to outline an object, <c>WorldSnapshot.TheftContainers</c> to tell a
/// theft container from a free one, <c>WorldSnapshot.Viewer.Faction</c> to name the viewer's own faction, and <c>WorldSnapshot.RentableBeds</c>
/// with <c>BedSpot.Piece</c> to outline the beds the player would rent. Without the first the mod outlines nothing; without the second every other
/// faction's container counts as theft; without the third the first player character's faction counts as yours; without the last no bed is
/// outlined.
/// <c>ModFrame.Highlighting</c>, where the game has it, says whether its Highlight view shows (its Highlight toggles setting); the outlines then
/// follow it.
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
    /// Whether the game's Highlight view shows (held, or toggled on with its Highlight toggles setting); null without the hook.
    /// </summary>
    public Func<ModFrame, bool>? Highlighting { get; }

    /// <summary>
    /// The viewer's own faction index (-1 before a game starts); null without the hook.
    /// </summary>
    public Func<WorldSnapshot, int>? ViewerFaction { get; }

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
        Highlighting = Getter<ModFrame, bool>(frame, "Highlighting");
        TheftContainers = TheftContainersOf(snapshot);
        ViewerFaction = ViewerFactionOf(snapshot);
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
    /// <c>snapshot.Viewer.Faction</c> (Meitou 0.28.0) of <paramref name="snapshot"/> as a delegate, -1 with no viewer; null when it has none or
    /// the type is not <see cref="WorldSnapshot"/>. The seat view's type is named only through reflection, so the mod loads on older games.
    /// </summary>
    static Func<WorldSnapshot, int>? ViewerFactionOf(Type snapshot)
    {
        var flags = BindingFlags.Public | BindingFlags.Instance;
        var viewer = snapshot.GetProperty("Viewer", flags);
        if (viewer?.GetMethod is not { } getViewer || getViewer.DeclaringType != typeof(WorldSnapshot)) return null;
        var faction = viewer.PropertyType.GetProperty("Faction", flags);
        if (faction?.GetMethod is null || faction.PropertyType != typeof(int)) return null;

        var s = Expression.Parameter(typeof(WorldSnapshot), "snapshot");
        var view = Expression.Variable(viewer.PropertyType, "view");
        var body = Expression.Block(
            [view],
            Expression.Assign(view, Expression.Property(s, viewer)),
            Expression.Condition(Expression.Equal(view, Expression.Constant(null, viewer.PropertyType)),
                Expression.Constant(-1),
                Expression.Property(view, faction)));
        return Expression.Lambda<Func<WorldSnapshot, int>>(body, s).Compile();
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
