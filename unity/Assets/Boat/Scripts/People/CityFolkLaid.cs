using System.Collections.Generic;
using UnityEngine;

// A great city's people at one moment put into as few draws as they need (#607), all sums of CityFolkDrawn: everybody at their act (FolkNow) as one of the figures by how near they are, all outfits in one mesh (CrowdTogether people), the nearest few, whose faces move, in one of their own (nearest), the rain cloaks in a third (cloaks), and what is held and worked at in a fourth (HeldTogether things). Who comes, goes or changes to the farthest figure is drawn in a part of the screen's dither (bands, CityFolkDrawn.Band). The nearest throw the shade of the figure after theirs. An outfit is drawn once it has been handed over (Ready), a cloak once it is laid (Draped).
public sealed class CityFolkLaid
{
    public const float ThingsTo = 45f;
    public const int Hooded = 1, Bare = 2;

    readonly CityPacked packed;
    readonly int[,] figures;
    readonly int[,] nearer;
    readonly int[,] sheets;
    readonly CloakBake[] drapes;
    readonly Dictionary<(PersonThing thing, bool far), int> held = new();
    readonly Dictionary<WorkStand, int> stands = new();
    readonly Dictionary<int, FolkFace> faces = new();
    readonly Dictionary<int, FolkLevel> levels = new(), before = new();
    readonly List<int> gone = new();
    double world;
    bool shades;
    CrowdSight sight;

    public readonly CrowdTogether people = new(), nearest = new(), cloaks = new();
    public readonly HeldTogether things = new();
    public readonly List<(Vector3 at, float metres)> lamps = new();
    public int near, middle, less, far;

    public CityFolkLaid(CityPacked packed)
    {
        this.packed = packed;
        int n = packed.outfits.Length;
        (figures, nearer, sheets, drapes) = (new int[n, CityWardrobe.Levels], new int[n, 1], new int[n, 2], new CloakBake[n]);
        for (int o = 0; o < n; o++)
        {
            for (int l = 0; l < CityWardrobe.Levels; l++) figures[o, l] = -1;
            (nearer[o, 0], sheets[o, 0], sheets[o, 1]) = (-1, -1, -1);
        }
    }

    public bool Has(int outfit) => figures[outfit, 0] >= 0;

    public bool Cloaked(int outfit) => sheets[outfit, 0] >= 0;

    public void Ready(int outfit)
    {
        var o = packed.outfits[outfit];
        for (int l = 0; l < CityWardrobe.Levels; l++)
        {
            var under = l < o.under.Length ? o.under[l] : new int[0][];
            figures[outfit, l] = people.Add(CrowdShape.Of(o.meshes[l], o.painted[l], o.bones[l], o.seated[l], null, under));
            if (l == (int)FolkLevel.Near) nearer[outfit, 0] = nearest.Add(CrowdShape.Of(o.meshes[l], o.painted[l], o.bones[l], o.seated[l], o.faces, under));
        }
    }

    public void Draped(int outfit, CloakBake drape)
    {
        drapes[outfit] = drape;
        sheets[outfit, 0] = cloaks.Add(CrowdShape.Of(drape.near));
        sheets[outfit, 1] = cloaks.Add(CrowdShape.Of(drape.middle));
    }

    public void Begin(double world, Vector3 eye, bool shades, CrowdSight sight)
    {
        (this.world, this.shades, this.sight) = (world, shades, sight);
        near = middle = less = far = 0;
        people.Begin();
        nearest.Begin();
        cloaks.Begin();
        things.Begin(eye);
        lamps.Clear();
        before.Clear();
        foreach (var (who, level) in levels) before[who] = level;
        levels.Clear();
    }

    public void End()
    {
        gone.Clear();
        foreach (int who in faces.Keys)
            if (!levels.TryGetValue(who, out var level) || level != FolkLevel.Near) gone.Add(who);
        foreach (int who in gone) faces.Remove(who);
        people.End(sight);
        nearest.End(sight);
        cloaks.End(sight);
        things.End();
    }

    readonly Dictionary<HeldShape, int> others = new();

    public void Lies(HeldShape shape, Vector3 at, Quaternion turn, bool casts)
    {
        if (!others.TryGetValue(shape, out int k)) others[shape] = k = things.Add(shape);
        float round = things.Round(k);
        things.Put(k, at, turn, 1f, sight.Pictures(at, round), casts && sight.Shades(at, round) != 0);
    }

    static bool Drawn(int band) => band % (Bands + 1) > band / (Bands + 1);

    public const int Bands = 16;

