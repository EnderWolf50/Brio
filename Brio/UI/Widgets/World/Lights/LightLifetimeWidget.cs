using Brio.Capabilities.World;
using Brio.Game.World;
using Brio.UI.Controls;
using Brio.UI.Controls.Editors;
using Brio.UI.Controls.Stateless;
using Brio.UI.Widgets.Core;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;

namespace Brio.UI.Widgets.World.Lights;

public class LightLifetimeWidget(LightLifetimeCapability lightLifetimeCapability, LightingService lightingService) : Widget<LightLifetimeCapability>(lightLifetimeCapability)
{
    public override string HeaderName => Loc.T("Lifetime");
    public override WidgetFlags Flags => WidgetFlags.DrawPopup | WidgetFlags.DrawQuickIcons;

    public override void DrawQuickIcons()
    {
        if(ImBrio.FontIconButton("lifetimewidget_spawnnew", FontAwesomeIcon.Plus, Loc.T("Spawn New Light")))
        {
            ImGui.OpenPopup("DrawLightSpawnMenuPopup");
        }

        ImGui.SameLine();

        if(ImBrio.FontIconButton("lifetimewidget_clone", FontAwesomeIcon.Clone, Loc.T("Clone Light"), Capability.CanClone))
        {
            Capability.Clone();
        }

        ImGui.SameLine();

        if(ImBrio.FontIconButton("lifetimewidget_destroy", FontAwesomeIcon.Trash, Loc.T("Destroy Light"), Capability.CanDestroy))
        {
            Capability.Destroy();
        }

        ImGui.SameLine();

        if(ImBrio.FontIconButton("lifetimewidget_rename", FontAwesomeIcon.Signature, Loc.T("Rename Light")))
        {
            RenameActorModal.Open(Capability.Entity);
        }

        ImGui.SameLine();

        if(ImBrio.FontIconButtonRight($"lifetimewidget_openAdvaned", FontAwesomeIcon.SquareArrowUpRight, 1, Capability.IsLightWindowOpen ? Loc.T("Close Light Window") : Loc.T("Open Light Window")))
        {
            Capability.ToggleLightWindow();
        }

        LightEditor.DrawSpawnMenu(lightingService);
    }

    public override void DrawPopup()
    {
        if(Capability.CanClone)
        {
            if(ImGui.MenuItem(Loc.T("Clone###actorlifetime_clone")))
            {
                Capability.Clone();
            }
        }

        if(Capability.CanDestroy)
        {
            if(ImGui.MenuItem(Loc.T("Destroy###actorlifetime_destroy")))
            {
                Capability.Destroy();
            }
        }

        if(ImGui.MenuItem(Loc.F("Rename {0}###actorlifetime_rename", Capability.Entity.FriendlyName)))
        {
            ImGui.CloseCurrentPopup();

            RenameActorModal.Open(Capability.Entity);
        }

        if(ImGui.MenuItem(Loc.T("Open Light Window###actorlifetime_lightwindow")))
        {
            Capability.OpenLightWindow();
        }
    }
}
