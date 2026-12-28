using UnityEngine;

// The taro of the gardens behind home's village with a drawn edge (#1709, -cut-leaves): the same plant from the same numbers as IslandPlantShapes.Taro, each leaf a few faces cut from the sheet's picture of one (Leaves/CutLeaves.cs), the stalks from the strip beside it; far off, a leaf is two faces.
public static partial class IslandPlantShapes
{
    public static ForestShapes.Shape CutTaro(int shape, Level level)
    {
        var b = new PlantBrush(20900 + shape * 43);
        var s = b.shape;
        int leaves = By(level, 7, 5, 4);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.39996f + shape, high = b.U(0.45f, 0.95f), out2 = b.U(0.18f, 0.42f), size = b.U(0.32f, 0.46f), beat = b.U() * 6.28f, droop = b.U(0.35f, 0.95f), lean = b.U(-0.5f, 0.5f), lit = Mathf.Lerp(0.2f, 1f, Mathf.InverseLerp(0.45f, 0.95f, high)) * b.U(0.75f, 1f);
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var top = w * out2 + V(0f, high, 0f);
            b.Stem(V(0f, 0f, 0f), top, By(level, 14, 20, 28) * 0.001f, Color.white, 0.7f, 0.2f);
            while (s.cut.Count < s.verts.Count) s.cut.Add(CutLeaves.Stalk(0.35f, 0.15f));
            var way = (w + Vector3.down * droop).normalized;
            var side = Vector3.Cross(way, Vector3.up).normalized;
            var up = Vector3.Cross(side, way).normalized;
            var spray = (k + shape) % 5 == 3 ? LeafSpray.TaroTorn : LeafSpray.Taro;
            float length = size * 1.75f;
            float bright = b.U(0.8f, 1.08f);
            var tone = new Color(bright * b.U(0.9f, 1.08f), bright, bright * b.U(0.85f, 1.1f));
            if (b.U() < 0.05f) tone = new Color(1.5f, 1.05f, 0.5f);
            float turned = b.U() < 0.5f ? -1f : 1f;
            int first = s.verts.Count;
            var corners = level == Level.Whole ? CutLeaves.TaroCorners : CutLeaves.TaroFar;
            foreach (var (across, along, lift) in corners)
            {
                b.Corner(top + side * (across * length) - way * (along * length) + up * (lift * length) + Vector3.up * (lean * across * length), (up * 0.8f + Vector3.up * 0.3f - side * (across * 1.5f)).normalized, tone, 0.4f + 0.6f * Mathf.Abs(along), 0.35f, beat);
                s.cut.Add(CutLeaves.Corner(spray, CutLeaves.TaroMiddle + turned * across, CutLeaves.TaroHeld + along, lit * (1f - 0.35f * Mathf.Max(0f, along)), 0.2f + 0.8f * Mathf.Abs(along)));
            }
            var faces = level == Level.Whole ? CutLeaves.TaroFaces : CutLeaves.TaroFarFaces;
            for (int i = 0; i < faces.Length; i += 3) b.Tri(first + faces[i], first + faces[i + 1], first + faces[i + 2]);
        }
        return b.Done(0.15f);
    }
}
