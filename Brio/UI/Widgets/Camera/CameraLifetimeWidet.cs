using Brio.Capabilities.Camera;
using Brio.UI.Controls;
using Brio.UI.Controls.Editors;
using Brio.UI.Controls.Stateless;
using Brio.UI.Widgets.Core;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;

namespace Brio.UI.Widgets.Camera;

public class CameraLifetimeWidget(CameraLifetimeCapability capability) : Widget<CameraLifetimeCapability>(capability)
{
    public override string HeaderName => Loc.T("Lifetime");

    public override WidgetFlags Flags => WidgetFlags.DrawPopup | WidgetFlags.DrawQuickIcons;

    public override void DrawQuickIcons()
    {
        using(ImRaii.Disabled(Capability.IsAllowed == false))
        {
            if(ImBrio.FontIconButton("CameraLifetime_spawnnew", FontAwesomeIcon.Plus, Loc.T("New Camera")))
            {
                ImGui.OpenPopup("DrawSpawnMenuPopup");
            }
            CameraEditor.DrawSpawnMenu(Capability.VirtualCameraManager);

            ImGui.SameLine();

            if(ImBrio.FontIconButton("CameraLifetime_clone", FontAwesomeIcon.Clone, Loc.T("Clone Camera")))
            {
                Capability.VirtualCameraManager.CloneCamera(Capability.CameraEntity.CameraID);
            }

            ImGui.SameLine();

            using(ImRaii.Disabled(Capability.CameraEntity.CameraID == 0))
            {
                if(ImBrio.FontIconButton("CameraLifetime_destroy", FontAwesomeIcon.Trash, Loc.T("Destroy Camera"), Capability.CanDestroy))
                {
                    Capability.VirtualCameraManager.DestroyCamera(Capability.CameraEntity.CameraID);
                }

                ImGui.SameLine();

                if(ImBrio.FontIconButton("CameraLifetime_rename", FontAwesomeIcon.Signature, Loc.T("Rename")))
                {
                    RenameActorModal.Open(Capability.Entity);
                }
            }

            ImGui.SameLine();

            if(ImBrio.FontIconButton("CameraLifetime_target", FontAwesomeIcon.Bullseye, Loc.T("Target Camera")))
            {
                Capability.VirtualCameraManager.SelectCamera(Capability.VirtualCamera);
            }

        }
    }

    public override void DrawPopup()
    {
        if(Capability.IsAllowed == false)
            return;

        if(ImGui.MenuItem(Loc.T("Target###CameraLifetime_target")))
        {
            Capability.VirtualCameraManager.SelectCamera(Capability.VirtualCamera);
        }

        if(ImGui.MenuItem(Loc.T("Clone###CameraLifetime_clone")))
        {
            Capability.VirtualCameraManager.CloneCamera(Capability.CameraEntity.CameraID);
        }

        if(Capability.CanDestroy)
        {
            if(ImGui.BeginMenu(Loc.T("Destroy###actorlifetime_destroy")))
            {
                if(ImGui.MenuItem(Loc.T("Confirm Destruction###CameraLifetime_destroy_confirm")))
                {
                    Capability.VirtualCameraManager.DestroyCamera(Capability.CameraEntity.CameraID);
                }
            
                ImGui.EndMenu();
            }


            if(ImGui.MenuItem(Loc.F("Rename {0}###CameraLifetime_rename", Capability.CameraEntity.FriendlyName)))
            {
                ImGui.CloseCurrentPopup();

                RenameActorModal.Open(Capability.Entity);
            }
        }
    }
}
