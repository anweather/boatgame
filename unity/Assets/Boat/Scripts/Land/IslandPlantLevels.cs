using System.Collections.Generic;
using UnityEngine;

// An ordinary island's plants, which of them are drawn and how finely (#202): each square's share of a kind goes from the whole shape to the plain one, to the far one and to none by how far the eye is from it, and what is drawn is gathered into four lists, nearest first. Drawing the lists is IslandPlantStand.cs.
public sealed partial class IslandPlantStand
{
    public const float ShadowReach = PalmStand.ShadowReach;
    const int Whole = 0, LowShading = 1, LowQuiet = 2, Far = 3, Lists = 4;

    public enum Forced { No, Whole, Low, Unshaded, OldFar, Picture }

    class SlotLevels
    {
        public int slot;
        public IslandPlantShapes.Levels to;
        public bool pictured;
        public float line;
        public readonly List<Matrix4x4>[] drawn = System.Array.ConvertAll(new int[Lists], _ => new List<Matrix4x4>());
        public readonly bool[] fades = new bool[Lists];
        public readonly List<Stand> stands = new();
        public bool stale = true, uploads, nears, wasLow;
        public float wasFar = -1f;
    }

    sealed class Stand
    {
        public readonly Block block;
        public readonly List<Held> held = new(), fading = new();
        public Vector3 levelledFrom;
        public float room = -1f;

        public Stand(Block block) => this.block = block;

        public bool Settled(Vector3 eye) => !block.turned && room > 0f && (eye - levelledFrom).sqrMagnitude < room * room;

        public void Unsettle()
        {
            room = -1f;
            foreach (var h in held) h.calm = default;
        }
    }

    sealed class Held
    {
        public Square32 square;
        public List<Matrix4x4> places, leafed;
        public float shown, whole, distant, smallest, tallest;
        public bool draws, shades, nears, fars;
        public CalmBand calm;
    }

    sealed partial class Square32
    {
        public bool seen, wasSeen, comes;
        public int box = -1;
        public float away, across;
    }

    sealed partial class Block
    {
        public Laid of;
        public readonly List<Square32> squares = new();
        public bool near, wasNear, comes, turned;
        public Vector3[] lo, hi;
    }

    static (float smallest, float tallest) Talls(List<Matrix4x4> places)
    {
        float least = float.MaxValue, most = 0f;
        foreach (var m in places)
        {
            float tall = Mathf.Sqrt(m.m01 * m.m01 + m.m11 * m.m11 + m.m21 * m.m21);
            least = Mathf.Min(least, tall);
            most = Mathf.Max(most, tall);
        }
        return (least, most);
    }

    static readonly System.Comparison<Held> NearestFirst = (a, b) => a.square.away.CompareTo(b.square.away);
    static readonly List<Held> before = new();

    static readonly System.Predicate<Held> ShadesSeen = h => h.shades && h.square.seen;

    static bool Shades(SlotLevels slot)
    {
        foreach (var stand in slot.stands)
            if (stand.block.near && stand.held.Exists(ShadesSeen)) return true;
        return false;
    }

    const float Slack = 0.02f;

    readonly struct Lines
    {
        public readonly float far, whole, low, shade, step;
        public readonly Forced forced;

        public Lines(SlotLevels slot, float far, float step, bool low, Forced forced)
        {
            (this.far, this.step, this.forced) = (far, step, forced);
            (whole, this.low, shade) = (StandIns.To(slot.to.whole, low), StandIns.To(slot.to.low, low), StandIns.To(ShadowReach, low));
        }
    }

    static void Level(SlotLevels slot, Stand stand, Vector3 eye, in Lines lines)
    {
        if (lines.forced != Forced.No || !stand.Settled(eye)) LevelAll(slot, stand, eye, lines);
        else if (stand.fading.Count > 0) LevelFading(slot, stand, eye, lines);
    }

