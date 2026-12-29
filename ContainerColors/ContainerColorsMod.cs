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
    /// Registers the settings and, when the game has the outline hook, the frame callback (else the mod outlines no objects and says so once).
    /// </summary>
    public void Initialize(ModContext context)
    {
        ModText.Register(context);
        var settings = new ContainerColorsSettings();
        var hooks = EngineHooks.Find();
        settings.RentableBedHook = hooks.RentableBeds is not null;
        settings.FillHook = OutlineFill.Available;
        WhatsNewWindow.Add(context, context.AddSettings(settings));

        OutlineFill.Settings = settings;
        OutlineFill.Log = context.Log;
        OutlineFill.NoteEngineSetting(settings, context.Log);
        if (OutlineFill.Available) context.Harmony.PatchAll(typeof(ContainerColorsMod).Assembly);

        var range = new HighlightRange(settings);
        if (hooks.Outline is null)
        {
            context.Log("this game has no ModFrame.Outline: containers are not outlined");
            return;
        }

        var outliner = new Outliner(settings, range, hooks, context.Log);
        context.AddFrame(outliner.Frame);
    }
}
