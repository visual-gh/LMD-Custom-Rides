using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Animations;

namespace LMDCustomRides.Game;

/// <summary>
/// The Super Bike's headlight (the mesh "polySurface2") follows the handlebar bone through a ParentConstraint, which Unity evaluates before the game's
/// late update turns the bars. So the light trails the bars by an update while riding, up to 28 cm off them at night on Graterhorn (measured),
/// and steps against the picture at 240 Hz. A base-game fault of this bike: no other bike's front light hangs on the bars this way. Here the
/// constraint is switched off and the light is put on the bars right before each render, after every late update, from the constraint's own offsets.
/// </summary>
internal static class SuperBikeLight
{
    private const string LightName = "polySurface2";
    private const string BarsName = "handlebar_BindJNT";
    private const float LookEvery = 1f;

    private static Camera.CameraCallback _hook;
    private static ParentConstraint _constraint;
    private static Transform _light;
    private static Transform _bars;
    private static Vector3 _offset;
    private static Quaternion _turn;
    private static float _lookedAt = float.NegativeInfinity;
    private static int _placedFrame = -1;
    private static bool _failed;

    /// <summary>Per frame: finds the light once per bike (a look a second while there is none), lets go when the Super Bike isn't ridden.</summary>
    public static void Update()
    {
        if (_failed)
        {
            return;
        }

        try
        {
            if (!GameState.SuperBikeSelected)
            {
                Release();
                return;
            }

            if (_light != null && _bars != null)
            {
                return;
            }

            _constraint = null;
            if (Time.unscaledTime - _lookedAt >= LookEvery)
            {
                _lookedAt = Time.unscaledTime;
                Find();
            }
        }
        catch (Exception e)
        {
            Fail(e);
        }
    }

    private static void Find()
    {
        var bike = GameObject.Find("Bike(Clone)");
        if (bike == null)
        {
            return;
        }

        foreach (var constraint in bike.GetComponentsInChildren<ParentConstraint>(true))
        {
            if (constraint.transform.name != LightName || constraint.sourceCount < 1 || !constraint.constraintActive)
            {
                continue;
            }

            var bars = constraint.GetSource(0).sourceTransform;
            if (bars == null || bars.name != BarsName)
            {
                continue;
            }

            _constraint = constraint;
            _light = constraint.transform;
            _bars = bars;
            _offset = constraint.GetTranslationOffset(0);
            _turn = Quaternion.Euler(constraint.GetRotationOffset(0));

            // Where the constraint had it against where this puts it: the two agree, or the offsets aren't read the way the constraint uses them.
            var off = (Place(false) - _light.position).magnitude;
            constraint.constraintActive = false;
            if (_hook == null)
            {
                _hook = DelegateSupport.ConvertDelegate<Camera.CameraCallback>(new Action<Camera>(PreCull));
                Camera.onPreCull = Il2CppSystem.Delegate.Combine(Camera.onPreCull, _hook).Cast<Camera.CameraCallback>();
            }

            Mod.Log.Msg(FormattableString.Invariant($"Super Bike headlight: placed on the bars before each render ({off * 100f:0.0} cm from the constraint's place)"));
            return;
        }
    }

    private static void PreCull(Camera camera)
    {
        if (_failed || _light == null || _bars == null || Time.frameCount == _placedFrame)
        {
            return;
        }

        try
        {
            _placedFrame = Time.frameCount;
            Place(true);
        }
        catch (Exception e)
        {
            Fail(e);
        }
    }

    /// <summary>The constraint's result for its one source at full weight: the offset in the bars' space, its turn after theirs.</summary>
    private static Vector3 Place(bool apply)
    {
        var position = _bars.position + _bars.rotation * Vector3.Scale(_offset, _bars.lossyScale);
        if (apply)
        {
            _light.SetPositionAndRotation(position, _bars.rotation * _turn);
        }

        return position;
    }

    private static void Release()
    {
        if (_constraint != null)
        {
            _constraint.constraintActive = true;
        }

        _constraint = null;
        _light = null;
        _bars = null;
    }

    private static void Fail(Exception e)
    {
        _failed = true;
        Mod.Log.Warning("Super Bike headlight left to the game: " + e.Message);
        try
        {
            Release();
        }
        catch
        {
            // the bike is gone with it
        }
    }
}