    static void LevelAll(SlotLevels slot, Stand stand, Vector3 eye, in Lines lines)
    {
        float room = float.MaxValue;
        stand.fading.Clear();
        foreach (var h in stand.held)
        {
            var s = h.square;
            if (!s.seen && !s.wasSeen) continue;
            bool stays = s.seen && s.wasSeen;
            if (!stays || lines.forced != Forced.No || !h.calm.Holds(s.away)) Level(slot, h, lines, stays ? lines.step : -1f);
            if (!s.seen) continue;
            if (h.calm.Holds(s.away)) room = Mathf.Min(room, h.calm.Room(s.away));
            else stand.fading.Add(h);
        }
        (stand.room, stand.levelledFrom) = (room - Slack, eye);
    }

    static void LevelFading(SlotLevels slot, Stand stand, Vector3 eye, in Lines lines)
    {
        float gone = Vector3.Distance(eye, stand.levelledFrom);
        for (int k = stand.fading.Count - 1; k >= 0; k--)
        {
            var h = stand.fading[k];
            Level(slot, h, lines, lines.step);
            if (!h.calm.Holds(h.square.away)) continue;
            stand.room = Mathf.Min(stand.room, h.calm.Room(h.square.away) - gone - Slack);
            stand.fading.RemoveAt(k);
        }
    }

    static void Level(SlotLevels slot, Held h, in Lines lines, float seconds)
    {
        var s = h.square;
        var forced = lines.forced;
        float shown = TreeLevels.Within(h.shown, s.away, lines.far, seconds), whole = TreeLevels.Within(h.whole, s.away, lines.whole, seconds), distant = TreeLevels.Beyond(h.distant, s.away, lines.low, seconds);
        if (forced != Forced.No) (shown, whole, distant) = (1f, forced == Forced.Whole ? 1f : 0f, forced >= Forced.OldFar ? 1f : 0f);
        bool owns = slot.pictured && forced == Forced.No;
        float least = owns ? TreeLevels.OwnLeast(slot.line, h.smallest) - s.across : 0f, most = owns ? TreeLevels.OwnMost(slot.line, h.tallest) : 0f;
        bool nears = owns && s.away < most, fars = owns && s.away > least;
        bool shades = forced != Forced.Unshaded && slot.to.shadow && s.away < lines.shade;
        h.calm = forced == Forced.No ? CalmBand.Of(s.away, (shown, lines.far), (whole, lines.whole), (distant, lines.low), lines.shade, least, most) : default;
        bool draws = s.seen && shown > 0f;
        if (draws != h.draws || draws && (shown != h.shown || whole != h.whole || distant != h.distant || shades != h.shades || nears != h.nears || fars != h.fars)) slot.stale = true;
        (h.draws, h.shown, h.whole, h.distant) = (draws, shown, whole, distant);
        (h.shades, h.nears, h.fars) = (shades, nears, fars);
    }

    static void Adds(SlotLevels slot, int list, List<Matrix4x4> places, TreeLevels.Form form, float shown, float whole, float distant = 0f) => slot.fades[list] |= TreeLevels.Add(slot.drawn[list], places, form, shown, whole, distant);

    static void SeenOf(Stand stand, List<Held> into)
    {
        if (!stand.block.near) return;
        foreach (var h in stand.held)
            if (h.square.seen && h.shown > 0f) into.Add(h);
    }

    static void Gather(SlotLevels slot, bool cut)
    {
        slot.stale = false;
        foreach (var list in slot.drawn) list.Clear();
        System.Array.Clear(slot.fades, 0, Lists);
        before.Clear();
        foreach (var stand in slot.stands) SeenOf(stand, before);
        before.Sort(NearestFirst);
        foreach (var h in before)
        {
            var places = cut ? h.leafed : h.places;
            Adds(slot, Whole, places, TreeLevels.Form.Whole, h.shown, h.whole);
            if (h.nears || h.fars)
            {
                if (h.nears) Adds(slot, h.shades ? LowShading : LowQuiet, places, TreeLevels.Form.Plain, h.shown, h.whole);
                if (h.fars) Adds(slot, Far, places, TreeLevels.Form.Plain, h.shown, h.whole);
                continue;
            }
            Adds(slot, h.shades ? LowShading : LowQuiet, places, TreeLevels.Form.Plain, h.shown, h.whole, h.distant);
            Adds(slot, Far, places, TreeLevels.Form.Distant, h.shown, h.whole, h.distant);
        }
    }
}
