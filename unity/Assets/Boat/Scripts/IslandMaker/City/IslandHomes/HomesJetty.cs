using System;
using System.Linq;
using UnityEngine;

// What the country hands share: a small village's jetty laid out from its landing to where a boat floats (HomesJetty), each people in its own wood; and a recipe's looks turned to another island's stuff (CountryLooks.Turned).
public static class HomesJetty
{
    public static void Lay(HomesLaying l, string plank, string old, string post, Action<KitRecipe> own = null)
    {
        Vector2 shore = l.laid.landing, sea = l.laid.seaward;
        float length = 6f;
        while (length < 22f && l.laid.ground.Height((shore + sea * length).x, (shore + sea * length).y) > -1.1f) length += 1f;
        const float level = 0.75f;
        var from = shore - sea * 1.2f;
        l.Put("the jetty", from, HomesLaying.Heading(sea), (r, seed) =>
        {
            for (float z = 0.5f; z <= length; z += 2.6f)
                foreach (float x in new[] { -0.75f, 0.75f })
                {
                    var p = from + sea * z;
                    BoneSkin.Rod(r, post, new Vector3(x, Mathf.Min(-0.8f, l.laid.ground.Height(p.x, p.y) - level - 0.5f), z), new Vector3(x, 0.1f + (z > length - 3f ? 0.7f : 0f), z), 0.17f, 0.15f);
                }
            r.Begin(KitPart.Floor, plank);
            for (float z = 0f; z < length; z += 0.42f) r.Add(SolidShape.Box, HomesHands.U(seed, (int)(z * 9f), 9931) < 0.3f ? old : plank, new Vector3(0.05f * KitNoise.Hash(seed, (int)(z * 9f), 9933), -0.05f, z + 0.2f), new Vector3(1.75f, 0.07f, 0.38f), Quaternion.Euler(0f, 2f * KitNoise.Hash(seed, (int)(z * 7f), 9935), 0f));
            own?.Invoke(r);
        }, level: level);
        l.laid.deck = (new[] { from, from + sea * length }, 0.85f, new[] { level, level });
    }
}

public static class CountryLooks
{
    public static void Turned(KitRecipe r, Func<string, string> to)
    {
        foreach (var list in new[] { r.near, r.block, r.within, r.inside, r.plain })
            for (int i = 0; i < list.Count; i++)
                if (to(list[i].look) is var look && look != list[i].look) list[i] = list[i].Looked(look);
        for (int i = 0; i < r.partLooks.Count; i++) r.partLooks[i] = to(r.partLooks[i]);
        var grown = r.grown.ToList();
        r.grown.Clear();
        foreach (var g in grown)
        {
            string look = to(g.look);
            var into = r.grown.Find(o => o.look == look && o.shown == g.shown && o.within == g.within);
            if (into == null)
            {
                r.grown.Add(look == g.look ? g : g.Looked(look));
                continue;
            }
            int from = into.vertices.Count;
            into.vertices.AddRange(g.vertices);
            into.normals.AddRange(g.normals);
            into.uvs.AddRange(g.uvs);
            foreach (int i in g.triangles) into.triangles.Add(from + i);
        }
    }
}
