using Il2CppMegagon.Downhill.UI;
using Il2CppTMPro;
using UnityEngine;

namespace LMDCustomRides.Ui.Kit;

/// <summary>
/// A copy of one of the game's input-bound texts ("[Enter] Start Ride", or the gamepad button): its text is a loca key
/// with "{0}" for the key. The game's element works out the text and the key for the device in use, into a hidden text of
/// its own: it does that late, whenever its refresh finishes, and written into the label it would land over the mod's
/// writes (Left Ctrl over "[C]", a frame off the baseline). The label is written here only, every frame it is on screen
/// (cheap when nothing changed).
/// </summary>
internal sealed class KeyLabel
{
    private readonly InteractiveUIElement _input;
    private readonly TextMeshProUGUI _text;
    private readonly TextMeshProUGUI _worked;
    private readonly string _keyboard;
    private string _wanted;
    private string _applied;

    /// <param name="keyboardKey">The key to show on the keyboard instead of the action's ("C" where the action's is Left Ctrl).</param>
    public KeyLabel(TextMeshProUGUI text, GameAction action, string keyboardKey = null)
    {
        _text = text;
        _keyboard = keyboardKey == null ? null : $"<color={Tokens.OrangeHex}>[{keyboardKey}]</color>";
        _input = text.GetComponent<InteractiveUIElement>();
        if (_input != null)
        {
            _input.m_rewiredActionID = GameInput.Id(action);
            var worked = new GameObject("KeyText");
            worked.SetActive(false);
            worked.transform.SetParent(text.transform, false);
            _worked = worked.AddComponent<TextMeshProUGUI>();
            _input.field_Private_TextMeshProUGUI_0 = _worked;
        }

        // On its baseline, not centred on the ink: a pad's glyph is taller than a key's brackets, and centred it moved the words.
        if (text.verticalAlignment == VerticalAlignmentOptions.Geometry)
        {
            text.verticalAlignment = VerticalAlignmentOptions.Baseline;
            _lower = BaselineDown;
        }
    }

    /// <summary>
    /// Baseline puts the baseline in the middle; centred on the ink, the keyboard's line had it lower by half its capitals (measured 0.35 of the size, at
    /// 36 and 46). Margins don't move a baseline-aligned text, and a layout owns the hints' places, so the text itself goes down, glyph and all.
    /// </summary>
    private const string BaselineDown = "<voffset=-0.35em>";

    private readonly string _lower = "";

    public RectTransform Rect => _text == null ? null : _text.rectTransform;

    /// <summary>Binds another game action (its key or button shows from the next <see cref="Apply"/>).</summary>
    public void SetAction(GameAction action)
    {
        var id = GameInput.Id(action);
        if (_input != null && _input.m_rewiredActionID != id)
        {
            _input.m_rewiredActionID = id;
            _applied = null;
        }
    }

    /// <summary>The text, a loca key with "{0}" for the key ("{0} Remove Ride").</summary>
    public void SetText(string locaKey) => _wanted = locaKey;

    public void Apply()
    {
        if (_input == null || _text == null)
        {
            return;
        }

        if (!_text.gameObject.activeInHierarchy)
        {
            _applied = null;
            return;
        }

        if (_applied != _wanted)
        {
            _applied = _wanted;
            _input.Method_Public_Virtual_Final_New_Void_String_0(_wanted);

            // A copy works its glyph out for the source's action, and only again when the device changes.
            _input.Method_Private_Void_Boolean_Boolean_0(true, true);
        }

        var format = _input.field_Private_String_0;
        var key = _input.field_Private_String_1;
        if (format != null && !format.Contains("{0}") && key != null && key.Contains("{0}"))
        {
            (format, key) = (key, format);
        }

        if (string.IsNullOrEmpty(format) || !format.Contains("{0}") || key == null)
        {
            return;
        }

        // A keyboard's key comes in brackets; a pad's is a glyph from the sprite asset the element picked.
        if (_keyboard != null && key.Contains('['))
        {
            key = _keyboard;
        }

        if (_worked.spriteAsset != null && _text.spriteAsset != _worked.spriteAsset)
        {
            _text.spriteAsset = _worked.spriteAsset;
        }

        UiTools.SetText(_text, _lower + format.Replace("{0}", key));
    }
}
