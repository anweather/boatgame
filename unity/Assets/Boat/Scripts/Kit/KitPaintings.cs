using System;
using System.Collections.Generic;
using UnityEngine;

// The kit's painted looks: a look whose skin carries where on a painting each of its points lies, and the painting it is laid with, drawn from numbers (a ship's side with its planks, seams, wear and iron: HullPaint). A look is painted by one line in the table here; KitDrawn and the kit bench lay whatever the table says, and KitThin carries the places on the painting through every level, a box in a painting that is laid by the metre (KitLaying: boards along its x over its own floor, a wall by its height) finds its places from where it stands, so a painted thing is one closed skin near and far and its colour at a distance is its painting's own mean. A painting repeats both ways; past its own distance (until) its look is laid in its mean colour alone (KitMesh.Afar), with what is not painted.
public readonly struct KitLaying
{
    public readonly float across, up;
    public readonly int columns;
    public readonly bool boards;

    public KitLaying(float across, float up, int columns = 1, bool boards = false)
    {
        this.across = across;
        this.up = up;
        this.columns = columns;
        this.boards = boards;
    }

    public bool ByTheMetre => across > 0f;

    public Vector2 On(Vector3 p, Vector3 n, Quaternion turn, int seed)
    {
        Vector3 x = turn * Vector3.right, y = turn * Vector3.up, z = turn * Vector3.forward;
        float nx = Mathf.Abs(Vector3.Dot(n, x)), ny = Mathf.Abs(Vector3.Dot(n, y)), nz = Mathf.Abs(Vector3.Dot(n, z));
        float along = Vector3.Dot(p, x), high = Vector3.Dot(p, y), deep = Vector3.Dot(p, z);
        float own = Mathf.Floor(columns * (0.5f + 0.5f * KitNoise.Hash(seed, 0, 9601))) / columns;
        if (ny >= nx && ny >= nz) return boards ? new Vector2(own + deep / across, along / up) : new Vector2(own + along / across, -deep / up);
        if (boards) return nx >= nz ? new Vector2(own + deep / across, high / up) : new Vector2(own + (deep - Mathf.Sign(Vector3.Dot(n, z)) * 0.1f) / across, along / up);
        return new Vector2(own + (nx >= nz ? deep : along) / across, high / up);
    }
}

public sealed class KitPainting
{
    public const float MetredTo = 120f;
    public readonly string name;
    public readonly int width, height;
    public readonly float until;
    public readonly KitLaying laying;
    readonly Func<float, float, Color> at;
    readonly string like;
    readonly float share;
    Color? mean;
    Vector3? even;

    public KitPainting(string name, int width, int height, Func<float, float, Color> at, float until = float.MaxValue, KitLaying laying = default, string like = null, float share = 1f)
    {
        this.like = like;
        this.share = share;
        this.laying = laying;
        this.until = until == float.MaxValue && laying.ByTheMetre ? MetredTo : until;
        this.name = name;
        this.width = width;
        this.height = height;
        this.at = at;
    }

    public int Stacked => height <= 128 ? 1024 / height : 1;

    public Color At(float u, float v) => Evened(at(u - Mathf.Floor(u), v - Mathf.Floor(v)));

    Color Evened(Color c)
    {
        if (like == null) return c;
        var by = Even;
        var l = c.linear;
        return new Color(l.r * by.x, l.g * by.y, l.b * by.z, 1f).gamma;
    }

    Color Liked
    {
        get
        {
            var l = KitPaintings.Seen(like).linear;
            return new Color(l.r * share, l.g * share, l.b * share, 1f).gamma;
        }
    }

    Vector3 Even
    {
        get
        {
            if (even is { } known) return known;
            Color said = Liked.linear, is_ = Averaged().linear;
            even = new Vector3(said.r / Mathf.Max(1e-4f, is_.r), said.g / Mathf.Max(1e-4f, is_.g), said.b / Mathf.Max(1e-4f, is_.b));
            return even.Value;
        }
    }

    Color[] ready;

    public void Ahead()
    {
        lock (at) ready ??= Painted();
    }

    public Color[] Pixels()
    {
        lock (at)
        {
            var pixels = ready ?? Painted();
            ready = null;
            return pixels;
        }
    }

    Color[] Painted()
    {
        var pixels = new Color[width * height];
        LowWork.For(0, height, y =>
        {
            for (int x = 0; x < width; x++) pixels[y * width + x] = Evened(at((x + 0.5f) / width, (y + 0.5f) / height));
        });
        return pixels;
    }

