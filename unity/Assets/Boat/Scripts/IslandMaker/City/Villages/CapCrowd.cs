using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Everybody out of doors in the cap landing at an hour (CapTown.Folk): at the stalls, tables, wells and works (AtAPiece), the children on the green at noon (OnTheGreen), and the ways as full as the feet that walk them (OnTheWays). Whoever would stand in another is left out.
public sealed class CapCrowd
{
    readonly CapTown town;
    readonly PlaceHour hour;
    readonly SettlementPlan settlement;
    readonly List<PlacePerson> all = new();
    int n, asked;

    public CapCrowd(CapTown town, PlaceHour hour, SettlementPlan settlement)
    {
        this.town = town;
        this.hour = hour;
        this.settlement = settlement;
    }

    public List<PlacePerson> Gathered()
    {
        foreach (var (recipe, corner, turn) in settlement.pieces) AtAPiece(recipe, corner, turn);
        if (hour == PlaceHour.Noon)
            foreach (var g in town.plan.places.Where(o => o.use == CapUse.Green))
                foreach (var (recipe, corner, turn) in settlement.pieces.Where(q => Vector2.Distance(new Vector2(q.corner.x, q.corner.z), g.at) < g.reach + 0.6f).ToList()) OnTheGreen(recipe, corner, turn);
        OnTheWays();
        return all;
    }

    float U(int salt) => CapGrowth.U(++asked, (int)hour, salt);

    void Put(Vector2 at, float turn, PlacePose pose, bool child = false, float up = 0f, float apart = 0.55f)
    {
        n++;
        if (all.Any(f => Vector2.Distance(new Vector2(f.at.x, f.at.z), at) < apart)) return;
        all.Add(new PlacePerson(new Vector3(at.x, town.HeightAt(at.x, at.y) + up, at.y), turn, pose, n, child ? 0.98f + 0.27f * CapGrowth.U(n, 5, 1) : 1.62f + 0.17f * CapGrowth.U(n, 5, 1)));
    }