    public void Put(in FolkNow f, int whole, int plain, float metres)
    {
        if (!Has(f.build)) return;
        var level = CityFolk.LevelOf(metres, near, before.TryGetValue(f.who, out var was) ? was : null);
        levels[f.who] = level;
        if (level == FolkLevel.Near) near++;
        else if (level == FolkLevel.Middle) middle++;
        else if (level == FolkLevel.Less) less++;
        else far++;
        var build = packed.outfits[f.build].build;
        var close = level == FolkLevel.Far ? FolkLevel.Less : level;
        var face = Vector3.zero;
        if (level == FolkLevel.Near)
        {
            if (!faces.TryGetValue(f.who, out var own)) faces[f.who] = own = new FolkFace(f.who);
            face = own.Step(world, f.now.act.speaks, f.now.act.look == FaceShape.Blink);
        }
        bool pictured = sight.Pictures(f.now.at, f.size), clothed = f.cloaked && close != FolkLevel.Less;
        int shade = shades ? sight.Shades(f.now.at, f.size) : 0;
        if (Drawn(whole))
        {
            Lay(f, f.Drawn(close, build), whole, face, pictured, shade, clothed && f.donned >= 1f && whole == Bands ? f.hooded ? Hooded : Bare : 0);
            if (clothed) Clad(f, (int)close, whole, pictured, shade);
        }
        if (Drawn(plain)) Lay(f, FolkLevel.Far, plain, default, pictured, 0, 0);
        if (!Drawn(whole) || metres > ThingsTo) return;
        if (f.stand != WorkStand.None && (pictured || shade != 0)) Stand(f, build, pictured, shade != 0);
        for (int other = 0; other < 2; other++) Hold(f, build, other, close == FolkLevel.Less, metres, pictured);
    }

    void Lay(in FolkNow f, FolkLevel level, int band, Vector3 face, bool pictured, int shade, int part)
    {
        var o = packed.outfits[f.build];
        bool full = band == Bands, talks = full && level == FolkLevel.Near;
        var row = Row(f, o, f.Top(level, o.build), band, face);
        if (!full || level == FolkLevel.Far) shade = 0;
        if (pictured && talks) nearest.Show(nearest.Stand(nearer[f.build, 0], row), CrowdSet.Picture, row, part);
        bool own = shade != 0 && !talks;
        if (!talks && (pictured || own))
        {
            int slot = people.Stand(figures[f.build, (int)level], row);
            if (pictured) people.Show(slot, full ? CrowdSet.Picture : CrowdSet.Fading, row, part);
            if (own) people.Shade(slot, shade, row, part);
        }
        if (!talks || shade == 0) return;
        row = Row(f, o, f.hat, band, default);
        people.Shade(people.Stand(figures[f.build, (int)FolkLevel.Middle], row), shade, row);
    }

    static CrowdRow Row(in FolkNow f, CityPacked.Outfit o, bool top, int band, Vector3 face) => CrowdRow.Of(CrowdDrawn.Of(o.bake, f.now, Vector3.up * o.build.frame.EyeHeight, top), f.now, f.size, o.RowOf(f.look), band, o.number, o.bake.frame.joints[PersonBones.Neck], face);

    void Clad(in FolkNow f, int level, int band, bool pictured, int shade)
    {
        if (band != Bands) shade = 0;
        if (!pictured && shade == 0 || !Cloaked(f.build)) return;
        var o = packed.outfits[f.build];
        var one = CloakDrawn.Of(drapes[f.build], o.bake, f, Vector3.zero, 0f, o.build.frame.EyeHeight);
        var row = CrowdRow.Of(one, f.now, f.size, o.CloakRowOf(f.look, one.wet), band, o.number);
        int slot = cloaks.Stand(sheets[f.build, level], row);
        if (pictured) cloaks.Show(slot, band == Bands ? CrowdSet.Picture : CrowdSet.Fading, row);
        if (shade != 0) cloaks.Shade(slot, shade, row);
    }

    void Stand(in FolkNow f, CityWardrobe.Build build, bool pictured, bool shades)
    {
        if (!stands.TryGetValue(f.stand, out int shape)) stands[f.stand] = shape = things.Add(WorkStands.Shape(f.stand, packed.wardrobe.cloaks));
        things.Put(shape, f.now.at - Vector3.up * (build.sole * f.size), f.now.Turned, build.frame.share * f.size, pictured, shades);
    }

    void Hold(in FolkNow f, CityWardrobe.Build build, int other, bool afar, float metres, bool pictured)
    {
        var act = f.now.act;
        var own = packed.outfits[f.build].things;
        if (f.now.share < 0.5f || !own.Has(act, other)) return;
        var thing = ThingsBaked.Thing(act, other);
        if (!pictured && thing != PersonThing.HandLamp) return;
        var (on, turn) = own.At(act, other, f.now.actTime);
        if (act.Seated) on += Vector3.up * (f.now.seat - PersonActing.SeatHigh);
        var by = f.now.Turned;
        var at = f.now.at + by * on * f.size;
        if (pictured)
        {
            if (!held.TryGetValue((thing, afar), out int shape)) held[(thing, afar)] = shape = things.Add(afar ? ThingsInTown.Far(thing) : PersonThings.Of(thing));
            things.Put(shape, at, by * turn, build.frame.share * f.size, true, false);
        }
        if (thing == PersonThing.HandLamp) lamps.Add((at + Vector3.down * (0.2f * f.size), metres));
    }
}
