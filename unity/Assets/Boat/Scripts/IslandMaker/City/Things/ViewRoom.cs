using System.Collections.Generic;
using UnityEngine;

// Where an eye may stand to picture a home and its yard (C146's views): clear of every house and outbuilding, every bound (wall, fence, hedge bank), every laid stone or heap of them (a wall's cope, a retaining wall, a spoil heap), every tree and shrub (a hedge), on ground with no step beside it (a retaining wall's edge or a cut's scar) and no drop just before it (a terrace's edge, looking down over its wall), and seeing what it looks at with nothing of those across its line.
public sealed class ViewRoom
{
    public const float BuildingRoom = 0.9f, BoundRoom = 0.9f, StepMost = 0.4f, StepAcross = 1.1f, LineClear = 0.3f, NearEnd = 1.4f, Every = 0.25f, LowNear = 2.8f, ConeTall = 7f, Cone = 0.3f, DropNear = 4.5f, DropMost = 0.45f, UnderSight = 0.9f, UnderShare = 0.55f, FrameNear = 4.5f, FrameWide = 0.9f;

    readonly YardSite site;
    readonly System.Func<float, float, float> height;
    readonly List<(Vector2 at, float reach, bool tall, float top)> things = new();

    public ViewRoom(YardSite site, ITestGround ground, Vector2 near, float within)
    {
        this.site = site;
        height = ground.Height;
        var s = ground.Scatter();
        foreach (var t in s.trees)
        {
            var p = new Vector2(t.foot.x, t.foot.z);
            if (t.height > 0.6f && Vector2.Distance(p, near) < within) things.Add((p, Mathf.Max(0.5f, t.crown * 0.5f) + 0.2f, true, t.foot.y + t.height));
        }
        foreach (var st in s.stones)
        {
            var p = new Vector2(st.at.x, st.at.z);
            if ((st.laid || st.size > 0.3f) && Vector2.Distance(p, near) < within) things.Add((p, st.size * 0.5f + 0.25f, false, st.at.y + st.size * Mathf.Max(st.flat, 0.3f)));
        }
    }

    public int Things => things.Count;

    public bool FellBack { get; private set; }

