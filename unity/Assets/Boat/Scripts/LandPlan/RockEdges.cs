// What a loose rock's shader is told of the edges near a dot (697, WornEdge.hlsl), so a sharp edge can be drawn turned over, chipped and worn with no more triangles: for each triangle its four nearest edges among those of the flat face it belongs to, how far each corner lies from them in metres (which a dot between the corners reads exactly) and how far the stone turns at each and how wide it may wear (eleven bits an edge, two edges with the stone's colour in the number that only said it has one, two with whether water stands at its foot). How far the nearest inner corner is, where two faces meet the other way or another block of the same rock comes through this one, goes in the green of the near shape's colour, which no rock's shader read. One rock at a time is RockEdgesOfOne's. Neighbouring triangles of one face are told of the same edges, so nothing shows where they meet. A stone worn round has no edges and is told of none. Eight bytes a corner as halves, on the near shapes alone. What is drawn near by has its peaks drawn in as deep as they are worn (RockEdgesAgreed); what one stands on does not move.
using System.Collections.Generic;
using UnityEngine;

public static class RockEdges
{
    public const int Edges = 4, Codes = 2048, Turns = 128, Wides = 15, Rounds = 8;
    public const float Reach = 0.3f, Nothing = 100f, TurnLeast = 0.1f, TurnStep = 0.0188f, WideStep = 0.0085f, WearsOf = 0.13f, RoundLeast = 0.02f, RoundGrows = 1.3f, FaceTo = 27f, FlatTo = 13f;

    public const float WornNear = 41f, WornTill = 48f;

    public static bool WornFrom(float away, bool was) => away < (was ? WornTill : WornNear);

    public static int TurnTold(float turn) => 1 + Mathf.Clamp(Mathf.RoundToInt((turn - TurnLeast) / TurnStep), 0, Turns - 2);

    public static float TurnOf(int told) => told == 0 ? 0f : TurnLeast + TurnStep * (told - 1);

    public static int TurnIn(Vector2 code, int edge) => (int)(edge < 2 ? code.x : code.y) / (edge % 2 == 0 ? 1 : Codes) % Turns;

    public static int Told(float turn, float wide) => TurnTold(turn) + Turns * Mathf.Clamp(Mathf.RoundToInt(wide / WideStep), 1, Wides);

    public static float RoundOf(int told) => RoundLeast * Mathf.Pow(RoundGrows, told);

    public static int RoundTold(StoneWear? wear, float wide)
    {
        float stone = wear switch { StoneWear.Round => 0.08f, StoneWear.Crumbly => 0.066f, StoneWear.Flat => 0.055f, _ => 0.042f };
        float round = stone * Mathf.Lerp(0.5f, 1.8f, Mathf.InverseLerp(0.6f, 6f, wide));
        return Mathf.Clamp(Mathf.RoundToInt(Mathf.Log(round / RoundLeast) / Mathf.Log(RoundGrows)), 0, Rounds - 1);
    }

    public static bool Lump(IslandRocks.Rock r) => r.shape == RockShape.Round && !RockCrag.Is(r.kind, r.size);

    public static (Vector4[] outer, Vector2[] turns, float[] inner, Vector3[] near) Of(IslandRocks.Made made, Vector3[] faces)
    {
        var told = new Vector4[made.verts.Length];
        var turns = new Vector2[made.verts.Length];
        var inner = new float[made.verts.Length];
        var near = (Vector3[])made.verts.Clone();
        GridRows.Each(made.rocks.Count, i =>
        {
            var r = made.rocks[i];
            if (!Lump(r)) OfOne(made.verts, faces, r.first, r.count, told, turns, inner, near, RoundOf(r.round));
            else for (int k = r.first; k < r.first + r.count; k++) (told[k], inner[k]) = (new Vector4(Nothing, Nothing, Nothing, Nothing), Nothing);
        });
        return (told, turns, inner, near);
    }

    public static void OfOne(Vector3[] verts, Vector3[] faces, int first, int count, Vector4[] told, Vector2[] turns, float[] inner, Vector3[] near, float widest = 0.12f) => new RockEdgesOfOne(verts, faces, first, count, widest).Tell(told, turns, inner, near);
}
