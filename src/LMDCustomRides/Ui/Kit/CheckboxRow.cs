using Il2CppInterop.Runtime;
using Il2CppMegagon.Downhill.UI.Screens.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace LMDCustomRides.Ui.Kit;

/// <summary>
/// A switch as one checkbox (the Options row's "On" box alone in the value column): Enter or a click flips it, and
/// like the Options toggles it is white while its list has the input (green on the selected row when on), grey otherwise.
/// </summary>
internal sealed class CheckboxRow : Row
{
    private readonly SettingsToggle _toggle;
    private readonly Func<bool> _get;
    private readonly Action<bool> _set;
    private readonly RectTransform _box;
    private readonly Image _boxImage;
    private readonly Image _mark;
    private readonly Il2CppSystem.Action<bool> _onChange;
    private readonly Il2CppSystem.Func<bool> _getter;

    public CheckboxRow(RowList list, string labelKey, Func<bool> get, Action<bool> set)
        : base(list, GameAssets.ToggleRow, labelKey, Tokens.RowHeight)
    {
        _toggle = Entry.Cast<SettingsToggle>();
        _get = get;
        _set = set;

        // The row's own left = on / right = off is not used.
        _onChange = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<bool>>(new Action<bool>(_ => { }));
        _getter = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<bool>>(get);
        Setup();

        UiTools.Find(Root.transform, "Toggle_Off")?.gameObject.SetActive(false);
        UiTools.Find(Root.transform, "Toggle_On/TextMeshPro Text_On")?.gameObject.SetActive(false);
        _box = UiTools.Get<RectTransform>(Root.transform, "Toggle_On/Background");
        if (_box != null)
        {
            _box.anchoredPosition = new Vector2(Tokens.ValueCenter, 0f);
            _box.localScale = Vector3.one * Tokens.ControlScale;
            _boxImage = _box.GetComponent<Image>();
        }

        _mark = UiTools.Get<Image>(Root.transform, "Toggle_On/Background/Checkmark");
        CollectGraphics();
    }

    public override void Setup() => _toggle.Method_Public_Void_Action_1_Boolean_Func_1_Boolean_0(_onChange, _getter);

    public override RectTransform ClickTarget => _box;

    /// <summary>Flips the switch; a mixed one (on for some rides) turns on.</summary>
    public override bool Activate()
    {
        _set(Mixed || !_get());
        List.NotifyChanged();
        return true;
    }

    public override void Paint(bool selected)
    {
        base.Paint(selected);
        if (_mark == null)
        {
            return;
        }

        // Every frame: the row fades the mark its own way when it handles left and right. Mixed: the mark as a dash.
        var mixed = Mixed;
        var on = _get() || mixed;
        _mark.enabled = on;
        if (on)
        {
            _mark.canvasRenderer.SetAlpha(1f);
        }

        _mark.rectTransform.localScale = new Vector3(1f, mixed ? Tokens.MixedDash : 1f, 1f);

        // As the Options toggles: white in a list with the input, grey in one without; the selected row's box green when on.
        var shade = selected && on ? Tokens.Green : selected || Focused ? Tokens.White : Tokens.Grey;
        foreach (var graphic in new Graphic[] { _mark, _boxImage })
        {
            if (graphic != null)
            {
                graphic.color = new Color(shade.r, shade.g, shade.b, graphic.color.a);
            }
        }
    }
}