    static float To(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

    static Vector2 Off(Vector2 at, float turn, float side, float ahead)
    {
        float a = turn * Mathf.Deg2Rad;
        return at + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * side + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * ahead;
    }

    void AtAPiece(KitRecipe recipe, Vector3 corner, float turn)
    {
        var at = new Vector2(corner.x, corner.z);
        switch (recipe.type)
        {
            case "spore stall" when hour == PlaceHour.Dusk:
                Put(Off(at, turn, 0.55f, -0.85f), turn, PlacePose.Stand);
                for (int k = 0; k < 3; k++)
                    if (U(8701 + k) < 0.7f) Put(Off(at, turn, -0.9f + 0.9f * k, 1.25f + 0.3f * U(8705)), turn + 180f + 50f * (U(8706) - 0.5f), k == 1 && U(8707) < 0.5f ? PlacePose.Carry : PlacePose.Stand, U(8708) < 0.2f);
                break;
            case "an inn table" when hour == PlaceHour.Dusk:
                for (int k = 0; k < 4; k++)
                {
                    float a = 1.57f * k + 0.5f;
                    var seat = Off(at, turn, Mathf.Cos(a) * 1.12f, Mathf.Sin(a) * 1.12f);
                    if (U(8711) < 0.85f) Put(seat, To(seat, at), PlacePose.Sit, false, 0.38f);
                }
                break;
            case "a well":
            case "the spring":
                if (hour == PlaceHour.Dusk && U(8712) < 0.5f) break;
                Put(Off(at, turn, 0.15f, 1.95f), turn + 180f, PlacePose.Work);
                Put(Off(at, turn, -1.3f, 2.3f), turn + 40f, PlacePose.Carry);
                Put(Off(at, turn, 1.25f, 2.35f), turn + 230f, PlacePose.Stand);
                if (U(8713) < 0.7f) Put(Off(at, turn, 1.9f, 1.7f), turn + 250f, PlacePose.Stand, true);
                break;
            case "the washing stones" when hour != PlaceHour.Dusk:
                for (int k = 0; k < 3; k++) Put(Off(at, turn, -2f + 1.4f * k, -0.55f), turn, PlacePose.Work, false, -0.1f);
                break;
            case "the boat slip" when hour != PlaceHour.Dusk:
                foreach (var (x, z, way, up) in new[] { (2.9f, -3.4f, 250f, 0f), (-3f, -7.6f, 90f, 0f), (3.4f, -9.2f, 270f, 1.6f), (3.5f, -6.2f, 280f, 1.6f), (-6.2f, -9.6f, 200f, 0f), (5.2f, 0.4f, 200f, 0f), (-7f, 0.6f, 200f, 0f) }) Put(at + new Vector2(x, z), way, x == 5.2f ? PlacePose.Carry : x == -7f ? PlacePose.Stand : PlacePose.Work, false, up);
                break;
            case "the dye yard" when hour != PlaceHour.Dusk:
                foreach (var (x, z, way) in new[] { (-2.4f, -2.1f, 215f), (0.9f, -2.2f, 150f), (1.4f, -0.2f, 240f), (2.6f, -4.9f, 60f) }) Put(at + new Vector2(x, z), way, PlacePose.Work);
                break;
            case "the eel jetty" when hour != PlaceHour.Dusk:
                Put(at + new Vector2(0.1f, 9.6f), 270f, PlacePose.Work, false, 1.12f - town.HeightAt(at.x + 0.1f, at.y + 9.6f));
                Put(at + new Vector2(0.2f, 4f), 200f, PlacePose.Carry, false, 1.12f - town.HeightAt(at.x + 0.2f, at.y + 4f));
                break;
            case "a spawn bed" when hour == PlaceHour.Dawn:
                if (U(8714) < 0.4f) Put(Off(at, turn, 0.6f, 1.05f), turn + 180f, PlacePose.Work);
                break;
            case "the lookout":
                var post = Off(at, turn, 0.45f, 2.4f);
                Put(post, turn, PlacePose.Stand, false, corner.y - town.HeightAt(post.x, post.y) + 0.02f);
                break;
            case "the hill gate":
                Put(Off(at, turn, 2.9f, -1.5f), turn + 200f, PlacePose.Stand);
                break;
        }
    }

    void OnTheGreen(KitRecipe recipe, Vector3 corner, float turn)
    {
        var at = new Vector2(corner.x, corner.z);
        if (recipe.type == "a yard thing" && recipe.seed > 700)
        {
            Put(Off(at, turn, -0.4f, 0.12f), turn, PlacePose.Sit, false, 0.5f);
            if (U(8721) < 0.4f) Put(Off(at, turn, 0.45f, 0.12f), turn + 20f, PlacePose.Sit, U(8722) < 0.4f, 0.5f);
        }
        foreach (var (x, z, up, way, pose) in PlaySpots(recipe.type))
            if (U(8723) < 0.88f) Put(at + new Vector2(x, z), way, pose, true, up + corner.y - town.HeightAt(at.x + x, at.y + z), 0.3f);
    }

    static (float x, float z, float up, float way, PlacePose pose)[] PlaySpots(string thing) => thing switch
    {
        "a play thing: swing" => new[] { (-0.95f, 0.7f, 0.86f, 0f, PlacePose.Sit), (0.95f, 0.05f, 0.62f, 0f, PlacePose.Sit), (-0.9f, -0.7f, 0f, 0f, PlacePose.Stand) },
        "a play thing: slide" => new[] { (-2.3f, 0f, 1.12f, 270f, PlacePose.Sit), (-0.2f, 0.15f, 2f, 270f, PlacePose.Stand), (0.9f, 1.75f, 0f, 210f, PlacePose.Walk) },
        "a play thing: steps" => new[] { (1.35f * Mathf.Cos(1.5f), 1.35f * Mathf.Sin(1.5f), 0.5f, 300f, PlacePose.Play), (1.35f * Mathf.Cos(3.75f), 1.35f * Mathf.Sin(3.75f), 0.83f, 150f, PlacePose.Play) },
        "a play thing: bounce" => new[] { (0f, 0f, 1.15f, 40f, PlacePose.Play), (1.05f, 0.5f, 0.75f, 250f, PlacePose.Play), (-1.3f, 0.7f, 0f, 120f, PlacePose.Stand) },
        "a play thing: rock" => new[] { (1.3f, 0f, 0.84f, 270f, PlacePose.Sit), (-1.3f, 0f, 0.46f, 90f, PlacePose.Sit) },
        "a play thing: hollow" => new[] { (0.3f, 0f, 1.36f, 90f, PlacePose.Sit), (-2.4f, 0.2f, 0f, 90f, PlacePose.Stand) },
        "a play thing: shell" => new[] { (1.5f, 0.9f, 0f, 235f, PlacePose.Stand), (-0.1f, 0f, 2.1f, 30f, PlacePose.Sit) },
        _ => Array.Empty<(float, float, float, float, PlacePose)>(),
    };

    void OnTheWays()
    {
        float total = town.feet[hour].Sum(f => f.Value * Vector2.Distance(town.net.at[f.Key.a], town.net.at[f.Key.b])), each = total / (hour == PlaceHour.Dusk ? 95f : 75f), run = 0f;
        foreach (var (key, count) in town.feet[hour].OrderBy(f => f.Key.a).ThenBy(f => f.Key.b))
        {
            run += count * Vector2.Distance(town.net.at[key.a], town.net.at[key.b]);
            if (run < each || town.net.way[key.a] != town.net.way[key.b]) continue;
            run -= each;
            var way = town.net.way[key.a];
            bool back = U(8731) < 0.5f;
            Vector2 a = town.net.at[back ? key.b : key.a], b = town.net.at[back ? key.a : key.b];
            float turn = To(a, b);
            if (way.kind is CapWay.Door or CapWay.Quay) continue;
            var at = Off(Vector2.Lerp(a, b, U(8732)), turn, (back ? -1f : 1f) * way.half * (0.2f + 0.55f * U(8733)), 0f);
            Put(at, turn, U(8734) < (hour == PlaceHour.Dusk ? 0.2f : 0.45f) ? PlacePose.Carry : PlacePose.Walk, U(8735) < 0.15f, 0.03f, 0.8f);
            if (U(8736) < 0.4f) Put(Off(at, turn, 0.75f, -0.15f), turn, PlacePose.Walk, U(8737) < 0.4f, 0.03f, 0.5f);
        }
    }
}
