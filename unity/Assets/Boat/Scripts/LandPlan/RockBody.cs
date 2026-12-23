// What a skin is drawn over and a falling stone lands on (#1661, #1660): a body of rock that says whether a place is stone, which way the stone faces where it meets the air, and whether a skin may pass near a place. BrokenBody is rock cut into blocks some of which are gone: between two blocks the crack's own plane is the face, within one block the old face's slope is.
using System;
using UnityEngine;

public interface IRockBody
{
    bool Solid(Vector3 p);
    Vector3 Slope(Vector3 p);
    Vector3 Side(Vector3 rock, Vector3 air, Vector3 at);
    bool Near(Vector3 middle, float reach);
    void Grid(float step);
}

public sealed class BrokenBody : IRockBody
{
    readonly RockTree tree;
    readonly bool[] gone;
    readonly Func<Vector3, float> face;
    float small;

    public BrokenBody(RockTree tree, bool[] gone, Func<Vector3, float> face)
    {
        this.tree = tree;
        this.gone = gone;
        this.face = face;
    }

    public void Grid(float step) => small = 0.45f * step;

    public bool Solid(Vector3 p) => face(p) < 0f && (gone == null || !gone[tree.LeafAt(p)]);

    public Vector3 Slope(Vector3 p)
    {
        const float e = 0.06f;
        return new Vector3(face(p + Vector3.right * e) - face(p - Vector3.right * e), face(p + Vector3.up * e) - face(p - Vector3.up * e), face(p + Vector3.forward * e) - face(p - Vector3.forward * e)).normalized;
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at)
    {
        if (tree == null || tree.LeafAt(rock) == tree.LeafAt(air)) return Slope(at);
        if ((gone == null || !gone[tree.LeafAt(air)]) && face(air) < small) return Slope(rock);
        var cut = tree.Between(rock, air);
        return Vector3.Dot(cut.n, air - rock) >= 0f ? cut.n : -cut.n;
    }

    public bool Near(Vector3 middle, float reach)
    {
        float f = face(middle), far = reach * 1.6f + 0.8f;
        if (f > far) return false;
        if (f >= -far) return true;
        if (gone == null || f < -900f) return false;
        for (int t = 0; t < 27; t++)
            if (gone[tree.LeafAt(middle + new Vector3(t % 3 - 1, t / 3 % 3 - 1, t / 9 - 1) * (reach / 1.74f))]) return true;
        return false;
    }
}
