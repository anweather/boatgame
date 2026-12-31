// The rocks of seed 1's home, wreck and forest islands (B82) in the core, on each plan's own ground and clear of nothing else, kept as a table: their count by kind and the bits of every point, normal, colour and rock laid (R21: the same table as before IslandRocks read Seeded.Unit and the plan's wash-up height in place of Islands.Unit and WashUp.AboveSea).
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class IslandRocksTests
{
    const int Seed = 1;

    static readonly string[] Kept =
    {
        "home: 4978 rocks outcrop 0 boulder 4574 scree 244 stone 160 column 0 block 0; 886992 points, 329097 far; rocks c791fe328b76fcaf points 5875db5dd8708f22 normals 2668d05f02dfefdd colours a53e30b25c70cabc tris ed29901f20d672a5 far 6bbb101778ada7e3 6586494a668f503a 3186bcc3a013b21a 2da4613d54112123",
        "wreck: 0 rocks outcrop 0 boulder 0 scree 0 stone 0 column 0 block 0; 0 points, 0 far; rocks cbf29ce484222325 points cbf29ce484222325 normals cbf29ce484222325 colours cbf29ce484222325 tris cbf29ce484222325 far cbf29ce484222325 cbf29ce484222325 cbf29ce484222325 cbf29ce484222325",
        "forest: 2631 rocks outcrop 153 boulder 545 scree 559 stone 47 column 608 block 719; 308484 points, 85545 far; rocks 64c0b8f95eeaecf0 points 614621bdd578b8c1 normals ed45626d3c7c2612 colours 92c37329e0ef15f4 tris 87ef50adda61e161 far 54a3d65937a55a66 e1dffd36007c1d5b 85aadb50c649a9e4 145e79d4e20f3462",
    };

    public static string[] Table()
    {
        var plans = new (string name, IslandPlan plan)[] { ("home", IslandPlan.Home(Seed)), ("wreck", IslandPlan.Wreck(Seed)), ("forest", IslandPlan.Forest(Seed)) };
        var lines = new List<string>();
        foreach (var (name, plan) in plans)
        {
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            var made = IslandRocks.Build(plan, heights, n, step, null);
            var kinds = new int[6];
            ulong rocks = Bits.Start;
            foreach (var r in made.rocks)
            {
                kinds[(int)r.kind]++;
                rocks = Bits.Add(Bits.Add(Bits.Add(Bits.Add(rocks, r.at), r.size), r.turn), r.first, r.count, (int)r.kind);
            }
            var line = new StringBuilder($"{name}: {made.rocks.Count} rocks");
            for (int k = 0; k < kinds.Length; k++) line.Append($" {((IslandRocks.Kind)k).ToString().ToLowerInvariant()} {kinds[k]}");
            line.Append($"; {made.verts.Length} points, {made.farVerts.Length} far; rocks {rocks:x16}");
            line.Append($" points {Bits.Of(made.verts):x16} normals {Bits.Of(made.normals):x16} colours {Bits.Of(made.colors):x16} tris {Bits.Of(made.tris):x16}");
            line.Append($" far {Bits.Of(made.farVerts):x16} {Bits.Of(made.farNormals):x16} {Bits.Of(made.farColors):x16} {Bits.Of(made.farTris):x16}");
            lines.Add(line.ToString());
        }
        return lines.ToArray();
    }

    [Test]
    public void TheRocksOfTheFirstThreeIslandsAreTheKeptTable()
    {
        var table = Table();
        foreach (var l in table) TestContext.Out?.WriteLine(l);
        Assert.AreEqual(Kept, table);
    }

    static class Bits
    {
        public const ulong Start = 14695981039346656037UL;

        public static ulong Add(ulong h, params int[] values)
        {
            unchecked
            {
                foreach (int v in values)
                    for (int b = 0; b < 4; b++) h = (h ^ (byte)(v >> (8 * b))) * 1099511628211UL;
            }
            return h;
        }

        static int F(float f) => System.BitConverter.SingleToInt32Bits(f);

        public static ulong Add(ulong h, Vector3 v) => Add(h, F(v.x), F(v.y), F(v.z));
        public static ulong Add(ulong h, Quaternion q) => Add(h, F(q.x), F(q.y), F(q.z), F(q.w));

        public static ulong Of(Vector3[] a)
        {
            ulong h = Start;
            foreach (var v in a) h = Add(h, v);
            return h;
        }

        public static ulong Of(Color[] a)
        {
            ulong h = Start;
            foreach (var c in a) h = Add(h, F(c.r), F(c.g), F(c.b), F(c.a));
            return h;
        }

        public static ulong Of(int[] a)
        {
            ulong h = Start;
            foreach (int v in a) h = Add(h, v);
            return h;
        }
    }
}
