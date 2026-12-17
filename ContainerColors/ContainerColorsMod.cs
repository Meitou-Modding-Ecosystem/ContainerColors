using GutenStructure.Localisation;
using GutenStructure.WhatsNew;
using Meitou.Modding;

namespace ContainerColors;

/// <summary>
/// The mod's entry, named by "entry" in meitou.json: the settings and the frame callback that outlines containers and furniture while the
/// Highlight key is held (docs/container-colors.md).
/// </summary>
public sealed class ContainerColorsMod : IMod
{
    /// <summary>
    /// The mod's manifest id.
    /// </summary>
    public const string Id = "container.colors";

    /// <summary>
    /// Registers the settings, the characters' Highlight range filter when the game has that hook, and the frame callback when the game has the
    /// outline hook (else the mod outlines no objects and says so once).
    /// </summary>
    public void Initialize(ModContext context)
    {
        ModText.Register(context);
        var settings = new ContainerColorsSettings();
        var hooks = EngineHooks.Find();
        settings.CharacterHook = hooks.AddHighlightReachFilter is not null;
        settings.RentableBedHook = hooks.RentableBeds is not null;
        WhatsNewWindow.Add(context, context.AddSettings(settings));

        var range = new HighlightRange(settings);
        hooks.AddHighlightReachFilter?.Invoke(context, range.Characters);
        if (hooks.Outline is null)
        {
            context.Log("this game has no ModFrame.Outline: containers are not outlined");
            return;
        }

        var outliner = new Outliner(settings, range, hooks, context.Log);
        context.AddFrame(outliner.Frame);
    }
}
