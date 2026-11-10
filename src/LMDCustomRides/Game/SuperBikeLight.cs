using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.Animations;

namespace LMDCustomRides.Game;

/// <summary>
/// The Super Bike's headlight (the mesh "polySurface2") follows the handlebar bone through a ParentConstraint, which Unity evaluates before the game's
/// late update turns the bars. So the light trails the bars by an update while riding, up to 28 cm off them at night on Graterhorn (measured),
/// and steps against the picture at 240 Hz. A base-game fault of this bike: no other bike's front light hangs on the bars this way. Here the
/// constraint is switched off and the light is put on the bars right before each render, after every late update, from the constraint's own offsets.
/// Its spot light also cast the shadows of what sits within a metre of it (bars, cables, hands) into its own beam: thin dark bands that flicked
/// through it while riding (frame strips). Its shadows now start past them, at <see cref="ShadowsFrom"/>; the trail ahead still casts.
/// </summary>
internal static class SuperBikeLight
{
    private const string LightName = "polySurface2";
    private const string BarsName = "handlebar_BindJNT";
    private const float LookEvery = 1f;

    /// <summary>Metres from the light where its shadows start (the game has 0.3). 0.6 still showed the cables' lines; 1.1 was clean in 96 frames.</summary>
    private const float ShadowsFrom = 1.1f;

    private static Light _spot;
    private static float _spotNear;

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
            _spot = _light.GetComponentsInChildren<Light>(true).FirstOrDefault(l => l.name == "Spot Light");
            if (_spot != null)
            {
                _spotNear = _spot.shadowNearPlane;
                _spot.shadowNearPlane = Mathf.Max(_spotNear, ShadowsFrom);
            }

            if (_hook == null)
            {
                _hook = DelegateSupport.ConvertDelegate<Camera.CameraCallback>(new Action<Camera>(PreCull));
                Camera.onPreCull = Il2CppSystem.Delegate.Combine(Camera.onPreCull, _hook).Cast<Camera.CameraCallback>();
            }

            Mod.Log.Msg(FormattableString.Invariant($"Super Bike headlight: placed on the bars before each render ({off * 100f:0.0} cm from the constraint's place), its shadows from {ShadowsFrom} m"));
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

        if (_spot != null)
        {
            _spot.shadowNearPlane = _spotNear;
        }

        _spot = null;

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
