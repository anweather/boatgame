using System.Collections.Generic;
using UnityEngine;

// A grass fire on the valley isle drawn (I26b): tongues and bands of flame at the cells on its burning edge near the eye, a wall of them close by, smoke along the line, tall columns over the front's lights, thin smoke from cells that only smoulder, and one soft light over its middle. Everything is emitted from the cells' places and a turn count, never from chance.
public sealed class ValleyFlames
{
    const float FlamesWithin = 300f, ColumnsEvery = 1.3f, ColumnLean = 1.6f, SmokeLean = 2.4f, SmokeFrom = 2.6f;
    const int FlamesAtOnce = 70, SmokesAtOnce = 5;
    static readonly Color SmokeColour = new(0.74f, 0.7f, 0.64f, 0.75f), ColumnColour = new(0.7f, 0.67f, 0.62f, 0.9f);
    const float BandWide = 1.6f, BandHigh = 1.5f, BandLife = 1.3f;
    const float TongueHigh = 1.25f, TongueLeast = 0.6f, TongueMost = 1.4f, TongueThin = 0.8f, TongueLife = 1.3f, HeadTaller = 1.2f, LeanMost = 28f, TongueCard = 1.08f, TongueDepth = 1.4f, TongueDimmest = 0.6f;
    const float WallNear = 30f, WallSpread = 3.2f;
    const int TongueEvery = 2, BandEvery = 8, BlazeMost = 1600, LineSmokes = 3;
    const float LineSmokeFrom = 1.6f, LineSmokeLean = 3.2f;

    readonly ParticleSystem flames, blaze, smoke, columns;
    readonly Light glow;
    readonly ValleyFrontLights front = new();
    readonly List<(int x, int y)> picked = new(), pickedNear = new();
    readonly List<Vector3> feet = new();
    ValleyChemistry valley;
    ValleyCellLook look;
    float nextColumn;
    int turn;

    public int Shown => flames.particleCount + blaze.particleCount;
    public Bounds Span => blaze.GetComponent<ParticleSystemRenderer>().bounds;

