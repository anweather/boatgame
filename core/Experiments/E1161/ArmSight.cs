using System;
using UnityEngine;

// The sums of experiment #1161 in doubles: a held-out arm's line, where it points, where it meets the sea, and how far a sign lies off it as a second sailor sees it.
public readonly struct D3
{
    public readonly double x, y, z;

    public D3(double x, double y, double z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static D3 From(Vector3 v) => new(v.x, v.y, v.z);

    public Vector3 ToFloat => new((float)x, (float)y, (float)z);

    public static D3 operator +(D3 a, D3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);

    public static D3 operator -(D3 a, D3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);

    public static D3 operator *(D3 a, double k) => new(a.x * k, a.y * k, a.z * k);

    public double Length => Math.Sqrt(x * x + y * y + z * z);

    public double Flat => Math.Sqrt(x * x + z * z);

    public D3 Unit => this * (1.0 / Length);

    public static double Dot(D3 a, D3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

    public static D3 Cross(D3 a, D3 b) => new(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);

    public double Bearing => Math.Atan2(x, z) * ArmSight.Deg;

    public double Elevation => Math.Atan2(y, Flat) * ArmSight.Deg;

    public static double Between(D3 a, D3 b) => Math.Acos(Math.Clamp(Dot(a.Unit, b.Unit), -1.0, 1.0)) * ArmSight.Deg;
}

public enum ArmKind
{
    AsBuilt,
    YawAimed,
    AlongLook,
    Aimed,
}

public readonly struct Pointing
{
    public readonly D3 eye, shoulder, hand, target;
    public readonly int side;
    public readonly ArmKind kind;

    public Pointing(D3 eye, D3 shoulder, D3 hand, D3 target, int side, ArmKind kind)
    {
        this.eye = eye;
        this.shoulder = shoulder;
        this.hand = hand;
        this.target = target;
        this.side = side;
        this.kind = kind;
    }

    public D3 Way => (hand - shoulder).Unit;

    public double Reach => (hand - shoulder).Length;
}

public readonly struct Reading
{
    public readonly double armOff, rise, steer, lookAt, offLine, armSeen, slop, seaAt, toBuoy;

    public Reading(double armOff, double rise, double steer, double lookAt, double offLine, double armSeen, double slop, double seaAt, double toBuoy)
    {
        this.armOff = armOff;
        this.rise = rise;
        this.steer = steer;
        this.lookAt = lookAt;
        this.offLine = offLine;
        this.armSeen = armSeen;
        this.slop = slop;
        this.seaAt = seaAt;
        this.toBuoy = toBuoy;
    }

    public string Glance => offLine <= ArmSight.Glance ? "yes" : offLine <= ArmSight.Edge ? "edge" : "no";
}

public static class ArmSight
{
    public const double Deg = 180.0 / Math.PI;
    public const double Glance = 2.0, Edge = 5.0, OrientationSlop = 2.0;
    public static readonly D3 ShoulderFromEyes = new(0.2, -0.24, -0.04);
    public const float ArmShare = 0.95f;

    public static double Wrap(double degrees)
    {
        while (degrees > 180.0) degrees -= 360.0;
        while (degrees < -180.0) degrees += 360.0;
        return degrees;
    }

    public static Pointing Point(D3 eye, D3 target, int side, ArmKind kind)
    {
        var look = target - eye;
        float yaw = (float)look.Bearing;
        var body = Quaternion.Euler(0f, yaw, 0f);
        var shoulder = eye + D3.From(body * new Vector3((float)(side == 0 ? -ShoulderFromEyes.x : ShoulderFromEyes.x), (float)ShoulderFromEyes.y, (float)ShoulderFromEyes.z));
        double reach = FreeHands.Reach * ArmShare;
        D3 hand;
        var toTarget = target - shoulder;
        switch (kind)
        {
            case ArmKind.AsBuilt:
                hand = shoulder + D3.From(body * new Vector3(side == 0 ? -0.12f : 0.12f, 0.05f, 1f).normalized * (float)reach);
                break;
            case ArmKind.YawAimed:
                var flat = new D3(toTarget.x, 0, toTarget.z).Unit;
                hand = shoulder + (flat + new D3(0, 0.05, 0)).Unit * reach;
                break;
            case ArmKind.AlongLook:
                hand = shoulder + look.Unit * reach;
                break;
            default:
                hand = shoulder + toTarget.Unit * reach;
                break;
        }
        return new Pointing(eye, shoulder, hand, target, side, kind);
    }

    public static Reading Read(Pointing p, D3 helm)
    {
        var way = p.Way;
        var toTarget = p.target - p.shoulder;
        double armOff = Wrap(way.Bearing - toTarget.Bearing);
        double rise = way.Elevation - toTarget.Elevation;
        var fromHelm = p.target - helm;
        double steer = Wrap(way.Bearing - fromHelm.Bearing);
        double along = toTarget.Flat / way.Flat;
        var onLine = p.shoulder + way * along;
        double lookAt = D3.Between(onLine - helm, fromHelm);
        var normal = D3.Cross(p.shoulder - helm, way).Unit;
        double offLine = Math.Asin(Math.Min(1.0, Math.Abs(D3.Dot(normal, fromHelm.Unit)))) * Deg;
        double armSeen = D3.Between(p.shoulder - helm, p.hand - helm);
        double toBuoy = D3.Between(p.hand - helm, fromHelm);
        double slop = toBuoy * Math.Sin(OrientationSlop / Deg);
        double seaAt = way.y < 0 ? -p.shoulder.y / way.y * way.Flat : double.PositiveInfinity;
        return new Reading(armOff, rise, steer, lookAt, offLine, armSeen, slop, seaAt, toBuoy);
    }
}
