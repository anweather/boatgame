using System.Collections.Generic;
using UnityEngine;

// What people have left along an ordinary island's footpath (#202): a cairn beside it now and then where the ground is open, nearest where it turns, and a taller one at the view it leads to; a log let in across it at each step where it climbs hard; branches laid side by side over it where it is wet. Laid along the worn path's own line, from the island's seed, before the plants, which keep clear of the cairns.
public static class PathMarks
{
    public const float CairnEvery = 38f, CairnOff = 0.75f, StepSteep = 0.27f, StepEvery = 1.15f, WetFrom = 0.45f, BranchEvery = 0.34f, WalkedBy = 0.23f, OpenShade = 0.35f, FirstCairn = 9f, ViewBare = 4f;

    public static List<PlantedPiece> Lay(PlantedIsland planted, System.Func<Vector2, PlantPlace> at)
    {
        var pieces = new List<PlantedPiece>();
        int salt = 0;
        foreach (var run in planted.trodden) Along(planted, run, at, pieces, ++salt);
        if (planted.view.HasValue)
        {
            var p = planted.view.Value + (planted.overlook == Vector2.zero ? CairnFrom(planted.seed) : Behind(planted.overlook, planted.seed));
            Put(pieces, IslandPlant.Cairn, 1, at(p), 1.25f, planted.seed % 360, Vector3.up, 0.5f);
        }
        return pieces;
    }

    public static Vector2 CairnFrom(int seed) => new Vector2(Mathf.Cos(seed * 0.7f), Mathf.Sin(seed * 0.7f)) * 2.4f;

    static Vector2 Behind(Vector2 over, int seed) => (new Vector2(-over.y, over.x) * (seed % 2 == 0 ? 1f : -1f) - over * 0.7f).normalized * 2.4f;

    static bool AtTheOverlook(PlantedIsland planted, Vector2 p) => planted.overlook != Vector2.zero && planted.view.HasValue && (planted.view.Value - p).sqrMagnitude < ViewBare * ViewBare;

    static void Put(List<PlantedPiece> pieces, IslandPlant kind, int shape, PlantPlace at, float size, float turn, Vector3 up, float stem = 0f)
    {
        if (at.height < IslandPlanting.Lowest) return;
        pieces.Add(new PlantedPiece { kind = kind, shape = (byte)shape, at = new Vector3(at.p.x, at.height, at.p.y), size = size, high = size, turn = Mathf.Repeat(turn, 360f), up = up, stem = stem });
    }

    static void Along(PlantedIsland planted, List<Vector2> run, System.Func<Vector2, PlantPlace> at, List<PlantedPiece> pieces, int salt)
    {
        float walked = 0f, sinceCairn = CairnEvery - FirstCairn, sinceStep = 0f, sinceBranch = 0f;
        int count = 0;
        for (int k = 1; k < run.Count; k++)
        {
            var a = run[k - 1];
            var way = run[k] - a;
            float length = way.magnitude;
            if (length < 1e-3f) continue;
            way /= length;
            var side = new Vector2(-way.y, way.x);
            float turn = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            for (float d = 0f; d < length; d += WalkedBy)
            {
                walked += WalkedBy;
                sinceCairn += WalkedBy;
                sinceStep += WalkedBy;
                sinceBranch += WalkedBy;
                if (sinceStep < StepEvery && sinceBranch < BranchEvery && sinceCairn < CairnEvery) continue;
                var p = a + way * d;
                var here = at(p);
                float roll = Seeded.Grain(planted.seed + salt * 977, ++count, 5);
                float climb = (at(p + way * 0.8f).height - at(p - way * 0.8f).height) / 1.6f;
                if (here.wet > WetFrom || here.hollow > 0.85f && Mathf.Abs(climb) < 0.15f)
                {
                    if (sinceBranch < BranchEvery) continue;
                    sinceBranch = 0f;
                    Put(pieces, IslandPlant.LaidBranch, roll < 0.5f ? 0 : 1, here, Mathf.Lerp(0.85f, 1.15f, roll), turn + (roll - 0.5f) * 22f, new Vector3(-way.x * climb, 1f, -way.y * climb).normalized);
                }
                else if (Mathf.Abs(climb) > StepSteep)
                {
                    if (sinceStep < StepEvery || AtTheOverlook(planted, p)) continue;
                    sinceStep = 0f;
                    Put(pieces, IslandPlant.StepLog, roll < 0.5f ? 0 : 1, here, Mathf.Lerp(0.92f, 1.1f, roll), (climb > 0f ? turn : turn + 180f) + (roll - 0.5f) * 10f, Vector3.up);
                }
                if (sinceCairn < CairnEvery || here.shade > OpenShade) continue;
                sinceCairn = (roll - 0.5f) * 12f;
                var beside = at(p + side * ((roll < 0.5f ? 1f : -1f) * (PlantedIsland.TroddenHalf + CairnOff)));
                if (beside.slope < 0.5f && beside.Dry) Put(pieces, IslandPlant.Cairn, 0, beside, Mathf.Lerp(0.8f, 1.15f, roll), roll * 360f, Vector3.up, 0.24f);
            }
        }
    }
}
