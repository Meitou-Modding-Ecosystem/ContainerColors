using System.Reflection;
using HarmonyLib;

namespace ContainerColors;

/// <summary>
/// Turns off the tint the game draws inside every outline (characters, buildings and the mod's objects) where the game has no setting for it
/// (docs/container-colors.md "Outline fill"). The game draws all outlines through one renderer whose fragment shader tints the visible inside in
/// the outline's colour. With <see cref="ContainerColorsSettings.Fill"/> off, a prefix on that renderer's <c>Record</c> hands the frame to a
/// second renderer built from the same shader with the tint taken out (a prefix on <c>LegacyProgram.Create</c> rewrites its text while it is
/// built). Steps aside on a game with its own Outline tint setting (<c>UserConfig.OutlineTint</c>), and leaves the tint on, logging once, where
/// the shader no longer has the text it rewrites.
/// </summary>
[HarmonyPatch]
public static class OutlineFill
{
    #region Engine members

    /// <summary>
    /// The shader's name, as the renderer gives it to <c>LegacyProgram.Create</c>.
    /// </summary>
    public const string ProgramName = "hover outline";

    /// <summary>
    /// The statement that writes the tint inside a mask; a discard put in front of it leaves only the outline.
    /// </summary>
    public const string TintStatement = "float a = uColour.a * 0.11;";

    /// <summary>
    /// The engine's outline renderer.
    /// </summary>
    static readonly Type? RendererType = Game("Meitou.Game.Rendering.Overlays.HoverOutlineRenderer");

    /// <summary>
    /// Its per-frame draw.
    /// </summary>
    static readonly MethodInfo? Record = RendererType is null ? null : AccessTools.Method(RendererType, "Record");

    /// <summary>
    /// The device it draws on, which the second renderer is built on.
    /// </summary>
    static readonly FieldInfo? GpuField = RendererType is null ? null : AccessTools.Field(RendererType, "_gpu");

    /// <summary>
    /// Whether the game has its own Outline tint setting.
    /// </summary>
    public static bool EngineSetting { get; } = Game("Meitou.Game.Host.UserConfig")?.GetProperty("OutlineTint") is not null;

    /// <summary>
    /// Whether the mod can turn the tint off on this game: it has the renderer and no setting of its own.
    /// </summary>
    public static bool Available => !EngineSetting && Record is not null && GpuField is not null;

    /// <summary>
    /// The game assembly's type named <paramref name="name"/>; null when it has none.
    /// </summary>
    static Type? Game(string name) => typeof(Meitou.Modding.ModFrame).Assembly.GetType(name);

    #endregion

    #region State

    /// <summary>
    /// The settings read each frame; set by the mod.
    /// </summary>
    public static ContainerColorsSettings? Settings { get; set; }

    /// <summary>
    /// Writes a line to the mod's log; set by the mod.
    /// </summary>
    public static Action<string>? Log { get; set; }

    /// <summary>
    /// The renderer without the tint, built on the first frame that wants it.
    /// </summary>
    static object? s_plain;

    /// <summary>
    /// The device <see cref="s_plain"/> was built on: a game renderer on another device (a new one) gets a new copy.
    /// </summary>
    static object? s_plainGpu;

    /// <summary>
    /// Whether building it failed (the shader lacks <see cref="TintStatement"/>): the tint then stays.
    /// </summary>
    static bool s_failed;

    /// <summary>
    /// Whether the next outline program built is the second renderer's, whose text is rewritten.
    /// </summary>
    [ThreadStatic]
    static bool s_building;

    /// <summary>
    /// Whether the last rewrite found <see cref="TintStatement"/>.
    /// </summary>
    [ThreadStatic]
    static bool s_rewrote;

    /// <summary>
    /// On a game with its own Outline tint setting, tells a player who had turned Outline fill off where the setting is now.
    /// </summary>
    public static void NoteEngineSetting(ContainerColorsSettings settings, Action<string> log)
    {
        if (EngineSetting && !settings.Fill) log("this game has its own Outline tint setting (Advanced): turn it off there; the mod's Outline fill is hidden");
    }

    #endregion

    #region Shader text

    /// <summary>
    /// The outline shader <paramref name="fragment"/> without the tint inside masks; null when it has no <see cref="TintStatement"/>.
    /// </summary>
    public static string? WithoutTint(string fragment)
    {
        int at = fragment.IndexOf(TintStatement, StringComparison.Ordinal);
        return at < 0 ? null : fragment.Insert(at, "discard; ");
    }

    #endregion

    #region Patches

    /// <summary>
    /// The draw patched: only on a game where <see cref="Available"/>.
    /// </summary>
    [HarmonyPrepare]
    static bool PrepareRecord() => Available;

    /// <summary>
    /// The renderer's draw.
    /// </summary>
    [HarmonyTargetMethod]
    static MethodBase RecordMethod() => Record!;

#pragma warning disable IDE1006 // Harmony passes the patched object and arguments only to parameters named __instance and __args.
    /// <summary>
    /// With the fill off, draws the frame through the renderer without the tint and skips the game's own; otherwise lets the game draw.
    /// </summary>
    [HarmonyPrefix]
    static bool BeforeRecord(object __instance, object[] __args)
#pragma warning restore IDE1006
    {
        if (Settings is not { Fill: false } || s_failed || ReferenceEquals(__instance, s_plain)) return true;
        if (Plain(__instance) is not { } plain) return true;

        Record!.Invoke(plain, __args);
        return false;
    }

    /// <summary>
    /// The renderer without the tint, built on <paramref name="game"/>'s device the first time and again when that device changes (the old copy
    /// disposed: it owns only its shader program); null when the shader could not be rewritten.
    /// </summary>
    static object? Plain(object game)
    {
        object? gpu = GpuField!.GetValue(game);
        if (s_plain is not null && ReferenceEquals(gpu, s_plainGpu)) return s_plain;

        (s_plain as IDisposable)?.Dispose();
        s_plain = null;
        s_building = true;
        s_rewrote = false;
        try
        {
            object? plain = Activator.CreateInstance(RendererType!, gpu);
            s_plainGpu = gpu;
            if (s_rewrote) return s_plain = plain;

            (plain as IDisposable)?.Dispose();
        }
        finally
        {
            s_building = false;
        }

        s_failed = true;
        Log?.Invoke("the game's outline shader has changed: Outline fill stays on");
        return null;
    }

    /// <summary>
    /// The program builder patched alongside the draw.
    /// </summary>
    [HarmonyPatch]
    static class ProgramText
    {
        /// <summary>
        /// Only on a game where <see cref="Available"/>.
        /// </summary>
        static bool Prepare() => Available && Create is not null;

        /// <summary>
        /// The engine's program builder from GLSL text.
        /// </summary>
        static readonly MethodInfo? Create = AccessTools.Method(Game("Meitou.Game.Rendering.Gpu.LegacyProgram"), "Create",
            [Game("Meitou.Game.Rendering.Gpu.IGpuContext"), typeof(string), typeof(string), typeof(string)]);

        /// <summary>
        /// The method patched.
        /// </summary>
        static MethodBase TargetMethod() => Create!;

        /// <summary>
        /// While the second renderer is built, takes the tint out of the outline shader's text.
        /// </summary>
        static void Prefix(ref string fragmentGlsl, string name)
        {
            if (!s_building || name != ProgramName || WithoutTint(fragmentGlsl) is not { } plain) return;

            fragmentGlsl = plain;
            s_rewrote = true;
        }
    }

    #endregion
}
