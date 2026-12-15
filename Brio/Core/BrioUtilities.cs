using Brio.Files;
using Brio.Game.Actor.Appearance;

namespace Brio.Core;


public static class BrioUtilities
{
    // A color the file does not record stays null, so the actor keeps its own value.
    // Brio for game 7.5 no longer saves SkinGloss or HairGloss.
    public static void ImportShadersFromFile(ref ModelShaderOverride modelShaderOverride, AnamnesisCharaFile chara)
    {
        modelShaderOverride.SkinColor = chara.SkinColor;
        modelShaderOverride.SkinGloss = chara.SkinGloss;
        modelShaderOverride.MuscleTone = chara.IsExtendedAppearanceValid ? chara.MuscleTone : null;
        modelShaderOverride.MouthColor = chara.MouthColor;
        modelShaderOverride.HairColor = chara.HairColor;
        modelShaderOverride.HairGloss = chara.HairGloss;
        modelShaderOverride.HairHighlight = chara.HairHighlight;
        modelShaderOverride.LeftEyeColor = chara.LeftEyeColor;
        modelShaderOverride.RightEyeColor = chara.RightEyeColor;
        modelShaderOverride.FeatureColor = chara.LimbalRingColor;
    }

    public static float DegreesToRadians(float degrees)
    {
        if(degrees == 0)
            return 0;

        return degrees * (float)(System.Math.PI / 180);
    }

    public static float RadiansToDegrees(float radians)
    {
        if(radians == 0)
            return 0;

        return radians * (float)(180 / System.Math.PI);
    }
}
