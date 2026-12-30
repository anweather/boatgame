using System.Collections.Generic;
using UnityEngine;

// What lies along the ways over the sea (-sea-on-the-way; SeaLaidNear), drawn beside what lies half way (SeaRockDrawn): its rocks with the white water round them, bare or with their seals, its masts and the fishers at anchor by night. At most one is made a frame, seals are drawn from SealsTo, no hand takes anything from it, and a crew that hurries slows before its stone as before land (SeaDangers). The surf on a rock and the birds on it are heard, by night too; a hand raised near a fisher, or a voice, is a hail: the fisher calls back and lifts the lamp, and turns to a crew that comes near.
public sealed partial class HalfWayShown
{
    const int LaidFrom = 100;
    const float RockMargin = 5f, LampBright = 1.6f, EyesUp = 1.6f;

    readonly List<(Vector3 at, bool raised, float voice)> hailing = new();
    readonly FisherLamps lamps = new();

    sealed class OnWay
    {
        public SeaRockDrawn main;
        public FisherDrawn fisher;
        public readonly SeaRockDrawn[] down = new SeaRockDrawn[SealsAt.Count], up = new SeaRockDrawn[SealsAt.Count];
        public SeaLaidNear.Made made;
        public bool stands;

        public void Gone()
        {
            fisher?.Gone();
            main?.Gone();
            foreach (var s in down) s?.Gone();
            foreach (var s in up) s?.Gone();
        }
    }

    void OnTheWay(SomebodyKnows knows, Vector3 eye, Vector2 here)
    {
        knows.OnTheWay.Look(here);
        Hailing();
        float hour = theSky.Here ? theSky.HourAt(GameClock.World, Flat(eye)) : 12f;
        bool madeOne = false;
        foreach (var m in knows.OnTheWay.Things)
        {
            float away = World.Distance(here, m.at), from = m.fisher ? SeaLaidNear.FisherFrom : SeaLaidNear.ShownFrom;
            int key = LaidFrom + m.laid;
            bool known = shown.TryGetValue(key, out var s);
            if (away > (known ? from + 250f : from) || !known && madeOne) continue;
            if (!known)
            {
                shown[key] = s = Laid(m, knows);
                madeOne = true;
            }
            gone.Remove(key);
            if (m.fisher) Fisher(s, eye, away, hour);
            else
            {
                Show(s, knows, eye, away);
                Stands(s, knows.Isles.seed, eye, away);
            }
        }
    }

    Shown Laid(ThingMet m, SomebodyKnows knows)
    {
        var s = new Shown { of = m, own = LaidLook.OwnOf(m.laid), root = new GameObject("On the way: " + HalfWay.Things[m.thing]).transform, laidAs = new OnWay { made = knows.OnTheWay.ShapesOf(m) } };
        s.root.SetParent(transform, false);
        var (made, on) = (s.laidAs.made, s.laidAs);
        if (made.rock != null) on.main = new SeaRockDrawn(s.root, made.rock, made.foam, m.turn);
        if (made.mast != null) on.main = new SeaRockDrawn(s.root, made.mast, "The mast");
        if (made.fisher != null) on.fisher = new FisherDrawn((on.main = new SeaRockDrawn(s.root, made.fisher, "A fisher at anchor")).root, on.main.look, made.near, made.far);
        if (made.under != null) s.whole = KitDrawn.Draw(s.root, "The ship", made.under, true);
        for (int k = 0; made.down != null && k < SealsAt.Count; k++)
        {
            on.down[k] = new SeaRockDrawn(s.root, made.down[k], "A seal lying");
            on.up[k] = new SeaRockDrawn(s.root, made.up[k], "A seal looking");
            (s.down[k], s.up[k]) = (on.down[k].root, on.up[k].root);
        }
        return s;
    }

