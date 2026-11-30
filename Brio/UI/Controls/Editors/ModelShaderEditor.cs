using Brio.Capabilities.Actor;
using Brio.Game.Actor.Appearance;
using Brio.Game.Actor.Interop;
using Brio.UI.Controls.Stateless;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using System;
using System.Numerics;

namespace Brio.UI.Controls.Editors;

public class ModelShaderEditor()
{
    private static float MaxItemWidth => ImGui.GetContentRegionAvail().X - ImGui.CalcTextSize("XXXXXXXXXX").X;
    private static float LabelStart => MaxItemWidth + ImGui.GetCursorPosX() + ImGui.GetStyle().FramePadding.X * 2f;

    private ActorAppearanceCapability _capability = null!;

    public bool Draw(BrioHuman.ShaderParams original, ref ModelShaderOverride apply, ActorAppearanceCapability capability)
    {
        _capability = capability;

        bool didChange = false;

        didChange |= DrawReset(original, ref apply);
        didChange |= DrawMuscleTone(original, ref apply);
        didChange |= DrawBodyColors(original, ref apply);
        didChange |= DrawHairColors(original, ref apply);
        didChange |= DrawOtherColors(original, ref apply);

        return didChange;
    }

    private bool DrawReset(BrioHuman.ShaderParams original, ref ModelShaderOverride apply)
    {
        var resetTo = ImGui.GetCursorPos();
        bool shaderChange = apply.HasOverride;
        if(ImBrio.FontIconButtonRight("reset_shaders", FontAwesomeIcon.Undo, 1, Loc.T("Reset Shaders"), shaderChange))
        {
            apply.Reset();
            _ = _capability.Redraw();
        }
        ImGui.SetCursorPos(resetTo);

        return false;
    }

    private unsafe bool DrawMuscleTone(BrioHuman.ShaderParams original, ref ModelShaderOverride apply)
    {
        bool didChange = false;

        ImGui.SetNextItemWidth(MaxItemWidth);
        if(ImGui.SliderFloat("###muscle", ref original.MuscleTone, 0.0f, 2.0f, "%.2f"))
        {
            apply.MuscleTone = original.MuscleTone;
            didChange |= true;
        }
        ImGui.SameLine();
        ImGui.SetCursorPosX(LabelStart);
        ImGui.Text(Loc.T("Muscle"));

        return didChange;
    }

    private bool DrawBodyColors(BrioHuman.ShaderParams original, ref ModelShaderOverride apply)
    {
        bool didChange = false;

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.SkinColor, "skinColor", Loc.T("Skin Color")))
        {
            apply.SkinColor = original.SkinColor;
            didChange |= true;
        }
        ImGui.SameLine();
        if(AppearanceEditorCommon.DrawExtendedColor(ref original.SkinGloss, "skinGloss", Loc.T("Skin Gloss")))
        {
            apply.SkinGloss = original.SkinGloss;
            didChange |= true;
        }
        ImGui.SameLine();

        // This is still not working right (TODO FIX Ken)
        if(AppearanceEditorCommon.DrawExtendedColor(ref original.MouthColor, "mouthColor", Loc.T("Mouth Color")))
        {
            apply.MouthColor = original.MouthColor;
            didChange |= true;
        }
        ImGui.SameLine();

        ImGui.SameLine();
        ImGui.SetCursorPosX(LabelStart);
        ImGui.Text(Loc.T("Body"));

        return didChange;
    }

    private bool DrawOtherColors(BrioHuman.ShaderParams original, ref ModelShaderOverride apply)
    {
        bool didChange = false;

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.LeftEyeColor, "leftEyeColor", Loc.T("Left Eye Color")))
        {
            apply.LeftEyeColor = original.LeftEyeColor;
            didChange |= true;
        }
        ImGui.SameLine();

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.RightEyeColor, "rightEyeColor", Loc.T("Right Eye Color")))
        {
            apply.RightEyeColor = original.RightEyeColor;
            didChange |= true;
        }

        ImGui.SameLine();

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.FeatureColor, "featureColor", Loc.T("Feature Color")))
        {
            apply.FeatureColor = original.FeatureColor;
            didChange |= true;
        }

        ImGui.SameLine();
        ImGui.SetCursorPosX(LabelStart);
        ImGui.Text(Loc.T("Other"));

        return didChange;
    }

    private bool DrawHairColors(BrioHuman.ShaderParams original, ref ModelShaderOverride apply)
    {

        bool didChange = false;

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.HairColor, "hairColor", Loc.T("Hair Color")))
        {
            apply.HairColor = original.HairColor;
            didChange |= true;
        }
        ImGui.SameLine();

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.HairHighlight, "hairHighlight", Loc.T("Hair Highlight")))
        {
            apply.HairHighlight = original.HairHighlight;
            didChange |= true;
        }
        ImGui.SameLine();

        if(AppearanceEditorCommon.DrawExtendedColor(ref original.HairGloss, "hairGloss", Loc.T("Hair Gloss")))
        {
            apply.HairGloss = original.HairGloss;
            didChange |= true;
        }
        ImGui.SameLine();

        ImGui.SameLine();
        ImGui.SetCursorPosX(LabelStart);
        ImGui.Text(Loc.T("Hair"));

        return didChange;
    }

}
