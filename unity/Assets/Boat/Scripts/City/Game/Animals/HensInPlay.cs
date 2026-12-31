using System.Collections.Generic;
using UnityEngine;

// The hens out in the dark in play (-first-evening, off), beside the village's other animals (BeastsDrawn): hands HensOut who is where and how fast, and every light one can carry that burns (a torch, a lidded lamp, the camp's lamp), who holds one or that it stands; the machine that keeps the world decides and tells what changed, and again every few seconds for whoever comes late; a hand's taking and letting go comes to it as for every animal of the village. One day's animals follow another at midnight, so where the hens are is kept here between them.
public sealed class HensInPlay
{
    public const float TellsAgainEvery = 3f, PaceOver = 0.5f;

    readonly VillageBeasts home;
    readonly List<HenLight> lights = new();
    readonly Dictionary<int, (Vector3 at, float pace, double when)> paces = new();
    readonly System.Action<string> hears;
    string told;
    float nextTell;
    double creaked = double.NaN, fell = double.NaN;

    public HensInPlay(VillageBeasts home)
    {
        this.home = home;
        HensKept.Now.Becomes(Shared.Me, Shared.Keeper);
        home.EveningTold(HensKept.Now.said);
        home.mayOpen = (day, hour, world) => WhoseEvening.May(EveningOf.Hens, day, hour, world);
        Shared.Hens.told = hears = text => told = text;
    }

    public void Dispose()
    {
        if (Shared.Hens.told == hears) Shared.Hens.told = null;
    }

    public bool Hand(int which, int who, bool take, Vector2 at, double world)
    {
        int hen = home.HenOf(which);
        if (hen < 0) return false;
        if (!Shared.Keeper) return true;
        if (take ? home.HensOut.Takes(hen, who, home.FeetOf(who) ?? at, world) : home.HensOut.LetsGo(hen, who, at, world)) nextTell = 0f;
        return true;
    }

    public void Step(double world, float t, List<BeastCrew> crew)
    {
        if (HensKept.Now.Becomes(Shared.Me, Shared.Keeper) && !Shared.Keeper) home.EveningTold(HensKept.Now.said);
        Hears(world);
        Paced(world, crew);
        Lit(world);
        if (home.EveningSteps(world, t, crew, lights, Shared.Keeper)) nextTell = 0f;
        var kept = HensKept.Now.said = home.HensOut.said;
        Pole(world, kept);
        if (!Shared.Keeper || !Shared.Joined || !Shared.Together || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsAgainEvery);
        Shared.Send.HensText(kept.Text);
    }

    void Hears(double world)
    {
        if (HensKept.Now.loaded is { } save)
        {
            home.EveningOpens(HensOutSaid.Read(save), world);
            HensKept.Now.loaded = null;
        }
        if (told != null && !Shared.Keeper) home.EveningTold(HensOutSaid.Read(told));
        told = null;
    }

    float Pace(int key, Vector3 at, double world)
    {
        if (!paces.TryGetValue(key, out var was) || world - was.when is < 0.0 or > 2.0) was = (at, 0f, world);
        float dt = (float)(world - was.when), moved = new Vector2(at.x - was.at.x, at.z - was.at.z).magnitude;
        float pace = dt <= 0f ? was.pace : Mathf.Lerp(was.pace, moved / dt, 1f - Mathf.Exp(-dt / (PaceOver * 0.5f)));
        paces[key] = (at, pace, world);
        return pace;
    }

    void Paced(double world, List<BeastCrew> crew)
    {
        for (int k = 0; k < crew.Count; k++)
        {
            var c = crew[k];
            c.pace = Pace(-1 - c.who, c.feet, world);
            crew[k] = c;
        }
    }

    void Lit(double world)
    {
        lights.Clear();
        foreach (var torch in Torch.All)
            if (torch != null && torch.Burning) Shines(torch.Thing, torch.Head, world);
        foreach (var lamp in LidLamp.All)
            if (lamp != null && lamp.Shows) Shines(lamp.Thing, lamp.FlameAt, world);
        if (LooseThings.Instance is not { } things) return;
        foreach (var x in things.All)
            if (x != null && x.IsLamp && x.State != LooseState.Used) Shines(x, x.transform.position, world);
    }

    void Shines(Loose thing, Vector3 at, double world)
    {
        if (thing == null) return;
        lights.Add(new HenLight { at = new Vector2(at.x, at.z), reach = HensOut.ShineReach, pace = Pace(thing.Id, at, world), loose = thing.State != LooseState.Used });
    }

    void Pole(double world, HensOutSaid kept)
    {
        double since = kept.since;
        if (kept.evening == HensEvening.Creaks && creaked != since)
        {
            creaked = since;
            Heard(HeardHere.Mast, 0.5f, 1.5f);
        }
        if (kept.evening != HensEvening.Out || fell == since) return;
        fell = since;
        if (world - since < HensOut.CreaksFor + 3f) Heard(HeardHere.Settles, 1f, 1.1f);
    }

    void Heard(string name, float loud, float pitch)
    {
        if (Camera.main is { } cam) HeardHere.Play(new HeardThing { name = name, at = home.PoleAt, loud = loud, pitch = pitch }, cam.transform.position);
    }
}
