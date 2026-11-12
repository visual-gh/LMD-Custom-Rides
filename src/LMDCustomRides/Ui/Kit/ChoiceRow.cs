using Il2CppInterop.Runtime;
using Il2CppMegagon.Downhill.UI.Screens.Settings;
using Il2CppTMPro;
using LMDCustomRides.Game;
using UnityEngine;
using UnityEngine.UI;

namespace LMDCustomRides.Ui.Kit;

/// <summary>
/// A value selector (the Options screen's enum row): left and right step through the values and stop at the ends, as
/// the game's do; an arrow lights up on the selected row when there is a value that way. A long list of numbers can
/// wrap around instead (<see cref="Wrapping"/>): one more press at an end goes to the other end, both arrows lit; held,
/// Left / Right step on after a pause, by nine after a while (the last digit keeps moving), and stop at the ends.
/// </summary>
internal sealed class ChoiceRow : Row
{
    private bool _wraps;
    private int _before;

    private readonly SettingsEnum _choice;
    private readonly Func<string[]> _keys;
    private readonly Func<int> _get;
    private readonly Action<int> _set;
    private readonly Image _left;
    private readonly Image _right;
    private readonly Il2CppSystem.Func<int> _getter;
    private readonly Il2CppSystem.Action<int> _onChange;
    private readonly TextMeshProUGUI _value;
    private int _count;
    private bool _resetup;
    private bool _wasMixed;

    public ChoiceRow(RowList list, string labelKey, Func<string[]> keys, Func<int> get, Action<int> set)
        : base(list, GameAssets.ChoiceRow, labelKey, Tokens.RowHeight)
    {
        _choice = Entry.Cast<SettingsEnum>();
        _keys = keys;
        _get = get;
        _set = set;
        _left = UiTools.Get<Image>(Root.transform, "Image_ArrowLeft");
        _right = UiTools.Get<Image>(Root.transform, "Image_ArrowRight");
        _value = UiTools.Get<TextMeshProUGUI>(Root.transform, "TextMeshPro Text_Enum");
        _getter = DelegateSupport.ConvertDelegate<Il2CppSystem.Func<int>>(new Func<int>(() => Math.Clamp(_get(), 0, Math.Max(0, _count - 1))));
        _onChange = DelegateSupport.ConvertDelegate<Il2CppSystem.Action<int>>(new Action<int>(OnChange));
        Setup();
        CollectGraphics(_left, _right);
    }

    /// <summary>Values (loca keys) asked again, so the list can change (the trails of another mountain).</summary>
    public override void Setup()
    {
        var keys = _keys();
        _count = keys.Length;
        _choice.Method_Public_Void_ObjectPublicDi2StInLi1InDi2StUnique_Boolean_Func_1_Int32_Action_1_Int32_0(Options(keys), false, _getter, _onChange);
    }

    /// <summary>A new press past an end goes round to the other end (a held key stops there).</summary>
    public ChoiceRow Wrapping()
    {
        _wraps = true;
        return this;
    }

    private int Index => Math.Clamp(_get(), 0, Math.Max(0, _count - 1));

    public override void Tick()
    {
        if (_resetup)
        {
            _resetup = false;
            Setup();
        }

        _before = Index;
    }

    /// <summary>
    /// After the game's row had the input (it stops at the ends): a press past an end wraps; on a mixed row it takes the
    /// value underneath when the row could not step.
    /// </summary>
    private void Wrap(bool selected, bool mixed)
    {
        if ((!_wraps && !mixed) || !selected || !Selectable || _count < 2 || Index != _before)
        {
            return;
        }

        var click = Input.GetMouseButtonDown(0);
        var left = GameInput.Pressed(GameAction.Left) || (click && UiTools.MouseOver(_left.rectTransform));
        var right = GameInput.Pressed(GameAction.Right) || (click && UiTools.MouseOver(_right.rectTransform));
        var to = !_wraps ? (left || right ? _before : -1)
            : left && _before == 0 ? _count - 1 : right && _before == _count - 1 ? 0 : -1;
        if (to >= 0)
        {
            _set(to);
            List.NotifyChanged();
            Setup();
        }
    }

    // A held arrow key on a wrapping row (the game's row takes single presses only): when it started, the next step.
    private const float FastAfter = 2f;
    private float _heldSince = -1f;
    private float _nextStep;

    /// <summary>Held Left / Right: a step after the key repeat's pause, then at its pace, by nine after a while; it stops at the ends.</summary>
    private void Repeat(bool selected)
    {
        var direction = GameInput.Held(GameAction.Left) ? -1 : GameInput.Held(GameAction.Right) ? 1 : 0;
        if (!_wraps || !selected || !Selectable || direction == 0)
        {
            _heldSince = -1f;
            return;
        }

        var now = Time.unscaledTime;
        if (_heldSince < 0f)
        {
            _heldSince = now;
            _nextStep = now + GameInput.RepeatDelay;
            return;
        }

        if (now < _nextStep)
        {
            return;
        }

        _nextStep = now + GameInput.RepeatInterval;
        var to = Math.Clamp(Index + direction * (now - _heldSince > FastAfter ? 9 : 1), 0, _count - 1);
        if (to != Index)
        {
            _set(to);
            List.NotifyChanged();
            Setup();
        }
    }

    /// <summary>The row steps on its own (and wraps); inactive rows do not change.</summary>
    private void OnChange(int value)
    {
        if (!Selectable || value == _get())
        {
            _resetup = true;
            return;
        }

        _set(value);
        List.NotifyChanged();
    }

    public override void Paint(bool selected)
    {
        base.Paint(selected);
        var mixed = Mixed;
        Wrap(selected, mixed);
        Repeat(selected);
        mixed = Mixed;

        // "Mixed" in place of the value; the row's own text comes back once it is not.
        if (mixed)
        {
            UiTools.SetText(_value, Texts.Get("LMDMOD_MIXED"));
        }
        else if (_wasMixed)
        {
            Setup();
        }

        _wasMixed = mixed;
        var index = Index;
        Lit(_left, selected && _count > 1 && (_wraps || mixed || index > 0));
        Lit(_right, selected && _count > 1 && (_wraps || mixed || index < _count - 1));

        // The arrows (not dimmed with the row: their button shades them) go with a folding row.
        foreach (var arrow in new[] { _left, _right })
        {
            if (arrow != null && arrow.gameObject.activeSelf != Open >= 1f)
            {
                arrow.gameObject.SetActive(Open >= 1f);
            }
        }
    }

    private static void Lit(Image arrow, bool lit)
    {
        var button = arrow == null ? null : arrow.GetComponent<Button>();
        if (button != null && button.interactable != lit)
        {
            button.interactable = lit;
        }
    }
}
