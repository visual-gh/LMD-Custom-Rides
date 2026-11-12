using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppMegagon.Downhill.UI;
using Il2CppMegagon.Downhill.UI.Screens;
using Il2CppMegagon.Downhill.UI.Screens.Settings;
using Il2CppTMPro;
using LMDCustomRides.Game;
using UnityEngine;
using UnityEngine.UI;

namespace LMDCustomRides.Ui.Kit;

/// <summary>
/// A row of a <see cref="RowList"/>, made of one of the game's Options rows (its look, sounds and left/right handling
/// are the game's), resized to the Daily Rides panel. A row can be inactive (dimmed and skipped) and have a leading
/// icon. Rows are made through the list (<see cref="RowList.Choice"/> and so on).
/// </summary>
internal abstract class Row
{
    private readonly List<(Graphic Graphic, float Alpha)> _graphics = new();
    private readonly float _height;
    private Func<bool> _enabled;
    private Func<bool> _shown;
    private bool _opening = true;
    private Image _background;
    private Image _icon;
    private Func<Sprite> _iconSprite;
    private Func<bool> _iconLit;

    protected readonly RowList List;
    protected readonly BaseSettingsEntry Entry;
    protected readonly TextMeshProUGUI Label;

    public GameObject Root { get; }
    public RectTransform Rect { get; }

    /// <summary>Headings and text lines: never selected, never dimmed.</summary>
    public virtual bool Passive => false;

    public bool Selectable => !Passive && !Collapsed && (_enabled == null || _enabled());

    /// <summary>Folded away (a sub-setting whose parent is off): no height, not shown, never selected.</summary>
    public bool Collapsed => _shown != null && !_shown();

    /// <summary>How far the row is open: 1 shown, 0 folded away (animated between).</summary>
    protected float Open { get; private set; } = 1f;

    public ScreenElement Element => Root.GetComponent<ScreenElement>();

    protected Row(RowList list, GameObject prefab, string labelKey, float height)
    {
        List = list;
        Root = UnityEngine.Object.Instantiate(prefab, list.Root.transform, false);
        Root.name = "Row_" + labelKey;
        Root.SetActive(true);
        Rect = Root.GetComponent<RectTransform>();
        Entry = Root.GetComponent<BaseSettingsEntry>();
        var label = Root.transform.Find("TextMeshPro Text_SettingsLabel");
        Label = label == null ? null : label.GetComponent<TextMeshProUGUI>();
        var localized = label == null ? null : label.GetComponent<TextMeshProLocalized>();
        if (localized != null)
        {
            localized.m_locaKeyString = labelKey;
            localized.Method_Public_Void_0();
        }

        if (Label != null)
        {
            Label.text = Texts.Get(labelKey);
        }

        _labelKey = labelKey;
        _height = height;
        _background = Root.GetComponent<Image>();
        SetHeight(height);
        Resize(list.Width);
    }

    private void SetHeight(float height)
    {
        Rect.sizeDelta = new Vector2(Rect.sizeDelta.x, height);
        var element = Root.GetComponent<LayoutElement>();
        if (element != null)
        {
            element.minHeight = height;
            element.preferredHeight = height;
        }
    }

    /// <summary>
    /// Per frame: opens or folds the row when its condition changes. The row keeps its size: a spacer in the list makes
    /// room for it (the rows below slide down or up) while the row fades in moving down into place, or fades out moving
    /// up, as the game's own screen elements move.
    /// </summary>
    internal void Animate()
    {
        if (_shown == null)
        {
            return;
        }

        var target = _shown() ? 1f : 0f;
        if (!Mathf.Approximately(Open, target))
        {
            _opening = target > Open;
            Open = Mathf.MoveTowards(Open, target, Time.unscaledDeltaTime / Tokens.CollapseSeconds);
            ApplyOpen();
        }

        // The game's own selection fades set the background's alpha back (when the page shows): a folded row's strip is
        // kept hidden every frame, as its texts and icons are (Paint).
        if (_background != null && Open < 1f)
        {
            _background.canvasRenderer.SetAlpha(Open);
        }

        FollowSpacer();
    }

    // Ease-out both ways: fast at first, slowing down at the end.
    private float Eased => _opening ? 1f - (1f - Open) * (1f - Open) : Open * Open;

