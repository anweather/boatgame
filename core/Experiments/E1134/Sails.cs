// E1134's two sails on one rig: the sums (SailShape.Shape as the game calls it, its fill and shiver eased from the game's own flat-plate push, Sail's numbers) and the cloth (a Verlet grid of the same 25 x 19 points, its luff and yard pinned, its seams held by Jakobsen's relaxation, each triangle pushed as a little plate by the same numbers, the clew on a sheet of fixed length or let go).
using System;
using UnityEngine;

public sealed class SumsSail
{
    public const float NormalCoefficient = 1.3f, Along = 0.05f, MatStrip = 0.35f;

    public readonly Rig rig;
    public readonly Vector3[] local = new Vector3[SailShape.Points], world = new Vector3[SailShape.Points];
    readonly SailShape.Hang hang = new SailShape.Hang().Even(Rig.Wide, Rig.Tall, Rig.Foot, 0f, Rig.Luff);
    public float fill, shiver, angleOfAttack;

    public SumsSail(Rig rig) => this.rig = rig;

    public static float Coefficient(float alpha) => NormalCoefficient * Mathf.Sin(Mathf.Min(alpha * 2.2f, 90f) * Mathf.Deg2Rad);

    public void Step(float t, float dt)
    {
        Vector3 middle = rig.ToWorld(new Vector3(0f, Rig.Foot + Rig.Tall * 0.5f, -Rig.Luff - Rig.Wide * 0.5f), t);
        Vector3 apparent = Rig.Turned(rig.Wind(t) - rig.RollVelocity(middle, t), -rig.Roll(t));
        apparent.y = 0f;
        Vector3 chord = rig.Chord, w = apparent.normalized;
        float alpha = Mathf.Acos(Mathf.Clamp(Vector3.Dot(w, chord), -1f, 1f)) * Mathf.Rad2Deg;
        if (alpha > 90f) alpha = 180f - alpha;
        angleOfAttack = alpha;
        Vector3 normal = new(chord.z, 0f, -chord.x);
        if (Vector3.Dot(normal, w) < 0f) normal = -normal;
        float q = 0.5f * Rig.Air * apparent.sqrMagnitude, area = Rig.Canoe.sailArea;
        Vector3 push = normal * (q * area * Coefficient(alpha)) + w * (q * area * Along);
        float want = SailShape.Wanted(Vector3.Dot(push, rig.Across), area, 1f, false);
        fill = SailShape.Eased(fill, want, dt, 0.22f);
        shiver = SailShape.Eased(shiver, alpha < 4f ? 1f : 0f, dt, 0.3f);
        float wind = Mathf.Clamp01(apparent.magnitude / 12f);
        SailShape.Shape(local, false, fill, shiver, wind, t, hang, false, MatStrip);
        for (int k = 0; k < local.Length; k++) world[k] = rig.ToWorld(local[k], t);
    }
}

public sealed class ClothSail
{
    public const int W = SailShape.Across + 1, H = SailShape.Up + 1;
    public const float Damping = 0.998f;
    public static readonly Vector3 Gravity = new(0f, -9.81f, 0f);

    public readonly Rig rig;
    public readonly int passes;
    public readonly float density, pointMass;
    public readonly Vector3[] now = new Vector3[SailShape.Points], was = new Vector3[SailShape.Points], push = new Vector3[SailShape.Points];
    readonly float[] inverse = new float[SailShape.Points];
    readonly int[] la, lb;
    readonly float[] rest, stiff;
    public readonly int seams;
    public float lastDt = 1f / 60f;

    public static int At(int i, int j) => j * W + i;
    public static bool Pinned(int i, int j) => i == 0 || j == SailShape.Up;
    public static int Clew => At(SailShape.Across, 0);

