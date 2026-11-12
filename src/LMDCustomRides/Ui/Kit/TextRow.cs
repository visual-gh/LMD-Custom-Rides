using Il2CppMegagon.Downhill.UI;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LMDCustomRides.Ui.Kit;

/// <summary>A line of text across the whole row (information panels): its text and colour are asked every frame.</summary>
internal sealed class TextRow : Row
{
    private readonly Func<string> _line;
    private readonly Func<Color> _color;

    public TextRow(RowList list, Func<string> line, Func<Color> color, float height, float scale)
        : base(list, GameAssets.ChoiceRow, "LMDMOD_EMPTY", height)
    {
        _line = line;
        _color = color;
        LabelOnly("LMDMOD_EMPTY");
        var background = Root.GetComponent<Image>();
        if (background != null)
        {
            background.enabled = false;
        }

        var localized = Label == null ? null : Label.GetComponent<TextMeshProLocalized>();
        if (localized != null)
        {
            localized.enabled = false;
        }

        if (Label != null)
        {
            var rect = Label.rectTransform;
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMax = new Vector2(-24f, rect.offsetMax.y);
            UnityEngine.Object.DestroyImmediate(Label.GetComponent<ContentSizeFitter>());
            Label.enableAutoSizing = false;
            Label.fontSize = Tokens.RowFont * scale;

            // One line, never hidden (the ellipsis mode hides a line taller than the row).
            Label.enableWordWrapping = false;
            Label.overflowMode = TextOverflowModes.Overflow;
        }

        CollectGraphics();
    }

    public override bool Passive => true;

    public override void Paint(bool selected)
    {
        base.Paint(selected);
        if (Label == null)
        {
            return;
        }

        var color = _color?.Invoke() ?? Tokens.White;
        Label.color = new Color(color.r, color.g, color.b, Label.color.a);
        UiTools.SetText(Label, _line() ?? "");
    }
}
