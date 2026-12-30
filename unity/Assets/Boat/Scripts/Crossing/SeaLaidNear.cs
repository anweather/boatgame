using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What lies on the way near the eye (SeaLaid), looked for every LooksEvery seconds on a low worker and handed over when it is done, as things that lie as those half way do (ThingMet, whose number is laid) and are used already: nothing on the way is taken, so none of it is told, sent or saved. The shapes of the Shapes different rocks and their seals are made on the worker too, once each, before a thing that wears them is handed over (Made).
public sealed class SeaLaidNear
{
    public const float LooksEvery = 2f, ShownFrom = 1500f, LetGoPast = 1750f, SealsTo = 600f;
    public const int Shapes = 4, OwnFrom = 100;

    public readonly struct Made
    {
        public readonly KitMesh whole;
        public readonly KitMesh[] down, up;

        public Made(KitMesh whole, KitMesh[] down, KitMesh[] up)
        {
            this.whole = whole;
            this.down = down;
            this.up = up;
        }
    }

    readonly KnownIsles isles;
    readonly WindBelts belts;
    readonly Dictionary<int, Made> made = new();
    readonly List<SeaOnTheWay.Laid> found = new();
    readonly Dictionary<int, ThingMet> known = new();
    SeaLaid laid;
    Task<List<ThingMet>> looking;
    float next;

    public List<ThingMet> Things { get; private set; } = new();

    public SeaLaidNear(KnownIsles isles, WindBelts belts)
    {
        this.isles = isles;
        this.belts = belts;
    }

    public static int ShapeOf(int number) => number % Shapes;

    public static int OwnOf(int number) => OwnFrom + 16 * ShapeOf(number);

    public Made ShapesOf(ThingMet m)
    {
        lock (made) return made[KeyOf(m)];
    }

    static int KeyOf(ThingMet m) => m.thing * Shapes + ShapeOf(m.laid) + (m.bare ? 1000 : 0);

    public void Look(Vector2 at)
    {
        if (looking != null)
        {
            if (!looking.IsCompleted) return;
            if (looking.IsFaulted) Debug.LogException(looking.Exception);
            else Things = looking.Result;
            looking = null;
        }
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        looking = LowWork.Run(() => Near(at));
    }

    public List<ThingMet> Near(Vector2 at)
    {
        laid ??= SeaLaid.Of(isles, isles.Lanes(), belts);
        laid.Near(at, LetGoPast, found);
        var things = new List<ThingMet>();
        foreach (var l in found)
        {
            if (!laid.Stands(l)) continue;
            if (!known.TryGetValue(l.number, out var m)) known[l.number] = m = Of(l);
            Make(m);
            things.Add(m);
        }
        return things;
    }

    static ThingMet Of(SeaOnTheWay.Laid l) => new()
    {
        thing = Array.IndexOf(HalfWay.Things, l.what switch { LaidThing.Gulls => HalfWay.Gulls, LaidThing.Mast => HalfWay.Mast, _ => HalfWay.Seals }),
        stage = ThingMet.Used,
        laid = l.number,
        bare = l.what == LaidThing.Rock,
        birds = l.birds,
        at = l.at,
        turn = l.turn,
    };

    void Make(ThingMet m)
    {
        int key = KeyOf(m);
        lock (made)
            if (made.ContainsKey(key)) return;
        int own = isles.seed + OwnOf(m.laid);
        string what = HalfWay.Things[m.thing];
        KitMesh whole = what == HalfWay.Seals ? KitMesh.Of(HalfWayShapes.Rock(own)) : what == HalfWay.Mast ? KitMesh.Of(HalfWayShapes.Wreck(own)) : null;
        KitMesh[] down = null, up = null;
        if (what == HalfWay.Seals && !m.bare)
        {
            (down, up) = (new KitMesh[SealsAt.Count], new KitMesh[SealsAt.Count]);
            for (int k = 0; k < SealsAt.Count; k++) (down[k], up[k]) = (KitMesh.Of(HalfWayShapes.Seal(own + k, 0.1f)), KitMesh.Of(HalfWayShapes.Seal(own + k, 1f)));
        }
        lock (made) made[key] = new Made(whole, down, up);
    }
}
