using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What lies on the way near the eye (SeaLaid), looked for every LooksEvery seconds on a low worker and handed over when it is done, as things that lie as those half way do (ThingMet, whose number is laid) and are used already: nothing on the way is taken, so none of it is told, sent or saved. Every rock is its own (SeaRockOf), made on the worker before it is handed over and forgotten when it is far; so is every fisher; seals and masts have Shapes of each. Passes says which rock with a name a crew comes by on its way to a shore somebody tells it of.
public sealed class SeaLaidNear
{
    public const float LooksEvery = 2f, ShownFrom = 1500f, LetGoPast = 1750f, FisherFrom = FisherAtNight.SeenFrom, SealsTo = 600f;

    public sealed class Made
    {
        public SeaRockMade rock;
        public (SeaRockFoam.Corner[] corners, int[] tris)[] foam;
        public List<Vector3> stands;
        public List<Vector3> perches;
        public CliffPiece.Part mast, fisher;
        public FisherBody near, far;
        public CliffPiece.Part[] down, up;
        public KitMesh under;
        public float reach;
    }

    readonly KnownIsles isles;
    readonly WindBelts belts;
    readonly Dictionary<int, Made> made = new();
    readonly List<SeaOnTheWay.Laid> found = new();
    readonly Dictionary<int, ThingMet> known = new();
    SeaLaid laid;
    Task<List<ThingMet>> looking;
    float next;
    byte[] kept;
    SeaFolk folk;

    public List<ThingMet> Things { get; private set; } = new();

    public SeaLaidNear(KnownIsles isles, WindBelts belts)
    {
        this.isles = isles;
        this.belts = belts;
    }

    public Made ShapesOf(ThingMet m)
    {
        lock (made) return made[KeyOf(m)];
    }

    static bool Stone(ThingMet m) => HalfWay.Things[m.thing] == HalfWay.Seals;

    static int KeyOf(ThingMet m) => Stone(m) || m.fisher ? m.laid : -1 - (m.thing * LaidLook.Shapes + LaidLook.ShapeOf(m.laid));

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
        kept ??= Resources.Load<TextAsset>(SeaFolk.File).bytes;
        looking = LowWork.Run(() => Near(at));
    }

    public List<ThingMet> Near(Vector2 at, byte[] people = null)
    {
        kept ??= people;
        Laid().Near(at, FisherFrom, found);
        var things = new List<ThingMet>();
        foreach (var l in found)
        {
            if (l.what != LaidThing.Fisher && World.Distance(l.at, at) > LetGoPast || !laid.Stands(l)) continue;
            if (!known.TryGetValue(l.number, out var m)) known[l.number] = m = LaidLook.Of(l);
            Make(m);
            things.Add(m);
        }
        LetGo(things);
        return things;
    }

    void Make(ThingMet m)
    {
        int key = KeyOf(m);
        lock (made)
            if (made.ContainsKey(key)) return;
        int own = isles.seed + LaidLook.OwnOf(m.laid);
        string what = HalfWay.Things[m.thing];
        var one = new Made();
        if (Stone(m))
        {
            var of = SeaRockOf.At(isles.seed, m.laid, m.at, m.bare ? m.arch ? LaidThing.Arch : LaidThing.Rock : LaidThing.Seals, m.birds);
            one.rock = new SeaRockMade(of.form, of.stone, of.own, m.bare);
            one.foam = SeaRockFoam.Sheets(one.rock.foot, of.form == SeaRockForm.Shelf);
            one.stands = of.form == SeaRockForm.Shelf ? one.rock.foot.Perches(SeaBirds.OnAShelf) : m.bare && m.birds ? one.rock.foot.Perches(SeaBirds.OnARock) : new List<Vector3>();
            one.reach = one.rock.wide * 1.2f;
            if (!m.bare)
            {
                one.perches = one.rock.foot.Perches(SealsAt.Count);
                (one.down, one.up) = Seals(own);
            }
        }
        else if (m.fisher)
        {
            one.fisher = SeaThings.Fisher(own);
            lock (made) folk ??= new SeaFolk(kept);
            (one.near, one.far) = (new FisherBody(folk, isles.seed + m.laid, true), new FisherBody(folk, isles.seed + m.laid, false));
        }
        else if (what == HalfWay.Mast)
        {
            one.mast = SeaThings.Mast(own);
            one.under = SeaThings.Under(KitMesh.Of(HalfWayShapes.Wreck(own)), SeaThings.MastFrom);
            one.reach = SeaOnTheWay.RockHalf;
        }
        lock (made) made[key] = one;
    }

    readonly Dictionary<int, (CliffPiece.Part[], CliffPiece.Part[])> seals = new();

    (CliffPiece.Part[] down, CliffPiece.Part[] up) Seals(int own)
    {
        if (seals.TryGetValue(own, out var known)) return known;
        var (down, up) = (new CliffPiece.Part[SealsAt.Count], new CliffPiece.Part[SealsAt.Count]);
        for (int k = 0; k < SealsAt.Count; k++) (down[k], up[k]) = (SeaThings.Seal(own + k, false), SeaThings.Seal(own + k, true));
        return seals[own] = (down, up);
    }

    void LetGo(List<ThingMet> things)
    {
        var kept = new HashSet<int>();
        foreach (var m in things) kept.Add(KeyOf(m));
        lock (made)
            foreach (int key in new List<int>(made.Keys))
                if (key >= 0 && !kept.Contains(key)) made.Remove(key);
    }

    readonly Dictionary<int, string> passes = new();
    readonly HashSet<int> asked = new();

    public string Passes(ShoreTold told)
    {
        lock (passes)
        {
            if (passes.TryGetValue(told.number, out string says)) return says;
            if (!asked.Add(told.number)) return null;
        }
        Vector2 from = told.at, to = told.toward;
        LowWork.Run(() =>
        {
            string says = Passed(from, to);
            lock (passes) passes[told.number] = says;
            return says;
        });
        return null;
    }

    public string Passed(Vector2 from, Vector2 to)
    {
        var all = Laid();
        float whole = World.Distance(from, to);
        var way = World.Offset(from, to) / Mathf.Max(whole, 1f);
        foreach (var (l, s, off) in all.Along(from, way, whole, PassesWithin))
        {
            var rock = SeaRockOf.Of(isles.seed, l);
            if (l.what is not (LaidThing.Rock or LaidThing.Arch) || !rock.Tall || !all.Stands(l)) continue;
            return SeaRockOf.Passed(SeaRockOf.Named(isles.seed, rock.form, l.number), off < 0f, l.what == LaidThing.Arch);
        }
        return null;
    }

    const float PassesWithin = 260f;

    readonly object laying = new();

    SeaLaid Laid()
    {
        lock (laying) return laid ??= SeaLaid.Of(isles, isles.Lanes(), belts);
    }
}
