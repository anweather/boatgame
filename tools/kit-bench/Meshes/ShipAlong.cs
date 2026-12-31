// Whoever sails along on the ship, laid on her for the bench's ship scene (-somebody-comes; a key with `along` and a moment: `sits`, `rail`, `holds`, `canoe`, `climbs`): the game's own bodies doing what they are told (PassengerAlive) in her own frame, and the near village's canoe coming to her side with one of the salters paddling (PassengerCanoe).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class ShipAlong
{
    sealed class Water : LiveVillage
    {
        public Water(LivePerson paddles) => life = new VillageLife(1, new List<LivePerson> { paddles });

        public override int Number => PassengerShores.Near;

        public override float High(Vector2 p) => -20f;
    }

    static readonly string[] moments = { "sits", "rail", "holds", "canoe", "climbs" };
    const double Now = 500.0;

    public readonly FolkLaid laid = new();
    public (KitRecipe recipe, Vector3 at, Quaternion turn)? canoe;

    public static string Moment(List<string> words) => words.Contains("along") ? words.Find(w => moments.Contains(w)) ?? "sits" : null;

    public ShipAlong(string moment)
    {
        PassengerDecks.Fill();
        var alive = new PassengerAlive(FolkLaid.Rows, FolkLaid.Frames, 1);
        var g = new PassengerScene { railed = true, raft = new ShipNow { there = true, turn = Quaternion.identity }, sea = ShipPlan.Waterline };
        if (moment is "canoe" or "climbs")
        {
            Paddled(alive, g, moment == "climbs");
            LaysAll();
            return;
        }
        Sits(alive, g, PassengerWords.Keo, PassengerSeats.OnTheShip[2], moment is "rail" or "holds", moment == "holds");
        Sits(alive, g, PassengerWords.NetMender, PassengerSeats.OnTheShip[1], moment == "holds", moment == "holds");
        LaysAll();
    }

    readonly List<(LivePerson one, Func<double, LiveNow> now)> all = new();

    void Lay(LivePerson one, Func<double, LiveNow> now) => all.Add((new LivePerson { index = all.Count, name = one.name, row = one.row, frame = one.frame }, now));

    void LaysAll() => laid.Lay(new VillageLife(1, all.Select(a => a.one).ToList()), 0f, new[] { (float)Now }, Vector3.zero, _ => false, (p, t) => all[p.index].now(t));

    void Sits(PassengerAlive alive, PassengerScene g, int who, Vector2 seat, bool rail, bool holds)
    {
        var told = PassengerTold.Fresh();
        var one = told.all[who];
        (one.at, told.railed, told.seat, told.atTheRail, told.walkedAt) = (PassengerIs.Aboard, true, seat, rail, rail ? 100.0 : 0.0);
        (told.does, told.doesSince) = (holds ? PassengerDoes.HoldsOn : rail ? PassengerDoes.Stands : PassengerDoes.Sits, 300.0);
        Lay(alive.life.people[who], t => alive.Now(who, told, g, t));
    }

    void Paddled(PassengerAlive alive, PassengerScene g, bool climbs)
    {
        const int who = PassengerWords.Keo;
        var row = NearCast.Rows(FolkLaid.Rows)[NearVillageFolk.Tovi];
        var village = new Water(new LivePerson { index = 0, name = "the paddler", row = row, frame = FolkLaid.Frames[row.model] });
        g.villages[PassengerShores.Near] = village;
        var c = new PassengerCanoe { shore = PassengerShores.Near, rider = who, wet = 1, side = 1f, name = "the salters' small canoe" };
        c.points.AddRange(new[] { new Vector2(70f, -34f), new Vector2(60f, -30f), new Vector2(PassengerSeats.ShipHalfWide + CanoeFinds.OffHerSide, ShipPlan.GangwayPort) });
        c.began = climbs ? Now - c.Reaches - PassengerCanoe.ClimbsFor * 0.52f : Now - c.Reaches + 5f;
        var told = PassengerTold.Fresh();
        (told.all[who].at, told.all[who].since, told.railed, told.seat) = (PassengerIs.Boards, c.began, true, PassengerSeats.OnTheShip[1]);
        told.all[who].shore = PassengerShores.Near;
        told.canoes[PassengerShores.Near] = c;
        Lay(village.life.people[0], t => alive.Paddler(c, g, t));
        Lay(alive.life.people[who], t => alive.Now(who, told, g, t));
        var (at, turn, _) = alive.CanoeAt(c, g, village, Now);
        var r = KitRecipe.Made("plain", c.name, c.length, 1f);
        HomeParts.Canoe(r, Vector3.zero, 0f, c.length, 7, null, false, c.HasAFloat);
        canoe = (r, at, turn);
    }
}
