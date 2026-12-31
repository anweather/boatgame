using System.Collections.Generic;
using UnityEngine;

// What is seen of the throwing (-between-two): the hoop between its two posts, swinging when something went through, and for a while on the ground the wet of a spilt bucket or a broken egg. Built from the kit's own looks; nothing is written and nothing counted.
public sealed class LooseSeen : MonoBehaviour
{
    public const float SplatFor = 14f, Wet = 1.1f, Yolk = 0.2f, Drops = 7, FliesFor = 0.55f;
    const int HoopParts = 14;

    sealed class Splat
    {
        public Transform look;
        public double at;
        public float wide;
        public readonly List<(Transform drop, Vector3 going)> drops = new();
    }

    readonly List<Splat> splats = new();
    Transform hoop;
    double rung = double.NegativeInfinity;
    ThrowingPlace place;

    static Transform Bare(Transform under, PrimitiveType shape, Vector3 at, Vector3 size, string look)
    {
        var go = GameObject.CreatePrimitive(shape);
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(under, false);
        go.transform.localPosition = at;
        go.transform.localScale = size;
        go.GetComponent<MeshRenderer>().sharedMaterial = KitDrawn.Material(look);
        return go.transform;
    }

    public void Lays(ThrowingPlace there)
    {
        place = there;
        if (there == null) return;
        var across = new Vector3(there.way.y, 0f, -there.way.x);
        var foot = there.hoop + Vector3.down * ThrowingPlace.HoopHigh;
        float half = ThrowingPlace.PostsApart * 0.5f, top = ThrowingPlace.HoopHigh + ThrowingPlace.HoopWide * 0.5f + 0.35f;
        for (int side = -1; side <= 1; side += 2)
            KitDrawn.Post(transform, foot + across * (side * half) + Vector3.down * 0.4f, foot + across * (side * half) + Vector3.up * (top + 0.15f), 0.11f, KitDrawn.Material(CityLooks.Pole));
        KitDrawn.Post(transform, foot - across * (half + 0.2f) + Vector3.up * top, foot + across * (half + 0.2f) + Vector3.up * top, 0.09f, KitDrawn.Material(CityLooks.Pole));
        hoop = new GameObject("The hoop").transform;
        hoop.SetParent(transform, false);
        hoop.SetPositionAndRotation(foot + Vector3.up * top, Quaternion.LookRotation(new Vector3(there.way.x, 0f, there.way.y)));
        float round = ThrowingPlace.HoopWide * 0.5f + 0.04f, down = there.hoop.y - hoop.position.y;
        for (int i = 0; i < HoopParts; i++)
        {
            float a = i * 2f * Mathf.PI / HoopParts;
            Bare(hoop, PrimitiveType.Cube, new Vector3(Mathf.Sin(a) * round, down + Mathf.Cos(a) * round, 0f), new Vector3(round * 0.5f, 0.07f, 0.07f), CityLooks.DarkWood).localRotation = Quaternion.Euler(0f, 0f, -a * Mathf.Rad2Deg);
        }
        Bare(hoop, PrimitiveType.Cube, new Vector3(0f, (down + round) * 0.5f, 0f), new Vector3(0.03f, -(down + round), 0.03f), CityLooks.Pole);
        Bare(hoop, PrimitiveType.Sphere, new Vector3(0f, down + round - 0.08f, 0f), Vector3.one * 0.12f, CityLooks.LampGlass);
    }

    public void Rings(double now)
    {
        if (now >= rung && now - rung < 0.3) return;
        rung = now;
        Sounds.Once("Bell: rung", place.hoop, 0.5f, 1.6f, 3f, 80f);
    }

    public void Splats(Vector3 at, bool egg)
    {
        var s = new Splat { at = GameClock.Now, wide = egg ? Yolk : Wet };
        var look = egg ? CityLooks.LampGlass : CityLooks.DarkWood;
        s.look = Bare(transform, PrimitiveType.Cylinder, at, Vector3.one * 0.01f, look);
        for (int i = 0; i < Drops; i++)
        {
            float a = i * 2f * Mathf.PI / Drops;
            s.drops.Add((Bare(transform, PrimitiveType.Sphere, at, Vector3.one * (egg ? 0.02f : 0.05f), look), new Vector3(Mathf.Sin(a), 1.7f + 0.3f * (i % 3), Mathf.Cos(a)) * (egg ? 0.7f : 1.5f)));
        }
        splats.Add(s);
        Sounds.Once(egg ? "Peg: knock" : "Fire: hiss", at, egg ? 0.35f : 0.3f, egg ? 2.2f : 0.7f, 2f, 30f);
    }

    public void Shows(double now)
    {
        if (hoop != null && now - rung < ThrowingPlace.Swings + 0.2) hoop.localRotation = Quaternion.LookRotation(new Vector3(place.way.x, 0f, place.way.y)) * Quaternion.Euler(ThrowingPlace.Swung(now - rung), 0f, 0f);
        for (int i = splats.Count - 1; i >= 0; i--)
        {
            var s = splats[i];
            float t = (float)(now - s.at);
            if (t > SplatFor || t < 0f)
            {
                Gone(s);
                splats.RemoveAt(i);
                continue;
            }
            float wide = s.wide * Mathf.SmoothStep(0f, 1f, t * 5f) * Mathf.Clamp01((SplatFor - t) * 0.5f);
            s.look.localScale = new Vector3(wide, 0.006f, wide);
            foreach (var (drop, going) in s.drops)
            {
                bool flies = t < FliesFor;
                if (drop.gameObject.activeSelf != flies) drop.gameObject.SetActive(flies);
                if (flies) drop.position = s.look.position + going * t + Vector3.down * (4.9f * t * t);
            }
        }
    }

    static void Gone(Splat s)
    {
        Destroy(s.look.gameObject);
        foreach (var (drop, _) in s.drops) Destroy(drop.gameObject);
    }
}
