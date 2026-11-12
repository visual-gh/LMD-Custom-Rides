using UnityEngine;
using UnityEngine.UI;

namespace LMDCustomRides.Ui.Kit;

/// <summary>A group heading: the label alone, in orange, a little smaller; never selected.</summary>
internal sealed class HeadingRow : Row
{
    public HeadingRow(RowList list, string labelKey)
        : base(list, GameAssets.ChoiceRow, labelKey, Tokens.RowHeight)
    {
        LabelOnly(labelKey);
        if (Label != null)
        {
            Label.enableAutoSizing = false;
            Label.fontSize = Tokens.RowFont * Tokens.HeadingScale;
        }

        var background = Root.GetComponent<Image>();
        if (background != null)
        {
            background.enabled = false;
        }

        CollectGraphics();
    }

    public override bool Passive => true;

    public override void Paint(bool selected)
    {
        base.Paint(selected);
        if (Label != null)
        {
            Label.color = new Color(Tokens.Orange.r, Tokens.Orange.g, Tokens.Orange.b, Label.color.a);
        }
    }
}
