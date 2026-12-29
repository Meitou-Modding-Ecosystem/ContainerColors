using System.Reflection;
using HarmonyLib;

namespace ContainerColors.Tests;

/// <summary>
/// The Outline fill stopgap (docs/container-colors.md "Outline fill"): its engine members are found on the pinned engine and the shader rewrite
/// takes the tint out.
/// </summary>
public sealed class OutlineFillTests
{
    /// <summary>
    /// The pinned engine's outline shader has the tint statement exactly once (a second would leave the rewrite unsure which it took), and the rewrite puts a discard in front of it; a shader without it is left alone.
    /// </summary>
    [Fact]
    public void The_rewrite_takes_the_tint_out_of_the_pinned_shader()
    {
        var renderer = AccessTools.TypeByName("Meitou.Game.Rendering.Overlays.HoverOutlineRenderer");
        string fragment = (string)AccessTools.Field(renderer, "Fragment").GetValue(null)!;

        string? plain = OutlineFill.WithoutTint(fragment);

        Assert.Single(System.Text.RegularExpressions.Regex.Matches(fragment, System.Text.RegularExpressions.Regex.Escape(OutlineFill.TintStatement)));
        Assert.NotNull(plain);
        Assert.Contains("discard; " + OutlineFill.TintStatement, plain);
        Assert.Null(OutlineFill.WithoutTint("void main() { }"));
    }

    /// <summary>
    /// On an engine without its own Outline tint setting the stopgap is available and its patches resolve their targets; on one with it the
    /// setting is the engine's and the mod's stays hidden.
    /// </summary>
    [Fact]
    public void The_patches_resolve_where_the_engine_has_no_setting_of_its_own()
    {
        if (OutlineFill.EngineSetting)
        {
            Assert.False(OutlineFill.Available);
            return;
        }

        Assert.True(OutlineFill.Available);
        var harmony = new Harmony("container.colors.tests.fill");
        try
        {
            harmony.PatchAll(typeof(OutlineFill).Assembly);
            var patched = harmony.GetPatchedMethods().Select(m => m.Name).ToList();
            Assert.Contains("Record", patched);
            Assert.Contains("Create", patched);
        }
        finally
        {
            harmony.UnpatchAll(harmony.Id);
        }
    }

    /// <summary>
    /// The fill is on by default, so the game looks as before until the player turns it off.
    /// </summary>
    [Fact]
    public void The_fill_is_on_by_default()
    {
        Assert.True(new ContainerColorsSettings().Fill);
    }
}
