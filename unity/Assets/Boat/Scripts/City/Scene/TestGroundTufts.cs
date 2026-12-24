using System.Collections.Generic;
using UnityEngine;

// The test ground's tufts as one mesh: each a clump of thin blades leaning out from its foot (a tussock's arching, a rush's upright), a fern's fronds arching out and down, a nettle's stems with their leaves in pairs or a dock's broad leaves round a stalk; each blade's colour a place in a small palette picture (Colour), darker at its foot and paler at its tip.
public static class TestGroundTufts
{
    public const int Columns = 12, Rows = 8;
    const int Tones = 8, FernColumn = 8, NettleColumn = 10, DockColumn = 11;
    static readonly Color[] TuftFoot = { new(0.2f, 0.27f, 0.1f), new(0.24f, 0.3f, 0.11f), new(0.3f, 0.3f, 0.14f), new(0.18f, 0.25f, 0.09f) };
    static readonly Color[] TuftTip = { new(0.5f, 0.56f, 0.26f), new(0.66f, 0.62f, 0.36f), new(0.42f, 0.52f, 0.2f), new(0.72f, 0.66f, 0.42f) };
    static readonly Color RushFoot = new(0.16f, 0.24f, 0.09f), RushTip = new(0.42f, 0.5f, 0.22f);
    static readonly Color[] FernFoot = { new(0.06f, 0.11f, 0.03f), new(0.1f, 0.12f, 0.04f) };
    static readonly Color[] FernTip = { new(0.2f, 0.34f, 0.07f), new(0.3f, 0.33f, 0.1f) };
    static readonly Color NettleFoot = new(0.07f, 0.1f, 0.035f), NettleTip = new(0.17f, 0.26f, 0.07f), DockFoot = new(0.16f, 0.12f, 0.05f), DockTip = new(0.26f, 0.32f, 0.1f);

    public static Color Colour(int i, int j)
    {
        float up = j / 7f;
        Color c = i == NettleColumn ? Color.Lerp(NettleFoot, NettleTip, Mathf.Sqrt(up)) : i == DockColumn ? Color.Lerp(DockFoot, DockTip, Mathf.Sqrt(up)) : i >= FernColumn ? Color.Lerp(FernFoot[i - FernColumn], FernTip[i - FernColumn], Mathf.Sqrt(up)) : i == Tones - 1 ? Color.Lerp(RushFoot, RushTip, up) : Color.Lerp(TuftFoot[i % 4], TuftTip[(i + i / 4) % 4], up * up);
        c.a = 1f;
        return c;
    }

