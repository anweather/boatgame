using System.Collections.Generic;
using UnityEngine;

// The animals of one island (#246): which herds it has and where, from its seed and size alone; the four steps a second in which they learn where the crew is; the few that a hand holds; and all of them written as one mesh for the eye that looks. Made on a worker; stepped and posed on one too.
public sealed class AshoreLife : IRemembersTime
{
    public const float SecondFrom = 200f, ThirdFrom = 450f;

    public readonly AshoreGround ground;
    public readonly List<AshoreHerd> herds = new();
    public readonly List<AshoreHeld> held = new();
    public readonly Vector3?[] hands = new Vector3?[AshoreTrack.MostCrew];

    public AshoreLife(AshoreGround ground, float hourSeconds, System.Func<PlantedPiece, float> tall, Vector2? toLand, Vector2? toFish, bool seaLions = false)
    {
        this.ground = ground;
        WentBack.Tells(this);
        var may = AshoreTable.Of(ground.biome);
        var lives = new List<AshoreKind>();
        foreach (var m in may)
            if (ground.radius >= m.least && Seeded.Unit(ground.seed, (int)m.kind, 601) < m.share) lives.Add(m.kind);
        int made = 0;
        foreach (var kind in lives)
            if (Settle(kind, hourSeconds, tall, toLand, toFish)) made++;
        foreach (var m in may)
        {
            if (made >= AshoreTable.Fewest(ground.radius)) break;
            if (!lives.Contains(m.kind) && ground.radius >= m.least && Settle(m.kind, hourSeconds, tall, toLand, toFish)) made++;
        }
        if (seaLions && SeaLionRocks.Lives(ground)) SettleSeaLions();
    }

    void SettleSeaLions()
    {
        var rocks = SeaLionRocks.Make(ground, 0, ground.landing, 26f, 120f) ?? SeaLionRocks.Make(ground, 1, ground.landing, 18f, 260f);
        if (rocks != null) herds.Add(rocks);
    }

    bool Settle(AshoreKind kind, float hourSeconds, System.Func<PlantedPiece, float> tall, Vector2? toLand, Vector2? toFish)
    {
        int companies = kind is AshoreKind.Frog or AshoreKind.Firefly or AshoreKind.FruitBat ? 1 : ground.radius > ThirdFrom ? 3 : ground.radius > SecondFrom ? 2 : 1;
        bool shore = kind is AshoreKind.Crab or AshoreKind.Gull or AshoreKind.Seal or AshoreKind.Puffin, any = false;
        for (int c = 0; c < companies; c++)
        {
            var about = c == 0 ? ground.landing : shore ? ground.Shore(Aside(ground.landing, c == 1 ? 2.4f : -1.5f)) : c == 1 ? ground.view : ground.Shore(Aside(ground.landing, 3.1f)) * 0.6f;
            int salt = c * 10;
            AshoreHerd h = kind switch
            {
                AshoreKind.Crab => CrabBeach.Make(ground, salt, about, 4f, 34f) ?? CrabBeach.Make(ground, salt + 1, about, 4f, 90f),
                AshoreKind.Gull => GullShore.Make(ground, salt, about, 16f, 60f),
                AshoreKind.Goat => WalkingHerd.Goats(ground, salt, about, hourSeconds),
                AshoreKind.Goose => WalkingHerd.Geese(ground, salt, about, hourSeconds),
                AshoreKind.Rabbit => RabbitWarren.Make(ground, salt, about, 26f, 75f),
                AshoreKind.Puffin => PuffinSlope.Make(ground, salt, about, 14f, 130f, toFish),
                AshoreKind.FruitBat => BatTree.Make(ground, salt, about, 160f, tall, toLand),
                AshoreKind.Frog => FrogBank.Make(ground, salt),
                AshoreKind.Firefly => FireflyGlade.Make(ground, salt),
                AshoreKind.Lark => LarkGround.Make(ground, salt, about, 35f, 110f),
                AshoreKind.Deer => WalkingHerd.Herd(ground, salt, about, hourSeconds),
                AshoreKind.Seal => SealBeach.Make(ground, salt, about, 40f, 170f),
                _ => null,
            };
            if (h == null) continue;
            herds.Add(h);
            any = true;
        }
        return any;
    }

