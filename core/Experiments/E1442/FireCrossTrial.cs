using System.Collections.Generic;
using UnityEngine;

// The step the experiment tries (#1442): heat that passes from every burning patch of one thing to the patches of another within reach, a share of its material's heatOut that falls evenly to nothing at reach, more downwind and less upwind by the wind's strength up to a fresh one, none to a soaked, burnt or broken patch. Things stand at any place and turn (Set). Who burns is read before any thing steps and every gift is rounded to whole heat by itself and only added up, then taken at once, so the order the pairs are taken in changes nothing. A second try limits what one patch takes a second to a share of its own catch heat (most), whatever burns beside it.
public readonly struct CrossDials
{
    public readonly float reach, share, down, up, fullWind, most;

    public CrossDials(float reach, float share, float down = 3f, float up = 0.3f, float fullWind = 9f, float most = float.PositiveInfinity)
    {
        this.reach = reach;
        this.share = share;
        this.down = down;
        this.up = up;
        this.fullWind = fullWind;
        this.most = most;
    }

    public override string ToString() => $"reach {reach:0.##} m, share {share:0.####}, downwind {down:0.##}, upwind {up:0.##}{(float.IsPositiveInfinity(most) ? "" : $", at most {most:0.###} of its catch heat a second")}";
}

public sealed class Standing
{
    public readonly string name;
    public readonly Patches set;
    public readonly PatchFire fire;
    public Vector3 at;
    public Quaternion turn = Quaternion.identity;
    public const float Cell = 0.5f;
    readonly Vector3 lo, hi;
    readonly int nx, ny, nz;
    readonly int[] starts, held;
    readonly int[] owed;
    readonly float[] gives, catches;
    readonly List<int> owing = new();

    public Standing(string name, Patches set)
    {
        this.name = name;
        this.set = set;
        fire = new PatchFire(new PatchWeather(set));
        owed = new int[set.Count];
        gives = new float[set.Count];
        catches = new float[set.Count];
        foreach (var skin in set.Skins)
        {
            var m = set.Rules.Of(skin.material);
            System.Array.Fill(gives, m.heatOut * set.StepSeconds, skin.first, skin.Count);
            System.Array.Fill(catches, m.catchHeat * set.StepSeconds, skin.first, skin.Count);
        }
        lo = Vector3.one * float.MaxValue;
        hi = Vector3.one * float.MinValue;
        for (int i = 0; i < set.Count; i++)
        {
            lo = Vector3.Min(lo, set.PlaceOf(i));
            hi = Vector3.Max(hi, set.PlaceOf(i));
        }
        (nx, ny, nz) = (At(hi.x - lo.x) + 1, At(hi.y - lo.y) + 1, At(hi.z - lo.z) + 1);
        starts = new int[nx * ny * nz + 1];
        for (int i = 0; i < set.Count; i++) starts[CellOf(set.PlaceOf(i)) + 1]++;
        for (int c = 1; c < starts.Length; c++) starts[c] += starts[c - 1];
        held = new int[set.Count];
        var fill = (int[])starts.Clone();
        for (int i = 0; i < set.Count; i++) held[fill[CellOf(set.PlaceOf(i))]++] = i;
    }

    static int At(float along) => Mathf.FloorToInt(along / Cell);

    int CellOf(Vector3 p) => (At(p.z - lo.z) * ny + At(p.y - lo.y)) * nx + At(p.x - lo.x);

    public Vector3 World(int i) => at + turn * set.PlaceOf(i);

    public Vector3 Middle => at + turn * ((lo + hi) * 0.5f);

    public float Round => ((hi - lo) * 0.5f).magnitude;

    public bool Near(Vector3 local, float reach) =>
        local.x > lo.x - reach && local.y > lo.y - reach && local.z > lo.z - reach && local.x < hi.x + reach && local.y < hi.y + reach && local.z < hi.z + reach;

    public void Owe(int i, float heat)
    {
        int n = Mathf.RoundToInt(heat * PatchMaterial.HeatScale);
        if (n <= 0) return;
        if (owed[i] == 0) owing.Add(i);
        owed[i] += n;
    }

    public void Take(float most)
    {
        foreach (int i in owing)
        {
            float heat = owed[i] / (float)PatchMaterial.HeatScale;
            set.Heat(i, float.IsPositiveInfinity(most) ? heat : Mathf.Min(heat, catches[i] * most));
            owed[i] = 0;
        }
        owing.Clear();
    }

    public float GivesAStep(int i) => gives[i];

    static float Off(float at, int cell) => Mathf.Max(0f, Mathf.Max(cell * Cell - at, at - (cell + 1) * Cell));

    public void Around(Vector3 local, float reach, List<int> into)
    {
        into.Clear();
        var p = local - lo;
        for (int z = Mathf.Max(0, At(p.z - reach)); z <= Mathf.Min(nz - 1, At(p.z + reach)); z++)
            for (int y = Mathf.Max(0, At(p.y - reach)); y <= Mathf.Min(ny - 1, At(p.y + reach)); y++)
            {
                float oz = Off(p.z, z), oy = Off(p.y, y);
                for (int x = Mathf.Max(0, At(p.x - reach)); x <= Mathf.Min(nx - 1, At(p.x + reach)); x++)
                {
                    float ox = Off(p.x, x);
                    if (ox * ox + oy * oy + oz * oz >= reach * reach) continue;
                    int c = (z * ny + y) * nx + x;
                    for (int k = starts[c]; k < starts[c + 1]; k++) into.Add(held[k]);
                }
            }
    }
}

public static class FireCrossTrial
{
    static readonly float Within30 = Mathf.Cos(30f * Mathf.Deg2Rad);

    public static float ByWind(Vector3 way, Vector3 wind, in CrossDials d)
    {
        float speed = wind.magnitude, far = way.magnitude;
        if (speed < 1e-4f || far < 1e-4f) return 1f;
        float along = Mathf.Clamp(Vector3.Dot(way, wind) / (speed * far * Within30), -1f, 1f), strong = Mathf.Clamp01(speed / d.fullWind);
        float full = along >= 0f ? Mathf.Lerp(1f, d.down, along) : Mathf.Lerp(1f, d.up, -along);
        return Mathf.Lerp(1f, full, strong);
    }

    public static int Give(Standing from, Standing to, Vector3 wind, in CrossDials d)
    {
        if (from.set.BurningCount == 0 || (from.Middle - to.Middle).magnitude > from.Round + to.Round + d.reach) return 0;
        var back = Quaternion.Inverse(to.turn);
        var windThere = back * wind;
        var turned = back * from.turn;
        var moved = back * (from.at - to.at);
        var near = new List<int>();
        int pairs = 0;
        for (int i = 0; i < from.set.Count; i++)
        {
            if (!from.set.Burning(i)) continue;
            var p = moved + turned * from.set.PlaceOf(i);
            if (!to.Near(p, d.reach)) continue;
            float gives = from.GivesAStep(i) * d.share;
            to.Around(p, d.reach, near);
            foreach (int j in near)
            {
                var way = to.set.PlaceOf(j) - p;
                float far2 = way.sqrMagnitude;
                if (far2 >= d.reach * d.reach || !to.set.CouldCatch(j)) continue;
                pairs++;
                to.Owe(j, gives * (1f - Mathf.Sqrt(far2) / d.reach) * ByWind(way, windThere, d));
            }
        }
        return pairs;
    }

    public static int GiveAll(IReadOnlyList<Standing> things, Vector3 wind, in CrossDials d)
    {
        int pairs = 0;
        for (int a = 0; a < things.Count; a++)
            for (int b = 0; b < things.Count; b++)
                if (a != b) pairs += Give(things[a], things[b], wind, d);
        foreach (var t in things) t.Take(d.most);
        return pairs;
    }
}
