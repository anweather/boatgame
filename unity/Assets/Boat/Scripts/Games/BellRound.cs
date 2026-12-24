// A round with the diving bell: the bell on her rope from the ship's yard beside a reef's wall, who has a hand on what, the barrel, the cord, the things worth fetching and the lamp that is not ours, stepped together. One machine steps it and the others are told. It is given where everybody is and what their hands do; it says what the bell, the ropes and the breath do then. The words for its parts: docs/design/studies/the-diving-bell/README.md.
using System.Collections.Generic;
using UnityEngine;

public enum BellPlace { Deck, Bell, Water }

public enum BellHold { Nothing, Bar, Brake, Brace, BarrelLine, Cord, Barrel, Thing, Glass }

public enum ThingIs { Lying, Carried, InBell, InBarrel, OnDeck, Lost }

public sealed class BellMan
{
    public int id;
    public BellPlace place;
    public Vector3 at;
    public BellHold left, right;
    public float push;
    public bool up;
    public int woke;
    public readonly BellDiver body = new BellDiver();

    public bool Has(BellHold what) => left == what || right == what;

    public void Drops(BellHold what)
    {
        if (left == what) left = BellHold.Nothing;
        if (right == what) right = BellHold.Nothing;
    }
}

public sealed class BellThing
{
    public ThingIs state;
    public Vector3 at, home;
    public float weight;
    public int by = -1, with = -1;

    public BellThing(Vector3 at, float weight)
    {
        this.at = at;
        home = at;
        this.weight = weight;
    }

    public float Each => with >= 0 ? weight * 0.5f : weight;
}

public sealed class BellRound
{
    public const float HangsAt = 1.3f, YardIn = 1.7f, YardOut = 4.9f, BraceHauls = 0.35f, ShipSide = 6.2f, DeckHigh = 1.5f, Grabs = 2f, Overlaps = 0.22f, TipsBySlack = 0.45f, MostTip = 0.55f, Sinks = 1.3f, StrainWears = 0.05f, StepsIn = 2.4f, Follows = 0.9f, RopesReach = 1.4f;

    public readonly BellAir air = new BellAir();
    public readonly BellRope rope = new BellRope();
    public readonly AirBarrel barrel = new AirBarrel();
    public readonly BellCord cord = new BellCord();
    public readonly ReefLamp lamp = new ReefLamp();
    public readonly List<BellMan> crew = new List<BellMan>();
    public readonly BellThing[] things = { new BellThing(new Vector3(-1f, -12.35f, 1.3f), 0.03f), new BellThing(new Vector3(5.2f, -21.1f, -0.4f), 0.07f), new BellThing(new Vector3(-4.6f, -32.8f, 1f), 0.2f) };
    public float now, yard = YardOut, side = YardOut, rim = -HangsAt, tip, slack, sinking, strain;
    public bool ended;

    public Vector3 Bell => new Vector3(0f, -rim, side);

    public float Inside => rim - air.WaterUp(rim);

    public BellMan Man(int id)
    {
        foreach (var m in crew) if (m.id == id) return m;
        var made = new BellMan { id = id, at = new Vector3(2f, DeckHigh, 8.5f) };
        crew.Add(made);
        return made;
    }

    public void Gone(int id)
    {
        for (int i = crew.Count - 1; i >= 0; i--)
        {
            if (crew[i].id != id) continue;
            LetsAllGo(crew[i]);
            crew.RemoveAt(i);
        }
    }

    public bool UnderTheRim(Vector3 p)
    {
        float x = p.x, z = p.z - side;
        return x * x + z * z < BellAir.RimWide * BellAir.RimWide && -p.y < rim + 0.5f && -p.y > rim - BellAir.High - 0.2f;
    }

    public bool AtTheRopes(Vector3 p)
    {
        float x = p.x, z = p.z - side;
        return x * x + z * z < RopesReach * RopesReach && -p.y > rim - 0.3f && -p.y < rim + 1.4f;
    }

    public bool InAir(BellMan m) => m.place == BellPlace.Deck || m.place == BellPlace.Bell && air.held > 0.05f || m.at.y > BellSea.Lift(now) - 0.05f;