    private void ApplyOpen()
    {
        if (_spacer != null)
        {
            _spacer.sizeDelta = new Vector2(_spacer.sizeDelta.x, _height * Eased);
            LayoutRebuilder.ForceRebuildLayoutImmediate(List.Root.GetComponent<RectTransform>());
        }

        if (_background != null)
        {
            _background.canvasRenderer.SetAlpha(Open);
        }
    }

    /// <summary>The row sits where its spacer is (its top at the spacer's top), a little higher while not fully open.</summary>
    private void FollowSpacer()
    {
        if (_spacer == null)
        {
            return;
        }

        var lift = (1f - Eased) * Tokens.CollapseSlide;
        var y = _spacer.anchoredPosition.y - _height * (1f - Rect.pivot.y) + lift;
        if (!Mathf.Approximately(Rect.anchoredPosition.y, y))
        {
            Rect.anchoredPosition = new Vector2(Rect.anchoredPosition.x, y);
        }
    }

    private RectTransform _spacer;

    /// <summary>The row leaves the list's layout; a spacer before it takes its place and its animated height.</summary>
    private void MakeSpacer()
    {
        var go = new GameObject("Spacer_" + Root.name, Il2CppType.Of<RectTransform>());
        _spacer = go.GetComponent<RectTransform>();
        _spacer.SetParent(List.Root.transform, false);
        _spacer.SetSiblingIndex(Root.transform.GetSiblingIndex());
        _spacer.anchorMin = new Vector2(0, 1);
        _spacer.anchorMax = new Vector2(0, 1);
        _spacer.pivot = new Vector2(Rect.pivot.x, 1f);
        _spacer.sizeDelta = new Vector2(List.Width, _height);

        var element = Root.GetComponent<LayoutElement>() ?? Root.AddComponent<LayoutElement>();
        element.ignoreLayout = true;
        Rect.anchorMin = new Vector2(0, 1);
        Rect.anchorMax = new Vector2(0, 1);
        Rect.sizeDelta = new Vector2(List.Width, _height);
        Rect.anchoredPosition = new Vector2(List.Width * Rect.pivot.x, Rect.anchoredPosition.y);
    }

    /// <summary>The Options row resized to the Daily Rides panel: its type size, a narrower value column.</summary>
    private void Resize(float width)
    {
        if (Label != null)
        {
            LimitFont(Label, Tokens.RowFont);
            var rect = Label.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(width - Tokens.LabelX - Tokens.ValueColumn, rect.sizeDelta.y);
        }

        var value = UiTools.Get<TextMeshProUGUI>(Root.transform, "TextMeshPro Text_Enum");
        if (value != null)
        {
            LimitFont(value, Tokens.RowFont);
            value.rectTransform.anchoredPosition = new Vector2(Tokens.ValueCenter, 0f);
            value.rectTransform.sizeDelta = new Vector2(Tokens.ValueWidth, value.rectTransform.sizeDelta.y);
        }

        foreach (var (name, x) in new[] { ("Image_ArrowLeft", Tokens.ArrowLeftX), ("Image_ArrowRight", Tokens.ArrowRightX) })
        {
            var arrow = UiTools.Get<RectTransform>(Root.transform, name);
            if (arrow != null)
            {
                arrow.anchoredPosition = new Vector2(x, 0f);
                arrow.localScale = Vector3.one * Tokens.ControlScale;
            }
        }

        CenterValue(value);
    }

    /// <summary>
    /// The value fills the room between the arrows as they are drawn (the right one is mirrored about its pivot), with
    /// the same padding on both sides, so a value shrinking to fit stays centred.
    /// </summary>
    private void CenterValue(TextMeshProUGUI value)
    {
        var left = UiTools.Get<RectTransform>(Root.transform, "Image_ArrowLeft");
        var right = UiTools.Get<RectTransform>(Root.transform, "Image_ArrowRight");
        if (value == null || left == null || right == null)
        {
            return;
        }

        var inner = EdgeX(left, true);
        var outer = EdgeX(right, false);
        var width = outer - inner - 2f * Tokens.ValuePadding;
        if (width <= 0f)
        {
            return;
        }

        // The value is anchored to the row's right edge: its x is measured from there.
        var center = (inner + outer) / 2f - Rect.rect.xMax;
        value.rectTransform.anchoredPosition = new Vector2(center, 0f);
        value.rectTransform.sizeDelta = new Vector2(width, value.rectTransform.sizeDelta.y);
    }