    public ValleyFlames(Transform parent)
    {
        flames = ValleyFireParts.Particles(parent, "Valley flames", 1400, false);
        blaze = ValleyFireParts.Particles(parent, "Valley blaze", BlazeMost, false);
        smoke = ValleyFireParts.Particles(parent, "Valley smoke", 500, true);
        columns = ValleyFireParts.Columns(parent);
        var lightGo = new GameObject("Valley fire's light");
        lightGo.transform.SetParent(parent, false);
        glow = lightGo.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.55f, 0.2f);
        glow.shadows = LightShadows.None;
        glow.enabled = false;
    }

    public void Begin(ValleyChemistry valley, ValleyCellLook look)
    {
        (this.valley, this.look) = (valley, look);
        Clear();
    }

    public void PutOut()
    {
        Clear();
        glow.enabled = false;
        picked.Clear();
        feet.Clear();
        front.Hold(0, feet);
    }

    void Clear()
    {
        flames.Clear();
        blaze.Clear();
        smoke.Clear();
        columns.Clear();
    }

    public void Emit(Vector2 eyeless)
    {
        ValleyFireParts.Flames(flames, "meadow");
        ValleyFireParts.Flames(blaze, "blaze");
        ValleyFireParts.Smoke(smoke, "_Sheet");
        ValleyFireParts.Smoke(columns, "_Column");
        var cam = Camera.main;
        var eye = cam != null ? new Vector2(cam.transform.position.x, cam.transform.position.z) : eyeless;
        var ep = new ParticleSystem.EmitParams();
        int near = look.PickEdge(eye, FlamesWithin, FlamesAtOnce, turn, picked);
        int stride = ValleyCellLook.Stride(near, FlamesAtOnce);
        var right = cam != null ? cam.transform.right : Vector3.right;
        var drift = Drift;
        GroundCells.Wind(WindOverLand.Now);
        feet.Clear();
        foreach (var (x, y) in picked)
        {
            var foot = look.Drawn(x, y);
            feet.Add(foot);
            Tongue(ep, x, y, foot, stride, drift, right);
        }
        int close = look.PickEdge(eye, WallNear, FlamesAtOnce, turn, pickedNear);
        int closeStride = ValleyCellLook.Stride(close, FlamesAtOnce);
        foreach (var (x, y) in pickedNear) Tongue(ep, x, y, look.Drawn(x, y), closeStride, drift, right, true);
        ep.ResetRotation();
        front.Hold(look.BurningCount, feet);
        RaiseColumns(drift);
        if (feet.Count > 0) LineSmoke(ep, drift);
        else SmokingCells(ep, eye, drift);
        turn++;
        Glow();
    }

    void LineSmoke(ParticleSystem.EmitParams ep, Vector3 drift)
    {
        for (int k = 0; k < LineSmokes; k++)
        {
            uint hash = (uint)(turn * 2654435761u) ^ (uint)(k * 83492791);
            float u = (hash & 1023) / 1023f, v = ((hash >> 10) & 1023) / 1023f;
            var foot = feet[(int)(hash >> 20) % feet.Count];
            ep.position = foot + new Vector3((u - 0.5f) * 2f, LineSmokeFrom, (v - 0.5f) * 2f) + drift * 0.5f;
            ep.velocity = Vector3.up * (1.3f + 0.6f * v) + drift * LineSmokeLean;
            ep.startSize = 6f + 4f * u;
            ep.startLifetime = 8f + 3f * v;
            ep.startColor = SmokeColour;
            smoke.Emit(ep, 1);
        }
    }

    void SmokingCells(ParticleSystem.EmitParams ep, Vector2 eye, Vector3 drift)
    {
        float m = valley.CellMetres;
        look.PickSmoking(eye, FlamesWithin, SmokesAtOnce, turn, picked);
        foreach (var (x, y) in picked)
        {
            uint hash = (uint)(x * 83492791) ^ (uint)(y * 2654435761u) ^ (uint)(turn * 7919);
            float u = (hash & 1023) / 1023f, v = ((hash >> 10) & 1023) / 1023f;
            ep.position = look.Drawn(x, y) + new Vector3((u - 0.5f) * m, SmokeFrom, (v - 0.5f) * m) + drift * 0.8f;
            ep.velocity = Vector3.up * (1.0f + 0.6f * v) + drift * SmokeLean;
            ep.startSize = 3f + 2f * u;
            ep.startLifetime = 6f + 2f * v;
            ep.startColor = SmokeColour;
            smoke.Emit(ep, 1);
        }
    }

    void Glow()
    {
        int burning = look.BurningCount;
        glow.enabled = burning > 0;
        if (burning > 0)
        {
            var mid = look.Middle();
            var (cx, cy) = valley.CellOf(mid);
            glow.transform.position = look.Ground(Mathf.Clamp(cx, 0, valley.cells.W - 1), Mathf.Clamp(cy, 0, valley.cells.H - 1)) + Vector3.up * 3f;
            glow.intensity = Mathf.Min(1.2f + burning * 0.004f, 4f);
            glow.range = Mathf.Min(14f + burning * 0.05f, 60f);
        }
    }

    void RaiseColumns(Vector3 drift)
    {
        if (front.Held == 0 || !GameClock.Reached(nextColumn)) return;
        nextColumn = GameClock.Next(ColumnsEvery);
        var ep = new ParticleSystem.EmitParams();
        for (int s = 0; s < front.Held; s++)
        {
            uint h = (uint)(turn * 2654435761u) ^ (uint)(s * 40503);
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f;
            ep.position = front.spots[s] + new Vector3((u - 0.5f) * 6f, 3f, (v - 0.5f) * 6f);
            ep.velocity = Vector3.up * (0.9f + 0.4f * v) + drift * ColumnLean;
            ep.startSize = 9f + 5f * u;
            ep.startLifetime = 14f + 5f * v;
            ep.startColor = ColumnColour;
            columns.Emit(ep, 1);
        }
    }

    void Tongue(ParticleSystem.EmitParams ep, int x, int y, Vector3 foot, int stride, Vector3 drift, Vector3 right, bool wall = false)
    {
        uint h = (uint)(x * 73856093) ^ (uint)(y * 19349663);
        int gate = wall ? 1 : Mathf.Max(1, TongueEvery / Mathf.Max(1, stride));
        var (dx, dy) = look.Unburnt(x, y);
        var ahead = look.Drawn(x + dx, y + dy) - foot;
        ahead.y = 0f;
        float wind = drift.magnitude;
        float head = wind > 0.05f && ahead.sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector3.Dot(ahead.normalized, drift / wind)) * Mathf.Clamp01(wind / 1.5f) : 0f;
        float lean = Mathf.Clamp(-Vector3.Dot(drift, right) * 14f, -LeanMost, LeanMost);
        if ((h + (uint)turn) % (uint)gate == 0)
        {
            uint e = h ^ (uint)(turn * 2654435761u);
            float u = (e & 1023) / 1023f, v = ((e >> 10) & 1023) / 1023f, k = ((e >> 20) & 1023) / 1023f;
            float high = TongueHigh * Mathf.Lerp(TongueLeast, TongueMost, k) * (1f + HeadTaller * head);
            float wide = high * TongueThin * (0.8f + 0.4f * u);
            float back = ((e >> 5) & 1023) / 1023f;
            var side = new Vector3(-ahead.z, 0f, ahead.x).normalized;
            float spread = wall ? WallSpread : 0.9f;
            ep.position = foot + side * ((u - 0.5f) * spread) + ahead.normalized * ((v - 0.5f) * 0.5f) + Vector3.up * 0.02f - ahead.normalized * back * TongueDepth;
            ep.velocity = Vector3.up * 0.25f + drift * 0.5f;
            ep.startSize3D = new Vector3(wide, high * TongueCard, 1f);
            ep.rotation = lean * (0.7f + 0.6f * v);
            ep.startLifetime = TongueLife * (0.75f + 0.5f * v);
            ep.startColor = new Color(1f, 1f, 1f, Mathf.Lerp(TongueDimmest, 1f, k));
            blaze.Emit(ep, 1);
        }
        if ((h / 7u + (uint)turn) % (uint)Mathf.Max(1, BandEvery / Mathf.Max(1, stride)) == 0)
        {
            uint e = (h * 40503u) ^ (uint)(turn * 2246822519u);
            float u = (e & 1023) / 1023f, v = ((e >> 10) & 1023) / 1023f;
            float wide = BandWide * (0.8f + 0.4f * u);
            ep.position = foot + new Vector3((v - 0.5f) * 0.4f, 0.02f, (u - 0.5f) * 0.4f);
            ep.velocity = Vector3.up * 0.15f + drift * 0.3f;
            ep.startSize3D = new Vector3(wide, wide * BandHigh / BandWide * (0.8f + 0.4f * v) * (1f + 0.5f * head), 1f);
            ep.rotation = lean * 0.5f;
            ep.startLifetime = BandLife * (0.8f + 0.4f * v);
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
        }
    }

    static Vector3 Drift
    {
        get
        {
            var w = Vector2.ClampMagnitude(WindOverLand.Now * 0.35f, 2.5f);
            return new Vector3(w.x, 0f, w.y);
        }
    }
}
