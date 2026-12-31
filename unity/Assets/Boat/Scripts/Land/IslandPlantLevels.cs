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
        public readonly List<(Block block, List<Held> held)> stands = new();
        public bool stale = true, uploads, nears, wasLow;
        public float wasFar = -1f;
    }

    sealed class Held
    {
        public Square32 square;
        public List<Matrix4x4> places, leafed;
        public float shown, whole, distant, smallest, tallest;
        public bool shades, nears, fars;
        public CalmBand calm;
    }

    sealed partial class Square32
    {
        public bool seen, wasSeen, hides;
        public int hidesAt = -1;
        public float away, across;
    }

    sealed partial class Block
    {
        public Laid of;
        public readonly List<Square32> squares = new();
        public bool near, wasNear;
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

    static bool Shades(SlotLevels slot)
    {
        foreach (var (block, held) in slot.stands)
            if (block.near && held.Exists(h => h.shades && h.square.seen)) return true;
        return false;
    }

    static void Level(SlotLevels slot, List<Held> held, float far, float step, bool low, Forced forced)
    {
        float wholeTo = StandIns.To(slot.to.whole, low), lowTo = StandIns.To(slot.to.low, low), shadeTo = StandIns.To(ShadowReach, low);
        foreach (var h in held)
        {
            var s = h.square;
            if (!s.seen && !s.wasSeen) continue;
            bool stays = s.seen && s.wasSeen;
            if (stays && forced == Forced.No && h.calm.Holds(s.away)) continue;
            float at = stays ? step : -1f;
            float shown = TreeLevels.Within(h.shown, s.away, far, at), whole = TreeLevels.Within(h.whole, s.away, wholeTo, at), distant = TreeLevels.Beyond(h.distant, s.away, lowTo, at);
            if (forced != Forced.No) (shown, whole, distant) = (1f, forced == Forced.Whole ? 1f : 0f, forced >= Forced.OldFar ? 1f : 0f);
            bool owns = slot.pictured && forced == Forced.No;
            float least = owns ? TreeLevels.OwnLeast(slot.line, h.smallest) - s.across : 0f, most = owns ? TreeLevels.OwnMost(slot.line, h.tallest) : 0f;
            bool nears = owns && s.away < most, fars = owns && s.away > least;
            bool shades = forced != Forced.Unshaded && slot.to.shadow && s.away < shadeTo;
            h.calm = forced == Forced.No ? CalmBand.Of(s.away, (shown, far), (whole, wholeTo), (distant, lowTo), shadeTo, least, most) : default;
            if (s.seen != s.wasSeen || shown != h.shown || whole != h.whole || distant != h.distant || shades != h.shades || nears != h.nears || fars != h.fars) slot.stale = true;
            h.shown = shown;
            h.whole = whole;
            h.distant = distant;
            h.shades = shades;
            h.nears = nears;
            h.fars = fars;
        }
    }

    static void Gather(SlotLevels slot, bool cut)
    {
        slot.stale = false;
        foreach (var list in slot.drawn) list.Clear();
        before.Clear();
        foreach (var (block, held) in slot.stands)
            if (block.near) before.AddRange(held);
        before.Sort(NearestFirst);
        foreach (var h in before)
        {
            if (!h.square.seen || h.shown <= 0f) continue;
            var places = cut ? h.leafed : h.places;
            TreeLevels.Add(slot.drawn[Whole], places, TreeLevels.Form.Whole, h.shown, h.whole);
            if (h.nears || h.fars)
            {
                if (h.nears) TreeLevels.Add(slot.drawn[h.shades ? LowShading : LowQuiet], places, TreeLevels.Form.Plain, h.shown, h.whole);
                if (h.fars) TreeLevels.Add(slot.drawn[Far], places, TreeLevels.Form.Plain, h.shown, h.whole);
                continue;
            }
            TreeLevels.Add(slot.drawn[h.shades ? LowShading : LowQuiet], places, TreeLevels.Form.Plain, h.shown, h.whole, h.distant);
            TreeLevels.Add(slot.drawn[Far], places, TreeLevels.Form.Distant, h.shown, h.whole, h.distant);
        }
    }
}