    public bool Stands(Vector2 p, int home)
    {
        for (int i = 0; i < site.homes.Count; i++)
        {
            var h = site.homes[i];
            if (new YardBuilding(h.at, h.front, h.wide, h.deep).Outside(p) < BuildingRoom) return false;
        }
        foreach (var b in site.buildings) if (b.Outside(p) < BuildingRoom) return false;
        foreach (var line in site.bounds) if (YardSite.ToLine(line, p) < BoundRoom) return false;
        foreach (var (at, reach, _, _) in things) if (Vector2.Distance(at, p) < reach + 0.3f) return false;
        float here = height(p.x, p.y);
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI * 0.25f;
            var q = p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * StepAcross;
            if (Mathf.Abs(height(q.x, q.y) - here) > StepMost) return false;
        }
        return true;
    }

    public bool Sees(Vector2 eye, float up, Vector2 at, float atUp, int home)
    {
        float length = Vector2.Distance(eye, at);
        if (length < NearEnd + 0.5f) return true;
        var dir = (at - eye) / length;
        float foot = height(eye.x, eye.y), eyeY = foot + up, atY = height(at.x, at.y) + atUp;
        for (float d = 0.5f; d < length - NearEnd; d += Every)
        {
            var p = eye + dir * d;
            float sight = Mathf.Lerp(eyeY, atY, d / length);
            if (height(p.x, p.y) > sight - 0.25f) return false;
            if (d < DropNear && Mathf.Abs(height(p.x, p.y) - height(p.x - dir.x * Every * 2f, p.y - dir.y * Every * 2f)) > DropMost) return false;
            for (int i = 0; i < site.homes.Count; i++)
            {
                var h = site.homes[i];
                if (i != home && new YardBuilding(h.at, h.front, h.wide, h.deep).Outside(p) < 0.2f) return false;
            }
            foreach (var b in site.buildings) if (b.Outside(p) < 0.2f) return false;
            bool near = d < LowNear;
            if (near) foreach (var line in site.bounds) if (YardSite.ToLine(line, p) < LineClear) return false;
            foreach (var (t, reach, tall, top) in things) if ((tall || near || (top > sight - UnderSight && d < length * UnderShare)) && Vector2.Distance(t, p) < reach * 0.8f) return false;
        }
        foreach (var (t, reach, tall, _) in things)
        {
            var to = t - eye;
            float ahead = Vector2.Dot(to, dir);
            if (tall && ahead > -0.3f && ahead < FrameNear && Mathf.Abs(to.x * dir.y - to.y * dir.x) < reach + Mathf.Max(0f, ahead) * FrameWide) return false;
            if (ahead < 0.3f || ahead > Mathf.Min(length - NearEnd, tall ? ConeTall : LowNear)) continue;
            float aside = Mathf.Abs(to.x * dir.y - to.y * dir.x);
            if (aside < reach + ahead * Cone) return false;
        }
        return true;
    }

    public Vector2 Clear(Vector2 from, Vector2 front, float back, Vector2 at, float atUp, int home)
    {
        var side = new Vector2(-front.y, front.x);
        Vector2? fallback = null;
        foreach (float reach in new[] { back, back * 2f })
            foreach (float shift in new[] { 0.6f, -0.6f, 1.6f, -1.6f, 0f, 2.6f, -2.6f, 3.6f, -3.6f })
                for (float step = reach; step > (reach > back ? back : 2.5f); step -= 0.25f)
                {
                    var p = from + front * step + side * shift;
                    if (!Stands(p, home)) continue;
                    if (Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
                    fallback ??= p;
                }
        foreach (float reach in new[] { back * 0.7f, back, back * 1.5f })
            for (int k = 1; k <= 10; k++)
            {
                float turn = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f * Mathf.Deg2Rad;
                var dir = new Vector2(front.x * Mathf.Cos(turn) - front.y * Mathf.Sin(turn), front.x * Mathf.Sin(turn) + front.y * Mathf.Cos(turn));
                var p = from + dir * reach;
                if (Stands(p, home) && Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
            }
        foreach (float reach in new[] { back * 0.8f, back * 1.2f, back * 1.6f })
            for (int k = 1; k <= 14; k++)
            {
                float turn = (k % 2 == 0 ? 1f : -1f) * (45f + ((k + 1) / 2) * 10f) * Mathf.Deg2Rad;
                var dir = new Vector2(front.x * Mathf.Cos(turn) - front.y * Mathf.Sin(turn), front.x * Mathf.Sin(turn) + front.y * Mathf.Cos(turn));
                var p = from + dir * reach;
                if (Stands(p, home) && Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
            }
        foreach (float along in new[] { 3f, -3f, 4f, -4f, 5f, -5f, 6.5f, -6.5f, 8f, -8f })
            foreach (float outward in new[] { 1.8f, 1.4f, 1.1f, 2.4f })
            {
                var p = from + front * outward + side * along;
                if (Stands(p, home) && Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
            }
        foreach (float reach in new[] { back * 1.5f, back * 2f, back * 2.6f, back * 3.2f })
            for (int k = 1; k <= 22; k++)
            {
                float turn = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f * Mathf.Deg2Rad;
                var dir = new Vector2(front.x * Mathf.Cos(turn) - front.y * Mathf.Sin(turn), front.x * Mathf.Sin(turn) + front.y * Mathf.Cos(turn));
                var p = from + dir * reach;
                if (Stands(p, home) && Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
            }
        FellBack = true;
        return fallback ?? from + front * back;
    }

    public Vector2 Around(Vector2 thing, Vector2 away, Vector2 at, float atUp, int home)
    {
        Vector2? fallback = null;
        foreach (float r in new[] { 3.4f, 4.2f, 2.8f, 5f })
            for (int k = 0; k < 24; k++)
            {
                float a = (k % 2 == 0 ? 1f : -1f) * (k / 2) * 15f * Mathf.Deg2Rad + 0.64f;
                var dir = new Vector2(away.x * Mathf.Cos(a) - away.y * Mathf.Sin(a), away.x * Mathf.Sin(a) + away.y * Mathf.Cos(a));
                var p = thing + dir * r;
                if (!Stands(p, home)) continue;
                if (Sees(p, 1.6f, at, atUp, home)) { FellBack = false; return p; }
                fallback ??= p;
            }
        FellBack = true;
        return fallback ?? thing + away * 3.4f;
    }
}