    /// <summary>An arrow's drawn edge in the row's space: the right edge of the left arrow, the left edge of the right one.</summary>
    private float EdgeX(RectTransform arrow, bool rightEdge)
    {
        var corners = new Vector3[4];
        arrow.GetWorldCorners(corners);
        var xs = corners.Select(c => Rect.InverseTransformPoint(c).x).ToList();
        return rightEdge ? xs.Max() : xs.Min();
    }

    private static void LimitFont(TextMeshProUGUI text, float size)
    {
        text.fontSizeMax = Math.Min(text.fontSizeMax, size);
        text.fontSize = Math.Min(text.fontSize, size);
    }

    /// <summary>A selector row showing only its label: one value, its value column and arrows hidden.</summary>
    protected void LabelOnly(string labelKey)
    {
        foreach (var name in new[] { "Image_ArrowLeft", "Image_ArrowRight", "TextMeshPro Text_Enum" })
        {
            UiTools.Find(Root.transform, name)?.gameObject.SetActive(false);
        }

        Entry.Cast<SettingsEnum>().Method_Public_Void_ObjectPublicDi2StInLi1InDi2StUnique_Boolean_Func_1_Int32_Action_1_Int32_0(
            Options(new[] { labelKey }), false,
            DelegateSupport.ConvertDelegate<Il2CppSystem.Func<int>>(new Func<int>(() => 0)),
            DelegateSupport.ConvertDelegate<Il2CppSystem.Action<int>>(new Action<int>(_ => { })));
    }

    /// <summary>Remembers the row's texts and images for dimming (not its own background, the selection highlight).</summary>
    protected void CollectGraphics(params Graphic[] except)
    {
        foreach (var graphic in Root.GetComponentsInChildren<Graphic>(true))
        {
            if (graphic.gameObject.Pointer != Root.Pointer && except.All(e => e == null || e.Pointer != graphic.Pointer))
            {
                _graphics.Add((graphic, graphic.color.a));
            }
        }
    }

    // ---------------------------------------------------------------- fluent options

    /// <summary>The row is active only while this is true (dimmed and skipped otherwise).</summary>
    public Row When(Func<bool> enabled)
    {
        _enabled = enabled;
        return this;
    }

    /// <summary>
    /// A row of a list without input shows lit (as selected: a checkbox white, not grey) while this is true: a control
    /// the page's own key works while it has the input (Playlists' speedrun clock).
    /// </summary>
    public Row Lit(Func<bool> lit)
    {
        IsLit = lit;
        return this;
    }

    internal Func<bool> IsLit { get; private set; }

    private string _labelKey;
    private KeyLabel _keyed;
    private TextMeshProUGUI _keyedText;
    private Func<bool> _mixed;

    /// <summary>
    /// The key that works the row from elsewhere on the page, written with the label as the game writes its hints (one
    /// text, a copy of a bottom bar hint, in the label's place, size and colour): "[C] Speedrun Clock" on the keyboard,
    /// the game's button glyph for <paramref name="padAction"/> with a gamepad. <paramref name="hintKey"/> is the label
    /// as a hint text ("{0} Speedrun Clock").
    /// </summary>
    public Row WithKey(string key, GameAction padAction, string hintKey)
    {
        if (Label == null)
        {
            return this;
        }

        var item = UnityEngine.Object.Instantiate(GameAssets.MiddleControls.transform.Find("GameObject").GetChild(0).gameObject, Root.transform, false);
        item.name = "KeyedLabel";
        Screens.Disarm(item);
        UnityEngine.Object.DestroyImmediate(item.GetComponent<ContentSizeFitter>());
        var rect = item.GetComponent<RectTransform>();
        var label = Label.rectTransform;
        rect.anchorMin = label.anchorMin;
        rect.anchorMax = label.anchorMax;
        rect.pivot = label.pivot;
        rect.anchoredPosition = label.anchoredPosition;
        rect.sizeDelta = label.sizeDelta;
        _keyedText = item.GetComponent<TextMeshProUGUI>();
        _keyedText.alignment = TextAlignmentOptions.MidlineLeft;
        _keyedText.enableAutoSizing = false;
        _keyedText.enableWordWrapping = false;
        _keyed = new KeyLabel(_keyedText, padAction, key);
        _keyed.SetText(hintKey);
        Label.enabled = false;
        return this;
    }