    public bool Pulls(int id)
    {
        var m = Man(id);
        if (rope.parted) return false;
        var end = m.place == BellPlace.Deck ? CordEnd.Above : CordEnd.Below;
        cord.Pull(end);
        lamp.heard = cord.Run(end);
        return true;
    }

    public int ThingBy(int id)
    {
        for (int i = 0; i < things.Length; i++) if (things[i].state == ThingIs.Carried && (things[i].by == id || things[i].with == id)) return i;
        return -1;
    }

    public int ThingNear(Vector3 p, float reach)
    {
        int best = -1;
        float near = reach;
        for (int i = 0; i < things.Length; i++)
        {
            if (things[i].state != ThingIs.Lying && things[i].state != ThingIs.Carried) continue;
            float d = (things[i].at - p).magnitude;
            if (d >= near) continue;
            near = d;
            best = i;
        }
        return best;
    }

    public bool Takes(int id, int thing)
    {
        var t = things[thing];
        var m = Man(id);
        if ((t.at - m.at).magnitude > Grabs || ThingBy(id) >= 0) return false;
        if (t.state == ThingIs.Lying)
        {
            t.state = ThingIs.Carried;
            t.by = id;
            t.with = -1;
            return true;
        }
        if (t.state != ThingIs.Carried || t.with >= 0) return false;
        t.with = id;
        return true;
    }

    public void Leaves(int id)
    {
        int i = ThingBy(id);
        if (i < 0) return;
        var t = things[i];
        var m = Man(id);
        if (t.with >= 0)
        {
            t.by = t.by == id ? t.with : t.by;
            t.with = -1;
            return;
        }
        t.by = -1;
        if (m.place == BellPlace.Bell || AtTheRopes(m.at)) t.state = ThingIs.InBell;
        else if (barrel.state == BarrelIs.Hanging && (barrel.At(Bell, now) - m.at).magnitude < AirBarrel.Near) t.state = ThingIs.InBarrel;
        else t.state = ThingIs.Lying;
    }

    public bool Catches(int id)
    {
        var m = Man(id);
        if (!barrel.CanCatch(m.place == BellPlace.Bell ? Bell + new Vector3(0f, -0.2f, 0.3f) : m.at, Bell, now)) return false;
        barrel.Catch(id);
        return true;
    }

    public void Frees(int id)
    {
        if (barrel.by == id) barrel.LetGo();
    }

    void LetsAllGo(BellMan m)
    {
        Leaves(m.id);
        Frees(m.id);
        m.left = BellHold.Nothing;
        m.right = BellHold.Nothing;
    }

    public float Load(int id)
    {
        int i = ThingBy(id);
        return i < 0 ? 0f : things[i].Each;
    }

    public float Goods()
    {
        float all = 0f;
        foreach (var t in things) if (t.state == ThingIs.InBell) all += t.weight;
        return all;
    }

    public float Weight => BellRope.Weight(rim, air.Room(rim), Goods());

    public void Step(float dt)
    {
        now += dt;
        float push = 0f, brace = 0f, line = 0f;
        bool lifted = false;
        int breathing = 0, back = 0;
        foreach (var m in crew)
        {
            if (m.place == BellPlace.Bell) breathing++;
            if (m.place != BellPlace.Deck) continue;
            if (m.Has(BellHold.Bar)) push += Mathf.Abs(m.push);
            if (m.Has(BellHold.Bar)) back++;
            if (m.Has(BellHold.Brake)) lifted = true;
            if (m.Has(BellHold.Brace)) brace += m.push;
            if (m.Has(BellHold.BarrelLine)) line -= m.push;
        }
        yard = Mathf.Clamp(yard - BraceHauls * brace * dt, YardIn, YardOut);
        float weight = Weight;
        rope.Step(dt, slack > 0.3f ? 0.05f : weight, push, back, lifted, rim > 1f ? BellSea.Swell(now) : -1f);
        Hangs(dt);
        air.Step(dt, rim, tip, breathing);
        if (rim < -0.3f) air.Fresh();
        Barrels(dt, Mathf.Clamp(line, -1f, 1f));
        Bodies(dt);
        Things(dt);
        cord.Step(dt);
        float nearest = 99f;
        foreach (var m in crew) if (m.place == BellPlace.Water) nearest = Mathf.Min(nearest, (m.at - lamp.at).magnitude);
        if (lamp.Step(dt, now, Bell, rim, things[2].at, things[2].state != ThingIs.Lying, nearest) && !rope.parted) cord.Pull(CordEnd.Nobody);
    }

