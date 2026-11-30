using System;
using Brutal.Numerics;
using KSA;
using MeowSci.CameraControllerOverrideLib.Model;

namespace MeowSci.CameraControllerOverrideLib.Game;

/// <summary>
/// Orthonormal cutscene frame expressed in ECL axes. Cutscene poses live in this frame; the
/// camera is placed relative to its follow target, so the origin is always the target itself.
/// </summary>
public readonly record struct TargetFrame(double3 X, double3 Y, double3 Z)
{
    public static TargetFrame Identity => new(double3.UnitX, double3.UnitY, double3.UnitZ);

    public double3 ToEcl(double3 local) => X * local.X + Y * local.Y + Z * local.Z;

    public double3 ToLocal(double3 ecl) => new(double3.Dot(ecl, X), double3.Dot(ecl, Y), double3.Dot(ecl, Z));

    public static TargetFrame FromRotation(doubleQuat frame2Ecl) => new(
        double3.UnitX.Transform(frame2Ecl), double3.UnitY.Transform(frame2Ecl), double3.UnitZ.Transform(frame2Ecl));

    /// <summary>
    /// Resolve <paramref name="kind"/> for <paramref name="target"/>. Uses the same constructions
    /// as KSA's own orbit camera reference frames (<c>OrbitController.GetFrame2Ecl</c>: Chase and
    /// Surface), so "up" and azimuth match what the player sees in the stock camera.
    /// </summary>
    public static TargetFrame Resolve(IFollowable target, CutsceneFrame kind)
    {
        switch (kind)
        {
            case CutsceneFrame.Stars:
                return Identity;
            case CutsceneFrame.Horizon when target is Vehicle vehicle && vehicle.GetEnu2Cce() is { } enu2Cce:
                return FromRotation(enu2Cce);
        }

        if (target is Vehicle chased)
        {
            // KSA Chase frame: helm (X fwd, Y right, Z down) flipped about X so Z is up and Y left.
            var flip = doubleQuat.CreateFromAxisAngle(double3.UnitX, Math.PI);
            return FromRotation(doubleQuat.Concatenate(flip, chased.GetHelm2Cce()));
        }
        return FromRotation(target.GetBodyFixed2Ecl());
    }
}