    static Vector2 Aside(Vector2 v, float turn) => new(v.x * Mathf.Cos(turn) - v.y * Mathf.Sin(turn), v.x * Mathf.Sin(turn) + v.y * Mathf.Cos(turn));

    public void Step(in AshoreNow now, AshoreTrack crew)
    {
        long tick = AshoreTrack.TickOf(now.clock);
        foreach (var h in herds) h.Step(tick, now, crew);
        for (int i = held.Count - 1; i >= 0; i--)
        {
            bool notYet = wentBack && held[i].since > now.clock;
            if (notYet && held[i].deed == AshoreDeed.Egg && !held[i].returned && herds[held[i].herd] is WalkingHerd geese) geese.eggs++;
            if (notYet || held[i].Over(now.clock)) held.RemoveAt(i);
        }
        wentBack = false;
    }

    volatile bool wentBack;

    public void ClockWentBack(double was, double now) => wentBack = true;

    public AshoreHeld HeldOf(int herd, int k)
    {
        foreach (var h in held)
            if (h.herd == herd && h.k == k) return h;
        return null;
    }

    public void Anew(IEnumerable<AshoreTold> told)
    {
        held.Clear();
        foreach (var h in herds)
            if (h is WalkingHerd geese) geese.eggs = geese.laid;
        foreach (var one in told) Told(one);
    }

    public void Becomes(int was, int now, AshoreTrack crew)
    {
        (was, now) = (AshoreTrack.Seat(was), AshoreTrack.Seat(now));
        if (was == now) return;
        foreach (var by in held)
            if (by.who == was) by.who = now;
            else if (by.Holds) by.LetGo(crew.Newest / (double)AshoreTrack.PerSecond, crew.At(crew.Newest, by.who, out var at) ? at : herds[by.herd].home);
        crew.Becomes(was, now);
    }

    public const float NestWithin = 1.3f;

    public void LetGoOfTheGone(in AshoreNow now, AshoreTrack crew)
    {
        foreach (var by in held)
        {
            if (hands[by.who].HasValue) by.missed = now.clock;
            if (!by.Holds || by.deed == AshoreDeed.Nipped || !AshoreTrack.HasLeft(now.clock, by.missed, by.since)) continue;
            var at = Pose(by.herd, by.k, now, crew).at;
            by.LetGo(now.clock, new Vector2(at.x, at.z));
        }
    }

    public bool Told(in AshoreTold told)
    {
        if (told.herd < 0 || told.herd >= herds.Count || told.which < 0 || told.which >= herds[told.herd].count) return false;
        var by = HeldOf(told.herd, told.which);
        int who = AshoreTrack.Seat(told.who);
        var geese = herds[told.herd] as WalkingHerd;
        if (!told.take)
        {
            if (by == null || !by.Holds || by.who != who) return false;
            by.LetGo(told.clock, told.at);
            if (by.deed == AshoreDeed.Egg && geese != null && (told.at - geese.nest).magnitude < NestWithin)
            {
                geese.eggs++;
                by.returned = true;
            }
            return true;
        }
        if (by != null && by.Holds && by.deed != AshoreDeed.Nipped && (by.since < told.clock || by.since == told.clock && by.who <= who)) return false;
        bool another = by != null && by.deed == AshoreDeed.Egg;
        if (told.deed == AshoreDeed.Egg)
        {
            if (geese == null || geese.eggs <= 0 && !(another && by.Holds)) return false;
            if (!(another && by.Holds)) geese.eggs--;
        }
        if (by != null) held.Remove(by);
        held.Add(new AshoreHeld { herd = told.herd, k = told.which, who = who, deed = told.deed, since = told.clock });
        return true;
    }

    public struct Touched
    {
        public int herd, which;
        public AshoreDeed deed;
        public Vector3 at;
        public float off;
    }

