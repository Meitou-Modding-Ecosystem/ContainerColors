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
    /// Registers the settings, then the frame callback when the game has the outline hook (else the mod does nothing and says so once).
    /// </summary>
    public void Initialize(ModContext context)
    {
        var settings = new ContainerColorsSettings();
        WhatsNewWindow.Add(context, context.AddSettings(settings));

        var hooks = EngineHooks.Find();
        if (hooks.Outline is null)
        {
            context.Log("this game has no ModFrame.Outline: containers are not outlined");
            return;
        }

        var outliner = new Outliner(settings, hooks, context.Log);
        context.AddFrame(outliner.Frame);
    }
}
