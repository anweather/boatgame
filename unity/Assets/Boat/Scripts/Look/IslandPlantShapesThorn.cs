using UnityEngine;
using static IslandPlantPalette;

// The shapes of Thorn scrub's plants (#202): the umbrella thorn, flat as a table on thin forked limbs, bare thornbushes, candelabra spurge, aloes with red pokers, dry gold grass, stoneflower mats in pink and orange, tumbleweeds, a dead thorn with nothing left but its limbs, red stones; and the jar tree, a ribbed clay-red pot taller than a man, narrow at the neck, with a few stiff twigs of round leaves out of its mouth.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape UmbrellaThorn(int shape, Level level)
    {
        var b = new PlantBrush(7100 + shape * 37);
        float high = shape == 2 ? 3.4f : 4.4f, wide = shape == 1 ? 3.5f : 3f;
        var fork = V(0.25f, high * 0.36f, 0.1f);
        if (level == Level.Far) b.Stem(V(0f, 0f, 0f), V(0.2f, high, 0f), 0.22f, AcaciaBark);
        else b.Tube(new[] { V(0f, -0.15f, 0f), V(-0.05f, high * 0.18f, 0f), fork }, new[] { 0.3f, 0.2f, 0.18f }, By(level, 7, 5, 3), AcaciaBark * 0.75f, AcaciaBark, 0.25f);
        int limbs = 5;
        for (int k = 0; k < limbs; k++)
        {
            float a = k * 2f * Mathf.PI / limbs + shape, reach = wide * b.U(0.45f, 0.72f), top = high * b.U(0.9f, 1.02f);
            var elbow = fork + V(Mathf.Sin(a) * reach * 0.42f, (top - fork.y) * 0.62f, Mathf.Cos(a) * reach * 0.42f);
            var end = V(Mathf.Sin(a) * reach + fork.x, top, Mathf.Cos(a) * reach);
            if (level == Level.Whole)
            {
                b.Tube(new[] { fork, elbow, end }, new[] { 0.12f, 0.08f, 0.03f }, 4, AcaciaBark, AcaciaBarkTop, 0.2f);
                b.Stem(elbow, end + V(Mathf.Cos(a) * 0.9f, 0.05f, -Mathf.Sin(a) * 0.9f), 0.035f, AcaciaBarkTop);
            }
            else if (level == Level.Low) b.Stem(fork, end, 0.08f, AcaciaBarkTop);
            Table(b, end + V(0f, 0.12f, 0f), V(wide * 0.42f, 0.3f, wide * 0.42f), level);
        }
        Table(b, V(fork.x, high * 1.06f, 0f), V(wide * 0.5f, 0.34f, wide * 0.5f), level);
        return b.Done(0.3f);
    }

    static void Table(PlantBrush b, Vector3 at, Vector3 size, Level level)
    {
        b.Lump(at, V(size.x, size.y * 0.6f, size.z) * (level == Level.Far ? 1.05f : 0.72f), By(level, 7, 6, 6), 2, AcaciaCore, level == Level.Far ? Color.Lerp(AcaciaDeep, AcaciaLit, 0.6f) : AcaciaDeep, 0.45f, 0.15f, 0.5f);
        int count = By(level, 74, 22, 0);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f, r = Mathf.Sqrt((k + b.U()) / count) * 1.05f;
            var p = at + V(Mathf.Sin(a) * r * size.x, size.y * (0.85f * (1f - r * r) + b.U(-0.45f, 0.15f)), Mathf.Cos(a) * r * size.z);
            b.Kite(p, V(Mathf.Sin(a + b.U(-1f, 1f)), b.U(0f, 0.35f), Mathf.Cos(a + b.U(-1f, 1f))), (Vector3.up + V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.35f * r).normalized, By(level, 42, 88, 0) * 0.01f, By(level, 17, 42, 0) * 0.01f, AcaciaDeep, Color.Lerp(AcaciaDeep, AcaciaLit, b.U(0.55f, 1.1f)), 0.25f, 0.1f);
        }
    }

    static ForestShapes.Shape JarTree(int shape, Level level)
    {
        var b = new PlantBrush(7500 + shape * 41);
        float[] high = { -0.15f, 0.15f, 0.7f, 1.35f, 1.95f, 2.45f, 2.75f, 3f, 3.16f };
        float[] wide = shape == 0 ? new[] { 0.62f, 0.85f, 1.18f, 1.22f, 0.98f, 0.6f, 0.4f, 0.42f, 0.5f } : new[] { 0.5f, 0.64f, 0.84f, 0.92f, 0.86f, 0.66f, 0.42f, 0.38f, 0.46f };
        float tall = shape == 0 ? 1f : 1.25f;
        int sides = By(level, 16, 8, 6), every = By(level, 1, 2, 4);
        int first = b.shape.verts.Count, rings = 0;
        for (int k = 0; k < high.Length; k += every, rings++)
        {
            float slope = k + 1 < high.Length ? (wide[k] - wide[k + 1]) / Mathf.Max(high[k + 1] - high[k], 0.01f) : -0.6f;
            for (int s = 0; s < sides; s++)
            {
                float a = s * 2f * Mathf.PI / sides;
                bool rib = level == Level.Whole && s % 2 == 0;
                float r = wide[k] * (rib ? 1.05f : level == Level.Whole ? 0.95f : 1f);
                var n = V(Mathf.Sin(a), Mathf.Clamp(slope, -1f, 1f) * 0.7f, Mathf.Cos(a)).normalized;
                var c = Color.Lerp(JarFoot, k >= 5 ? JarNeck : JarSide, Mathf.Clamp01(k / 4f));
                if (level == Level.Whole && !rib) c = Color.Lerp(c, JarRib, 0.7f);
                b.Corner(V(Mathf.Sin(a) * r, high[k] * tall, Mathf.Cos(a) * r), n, c * b.U(0.92f, 1.08f));
            }
        }
        for (int k = 0; k + 1 < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + k * sides + s, c = first + k * sides + (s + 1) % sides;
                b.Tri(a, a + sides, c);
                b.Tri(c, a + sides, c + sides);
            }
        var mouth = V(0f, 3.05f * tall, 0f);
        if (level != Level.Far) b.Fan(mouth, Vector3.up, 0.44f, 8, JarFoot * 0.25f, JarFoot * 0.6f, 0f, 0f);
        int twigs = By(level, 7, 5, 4);
        for (int k = 0; k < twigs; k++)
        {
            float a = k * 2.39996f + shape, up = b.U(0.7f, 1.2f), lng = b.U(0.9f, 1.4f);
            var end = mouth + PlantBrush.Way(a, up) * lng;
            b.Stem(mouth + V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.25f, end, 0.045f, JarFoot);
            int leaves = By(level, 11, 4, 2);
            for (int i = 0; i < leaves; i++)
            {
                float t = Mathf.Lerp(0.45f, 1.05f, i / (float)leaves), turn = i * 2.4f;
                var w = V(Mathf.Sin(turn), 0.5f, Mathf.Cos(turn)).normalized;
                b.Fan(Vector3.Lerp(mouth, end, t) + w * 0.16f, w, By(level, 15, 27, 44) * 0.01f, By(level, 6, 5, 4), JarLeaf, JarLeafLit, 0.15f, 0.25f);
            }
            if (level == Level.Whole && k % 2 == 0) b.Fan(end + V(0f, 0.08f, 0f), PlantBrush.Way(a, 0.9f), 0.13f, 6, JarTreeTouchA, JarBloom, 0.4f, 0.2f);
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape Thornbush(int shape, Level level)
    {
        var b = new PlantBrush(7900 + shape * 43);
        int stems = By(level, 11, 7, 4);
        if (level != Level.Whole) b.Lump(V(0f, 0.75f, 0f), V(0.75f, 0.42f, 0.75f), 6, 2, TwigDark, ThornLeaf, 0.5f, 0.1f, 0.4f);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f, up = b.U(0.55f, 1.3f), lng = b.U(1f, 1.55f);
            var end = PlantBrush.Way(a, up) * lng;
            b.Stem(V(0f, 0f, 0f), end, By(level, 22, 34, 50) * 0.001f, k % 2 == 0 ? TwigDark : TwigPale, 0.4f, 0.1f);
            if (level == Level.Whole)
                for (int i = 0; i < 3; i++)
                {
                    var from = end * b.U(0.35f, 0.8f);
                    b.Stem(from, from + PlantBrush.Way(a + b.U(-1.4f, 1.4f), b.U(0.1f, 1.2f)) * 0.45f, 0.012f, TwigPale);
                }
            int leaves = By(level, 7, 3, 1);
            for (int i = 0; i < leaves; i++)
            {
                var p = end * b.U(0.55f, 1.05f) + V(b.U(-0.22f, 0.22f), b.U(-0.1f, 0.2f), b.U(-0.22f, 0.22f));
                b.Kite(p, V(b.U(-1f, 1f), b.U(0f, 0.8f), b.U(-1f, 1f)), (p.normalized + Vector3.up).normalized, By(level, 15, 34, 60) * 0.01f, By(level, 8, 20, 40) * 0.01f, ThornLeaf, ThornLeafLit, 0.2f);
            }
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape Candelabra(int shape, Level level)
    {
        var b = new PlantBrush(8300 + shape * 47);
        int sides = By(level, 5, 4, 3), arms = shape == 0 ? 9 : 6;
        float high = shape == 0 ? 2.7f : 2f;
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0f, high * 0.35f, 0f), V(0f, high, 0f) }, new[] { 0.17f, 0.14f, 0.1f }, sides, TwigDark, SpurgeLit, 0.1f);
        for (int k = 0; k < arms; k++)
        {
            float a = k * 2.39996f, from = high * Mathf.Lerp(0.22f, 0.55f, k / (float)arms), out2 = b.U(0.4f, 0.85f), top = high * b.U(0.82f, 1.08f);
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var elbow = V(0f, from, 0f) + w * out2 + V(0f, 0.12f, 0f);
            var end = V(0f, top, 0f) + w * (out2 * 1.1f);
            if (level == Level.Far) b.Stem(V(0f, from, 0f), end, 0.1f, SpurgeLit);
            else b.Tube(level == Level.Whole ? new[] { V(0f, from, 0f), elbow, Vector3.Lerp(elbow, end, 0.5f), end } : new[] { V(0f, from, 0f), elbow, end }, level == Level.Whole ? new[] { 0.06f, 0.09f, 0.1f, 0.05f } : new[] { 0.06f, 0.09f, 0.06f }, By(level, 5, 3, 3), SpurgeDeep, SpurgeLit, 0.05f);
            if (level != Level.Far) b.Fan(end + V(0f, 0.04f, 0f), Vector3.up, By(level, 7, 11, 0) * 0.01f, 5, SpurgeTip, SpurgeTip * 0.8f, -0.4f, 0f);
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape Aloe(int shape, Level level)
    {
        var b = new PlantBrush(8700 + shape * 53);
        int leaves = By(level, 17, 10, 6);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f, up = Mathf.Lerp(0.2f, 1.35f, k / (float)leaves);
            b.Blade(V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.04f, PlantBrush.Way(a, up), b.U(0.46f, 0.62f), By(level, 95, 125, 190) * 0.001f, -0.35f, AloeDeep, k % 3 == 0 ? AloeRust : AloeLit, By(level, 2, 1, 1));
        }
        int spikes = shape == 0 ? 2 : 1;
        for (int s = 0; s < spikes; s++)
        {
            var top = V(0.12f - 0.24f * s, 1.05f - 0.18f * s, 0.06f);
            b.Stem(V(0f, 0.1f, 0f), top, 0.014f, AloeRust, 0.6f, 0.1f);
            int bells = By(level, 24, 7, 2);
            for (int k = 0; k < bells; k++)
            {
                float t = Mathf.Lerp(0.62f, 1.02f, k / (float)bells), a = k * 2.4f;
                b.Kite(Vector3.Lerp(V(0f, 0.1f, 0f), top, t), V(Mathf.Sin(a), Mathf.Lerp(-1.4f, 0.3f, (t - 0.62f) * 2.5f), Mathf.Cos(a)), V(Mathf.Sin(a), 1f, Mathf.Cos(a)).normalized, By(level, 7, 12, 22) * 0.01f, By(level, 25, 55, 110) * 0.001f, PokerTop, Color.Lerp(PokerLow, PokerTop, (t - 0.62f) * 2.5f), 0.05f, 0f);
            }
        }
        return b.Done(0.1f);
    }

    static ForestShapes.Shape DryGrass(int shape, Level level)
    {
        var b = new PlantBrush(9100 + shape * 59);
        int tufts = By(level, 3, 3, 2), blades = By(level, 8, 4, 3);
        for (int k = 0; k < tufts; k++)
        {
            float a = k * 2.39996f + shape, r = 0.72f * Mathf.Sqrt((k + 0.3f) / tufts), tall = b.U(0.6f, 1.15f) * (shape == 2 ? 0.65f : 1f);
            var foot = V(Mathf.Sin(a) * r, -0.03f, Mathf.Cos(a) * r);
            for (int i = 0; i < blades; i++)
                b.Blade(foot + V(b.U(-0.06f, 0.06f), 0f, b.U(-0.06f, 0.06f)), PlantBrush.Way(i * 2.39996f + k, b.U(0.85f, 1.45f)), 0.68f * tall, By(level, 20, 55, 130) * 0.001f, 0.55f, StrawLow, i % 3 == 0 ? StrawTip : StrawMid, By(level, 2, 1, 1));
        }
        return b.Done(0.5f);
    }

    static ForestShapes.Shape Stoneflower(int shape, Level level)
    {
        var b = new PlantBrush(9500 + shape * 61);
        var petal = shape == 0 ? FlowerPink : shape == 1 ? FlowerOrange : FlowerCream;
        for (int k = 0; k < By(level, 26, 10, 4); k++)
        {
            float a = k * 2.39996f, r = 0.8f * Mathf.Sqrt(b.U());
            b.Kite(V(Mathf.Sin(a) * r, 0.02f, Mathf.Cos(a) * r), V(b.U(-1f, 1f), 0.35f, b.U(-1f, 1f)), Vector3.up, By(level, 11, 30, 60) * 0.01f, By(level, 5, 22, 48) * 0.01f, MatLeafRed, MatLeaf, 0f, 0f);
        }
        int blooms = By(level, 17, 9, 5);
        for (int k = 0; k < blooms; k++)
        {
            float a = k * 2.39996f + 1f, r = 0.8f * Mathf.Sqrt((k + b.U()) / blooms);
            b.Fan(V(Mathf.Sin(a) * r, b.U(0.06f, 0.12f), Mathf.Cos(a) * r), V(b.U(-0.3f, 0.3f), 1f, b.U(-0.3f, 0.3f)), By(level, 55, 105, 180) * 0.001f, By(level, 6, 5, 4), Color.Lerp(FlowerCream, petal, 0.35f), petal, By(level, 25, 10, 10) * 0.01f, 0f, level == Level.Whole ? 0.42f : 1f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape Tumbleweed(int shape, Level level)
    {
        var b = new PlantBrush(9900 + shape * 67);
        float r = shape == 0 ? 0.42f : 0.3f;
        int hoops = By(level, 26, 12, 6);
        for (int k = 0; k < hoops; k++)
        {
            var w = PlantBrush.Way(k * 2.39996f, Mathf.Asin(1f - 2f * (k + 0.5f) / hoops));
            var side = Vector3.Cross(w, V(0.3f, 1f, 0.2f)).normalized;
            b.Kite(V(0f, r * 0.92f, 0f) + w * r - side * r * 0.75f, side - w * 0.1f, w, r * 1.5f, By(level, 25, 60, 140) * 0.001f, TwigPale, StrawMid, 0.05f, 0f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape DeadThorn(int shape, Level level)
    {
        var b = new PlantBrush(10300 + shape * 71);
        Color low = DeadThornLow, high = DeadThornHigh;
        var top = V(0.4f, 2.2f, 0.1f);
        b.Tube(new[] { V(0f, -0.1f, 0f), V(0.12f, 1.1f, 0f), top }, new[] { 0.24f, 0.17f, 0.1f }, By(level, 6, 4, 3), low, high, 0.3f);
        for (int k = 0; k < By(level, 8, 5, 3); k++)
        {
            float a = k * 2.39996f + shape, from = b.U(0.45f, 1f), lng = b.U(1.1f, 2.1f);
            var root = Vector3.Lerp(V(0.12f, 1.1f, 0f), top, from);
            var elbow = root + PlantBrush.Way(a, b.U(0.2f, 0.7f)) * lng * 0.55f;
            var end = elbow + PlantBrush.Way(a + b.U(-0.6f, 0.6f), b.U(0.3f, 1.1f)) * lng * 0.6f;
            if (level == Level.Whole)
            {
                b.Tube(new[] { root, elbow, end }, new[] { 0.08f, 0.05f, 0.012f }, 4, high, high, 0.2f);
                b.Stem(elbow, elbow + PlantBrush.Way(a + 1.3f, 0.5f) * 0.7f, 0.02f, high);
            }
            else b.Stem(root, end, By(level, 0, 40, 70) * 0.001f, high);
        }
        return b.Done(0.05f);
    }

    static ForestShapes.Shape RedStones(int shape, Level level)
    {
        var b = new PlantBrush(10700 + shape * 73);
        int count = By(level, 6, 4, 2);
        for (int k = 0; k < count; k++)
        {
            float a = k * 2.39996f + shape, r = k == 0 ? 0f : b.U(0.4f, 1f), s = k == 0 ? 0.34f : b.U(0.06f, 0.17f);
            bool quartz = k % 4 == 3;
            b.Stone(V(Mathf.Sin(a) * r, s * 0.25f, Mathf.Cos(a) * r), V(s * b.U(1f, 1.4f), s * (shape == 1 ? 0.45f : 0.75f), s), By(level, k == 0 ? 7 : 5, 4, 4), By(level, 3, 2, 2), quartz ? QuartzPale * 0.8f : RedLow, quartz ? QuartzPale : RedHigh, 0.4f);
        }
        return b.Done(0f);
    }
}