    public bool Within(Vector3 eye, Vector3 looks, float reach, in AshoreNow now, AshoreTrack crew, out Touched touched)
    {
        touched = new Touched { off = LooksWithin };
        for (int i = 0; i < herds.Count; i++)
        {
            var h = herds[i];
            if (h.kind is not (AshoreKind.Crab or AshoreKind.Goat or AshoreKind.Goose) || (new Vector2(eye.x, eye.z) - h.home).magnitude > h.round + 8f) continue;
            for (int k = 0; k < h.count; k++)
            {
                if (HeldOf(i, k) is { Holds: true }) continue;
                var pose = Pose(i, k, now, crew);
                if (pose.gone) continue;
                var at = pose.at + Vector3.up * (h.kind == AshoreKind.Goat ? 0.75f : h.kind == AshoreKind.Goose ? 0.2f : 0.05f);
                var to = at - eye;
                float d = to.magnitude, off = Vector3.Angle(looks, to);
                if (d > reach + Stoops(h.kind) || off >= touched.off) continue;
                var deed = AshoreHeld.Close(h, k, pose, HandToward(eye, at));
                if (deed != AshoreDeed.None) touched = new Touched { herd = i, which = k, deed = deed, at = at, off = off };
            }
        }
        return touched.deed != AshoreDeed.None;
    }

    const float LooksWithin = 14f;

    static float Stoops(AshoreKind kind) => kind == AshoreKind.Goat ? 0.5f : 1.3f;

    static Vector3 HandToward(Vector3 eye, Vector3 at)
    {
        var back = new Vector3(eye.x - at.x, 0f, eye.z - at.z);
        return at + back.normalized * Mathf.Min(back.magnitude, 0.3f);
    }

    public AshorePose Pose(int herd, int k, in AshoreNow now, AshoreTrack crew)
    {
        var h = herds[herd];
        var pose = h.Pose(k, now);
        var by = held.Count > 0 ? HeldOf(herd, k) : null;
        by?.Change(ref pose, h, k, now, crew, hands, ground);
        return pose;
    }

    public struct Seen
    {
        public int bodies, triangles;
    }

    public Seen Draw(AshoreBody body, Vector3 eye, Vector3 looks, float cos, in AshoreNow now, AshoreTrack crew)
    {
        var seen = new Seen();
        for (int i = 0; i < herds.Count; i++)
        {
            var h = herds[i];
            float away = (new Vector2(eye.x, eye.z) - h.home).magnitude - h.round;
            bool handled = false;
            foreach (var x in held) handled |= x.herd == i;
            if (away > h.seenTo && !handled) continue;
            for (int k = 0; k < h.count; k++)
            {
                var pose = Pose(i, k, now, crew);
                if (pose.gone) continue;
                var to = pose.at - eye;
                float d = to.magnitude;
                if (d > h.seenTo || d > 6f && Vector3.Dot(to / d, looks) < cos) continue;
                AshoreShapes.Put(body, pose, eye);
                if (h is WalkingHerd goats && goats.roped == k) AshoreHeld.Rope(body, pose, HeldOf(i, k), hands, now.clock);
                seen.bodies++;
            }
            Marks(body, i, eye, now.clock);
        }
        foreach (var x in held)
            if (x.deed == AshoreDeed.Egg && x.Holds && hands[x.who].HasValue) body.Bead(hands[x.who].Value, 0.045f, new Color(0.68f, 0.64f, 0.52f, 0f));
        seen.triangles = body.Tris;
        return seen;
    }

    const float MarksTo = 26f;

    void Marks(AshoreBody body, int herd, Vector3 eye, double clock)
    {
        var h = herds[herd];
        if ((new Vector2(eye.x, eye.z) - h.home).magnitude > h.round + MarksTo) return;
        if (h is WalkingHerd { nests: true } geese)
        {
            if ((new Vector2(eye.x, eye.z) - geese.nest).magnitude < MarksTo) AshoreShapes.Nest(body, NestOf(geese), ground.Up(geese.nest), geese.eggs);
            return;
        }
        for (int k = 0; k < h.count; k++)
        {
            Vector2 at;
            float size;
            switch (h)
            {
                case CrabBeach c: at = c.HoleOf(k); size = 0.07f; break;
                case RabbitWarren r when k < 4: at = r.HoleOf(k); size = 0.16f; break;
                case PuffinSlope p: at = p.HoleOf(k); size = 0.12f; break;
                default: return;
            }
            if ((new Vector2(eye.x, eye.z) - at).magnitude < MarksTo) AshoreShapes.Hole(body, new Vector3(at.x, ground.Height(at), at.y), ground.Up(at), size, h.kind == AshoreKind.Crab);
        }
    }

    public Vector3 NestOf(WalkingHerd geese) => new(geese.nest.x, ground.Height(geese.nest), geese.nest.y);
}
