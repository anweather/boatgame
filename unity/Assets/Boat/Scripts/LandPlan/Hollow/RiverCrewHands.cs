using UnityEngine;

// What two hands do on the raft underground (RiverCrew): the pole on the bed and against rock, the paddle, a bare hand on the roof or the wall, and the line held.
public sealed partial class RiverCrew
{
    bool Uses(float dt, BodyAsks asks)
    {
        bool uses = asks.left || asks.right;
        onLine &= uses;
        lamp.blown = lamp.holder == this && !lamp.lit && uses && SeesTheEmber() ? lamp.blown + dt : 0f;
        if (!uses) return false;
        if (lamp.blown > 0f)
        {
            does = RiverDoes.BlowsTheEmber;
            if (lamp.blown > LightsIn) lamp.lit = true;
            return true;
        }
        var feet = Feet;
        if (Has(RiverHeld.Pole)) return Poles(asks, feet);
        if (Has(RiverHeld.Paddle))
        {
            does = RiverDoes.Strokes;
            var way = Toward(yaw, asks, true);
            tip = feet + new Vector3(Mathf.Sin(yaw) * 0.7f + Mathf.Cos(yaw) * 0.6f, 0f, Mathf.Cos(yaw) * 0.7f - Mathf.Sin(yaw) * 0.6f);
            raft.Push(way * (PaddleStrong * 2f * Pulse), feet);
            raft.Turn(Mathf.Atan2(way.x, way.y), Steers);
            return true;
        }
        int free = (asks.left && left == RiverHeld.Nothing ? 1 : 0) + (asks.right && right == RiverHeld.Nothing ? 1 : 0);
        if (free == 0) return false;
        if (raft.mast > 0f && !raft.mastBroken && Aside(raft.Out(MastStands.x, 1.1f, MastStands.z), out float to) > 0.8f && to < 2f)
        {
            does = RiverDoes.LowersTheMast;
            raft.Lower(dt, free * 0.5f);
            return true;
        }
        return Hands(asks, feet, free);
    }

    bool Poles(BodyAsks asks, Vector3 feet)
    {
        var from = Eye - Vector3.up * 0.35f;
        var looks = Looks;
        float down = Mathf.Min(looks.y, -0.1f);
        for (float far = 0.6f; far < PoleLong; far += 0.1f)
        {
            var p = from + looks * far;
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            var n = rock.Out(p.x, p.y, p.z, 0.08f);
            float flat = Mathf.Sqrt(n.x * n.x + n.z * n.z);
            if (flat < 0.55f) break;
            tip = p;
            does = RiverDoes.Fends;
            raft.Push(new Vector2(n.x, n.z) / flat * (PoleStrong * 1.25f * (0.35f + 0.65f * Pulse)), feet);
            return true;
        }
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw);
        var way = Toward(yaw, asks, true);
        for (float depth = 0.2f; depth < PoleLong - 1.05f; depth += 0.1f)
        {
            var p = new Vector3(feet.x + 1.35f * c - way.x * 0.5f, feet.y - depth, feet.z - 1.35f * s - way.y * 0.5f);
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            tip = p;
            does = RiverDoes.Poles;
            raft.Push(way * (PoleStrong * 2f * Pulse * 0.8f), feet);
            raft.Turn(Mathf.Atan2(way.x, way.y), Steers * 1.4f);
            return true;
        }
        tip = from + new Vector3(s * 0.8f + c * 0.7f, -PoleLong * 0.75f, c * 0.8f - s * 0.7f);
        does = RiverDoes.Reaches;
        return true;
    }

    bool Hands(BodyAsks asks, Vector3 feet, int free)
    {
        var shoulder = Eye - Vector3.up * 0.12f;
        if (OnTheLine(shoulder, out var line, out var along))
        {
            does = RiverDoes.HoldsTheLine;
            onLine = true;
            hold = line;
            var way = Toward(yaw, asks, false);
            float pull = Vector2.Dot(way, along);
            var mine = raft.VelocityAt(feet);
            var wants = along * (pull * 0.75f);
            var force = (wants - mine) * 2600f + new Vector2(line.x - shoulder.x, line.z - shoulder.z) * 420f;
            float m = force.magnitude, most = 560f + 190f * free;
            raft.Push(m > most ? force * (most / m) : force, feet);
            return true;
        }
        if (roof < high + Arm - 0.2f && high < 1.25f)
        {
            does = RiverDoes.PressesTheRoof;
            hold = feet + new Vector3(Mathf.Sin(yaw) * 0.25f, roof, Mathf.Cos(yaw) * 0.25f);
            raft.Press(free);
            raft.Push(Toward(yaw, asks, false) * (RoofStrong * (0.5f + 0.5f * free) * (0.3f + Pulse)), feet);
            return true;
        }
        for (float far = 0.2f; far < Arm; far += 0.05f)
        {
            var p = shoulder + Looks * far;
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            if (asks.ahead > 0f && p.y > feet.y + 0.9f) return false;
            var n = rock.Out(p.x, p.y, p.z, 0.08f);
            float flat = Mathf.Max(Mathf.Sqrt(n.x * n.x + n.z * n.z), 0.2f);
            does = RiverDoes.PushesTheWall;
            hold = p;
            raft.Push(new Vector2(n.x, n.z) / flat * HandStrong * free, feet);
            return true;
        }
        return false;
    }

    bool OnTheLine(Vector3 shoulder, out Vector3 at, out Vector2 along)
    {
        var a = BlackRiver.LineFrom;
        var way = BlackRiver.LineTo - a;
        float t = Mathf.Clamp01(Vector3.Dot(shoulder - a, way) / way.sqrMagnitude), flat = Mathf.Sqrt(way.x * way.x + way.z * way.z);
        at = a + way * t;
        along = new Vector2(way.x / flat, way.z / flat);
        return Vector3.Distance(at, shoulder) < (beat > 0f && onLine ? 2.7f : 1.75f);
    }
}
