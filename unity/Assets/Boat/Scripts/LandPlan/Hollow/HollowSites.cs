// Where each building of the town in the hollow stands: its name, what it is, the middle of its front, the way its door looks (degrees from north, clockwise), its width and depth; the rock is cut level under each, and the town's maker builds on them.
using UnityEngine;

public readonly struct HollowSite
{
    public readonly string name, kind;
    public readonly Vector3 at;
    public readonly float faces, wide, deep;

    public HollowSite(string name, string kind, float x, float y, float z, float faces, float wide, float deep)
    {
        this.name = name;
        this.kind = kind;
        at = new Vector3(x, y, z);
        this.faces = faces;
        this.wide = wide;
        this.deep = deep;
    }

    public Vector3 Into
    {
        get
        {
            float a = faces * Mathf.Deg2Rad;
            return new Vector3(-Mathf.Sin(a), 0f, -Mathf.Cos(a));
        }
    }

    public Vector3 Right => new(-Into.z, 0f, Into.x);

    public bool OnRock => kind != "on stilts" && kind != "hung";

    public float Off(float x, float z)
    {
        var d = new Vector3(x - at.x, 0f, z - at.z);
        float a = Mathf.Abs(Vector3.Dot(d, Right)) - wide * 0.5f, b = Mathf.Abs(Vector3.Dot(d, Into) - deep * 0.5f) - deep * 0.5f;
        return Mathf.Max(a, b);
    }
}

public static class HollowSites
{
    static HollowSite[] all;

    public static HollowSite[] All => all ??= Whole();

    static HollowSite[] Whole()
    {
        var all = new System.Collections.Generic.List<HollowSite>(ByHand);
        string[] who = { "the spoon carver's", "the twins'", "the knot counter's", "the soup house", "the wick twister's", "the old rower's", "the salt weigher's", "the sleeve mender's", "the candle room", "the listener's", "the pot binder's", "the bell-less ringer's", "the three cousins'", "the wax house", "the glove house", "the left-handed smith's", "the uncle's", "the quilter's", "the needle house", "the tall aunt's", "the stone taster's", "the barrel house", "the whisperer's", "the ink maker's", "the net dyer's", "the drip counter's", "the bead house", "the tin mender's", "the sweeper's", "the lamp painter's" };
        int named = 0;
        void Row(string way, float every, float from, float side, float wide, float deep, bool face)
        {
            var at = HollowPlan.Way(way).at;
            float gone = -from;
            for (int k = 0; k + 1 < at.Length; k++)
            {
                Vector3 a = at[k], d = at[k + 1] - a;
                float long_ = d.magnitude;
                d /= long_;
                var out_ = new Vector3(-d.z, 0f, d.x) * side;
                for (; gone < long_; gone += every)
                {
                    if (gone < 0f) continue;
                    var p = a + d * gone + out_ * (HollowPlan.Way(way).wide * 0.5f + 0.55f);
                    float w = wide - 0.9f * ((named * 7) % 3) * 0.5f;
                    var s = new HollowSite(who[named % who.Length] + (named >= who.Length ? ", " + (named / who.Length + 1) : ""), face ? named % 4 == 1 ? "tall" : "cut" : "home", p.x, p.y, p.z, Mathf.Atan2(-out_.x, -out_.z) * Mathf.Rad2Deg, w, deep);
                    if (!Clear(s, all)) continue;
                    all.Add(s);
                    named++;
                }
                gone -= long_;
            }
        }
        Row("the keepers' row", 6.9f, 3f, 1f, 5.9f, 4.1f, true);
        Row("the weavers' row", 6.7f, 5f, 1f, 5.7f, 4.1f, true);
        Row("the highest row", 7f, 2f, 1f, 5.9f, 4.4f, true);
        Row("the rope walk", 7.6f, 4f, 1f, 6.4f, 4.8f, false);
        Row("the rope walk", 7.6f, 8f, -1f, 6.2f, 3.6f, false);
        Row("the quiet walk", 7.4f, 6f, 1f, 6f, 4.4f, false);
        Row("the back lane", 7.6f, 4f, -1f, 6f, 4.2f, false);
        Row("the school lane", 7.8f, 9f, 1f, 6f, 4.6f, false);
        float along = 51f, way_ = -1f, up_ = 33f, back = 87f;
        for (int i = 0; i < 28; i++)
        {
            float Own(int salt) => GorgeNoise.Hash(i, salt, 1, 2);
            bool turns = i is 10 or 19;
            if (turns)
            {
                way_ = -way_;
                up_ += 6.5f + 3f * Own(3);
                back = i == 10 ? 79f : 71f;
            }
            else if (i > 0)
            {
                along += way_ * (i is 5 or 14 or 24 ? 17f + 3f * Own(4) : 7f + 2.6f * Own(4));
                up_ += 3.4f * Own(5) - 1.45f;
            }
            all.Add(new HollowSite("the hung row, " + (i + 1), "hung", along, up_, back + (turns ? 0f : 1.6f * Own(6)), 180f, 4.2f + 1.3f * Own(9), 3.7f + 1.1f * Own(10)));
        }
        return all.ToArray();
    }