    /// <summary>The label with its key, for the device in use, in the label's own size and colour.</summary>
    private void PaintKey()
    {
        _keyedText.fontSize = Label.fontSize;
        _keyedText.color = Label.color;
        _keyed.Apply();
    }
    /// <summary>While true the row stands for several rides that differ: a value shows "Mixed", a checkbox a dash.</summary>
    public Row MixedWhen(Func<bool> mixed)
    {
        _mixed = mixed;
        return this;
    }

    protected bool Mixed => _mixed != null && _mixed();

    /// <summary>Set by the list each frame: its rows show white (it has the input, or the row is lit), else grey.</summary>
    internal bool Focused { get; set; }

    /// <summary>
    /// The row is there only while this is true: otherwise it fades out moving up and the rows below slide up into its
    /// place (its size never changes). For sub-settings of a switch; whole settings the mode does not allow are dimmed instead
    /// (<see cref="When"/>).
    /// </summary>
    public Row ShowWhen(Func<bool> shown)
    {
        _shown = shown;
        MakeSpacer();
        Open = shown() ? 1f : 0f;
        _opening = Open > 0f;
        ApplyOpen();
        return this;
    }

    /// <summary>A leading icon, as in the Daily Rides panel; unlit, it shows faded (a selector at its "none" value).</summary>
    public Row WithIcon(Func<Sprite> sprite, Func<bool> lit = null)
    {
        var go = new GameObject("Icon", Il2CppType.Of<RectTransform>());
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(Root.transform, false);
        UiTools.Place(rect, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(Tokens.IconRight, 0f), new Vector2(Tokens.IconSize, Tokens.IconSize));
        _icon = go.AddComponent<Image>();
        _icon.preserveAspect = true;
        _icon.raycastTarget = false;
        _iconSprite = sprite;
        _iconLit = lit;
        return this;
    }

    // ---------------------------------------------------------------- behaviour

    /// <summary>Reads the current value(s) into the row again.</summary>
    public virtual void Setup()
    {
    }

    /// <summary>Per frame, before input.</summary>
    public virtual void Tick()
    {
    }

    public void Select() => Entry?.OnSelect();

    public void Deselect() => Entry?.Method_Public_Abstract_Virtual_New_Void_0();

    /// <summary>Enter on the row; true if the row did something with it.</summary>
    public virtual bool Activate() => false;

    /// <summary>The part of the row a click acts on (or null: clicks only select it).</summary>
    public virtual RectTransform ClickTarget => null;

    /// <summary>Per frame, after the game's own input handling: the row's look.</summary>
    public virtual void Paint(bool selected)
    {
        if (_keyed != null)
        {
            PaintKey();
        }

        var factor = (Passive || _enabled == null || _enabled() ? 1f : Tokens.Dimmed) * Open;
        foreach (var (graphic, alpha) in _graphics)
        {
            if (graphic != null)
            {
                UiTools.SetAlpha(graphic, alpha * factor);
            }
        }

        if (_icon != null)
        {
            var sprite = _iconSprite();
            if (_icon.sprite != sprite)
            {
                _icon.sprite = sprite;
            }

            _icon.enabled = sprite != null;
            UiTools.SetAlpha(_icon, factor * (_iconLit == null || _iconLit() ? 1f : Tokens.Dimmed));
        }
    }

    // ---- shared by the selector rows: the game's options list format
    protected static ObjectPublicDi2StInLi1InDi2StUnique Options(IReadOnlyList<string> keys)
    {
        var options = new ObjectPublicDi2StInLi1InDi2StUnique
        {
            field_Public_Dictionary_2_String_Int32_0 = new Il2CppSystem.Collections.Generic.Dictionary<string, int>(),
            field_Public_List_1_Int32_0 = new Il2CppSystem.Collections.Generic.List<int>(),
        };
        for (var i = 0; i < keys.Count; i++)
        {
            options.field_Public_Dictionary_2_String_Int32_0[keys[i]] = i;
            options.field_Public_List_1_Int32_0.Add(i);
        }

        return options;
    }
}