    public ClothSail(Rig rig, int passes, float density, float bend = 0.1f, float cut = 0f)
    {
        this.rig = rig;
        this.passes = passes;
        this.density = density;
        pointMass = density * Rig.Wide * Rig.Tall / (SailShape.Across * SailShape.Up);
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
            {
                now[At(i, j)] = was[At(i, j)] = rig.ToWorld(Rig.Flat(i, j), 0f);
                inverse[At(i, j)] = Pinned(i, j) ? 0f : 1f / pointMass;
            }
        var links = new System.Collections.Generic.List<(int, int, float)>();
        void Tie(int i, int j, int di, int dj, float s)
        {
            int i2 = i + di, j2 = j + dj;
            if (i2 < 0 || i2 >= W || j2 >= H) return;
            if (inverse[At(i, j)] == 0f && inverse[At(i2, j2)] == 0f) return;
            links.Add((At(i, j), At(i2, j2), s));
        }
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
            {
                Tie(i, j, 1, 0, 1f);
                Tie(i, j, 0, 1, 1f);
            }
        seams = links.Count;
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
            {
                Tie(i, j, 1, 1, 1f);
                Tie(i, j, -1, 1, 1f);
            }
        if (bend > 0f)
            for (int j = 0; j < H; j++)
                for (int i = 0; i < W; i++)
                {
                    Tie(i, j, 2, 0, bend);
                    Tie(i, j, 0, 2, bend);
                }
        la = new int[links.Count];
        lb = new int[links.Count];
        rest = new float[links.Count];
        stiff = new float[links.Count];
        for (int k = 0; k < links.Count; k++)
        {
            (la[k], lb[k], stiff[k]) = links[k];
            rest[k] = Vector3.Distance(Cut(la[k], cut), Cut(lb[k], cut));
        }
    }

    static Vector3 Cut(int k, float cut)
    {
        var p = Rig.Flat(k % W, k / W);
        return new Vector3(p.x, p.y, p.z * (1f + cut));
    }

    public void Step(float t, float dt)
    {
        Vector3 wind = rig.Wind(t);
        Array.Clear(push, 0, push.Length);
        for (int j = 0; j < SailShape.Up; j++)
            for (int i = 0; i < SailShape.Across; i++)
            {
                int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
                Plate(a, b, c, wind);
                Plate(b, d, c, wind);
            }
        float damp = Damping, dt2 = dt * dt;
        for (int j = 0; j < H; j++)
            for (int i = 0; i < W; i++)
            {
                int k = At(i, j);
                if (inverse[k] == 0f)
                {
                    was[k] = now[k];
                    now[k] = rig.ToWorld(Rig.Flat(i, j), t);
                    continue;
                }
                Vector3 next = now[k] + (now[k] - was[k]) * damp + (push[k] * inverse[k] + Gravity) * dt2;
                was[k] = now[k];
                now[k] = next;
            }
        Vector3 cleat = rig.Cleat(t);
        float sheet = rig.SheetLength;
        for (int p = 0; p < passes; p++)
        {
            if (rig.sheeted)
            {
                Vector3 off = now[Clew] - cleat;
                float far = off.magnitude;
                if (far > sheet) now[Clew] = cleat + off * (sheet / far);
            }
            for (int k = 0; k < la.Length; k++)
            {
                int a = la[k], b = lb[k];
                Vector3 d = now[b] - now[a];
                float len = d.magnitude, wa = inverse[a], wb = inverse[b];
                if (len < 1e-9f) continue;
                float move = (len - rest[k]) / (len * (wa + wb)) * stiff[k];
                now[a] += d * (wa * move);
                now[b] -= d * (wb * move);
            }
        }
        lastDt = dt;
    }

    void Plate(int a, int b, int c, Vector3 wind)
    {
        Vector3 cross = Vector3.Cross(now[b] - now[a], now[c] - now[a]);
        float twice = cross.magnitude;
        if (twice < 1e-9f) return;
        Vector3 n = cross / twice;
        Vector3 v = (now[a] - was[a] + now[b] - was[b] + now[c] - was[c]) / (3f * lastDt);
        Vector3 rel = wind - v;
        float speed = rel.magnitude;
        if (speed < 1e-3f) return;
        float sn = Vector3.Dot(rel, n) / speed;
        float alpha = Mathf.Asin(Mathf.Clamp(Mathf.Abs(sn), 0f, 1f)) * Mathf.Rad2Deg;
        float q = 0.5f * Rig.Air * speed * speed * twice * 0.5f;
        Vector3 f = (n * (SumsSail.Coefficient(alpha) * Mathf.Sign(sn)) + rel / speed * SumsSail.Along) * (q / 3f);
        push[a] += f;
        push[b] += f;
        push[c] += f;
    }

    public (float mean, float most) Stretch()
    {
        float sum = 0f, most = 0f;
        for (int k = 0; k < seams; k++)
        {
            float s = Vector3.Distance(now[la[k]], now[lb[k]]) / rest[k] - 1f;
            sum += Mathf.Abs(s);
            most = Mathf.Max(most, s);
        }
        return (sum / seams, most);
    }

    public float FastestPoint()
    {
        float most = 0f;
        for (int k = 0; k < now.Length; k++) most = Mathf.Max(most, (now[k] - was[k]).magnitude / lastDt);
        return most;
    }

    public bool Broken()
    {
        foreach (var p in now)
            if (float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z) || p.magnitude > 100f) return true;
        return false;
    }
}
