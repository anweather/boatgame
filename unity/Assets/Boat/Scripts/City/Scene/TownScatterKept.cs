using UnityEngine;

// The stones, tufts and trees strewn over a kept town's ground (TownKept), written and read again in the same order.
static class TownScatterKept
{
    public static void WriteStones(TownPacked w, TestGroundScatter from)
    {
        w.Say(from.stones.Count);
        foreach (var s in from.stones)
        {
            TownWords.Centimetres(w, s.at);
            foreach (float v in new[] { s.size, s.flat, s.tone, s.deep }) w.Say(TownWords.Fine(v));
            w.Say(Mathf.RoundToInt(s.turn * 100f));
            w.Say(Mathf.RoundToInt(s.tilt * 100f));
            w.Say(s.shape * 8 + (s.laid ? 1 : 0) + (s.dark ? 2 : 0) + (s.worn ? 4 : 0));
        }
    }

    public static void ReadStones(TownPacked.Read r, TestGroundScatter into)
    {
        int n = r.Int();
        into.stones.Capacity = n;
        for (int i = 0; i < n; i++)
        {
            var at = TownWords.Centimetres(r);
            float size = r.Int() * 0.001f, flat = r.Int() * 0.001f, tone = r.Int() * 0.001f, deep = r.Int() * 0.001f, turn = r.Int() * 0.01f, tilt = r.Int() * 0.01f;
            int said = r.Int();
            into.stones.Add(new TestStone(at, size, flat, turn, tone, said >> 3, deep, tilt, (said & 1) != 0, (said & 2) != 0, (said & 4) != 0));
        }
    }

    public static void WriteGrows(TownPacked w, TestGroundScatter from)
    {
        w.Say(from.tufts.Count);
        foreach (var t in from.tufts)
        {
            TownWords.Centimetres(w, t.at);
            foreach (float v in new[] { t.wide, t.high, t.tone }) w.Say(TownWords.Fine(v));
            w.Say(Mathf.RoundToInt(t.turn * 100f));
            w.Say((int)t.kind);
        }
        w.Say(from.trees.Count);
        foreach (var t in from.trees)
        {
            TownWords.Centimetres(w, t.foot);
            foreach (float v in new[] { t.height, t.crown, t.girth, t.tone, t.clear, t.lean }) w.Say(TownWords.Fine(v));
            w.Say(Mathf.RoundToInt(t.turn * 100f));
            w.Say((int)t.kind);
            w.Say((int)t.species);
        }
    }

    public static void ReadGrows(TownPacked.Read r, TestGroundScatter into)
    {
        int n = r.Int();
        for (int i = 0; i < n; i++)
        {
            var at = TownWords.Centimetres(r);
            float wide = r.Int() * 0.001f, high = r.Int() * 0.001f, tone = r.Int() * 0.001f, turn = r.Int() * 0.01f;
            into.tufts.Add(new TestTuft(at, wide, high, turn, tone, (TestTuftKind)r.Int()));
        }
        n = r.Int();
        for (int i = 0; i < n; i++)
        {
            var foot = TownWords.Centimetres(r);
            float height = r.Int() * 0.001f, crown = r.Int() * 0.001f, girth = r.Int() * 0.001f, tone = r.Int() * 0.001f, clear = r.Int() * 0.001f, lean = r.Int() * 0.001f, turn = r.Int() * 0.01f;
            into.trees.Add(new TestTree(foot, height, crown, girth, lean, turn, tone, (TestTreeKind)r.Int(), (TestSpecies)r.Int(), clear));
        }
    }
}
