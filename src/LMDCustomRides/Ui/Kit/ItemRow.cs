using Il2CppMegagon.Downhill.UI;
using Il2CppTMPro;
using UnityEngine;

namespace LMDCustomRides.Ui.Kit;

/// <summary>
/// An entry of a pick list (pop-ups): a name on the left, a value on the right ("3/24"), the Options row's selection
/// look; Enter or a click picks it.
/// </summary>
internal sealed class ItemRow : Row
{
    private readonly Func<string> _label;
    private readonly Func<string> _value;
    private readonly Action _pick;
    private readonly TextMeshProUGUI _valueText;

    public ItemRow(RowList list, Func<string> label, Func<string> value, Action pick)
        : base(list, GameAssets.ChoiceRow, "LMDMOD_EMPTY", Tokens.RowHeight)
    {
        _label = label;
        _value = value;
        _pick = pick;
        LabelOnly("LMDMOD_EMPTY");
        var localized = Label == null ? null : Label.GetComponent<TextMeshProLocalized>();
        if (localized != null)
        {
            localized.enabled = false;
        }

        // No arrows: the name gets the room of the value column but a narrow one at the right for the value.
        var valueRight = Tokens.ItemValueRight + Tokens.ItemValueWidth;
        if (Label != null)
        {
            Label.enableWordWrapping = false;
            Label.overflowMode = TextOverflowModes.Ellipsis;
            Label.rectTransform.sizeDelta = new Vector2(list.Width - Tokens.LabelX - valueRight - Tokens.ValuePadding, Label.rectTransform.sizeDelta.y);
        }

        // The value column's text, shown again (without arrows) for the value.
        _valueText = UiTools.Get<TextMeshProUGUI>(Root.transform, "TextMeshPro Text_Enum");
        if (_valueText != null)
        {
            _valueText.gameObject.SetActive(true);
            _valueText.rectTransform.anchoredPosition = new Vector2(-(Tokens.ItemValueRight + Tokens.ItemValueWidth / 2f), 0f);
            _valueText.rectTransform.sizeDelta = new Vector2(Tokens.ItemValueWidth, _valueText.rectTransform.sizeDelta.y);
            // Right-aligned, as far in from the right as the name is from the left (counts line up).
            _valueText.alignment = TextAlignmentOptions.MidlineRight;
            var valueLocalized = _valueText.GetComponent<TextMeshProLocalized>();
            if (valueLocalized != null)
            {
                valueLocalized.enabled = false;
            }
        }

        CollectGraphics();
    }

    public override RectTransform ClickTarget => Rect;

    public override bool Activate()
    {
        _pick();
        return true;
    }

    public override void Paint(bool selected)
    {
        base.Paint(selected);
        UiTools.SetText(Label, _label() ?? "");
        UiTools.SetText(_valueText, _value?.Invoke() ?? "");
    }
}
