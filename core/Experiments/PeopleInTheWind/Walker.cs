using System;
using System.Collections.Generic;
using UnityEngine;

// A simple sailor played through the great storm, half a second at a time, on the game's own gusts (WindGusts): they walk a way laid for them (legs, each with when it may begin and how fast), take the lowest stance the wind asks for (one who does not heed keeps running, no lower than a lean, until the first fall teaches them), lie down thirty seconds when knocked off their feet (KnockedDown), tumble as far as the wind carries them, and are taken if it carries them TakenAfter metres in one go or into the sea: then they wake on the beach when it is over (D24: nobody dies). Log is what happened, in the order it did.
public sealed class WalkerLeg
{
    public string words, doing;
    public Vector2[] way;
    public float from, speed, waits;
}

public struct WalkerMinute
{
    public float at, wind;
    public WindStance stance;
    public Vector2 where;
    public string words;
    public bool big;
}

public sealed class Walker
{
    public const float Dt = 0.5f, TakenAfter = 60f, WadesTo = 0.5f, LeanFollows = 1.5f, StaysLow = 4f, Walks = 3.2f, Runs = 5.6f;

    public readonly string name;
    public readonly HomeInTheStorm storm;
    public readonly bool heeds;
    public readonly List<WalkerLeg> legs;
    public readonly List<WalkerMinute> log = new();
    public readonly List<(float at, Vector2 where, bool down, WindStance stance, float wind)> trail = new();
    readonly WindGusts gusts = new();
    readonly SailorInWind body;
    Vector2 at;
    WindStance stance;
    float along, waited, down, speed, thrown, leaned = -1f, lowUntil;
    int leg;

    public bool Taken { get; private set; }

    public int Falls { get; private set; }

    public float Farthest { get; private set; }

    public float ArrivedAt { get; private set; } = float.PositiveInfinity;

    public Walker(string name, HomeInTheStorm storm, bool heeds, List<WalkerLeg> legs)
    {
        this.name = name;
        this.storm = storm;
        this.heeds = heeds;
        this.legs = legs;
        body = storm.home.sailor;
        at = legs[0].way[0];
    }

    public Walker Play(float from, float to)
    {
        for (float t = from; t <= to && !Taken; t += Dt) Tick(t);
        return this;
    }

    void Say(float t, float wind, string words, bool big = true) => log.Add(new WalkerMinute { at = t, wind = wind, stance = stance, where = at, words = words, big = big });

    public static float Length(Vector2[] way)
    {
        float sum = 0f;
        for (int k = 1; k < way.Length; k++) sum += (way[k] - way[k - 1]).magnitude;
        return sum;
    }

    WindStance Lowest(WindOnSailor w)
    {
        for (var s = WindStance.Upright; s < WindStance.Flat; s++)
        {
            w.stance = s;
            var held = w;
            held.steady = held.lull = held.gust;
            if (body.Says(w).KeepsFeet && body.Says(held).KeepsFeet) return s;
        }
        return WindStance.Flat;
    }

    void Tick(float t)
    {
        gusts.Set(storm.hours.seed, storm.hours.Weather(t));
        float local = t - storm.hours.Later(at);
        var m = storm.hours.At(local);
        float share = storm.home.ShareAt(storm.Felt(local, m.way), at), wave = gusts.At(new Vector3(at.x, 0f, at.y), m.gusts);
        float feels = m.speed * share * wave;
        leaned = leaned < 0f ? feels : Mathf.Lerp(leaned, feels, Dt / LeanFollows);
        var worst = storm.home.On(at, m.way, share, m, storm.hours.Wet(local), stance);
        var now = worst;
        now.steady = leaned;
        now.gust = Mathf.Max(leaned, feels);
        now.lull = Mathf.Min(leaned, feels);
        trail.Add((t, at, down > 0f, stance, feels));
        if (down > 0f)
        {
            Lie(t, now, feels, m.way);
            return;
        }
        var wants = Lowest(worst);
        if (!heeds && Falls == 0 && wants > WindStance.Leaning) wants = WindStance.Leaning;
        if (leg >= legs.Count && wants < WindStance.Crouching && m.storm > 0.1f) wants = WindStance.Crouching;
        if (wants > stance) lowUntil = t + StaysLow;
        if (wants > stance || wants < stance && t >= lowUntil)
        {
            stance = wants;
            now.stance = stance;
            Say(t, feels, stance switch
            {
                WindStance.Upright => "upright again",
                WindStance.Leaning => "leans into it",
                WindStance.Crouching => "goes down on their heels",
                WindStance.Crawling => "down on hands and knees",
                _ => "flat on the ground",
            }, false);
        }
        now.stance = stance;
        var said = body.Says(now);
        if (said.does is WindDoes.LosesFeet or WindDoes.Carried)
        {
            Falls++;
            down = KnockedDown.ComesToAfter;
            speed = thrown = 0f;
            Say(t, feels, said.does == WindDoes.Carried ? "blown off their feet" : "knocked down");
            return;
        }
        if (said.does == WindDoes.Pushed) at += m.way * (Mathf.Min(said.speed, 1f) * Dt);
        Go(t, feels, said.pace);
    }

    void Lie(float t, WindOnSailor now, float feels, Vector2 way)
    {
        down -= Dt;
        now.gust = feels;
        float was = speed;
        speed = body.Tumbles(speed, now, Dt);
        at += way * (speed * Dt);
        thrown += speed * Dt;
        Farthest = Mathf.Max(Farthest, thrown);
        bool sea = storm.home.Ground(at) + WadesTo <= Mathf.Max(0f, storm.SeaAt(t));
        if (sea || thrown >= TakenAfter)
        {
            Taken = true;
            Say(t, feels, sea ? $"into the sea after {thrown:0} m: the dark; wakes on the beach" : $"carried {thrown:0} m and still going: the dark; wakes on the beach");
            return;
        }
        if (was > 0f && speed <= 0f) Say(t, feels, $"fetches up {thrown:0} m on");
        if (down > 0f) return;
        if (speed > 0f)
        {
            down = Dt;
            return;
        }
        thrown = 0f;
        stance = WindStance.Flat;
        Say(t, feels, "comes to");
    }

    void Go(float t, float feels, float pace)
    {
        if (leg >= legs.Count) return;
        var l = legs[leg];
        if (t < l.from) return;
        if (along == 0f && waited == 0f) Say(t, feels, l.doing);
        waited += Dt;
        if (waited <= l.waits) return;
        float whole = Length(l.way);
        var target = HomeVillageRuin.Along(l.way, Mathf.Min(1f, (along + 2f) / Mathf.Max(0.01f, whole)));
        float step = (stance == WindStance.Upright ? l.speed : Mathf.Min(l.speed, Walks)) * pace * Dt;
        var toward = target - at;
        float off = (HomeVillageRuin.Along(l.way, along / Mathf.Max(0.01f, whole)) - at).magnitude;
        at += toward.magnitude > 1e-3f ? toward.normalized * Mathf.Min(step, toward.magnitude) : Vector2.zero;
        if (off < 4f) along += step;
        if (along < whole || (l.way[^1] - at).magnitude > 2.5f) return;
        Say(t, feels, l.words);
        ArrivedAt = t;
        along = waited = 0f;
        leg++;
    }
}