    const int Sampled = 4;

    public Color Mean
    {
        get
        {
            mean ??= like != null ? Liked : PaintedMeans.Of(this) ?? Averaged();
            return mean.Value;
        }
    }

    public bool Alike => like != null;

    public Color Averaged()
    {
        var sum = Vector3.zero;
        int count = 0;
        for (int y = Sampled / 2; y < height; y += Sampled)
            for (int x = Sampled / 2; x < width; x += Sampled)
            {
                var c = at((x + 0.5f) / width, (y + 0.5f) / height).linear;
                sum += new Vector3(c.r, c.g, c.b);
                count++;
            }
        sum *= 1f / count;
        return new Color(sum.x, sum.y, sum.z, 1f).gamma;
    }
}

public static class KitPaintings
{
    static Dictionary<string, KitPainting> byLook = new()
    {
        { CityLooks.HullSkinTar, HullPaint.Side("hull-tarred", RigShapes.Tar) },
        { CityLooks.HullSkinOldTar, HullPaint.Side("hull-old-tar", RigShapes.OldTar) },
        { CityLooks.HullSkinBrown, HullPaint.Side("hull-brown", RigShapes.Brown) },
        { CityLooks.HullSkinBleached, HullPaint.Side("hull-bleached", RigShapes.Bleached) },
        { CityLooks.DeckSkin, HullPaint.Deck("ship-deck") },
        { CityLooks.StreetSkin, StreetPaint.Boards("street-boards") },
        { CityLooks.CaskSkin, StreetPaint.Cask("cask", RigShapes.Plank, RigShapes.OldPlank) },
        { CityLooks.CaskSkinDark, StreetPaint.Cask("cask-dark", RigShapes.Brown, RigShapes.OldTar) },
        { CityLooks.RopeSkin, StreetPaint.Rope("rope") },
        { CityLooks.StiltBoards, TidePaint.Boards("stilt-boards", 0.13f) },
        { CityLooks.StiltBoardsPale, TidePaint.Boards("stilt-boards-pale", 0.34f) },
        { CityLooks.StiltLeaf, TidePaint.Leafed("stilt-leaf") },
        { CityLooks.StiltPost, TidePaint.Post("stilt-post") },
        { CityLooks.StiltLime, TidePaint.Limed("stilt-lime", CityLooks.OldLimewash, TidePaint.MudUp) },
        { CityLooks.StiltLimeFresh, TidePaint.Limed("stilt-lime-fresh", CityLooks.Limewash, 0.24f) },
        { CityLooks.StiltMudWall, TidePaint.Daubed("stilt-mud") },
        { CityLooks.StiltPlait, TidePaint.Plaited("stilt-plait") },
        { CityLooks.LappedWhite, TimberPaint.Lapped("lapped-white", CityLooks.WhiteBoard) },
        { CityLooks.LappedRed, TimberPaint.Lapped("lapped-red", CityLooks.RedBoard) },
        { CityLooks.LappedOchre, TimberPaint.Lapped("lapped-ochre", CityLooks.OchreBoard) },
        { CityLooks.LappedTar, TimberPaint.Lapped("lapped-tar", CityLooks.Tarred) },
        { CityLooks.LappedWorn, TimberPaint.Lapped("lapped-worn", CityLooks.WornPlank) },
        { CityLooks.StoodRed, TimberPaint.Stood("stood-red", CityLooks.RedBoard) },
        { CityLooks.StoodTar, TimberPaint.Stood("stood-tar", CityLooks.Tarred) },
        { CityLooks.StoodWorn, TimberPaint.Stood("stood-worn", CityLooks.WornPlank) },
        { CityLooks.StoodOld, TimberPaint.Stood("stood-old", CityLooks.OldPlank) },
        { CityLooks.StoodWhite, TimberPaint.Stood("stood-white", CityLooks.WhiteBoard) },
        { CityLooks.StoodOchre, TimberPaint.Stood("stood-ochre", CityLooks.OchreBoard) },
        { CityLooks.StoodBlue, TimberPaint.Stood("stood-blue", CityLooks.BlueBoard) },
        { CityLooks.StoodGreen, TimberPaint.Stood("stood-green", CityLooks.GreenBoard) },
        { CityLooks.LogWallFresh, TimberPaint.LogWall("logs-fresh", CityLooks.Log) },
        { CityLooks.LogWallOld, TimberPaint.LogWall("logs-old", CityLooks.OldLog) },
        { CityLooks.LogWallGrey, TimberPaint.LogWall("logs-grey", CityLooks.GreyLog) },
        { CityLooks.SlateRoof, TimberPaint.Slate("slates") },
        { CityLooks.DryStone, TimberPaint.Stone("dry-stone") },
        { CityLooks.QuayBoards, TidePaint.Boards("quay-boards", CityLooks.WornPlank, CityLooks.OldPlank, 0.3f, CityLooks.OldPlank, 0f, 0.25f) },
        { CityLooks.LogEnds, TimberPaint.Ends("log-ends") },
        { CityLooks.GillSkin, GrownPaint.Gilled("gills") },
        { CityLooks.TuffCourses, GrownPaint.Tuff("tuff") },
        { CityLooks.ScaleSkin, GrownPaint.Scaled("scales") },
        { CityLooks.WovenWeed, GrownPaint.Woven("woven-weed", CityLooks.DriedWeed, CityLooks.OldWeed, CityLooks.OldWeed) },
        { CityLooks.WovenGreen, GrownPaint.Woven("woven-green", CityLooks.In("giant", "weed") + KitMesh.Worn, CityLooks.OldWeed, CityLooks.OldWeed) },
        { CityLooks.LaidRope, GrownPaint.Laid("laid-rope") },
        { CityLooks.ShelfBoards, TidePaint.Boards("shelf-boards", CityLooks.In("fungus", "shelf") + KitMesh.Worn, CityLooks.In("fungus", "shelf"), 0.2f, CityLooks.OldPlank, 0.2f, 0.28f) },
        { CityLooks.WhiteBlocks, RockPaint.WhiteBlocks("white-blocks") },
        { CityLooks.Flagstones, RockPaint.Flagged("flagstones") },
        { CityLooks.CliffRock, RockPaint.Close("cliff-rock") },
        { CityLooks.WetRock, RockPaint.Close("wet-rock", CityLooks.CliffDeep, 0.72f) },
        { CityLooks.HomeStrands, TidePaint.Leafed("home-strands", CityLooks.HomeStraw, CityLooks.HomeThatch, CityLooks.HomeGrey, 128, CityLooks.HomeStraw, 0.76f) },
        { CityLooks.HomeBands, TidePaint.Banded("home-bands", CityLooks.Plait, CityLooks.Pandanus, CityLooks.OldPlait, CityLooks.Pandanus) },
        { CityLooks.DriftBoards, TidePaint.Boards("drift-boards", CityLooks.Drift, CityLooks.WornPlank, 0.18f, CityLooks.HomeGrey, 0.12f, 0.34f) },
        { CityLooks.LaidLine, AboardPaint.Line("laid-line") },
        { CityLooks.RaftLog, AboardPaint.Wood("raft-log", CityLooks.Log, CityLooks.OldLog, CityLooks.GreyLog, 0.5f, 0.4f) },
        { CityLooks.RaftLogWet, AboardPaint.Wood("raft-log-wet", CityLooks.OldLog, CityLooks.WetLog, CityLooks.Log, 0.3f, 0.4f, CityLooks.WetLog) },
        { CityLooks.RaftPole, AboardPaint.Wood("raft-pole", CityLooks.Pole, CityLooks.OldLog, CityLooks.GreyLog, 0.45f, 0.14f, CityLooks.Pole, 0.92f) },
        { CityLooks.RoofLeaf, AboardPaint.Leaves("roof-leaf") },
        { CityLooks.RoofHem, AboardPaint.Leaves("roof-hem") },
        { CityLooks.RoofThatch, AboardPaint.Thatch("roof-thatch") },
        { CityLooks.RoofUnder, AboardPaint.Under("roof-under") },
        { CityLooks.SplitFish, AboardPaint.Fish("split-fish") },
        { CityLooks.RaftMat, AboardPaint.Mat("raft-mat", 0f) },
        { CityLooks.RaftMatWorn, AboardPaint.Mat("raft-mat-worn", 1f) },
        { CityLooks.ThrownClay, AboardPaint.Thrown("thrown-clay") },
        { CityLooks.SackCloth, AboardPaint.Sack("sack-cloth") },
        { CityLooks.WrapRed, AboardPaint.Sack("wrap-red", CityLooks.Russet, CityLooks.OldRed) },
        { CityLooks.WrapBlue, AboardPaint.Sack("wrap-blue", CityLooks.Woad, CityLooks.GreyLog) },
        { CityLooks.WaterCask, AboardPaint.Cask("water-cask") },
        { CityLooks.DeckWood, AboardPaint.Wood("deck-wood", CityLooks.WornPlank, CityLooks.OldPlank, CityLooks.GreyLog, 0.55f, 0.22f, CityLooks.ShipBoard) },
        { CityLooks.DeckWoodTrod, AboardPaint.Wood("deck-wood-trod", CityLooks.WornPlank, CityLooks.OldPlank, CityLooks.GreyLog, 0.35f, 0.16f, CityLooks.ShipTrodden, 0.72f) },
        { CityLooks.QuayStone, RockPaint.DarkBlocks("quay-stone") },
        { CityLooks.WreckPlank, WreckPaint.Planks("wreck-planks") },
        { CityLooks.HomeFire, FlamePaint.Tongue("home-fire") },
        { CityLooks.DeadCoral, WreckPaint.Coral("dead-coral") },
        { CityLooks.MarketBoards, TidePaint.Boards("market-boards", CityLooks.OldPlank, CityLooks.WornPlank, 0.06f, CityLooks.In("birdmount", "scrub"), 0.2f, 0.3f) },
        { CityLooks.CrownTop, GrownPaint.Crowned("crown-top", 0.84f, 9921, CityLooks.Flame) },
        { CityLooks.CrownUnder, GrownPaint.Crowned("crown-under", 0.3f, 9931) },
        { CityLooks.LampPanes, StreetPaint.Panes("lamp-panes") },
    };

