using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Every one of one small shape in the city under the sea (brief 361), a coral, a jar, a lamp, kept by the box of the table of sight it stands in, so that a box seen draws a run of them: each one's place and size, its lean, its turn, its colour and the light laid on it.
public struct DeepOne
{
    public Vector4 at, lean, colour, light;

    public void Take(int k, float v)
    {
        if (k < 4) at[k] = v;
        else if (k < 8) lean[k - 4] = v;
        else if (k < 11) colour[k - 8] = v;
        else light[k - 11] = v;
    }
}

public sealed class DeepThings
{
    public string shape;
    public DeepOne[] ones = System.Array.Empty<DeepOne>();
    public int[] boxes = System.Array.Empty<int>(), firsts = { 0 };

    public static DeepThings Of(string shape, List<DeepLaid> laid)
    {
        var t = new DeepThings
        {
            shape = shape,
            ones = laid.Select(l => new DeepOne
            {
                at = new Vector4(l.thing.at.x, l.thing.at.y, l.thing.at.z, l.thing.size), lean = new Vector4(l.lean.x, l.lean.y, l.lean.z, l.thing.turn * Mathf.Deg2Rad),
                colour = new Vector4(l.thing.colour.r, l.thing.colour.g, l.thing.colour.b, 1f), light = new Vector4(DeepMesh.Rooted(l.lamp.x), DeepMesh.Rooted(l.lamp.y), DeepMesh.Rooted(l.lamp.z), l.sky),
            }).ToArray(),
        };
        t.Boxed(laid.Select(l => l.box).ToArray());
        return t;
    }

    void Boxed(int[] of)
    {
        var b = new List<int>();
        var f = new List<int>();
        for (int i = 0; i < of.Length; i++)
        {
            if (i > 0 && of[i] == of[i - 1]) continue;
            b.Add(of[i]);
            f.Add(i);
        }
        f.Add(of.Length);
        (boxes, firsts) = (b.ToArray(), f.ToArray());
    }

    const float Mm = 1000f, Fine = 4096f, Eight = 255f;

    static readonly float[] Apart = { Mm, Mm, Mm, Fine, Fine, Fine, Fine, Fine, Eight, Eight, Eight, Eight, Eight, Eight, Eight };

    static float Said(in DeepOne o, int k) => k < 4 ? o.at[k] : k < 8 ? o.lean[k - 4] : k < 11 ? o.colour[k - 8] : o.light[k - 11];

    public void Write(TownPacked w)
    {
        TownWords.Word(w, shape);
        w.Say(ones.Length);
        w.Say(boxes.Length);
        foreach (int b in boxes) w.Say(b);
        foreach (int f in firsts) w.Say(f);
        for (int k = 0; k < Apart.Length; k++) w.Grid(ones.Select(o => Mathf.RoundToInt(Said(o, k) * Apart[k])).ToArray(), 1);
    }

    public static DeepThings Read(TownPacked.Read r)
    {
        var t = new DeepThings { shape = TownWords.Word(r) };
        t.ones = new DeepOne[r.Int()];
        t.boxes = new int[r.Int()];
        t.firsts = new int[t.boxes.Length + 1];
        for (int i = 0; i < t.boxes.Length; i++) t.boxes[i] = r.Int();
        for (int i = 0; i < t.firsts.Length; i++) t.firsts[i] = r.Int();
        for (int k = 0; k < Apart.Length; k++)
        {
            var v = r.Grid(1, t.ones.Length);
            for (int i = 0; i < v.Length; i++) t.ones[i].Take(k, v[i] / Apart[k]);
        }
        for (int i = 0; i < t.ones.Length; i++) t.ones[i].colour.w = 1f;
        return t;
    }
}
