// The people of a city made land first as they are shown (#1794): through a day, who stands in the water with no boards under them, who stands shoulder to shoulder with many, and how many are at the market. Told by E1794 (`folk <kind>:<world>`), held by FolkStandWellTests.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class FolkRead
{
    public const float Shoulder = 0.95f, Deep = 0.4f, AboutIt = 6f;
    const int Day = 3;
    public static readonly float[] Hours = { 8f, 10f, 12f, 15f, 18f };

    public int seen, wet, crowded, most, noonAtTheMarket, atStalls, trading;
    public readonly List<string> wetAt = new(), crowds = new();

    public FolkRead(CityPlan plan, IslandShape shape, int world, int key = 1)
    {
        Func<Vector2, float> ground = p => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        var underfoot = new CityUnderfoot(ground);
        var blocks = new CityBlocks();
        SquaresLaid squares = null;
        if (plan.ships != null) new ShipsLaid(LandFirst.By.Ships(plan), false).As(blocks, underfoot);
        else
        {
            foreach (var p in plan.plots) blocks.Add(p, ground, 0f, plan.slip);
            blocks.Market(plan, ground);
            blocks.Walkways(plan, ground, 0f, underfoot);
            CityDecks.Lay(plan, blocks, underfoot, ground, 0f);
            CityBoardwalks.Lay(plan, blocks, underfoot, ground, 0f);
            squares = SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p));
        }
        var town = TalkTowns.From(world, key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        if (blocks.stallsDrawn.Count > 0)
        {
            town.ground.stalls.Clear();
            foreach (var (at, facing) in blocks.stallsDrawn) town.ground.stalls.Add(new TalkThing { at = at, facing = facing });
        }
        if (squares != null) SquaresTold.To(town, squares.known);
        var crowd = new CityCrowd(new Folk(town));
        crowd.Day(Day);
        var quay = CityPaving.QuayLine(plan);
        bool OnThePier(Vector2 p) => FreshLines.Off(p, quay.from, quay.to) < CityPaving.QuayWide * 0.5f;
        foreach (float hour in Hours)
        {
            var out_ = crowd.Everyone(Day, hour).Where(f => f.Shown).ToList();
            seen += out_.Count;
            foreach (var f in out_.Where(f => underfoot.OnBoards(f.at) == null && (CityFloors.On || !plan.boarded || !CityBoardwalks.OnBoards(plan, f.at)) && !OnThePier(f.at) && ground(f.at) < -Deep))
            {
                wet++;
                wetAt.Add($"{hour:0}h {f.at} {ground(f.at):0.0} m {f.pose}, {plan.streets.Min(s => s.way.Nearest(f.at, out _) - s.way.halfWidth):0.00} off a street, {plan.areas.Where(a => a.radius > 0f).Min(a => a.Off(f.at)):0.00} off a deck");
            }
            foreach (var f in out_)
            {
                int beside = out_.Count(o => (o.at - f.at).magnitude < 3f) - 1, close = out_.Count(o => (o.at - f.at).magnitude is > 0f and < Shoulder);
                if (close >= 2 && beside >= 8)
                {
                    crowded++;
                    if (beside > most) crowds.Insert(0, $"{hour:0}h {beside} round {f.at} {f.pose}, {(f.at - plan.quay).magnitude:0} m from the quay, {(f.at - plan.market).magnitude:0} from the market");
                }
                most = Mathf.Max(most, beside);
            }
            if (hour == 12f) noonAtTheMarket = out_.Count(f => plan.OffTheMarket(f.at) < AboutIt);
            if (hour == 12f) atStalls = out_.Count(f => f.pose is CrowdPose.Keeping or CrowdPose.Buying && town.ground.stalls.Exists(t => (t.at - f.at).magnitude < 2.6f));
            if (hour == 12f) trading = out_.Count(f => f.pose is CrowdPose.Keeping or CrowdPose.Buying);
        }
    }

    public string Said() => $"{seen} seen through a day; {wet} in the water ({string.Join("; ", wetAt.Where((_, k) => k % Mathf.Max(1, wetAt.Count / 12) == 0))}); {crowded} shoulder to shoulder in a crowd of nine or more, the most {most} round one ({string.Join("; ", crowds.Take(3))}); {noonAtTheMarket} at the market at noon, {atStalls} of the {trading} who trade by a stall";
}
