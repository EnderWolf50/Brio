using Brio.Capabilities.World;
using Brio.Game.World;
using Brio.UI.Controls.Editors;
using Brio.UI.Controls.Stateless;
using Brio.UI.Widgets.Core;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using System;
using System.Numerics;

namespace Brio.UI.Widgets.World.Lights;

public class LightRenderingWidget(LightRenderingCapability lightRenderingCapability) : Widget<LightRenderingCapability>(lightRenderingCapability)
{
    public override string HeaderName => Loc.T("Light Properties");

    public override WidgetFlags Flags => WidgetFlags.DefaultOpen | WidgetFlags.DrawBody | WidgetFlags.DrawPopup | WidgetFlags.CanHide;

    public override void DrawPopup()
    {
        var togglenText = Capability.GameLight.IsVisible ? Loc.F("Turn OFF {0}", Capability.Entity.FriendlyName) : Loc.F("Turn ON {0}", Capability.Entity.FriendlyName);
        if(ImGui.MenuItem($"{togglenText}###togglelight"))
        {
            Capability.GameLight.ToggleLight();
        }
    }

    public unsafe override void DrawBody()
    {        
        LightEditor.DrawLightProperties(Capability);

        ImBrio.VerticalPadding(5);

        if(ImGui.CollapsingHeader(Loc.T("Advanced Shadows Settings"), ImGuiTreeNodeFlags.None))
        {
            LightEditor.DrawAdvancedShadows(Capability);
        }

        if(ImGui.CollapsingHeader(Loc.T("Advanced Settings"), ImGuiTreeNodeFlags.None))
        {
            LightEditor.DrawAdvancedSettings(Capability);
        }
    }
}
