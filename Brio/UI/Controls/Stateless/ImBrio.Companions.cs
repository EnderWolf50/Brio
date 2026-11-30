using Brio.Game.Types;
using Dalamud.Bindings.ImGui;
using System.Numerics;

namespace Brio.UI.Controls.Stateless;
public static partial class ImBrio
{
    public static bool BorderedGameIcon(string id, CompanionRowUnion union, bool showText = true, ImGuiButtonFlags flags = ImGuiButtonFlags.MouseButtonLeft, Vector2? size = null)
    {
        var (description, icon) = union.Match(
           companion => (Loc.F("{0}\n{1}\nModel: {2}", companion.Singular, companion.RowId, companion.Model.RowId), companion.Icon),
           mount => (Loc.F("{0}\n{1}\nModel: {2}", mount.Singular, mount.RowId, mount.ModelChara.RowId), mount.Icon),
           ornament => (Loc.F("{0}\n{1}\nModel: {2}", ornament.Singular, ornament.RowId, ornament.Model), ornament.Icon),
           none => (Loc.T("None"), (uint)0)
       );

        bool wasClicked = false;

        if(!showText)
        {
            description = string.Empty;
        }

        var placeholderIcon = union.Match(
                companion => "Images.Companion.png",
                mount => "Images.Mount.png",
                ornament => "Images.Ornament.png",
                none => "Images.Companion.png"
            );

        wasClicked = BorderedGameIcon(id, icon, placeholderIcon, description, flags, size);

        return wasClicked;
    }
}