    static void Fern(TestGroundShape into, TestTuft t, ref int salt)
    {
        int fronds = 6 + (int)(t.tone * 6f);
        float column = (FernColumn + (t.tone > 0.7f ? 1 : 0) + 0.5f) / Columns;
        for (int f = 0; f < fronds; f++)
        {
            salt++;
            float a = (f / (float)fronds + 0.35f * TestGround.Hash(salt, 1, 521)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
            var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var side = new Vector3(-outward.z, 0f, outward.x);
            float reach = t.wide * 0.5f * (0.6f + 0.4f * (TestGround.Hash(salt, 2, 521) * 0.5f + 0.5f));
            float rise = t.high * (0.6f + 0.4f * (TestGround.Hash(salt, 3, 521) * 0.5f + 0.5f));
            float wide = reach * 0.2f;
            var foot = t.at + Vector3.down * 0.03f;
            var p1 = foot + outward * reach * 0.3f + Vector3.up * rise * 0.75f;
            var p2 = foot + outward * reach * 0.68f + Vector3.up * rise;
            var tip = foot + outward * reach + Vector3.up * rise * (0.45f + 0.3f * TestGround.Hash(salt, 4, 521));
            var normal = (Vector3.up + outward * 0.3f).normalized;
            int i0 = into.v.Count;
            into.v.Add(foot - side * wide * 0.1f); into.v.Add(foot + side * wide * 0.1f);
            into.v.Add(p1 - side * wide * 0.9f); into.v.Add(p1 + side * wide * 0.9f);
            into.v.Add(p2 - side * wide * 0.75f); into.v.Add(p2 + side * wide * 0.75f);
            into.v.Add(tip);
            for (int k = 0; k < 7; k++) into.n.Add(normal);
            into.uv.Add(new Vector2(column, 0.06f)); into.uv.Add(new Vector2(column, 0.06f));
            into.uv.Add(new Vector2(column, 0.5f)); into.uv.Add(new Vector2(column, 0.5f));
            into.uv.Add(new Vector2(column, 0.8f)); into.uv.Add(new Vector2(column, 0.8f));
            into.uv.Add(new Vector2(column, 0.94f));
            into.tri.Add(i0); into.tri.Add(i0 + 2); into.tri.Add(i0 + 1);
            into.tri.Add(i0 + 1); into.tri.Add(i0 + 2); into.tri.Add(i0 + 3);
            into.tri.Add(i0 + 2); into.tri.Add(i0 + 4); into.tri.Add(i0 + 3);
            into.tri.Add(i0 + 3); into.tri.Add(i0 + 4); into.tri.Add(i0 + 5);
            into.tri.Add(i0 + 4); into.tri.Add(i0 + 6); into.tri.Add(i0 + 5);
        }
    }

    static void Leaf(TestGroundShape into, Vector3 foot, Vector3 outward, float reach, float rise, float wide, float droop, float column)
    {
        var side = new Vector3(-outward.z, 0f, outward.x);
        var p1 = foot + outward * reach * 0.35f + Vector3.up * rise;
        var p2 = foot + outward * reach * 0.72f + Vector3.up * rise * 0.9f;
        var tip = foot + outward * reach + Vector3.up * rise * droop;
        var normal = (Vector3.up + outward * 0.25f).normalized;
        int i0 = into.v.Count;
        into.v.Add(foot); into.v.Add(p1 - side * wide); into.v.Add(p1 + side * wide); into.v.Add(p2 - side * wide * 0.8f); into.v.Add(p2 + side * wide * 0.8f); into.v.Add(tip);
        for (int k = 0; k < 6; k++) into.n.Add(normal);
        into.uv.Add(new Vector2(column, 0.15f)); into.uv.Add(new Vector2(column, 0.55f)); into.uv.Add(new Vector2(column, 0.55f)); into.uv.Add(new Vector2(column, 0.8f)); into.uv.Add(new Vector2(column, 0.8f)); into.uv.Add(new Vector2(column, 0.9f));
        into.tri.Add(i0); into.tri.Add(i0 + 1); into.tri.Add(i0 + 2);
        into.tri.Add(i0 + 1); into.tri.Add(i0 + 3); into.tri.Add(i0 + 2);
        into.tri.Add(i0 + 2); into.tri.Add(i0 + 3); into.tri.Add(i0 + 4);
        into.tri.Add(i0 + 3); into.tri.Add(i0 + 5); into.tri.Add(i0 + 4);
    }

    static void Nettle(TestGroundShape into, TestTuft t, ref int salt)
    {
        float column = (NettleColumn + 0.5f) / Columns;
        int stems = 3 + (int)(t.tone * 5f);
        for (int s = 0; s < stems; s++)
        {
            salt++;
            float a = TestGround.Hash(salt, 1, 551) * Mathf.PI + t.turn * Mathf.Deg2Rad;
            var at = t.at + new Vector3(Mathf.Cos(a * 2f), 0f, Mathf.Sin(a * 2f)) * t.wide * 0.4f * (0.5f + 0.5f * TestGround.Hash(salt, 2, 551));
            float high = t.high * (0.6f + 0.4f * (0.5f + 0.5f * TestGround.Hash(salt, 3, 551)));
            var lean = new Vector3(TestGround.Hash(salt, 4, 551), 0f, TestGround.Hash(salt, 5, 551)) * 0.12f * high;
            var stemSide = new Vector3(0.012f, 0f, 0f);
            int i0 = into.v.Count;
            into.v.Add(at - stemSide); into.v.Add(at + stemSide); into.v.Add(at + lean + Vector3.up * high);
            for (int k = 0; k < 3; k++) into.n.Add(Vector3.up);
            into.uv.Add(new Vector2(column, 0.1f)); into.uv.Add(new Vector2(column, 0.1f)); into.uv.Add(new Vector2(column, 0.7f));
            into.tri.Add(i0); into.tri.Add(i0 + 2); into.tri.Add(i0 + 1);
            into.tri.Add(i0); into.tri.Add(i0 + 1); into.tri.Add(i0 + 2);
            int pairs = 4;
            for (int k = 1; k <= pairs; k++)
            {
                float f = k / (pairs + 0.6f);
                var node = at + lean * f + Vector3.up * high * f;
                float turn = a + k * Mathf.PI * 0.5f;
                float size = high * 0.22f * (1.1f - 0.5f * f);
                for (int side = -1; side <= 1; side += 2)
                {
                    var outward = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * side;
                    Leaf(into, node, outward, size, size * 0.15f, size * 0.32f, -0.35f, column);
                }
            }
        }
    }

    static void Dock(TestGroundShape into, TestTuft t, ref int salt)
    {
        float column = (DockColumn + 0.5f) / Columns;
        int leaves = 5 + (int)(t.tone * 4f);
        for (int f = 0; f < leaves; f++)
        {
            salt++;
            float a = (f / (float)leaves + 0.3f * TestGround.Hash(salt, 1, 561)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
            var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            float reach = t.wide * 0.5f * (0.7f + 0.3f * (0.5f + 0.5f * TestGround.Hash(salt, 2, 561)));
            Leaf(into, t.at + Vector3.down * 0.02f, outward, reach, t.high * 0.45f, reach * 0.26f, 0.15f, column);
        }
        if (t.tone > 0.55f)
        {
            var stalk = t.at + Vector3.up * t.high * 1.6f;
            int i0 = into.v.Count;
            into.v.Add(t.at + new Vector3(-0.02f, 0f, 0f)); into.v.Add(t.at + new Vector3(0.02f, 0f, 0f)); into.v.Add(stalk + new Vector3(-0.04f, -t.high * 0.6f, 0f)); into.v.Add(stalk + new Vector3(0.04f, -t.high * 0.6f, 0f)); into.v.Add(stalk);
            for (int k = 0; k < 5; k++) into.n.Add(Vector3.up);
            for (int k = 0; k < 5; k++) into.uv.Add(new Vector2(column, 0.05f));
            into.tri.Add(i0); into.tri.Add(i0 + 2); into.tri.Add(i0 + 1); into.tri.Add(i0 + 1); into.tri.Add(i0 + 2); into.tri.Add(i0 + 3); into.tri.Add(i0 + 2); into.tri.Add(i0 + 4); into.tri.Add(i0 + 3);
            into.tri.Add(i0); into.tri.Add(i0 + 1); into.tri.Add(i0 + 2); into.tri.Add(i0 + 1); into.tri.Add(i0 + 3); into.tri.Add(i0 + 2); into.tri.Add(i0 + 2); into.tri.Add(i0 + 3); into.tri.Add(i0 + 4);
        }
    }

    public static Mesh Of(List<TestTuft> list)
    {
        var into = new TestGroundShape();
        int salt = 0;
        foreach (var t in list)
        {
            if (t.kind == TestTuftKind.Fern)
            {
                Fern(into, t, ref salt);
                continue;
            }
            if (t.kind == TestTuftKind.Nettle)
            {
                Nettle(into, t, ref salt);
                continue;
            }
            if (t.kind == TestTuftKind.Dock)
            {
                Dock(into, t, ref salt);
                continue;
            }
            bool rush = t.kind == TestTuftKind.Rush;
            int blades = rush ? 22 : 18 + (int)(t.tone * 14f);
            float column = rush ? (Tones - 0.5f) / Columns : (Mathf.Floor(t.tone * (Tones - 1)) + 0.5f) / Columns;
            for (int b = 0; b < blades; b++)
            {
                salt++;
                float a = (b / (float)blades + 0.3f * TestGround.Hash(salt, 1, 511)) * Mathf.PI * 2f + t.turn * Mathf.Deg2Rad;
                var outward = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float spread = t.wide * 0.5f * Mathf.Sqrt(TestGround.Hash(salt, 2, 511) * 0.5f + 0.5f) * (rush ? 0.4f : 0.6f);
                float high = t.high * (0.55f + 0.45f * (TestGround.Hash(salt, 3, 511) * 0.5f + 0.5f));
                float lean = rush ? 0.12f + 0.12f * TestGround.Hash(salt, 4, 511) : 0.35f + 0.3f * (TestGround.Hash(salt, 4, 511) * 0.5f + 0.5f);
                float wide = rush ? 0.008f : 0.012f + 0.008f * TestGround.Hash(salt, 5, 511);
                var foot = t.at + outward * spread + Vector3.down * 0.03f;
                var side = new Vector3(-outward.z, 0f, outward.x) * wide;
                var mid = foot + outward * high * lean * 0.45f + Vector3.up * high * 0.6f;
                var tip = foot + outward * high * lean * 1.3f + Vector3.up * high * (rush ? 1f : 0.82f);
                var normal = (Vector3.up + outward * 0.4f).normalized;
                int i0 = into.v.Count;
                into.v.Add(foot - side); into.v.Add(foot + side); into.v.Add(mid - side * 0.7f); into.v.Add(mid + side * 0.7f); into.v.Add(tip);
                for (int k = 0; k < 5; k++) into.n.Add(normal);
                into.uv.Add(new Vector2(column, 0.06f)); into.uv.Add(new Vector2(column, 0.06f)); into.uv.Add(new Vector2(column, 0.55f)); into.uv.Add(new Vector2(column, 0.55f)); into.uv.Add(new Vector2(column, 0.94f));
                into.tri.Add(i0); into.tri.Add(i0 + 2); into.tri.Add(i0 + 1);
                into.tri.Add(i0 + 1); into.tri.Add(i0 + 2); into.tri.Add(i0 + 3);
                into.tri.Add(i0 + 2); into.tri.Add(i0 + 4); into.tri.Add(i0 + 3);
            }
        }
        return into.Drawn("Test ground tufts");
    }
}