    static bool Clear(HollowSite s, System.Collections.Generic.List<HollowSite> all)
    {
        for (float a = -0.5f; a <= 0.5f; a += 0.125f)
            for (float b = 0f; b <= 1f; b += 0.125f)
            {
                var p = s.at + s.Right * (s.wide * a) + s.Into * (s.deep * b);
                foreach (var o in all)
                    if (Mathf.Abs(o.at.y - p.y) < 5f && o.Off(p.x, p.z) < 0.6f) return false;
                foreach (var w in HollowPlan.Ways)
                    if (HollowPlan.Off(w.at, p.x, p.z, out float up) < w.wide * 0.5f + 0.4f && Mathf.Abs(up - p.y) < 6f) return false;
                foreach (var (x, z, wide) in HollowPlan.Pillars)
                    if ((x - p.x) * (x - p.x) + (z - p.z) * (z - p.z) < (wide + 3.4f) * (wide + 3.4f)) return false;
            }
        return true;
    }

    public static readonly HollowSite[] ByHand =
    {
        new("the boat keeper's", "home", -101f, 1.6f, 48.4f, 194f, 7.2f, 5.6f),
        new("the lamp filler's", "home", -91.5f, 1.6f, 46f, 194f, 6.8f, 5.6f),
        new("the net room", "work", -82f, 1.6f, 43.6f, 194f, 8f, 5.8f),
        new("the two sisters'", "tall", -73f, 1.6f, 41.4f, 194f, 6.2f, 5.6f),
        new("the fish cellar", "shop", -64.5f, 1.6f, 39.4f, 193f, 7f, 5.8f),
        new("the rope walker's", "home", -56f, 1.6f, 37.5f, 193f, 6.4f, 5.6f),
        new("the ferry house", "tall", -47.5f, 1.6f, 35.6f, 192f, 7f, 5.8f),
        new("the eel wife's", "on stilts", -71.6f, 1.7f, 22f, 90f, 6f, 5f),
        new("the bell mender's", "on stilts", -61f, 1.7f, 15f, 270f, 5.6f, 5f),
        new("the blind fisher's", "on stilts", -73f, 1.7f, 9f, 90f, 5.6f, 5f),
        new("the cradle house", "on stilts", -62.6f, 1.7f, 2.5f, 270f, 6f, 5f),
        new("the button cutter's", "home", -27.5f, 3f, 45.6f, 165f, 6.4f, 5f),
        new("the lid maker's", "shop", -18.4f, 3f, 40.6f, 160f, 6.6f, 5.4f),
        new("the long table", "inn", -4f, 3f, 37.2f, 180f, 11f, 6.4f),
        new("the oil shop", "shop", 17f, 3f, 37.6f, 184f, 7.4f, 5.4f),
        new("the bread oven", "shop", 27.4f, 3f, 35.6f, 200f, 6.4f, 5.2f),
        new("the chandler's", "shop", 25.6f, 3f, 5.6f, 340f, 7f, 5.4f),
        new("the long loom", "loom", 35.6f, 3f, -2f, 290f, 9.6f, 6f),
        new("the salt store", "store", 57f, 3f, -20f, 205f, 9f, 6f),
        new("the gate keeper's", "tall", 77f, 1.6f, -53.6f, 215f, 6.6f, 5.4f),
        new("the smithy", "smithy", 30f, 9f, -48f, 335f, 9f, 7f),
        new("the school", "school", 53.4f, 7f, 28f, 270f, 12f, 8f),
        new("the clock mender's", "home", -4.6f, 7f, 61f, 195f, 6.8f, 5.6f),
        new("the midwife's", "tall", -14.6f, 7f, 63.4f, 195f, 6.4f, 5.6f),
        new("the mushroom cook's", "home", -24f, 7f, 66f, 195f, 6.6f, 5.4f),
        new("the quarrelling brothers'", "home", -44f, 7f, 71.6f, 197f, 8.2f, 5.6f),
        new("the comb cutter's", "tall", -54.4f, 7f, 75.6f, 200f, 6.2f, 5.6f),
        new("the crystal sorter's", "work", -66f, 7f, 79.6f, 198f, 7.4f, 5.6f),
        new("the last house", "home", -89f, 7f, 86.6f, 200f, 6.8f, 5.4f),
        new("the window house", "home", -7f, 7f, 56.4f, 15f, 6.4f, 5f),
        new("the shoe house", "shop", -17.6f, 7f, 59.4f, 15f, 6.4f, 5f),
        new("the grandfather's", "home", 17.4f, 7f, 58.4f, 182f, 6.8f, 5.2f),
        new("the dyer's", "work", 29f, 7f, 56.4f, 196f, 7f, 5.4f),
        new("the slate carver's", "home", 61f, 7f, 8.6f, 216f, 7f, 5.4f),
        new("the cress carrier's", "home", 71f, 7f, 3f, 196f, 6.6f, 5.4f),
        new("the bed keeper's", "tall", 84f, 7f, -0.4f, 188f, 6.6f, 5.4f),
        new("the goat's", "home", 74f, 7f, -4.6f, 14f, 6.4f, 5f),
        new("the night baker's", "dark", -13f, 12f, 86.6f, 196f, 6.4f, 5f),
        new("the eel smoker's", "dark", -23.6f, 12f, 90f, 200f, 6.2f, 5f),
        new("the watchers'", "dark", -41f, 12f, 96f, 196f, 6.8f, 5f),
        new("the plaster mixer's", "work", 20f, 12f, 78.8f, 194f, 7f, 5.4f),
        new("the stair sweeper's", "home", 36f, 12f, 74.6f, 196f, 6.6f, 5.4f),
        new("the singer's", "tall", 47.6f, 12f, 70f, 205f, 6.2f, 5.4f),
        new("the pump keeper's", "home", 72.4f, 12f, 47.4f, 250f, 6.8f, 5.4f),
        new("the doll maker's", "home", 78f, 12f, 37f, 254f, 6.4f, 5.4f),
        new("the wall painter's", "tall", 82.6f, 12f, 25.6f, 250f, 6.2f, 5.4f),
        new("the mark keeper's", "home", 27f, 18f, 96.4f, 195f, 6.4f, 5.2f),
        new("the widow's", "home", 46f, 18f, 88.8f, 200f, 6.4f, 5.2f),
        new("the quiet house", "hung", 70f, 30f, 72.5f, 200f, 5.4f, 5f),
        new("the thinker's", "hung", 79.6f, 31.2f, 66.6f, 235f, 5f, 4.8f),
        new("the basket", "hung", 77f, 28.6f, 82f, 180f, 5f, 4.6f),
        new("nobody's", "hung", 61f, 31.6f, 84f, 160f, 4.8f, 4.6f),
    };
}