    public float OverWall(float depth, float wide) => BellSea.Wall(depth) - (side - wide);

    void Hangs(float dt)
    {
        float was = rim, free = rope.paid - HangsAt - BellSea.Lift(now) - BellSea.Roll(now) * (ShipSide - side) * 0.5f;
        strain = 0f;
        if (rope.parted)
        {
            free = rim + Sinks * dt;
            rope.paid = free + HangsAt;
        }
        float next = free;
        if (next > rim)
        {
            for (float d = rim; d < next; d += 0.05f)
            {
                if (OverWall(d + 0.05f, BellAir.RimWide) <= Overlaps && d < BellSea.Floor - 0.1f) continue;
                next = d;
                break;
            }
        }
        else if (OverWall(next - BellAir.High, BellAir.TopWide) > Overlaps && rim > BellAir.High)
        {
            next = rim;
            strain = Mathf.Max(0f, rim - free);
            if (rope.going < 0f)
            {
                rope.paid -= rope.going * dt;
                rope.going = 0f;
            }
            rope.wear[(int)(rope.paid / BellRope.WearEvery)] += StrainWears * dt;
        }
        rim = next;
        slack = Mathf.Max(0f, free - rim);
        sinking = (rim - was) / dt;
        
        side += (yard - side) * Mathf.Min(1f, Follows * dt);
        float most = -99f;
        for (int k = 0; k <= 4; k++) most = Mathf.Max(most, BellSea.Wall(rim - 0.12f - (BellAir.High - 0.12f) * k / 4f) + Mathf.Lerp(BellAir.RimWide, BellAir.TopWide, k / 4f));
        if (rim > 0.5f && rim < BellSea.Floor - 0.2f && side < most - Overlaps) side = most - Overlaps;
        float leans = Mathf.Min(MostTip, slack * TipsBySlack) + (strain > 0f ? 0.18f : 0f);
        tip = Mathf.MoveTowards(tip, leans, dt * 0.35f);
    }

    void Barrels(float dt, float line)
    {
        bool tips = false;
        if (barrel.by >= 0)
        {
            var m = Man(barrel.by);
            tips = m.up;
            if (m.place == BellPlace.Deck || (m.at - barrel.At(Bell, now)).magnitude > 3f) barrel.LetGo();
        }
        barrel.Step(dt, line, tips, rim, air);
    }

    void Bodies(float dt)
    {
        foreach (var m in crew)
        {
            m.body.Step(dt, InAir(m), m.place == BellPlace.Bell ? air.Foul : 0f, Load(m.id), m.place == BellPlace.Bell ? sinking : 0f);
            if (!m.body.Swooned && !(rope.parted && m.place == BellPlace.Bell)) continue;
            LetsAllGo(m);
            m.place = BellPlace.Deck;
            m.at = new Vector3(3.5f, DeckHigh, 8.2f);
            m.woke++;
            m.body.Woken();
        }
    }

    void Things(float dt)
    {
        bool all = true;
        foreach (var t in things)
        {
            if (t.state == ThingIs.Carried) t.at = Man(t.by).at + new Vector3(0f, -0.4f, 0f);
            else if (t.state == ThingIs.InBell) t.at = Bell;
            else if (t.state == ThingIs.InBarrel) t.at = barrel.At(Bell, now);
            else if (t.state == ThingIs.Lying) t.at = Falls(t.at, dt);
            if (t.state == ThingIs.InBell && rim < -0.9f) t.state = ThingIs.OnDeck;
            if (t.state == ThingIs.InBarrel && barrel.depth < -1.5f) t.state = ThingIs.OnDeck;
            if (t.state == ThingIs.InBell && rope.parted) t.state = ThingIs.Lost;
            all &= t.state == ThingIs.OnDeck || t.state == ThingIs.Lost;
        }
        if (all || rope.parted) ended = true;
    }

    static Vector3 Falls(Vector3 p, float dt)
    {
        float depth = -p.y;
        if (depth > BellSea.Floor - 0.3f || BellSea.Wall(depth + 0.35f) > p.z) return p;
        return new Vector3(p.x, p.y - 0.9f * dt, p.z);
    }
}