    static readonly Dictionary<string, float> atItsCorner = new()
    {
        { nameof(KitLook.FreshPlank), 0.356f },
        { nameof(KitLook.WornPlank), 0.535f },
        { nameof(KitLook.Tarred), 0.1f },
        { nameof(KitLook.Mat), 0.549f },
        { nameof(KitLook.Cloth), 0.549f },
        { nameof(KitLook.Sail), 0.549f },
        { nameof(KitLook.Adzed), 0.793f },
        { nameof(KitLook.Log), 0.91f },
        { nameof(KitLook.Rope), 0.91f },
        { nameof(KitLook.Thatch), 0.91f },
    };

    public static Color Seen(string look)
    {
        var c = KitMesh.ColourOf(look);
        if (Of(look) != null || KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait || !atItsCorner.TryGetValue(KitMesh.PaintOf(look), out float by)) return c;
        var l = c.linear;
        return new Color(l.r * by, l.g * by, l.b * by, 1f).gamma;
    }

    public static IEnumerable<string> Looks => byLook.Keys;

    public static void Hand(string look, KitPainting painting) => byLook = new Dictionary<string, KitPainting>(byLook) { [look] = painting };
    public static IEnumerable<KitPainting> All => byLook.Values;

    static readonly HashSet<string> aboard = new() { CityLooks.LaidLine, CityLooks.RaftLog, CityLooks.RaftLogWet, CityLooks.RaftPole, CityLooks.RoofLeaf, CityLooks.RoofHem, CityLooks.RoofThatch, CityLooks.RoofUnder, CityLooks.SplitFish, CityLooks.RaftMat, CityLooks.RaftMatWorn, CityLooks.ThrownClay, CityLooks.SackCloth, CityLooks.WrapRed, CityLooks.WrapBlue, CityLooks.WaterCask, CityLooks.DeckWood, CityLooks.DeckWoodTrod };

    public static bool OnlyAboard(string look) => aboard.Contains(look);

    static readonly HashSet<string> painted = new();

    public static void Ahead(IEnumerable<string> looks)
    {
        foreach (string look in looks)
        {
            if (!OnlyAboard(look) || Of(look) is not { } painting) continue;
            lock (painted)
                if (!painted.Add(look)) continue;
            painting.Ahead();
        }
    }

    public static int Draws(IEnumerable<KitMesh.Skin> skins, bool near)
    {
        int plain = 0, sheet = 0;
        foreach (var k in skins)
            if (near && Of(k.look) == null && KitGrain.Of(k.look) == null) plain++;
            else sheet = 1;
        return plain + sheet;
    }

    public static string SeenFrom(string look, float away) => Of(look) is { } p && away >= p.until ? look + KitMesh.Afar : look;

    public static KitPainting Of(string look) => byLook.TryGetValue(KitMesh.Outdoors(look), out var painting) ? painting : null;
}