    void Company(Shown s, int seed, Vector3 at, double now, float away)
    {
        if (s.laidAs?.made.rock is not { } rock) gulls.Keep(seed, at, now, away, What(s) == HalfWay.Mast ? 4f : 0f);
        else gulls.Keep(seed, at, now, away, rock.top * 0.8f, s.laidAs.made.stands, s.root.rotation, s.laidAs.made.stands.Count > 0 ? NearestBoat(at) : 0f);
    }

    void Stands(Shown s, int seed, Vector3 eye, float away)
    {
        var on = s.laidAs;
        double now = GameClock.World;
        on.main?.Show(theSea, away, now);
        if (on.made.reach > 0f) SeaDangers.Put(s, new SeaDangers.Danger(SeaDangers.Kind.Rock, Flat(s.root.position), on.made.reach + RockMargin, double.PositiveInfinity));
        if (on.made.rock == null || away > AfloatHeard.RockTo) return;
        double from = s.rockHeardTo;
        s.rockHeardTo = now;
        if (now - from > 0.5) return;
        float waves = theSea.InScene != null ? theSea.InScene.Waves.SignificantHeight : 0f;
        AfloatHeard.Rock(seed + s.of.laid * 977, s.root.position, on.made.rock.top, waves, s.of.birds, from, now, heard);
        HeardHere.Play(heard, Vector3.zero, eye);
    }

    void Hailing()
    {
        hailing.Clear();
        var voices = Shared.SeaLion.loud;
        if (Crews.Here is { } me) hailing.Add((me.transform.position, me.HandRaised, voices?.Invoke(Shared.Me) ?? 0f));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) hailing.Add((c.Feet, c.HandRaised, voices?.Invoke(c.Who) ?? 0f));
    }

    static float PixelWide() => Camera.main is { } cam ? 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight) : 0.001f;

    void Fisher(Shown s, Vector3 eye, float away, float hour)
    {
        var on = s.laidAs;
        bool isOut = FisherAtNight.Out(hour);
        if (isOut != on.stands && (away > FisherAtNight.NoPop || s.heardTo == double.PositiveInfinity)) on.stands = isOut;
        s.heardTo = 0.0;
        s.root.gameObject.SetActive(on.stands);
        if (!on.stands) return;
        double now = GameClock.World;
        var flat = World.InScene(World.Near(s.of.at, World.Of(new Vector2(eye.x, eye.z))));
        var at = new Vector3(flat.x, theSea.Here ? theSea.Level : 0f, flat.y);
        float turn = FisherAtNight.Turn(s.of.laid, s.of.turn, now);
        if (theSea.Here) Lie(s.root, at, turn, 1.4f);
        else s.root.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
        float nearest = float.PositiveInfinity;
        var crew = eye;
        foreach (var (place, raised, voice) in hailing)
        {
            float metres = Flat(place - s.root.position).magnitude;
            if (metres < nearest) (nearest, crew) = (metres, place + Vector3.up * EyesUp);
            if (FisherAtNight.Hailed(metres, raised, voice) && FisherAtNight.Answers(now, now, s.answered))
            {
                s.answered = now;
                HeardHere.Play(new HeardThing { name = HeardHere.FisherCalls, at = s.root.position + Vector3.up, loud = 1f, pitch = 0.94f + 0.12f * Uneven.Of(s.of.laid, 1, 1), late = FisherAtNight.AnswersAfter }, eye);
            }
        }
        on.main.Show(theSea, away, now);
        on.fisher.Show(s.root.InverseTransformPoint(crew), Mathf.Min(away, nearest), now, now - s.answered, 0f, PixelWide());
        var lamp = s.root.TransformPoint(SeatedAt.LampAt + Vector3.up * (SeatedAt.LiftsBy * FisherAtNight.Lifted(now - s.answered)));
        float lit = FisherAtNight.Lit(hour, away) * CitiesHeard.LampsLit(hour);
        on.main.Lamp(lamp, LampBright * lit);
        lamps.Draw(lamp, eye, lit * LightsOverSea.Seen(eye, lamp));
    }
}
