// One of the white salt city's people drawn as a simple figure for the kit bench's scenes (SaltFolk's places and poses): a long robe, a shawl over the shoulders, a wrapped head or a wide palm hat against the glare, arms and legs bent as the pose asks, a basket or a rake where the work wants one. A stand-in for the game's own people, to judge how many there are, where and how big, never how they look.
using System;
using UnityEngine;

public sealed class SaltFolkDrawn
{
    static readonly Color[] Browns = { new(0.5f, 0.33f, 0.22f), new(0.4f, 0.26f, 0.18f), new(0.6f, 0.42f, 0.3f) };

    readonly Func<string, string, Color, float, bool, Scene.Plain> skin;
    readonly int number;

    public SaltFolkDrawn(Func<string, string, Color, float, bool, Scene.Plain> skin, int number)
    {
        this.skin = skin;
        this.number = number;
    }

    static void Round(Scene.Plain s, Vector3 at, Vector3 size, Quaternion by, int sides = 10)
    {
        Vector3 On(int i, int j)
        {
            float a = 2f * Mathf.PI * i / sides, u = Mathf.PI * j / (sides / 2) - Mathf.PI * 0.5f;
            return new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u));
        }
        for (int i = 0; i < sides; i++)
            for (int j = 0; j < sides / 2; j++)
            {
                Vector3 a = On(i, j), b = On(i + 1, j), c = On(i + 1, j + 1), d = On(i, j + 1);
                Vector3 W(Vector3 v) => at + by * Vector3.Scale(v, size);
                Vector3 N(Vector3 v) => (by * new Vector3(v.x / size.x, v.y / size.y, v.z / size.z)).normalized;
                if (j > 0) s.Face(W(a), W(b), W(c), N(a), N(b), N(c));
                if (j < sides / 2 - 1) s.Face(W(a), W(c), W(d), N(a), N(c), N(d));
            }
    }

    public void Draw(SaltFolk.One f)
    {
        var by = Quaternion.Euler(0f, f.turn, 0f);
        float s = f.tall / 1.68f, big = f.tall < 1.3f ? 1.25f : 1f;
        var brown = skin($"skin {number % 3}", "", Browns[number % 3], 0.3f, false);
        var robe = skin("robe " + f.dress, "", KitMesh.ColourOf(f.dress), 0.05f, true);
        string second = f.dress == SaltParts.Pink ? CityLooks.Linen : f.dress == CityLooks.Linen ? SaltParts.Deep : SaltParts.Pink;
        var shawl = skin("robe " + second, "", KitMesh.ColourOf(second), 0.05f, true);
        Vector3 P(float x, float y, float z) => f.at + by * new Vector3(x * s, y * s, z * s);
        void Limb(Scene.Plain k, Vector3 a, Vector3 b, float ra, float rb)
        {
            Scene.Tapered(k, a, b, ra * s, rb * s, 8);
            Round(k, b, Vector3.one * (rb * s), by, 6);
        }
        bool sits = f.pose == SaltFolk.Pose.Sit, bent = f.pose is SaltFolk.Pose.Bend, rakes = f.pose == SaltFolk.Pose.Rake, climbs = f.pose == SaltFolk.Pose.Climb;
        float hip = sits ? 0.5f : bent ? 0.78f : 0.86f, lean = bent ? 0.46f : rakes ? 0.2f : climbs ? 0.16f : f.pose == SaltFolk.Pose.Walk ? 0.05f : 0.01f, up = bent ? 0.3f : 0.46f;
        float stride = f.pose is SaltFolk.Pose.Walk or SaltFolk.Pose.Carry ? 0.17f : f.pose == SaltFolk.Pose.Play ? 0.22f : rakes ? 0.2f : 0.05f;
        Vector3 pelvis = P(0f, hip, 0f), chest = P(0f, hip + up, lean), neck = P(0f, hip + up + 0.13f, lean * 1.25f), head = P(0f, hip + up + 0.27f * big, lean * 1.4f + 0.02f);
        float hem = sits ? 0.12f : climbs || rakes || f.pose == SaltFolk.Pose.Play ? 0.5f : 0.1f;
        if (sits)
        {
            Scene.Tapered(robe, P(0f, hip, 0.02f), P(0f, hip - 0.02f, 0.42f), 0.2f * s, 0.19f * s, 10);
            Scene.Tapered(robe, P(0f, hip + 0.02f, 0.42f), P(0f, 0.12f, 0.5f), 0.2f * s, 0.23f * s, 10);
            Round(robe, P(0f, hip, 0.42f), new Vector3(0.2f, 0.13f, 0.2f) * s, by);
        }
        else Scene.Tapered(robe, pelvis, P(0f, hem, 0f), 0.165f * s, (hem < 0.3f ? 0.27f : 0.23f) * s, 14);
        Scene.Tapered(robe, chest, pelvis, 0.17f * s, 0.17f * s, 12);
        Round(robe, chest, new Vector3(0.2f, 0.11f, 0.13f) * s, by);
        Scene.Tapered(shawl, P(0f, hip + up + 0.1f, lean * 1.1f), P(0f, hip + up - 0.18f, lean * 0.7f), 0.1f * s, 0.23f * s, 12);
        Limb(brown, chest, neck, 0.055f, 0.05f);
        Round(brown, head, new Vector3(0.082f, 0.11f, 0.092f) * (s * big), by);
        if (f.hat)
        {
            var straw = skin("palm hat", "", new Color(0.78f, 0.68f, 0.46f), 0.05f, true);
            Scene.Tapered(straw, head + Vector3.up * (0.03f * s), head + Vector3.up * (0.1f * s), 0.32f * s, 0.12f * s, 16);
            Scene.Tapered(straw, head + Vector3.up * (0.1f * s), head + Vector3.up * (0.19f * s), 0.12f * s, 0.06f * s, 12);
            Round(brown, head + Vector3.up * 0.02f, new Vector3(0.088f, 0.1f, 0.095f) * (s * big), by, 8);
        }
        else
        {
            Round(shawl, head + Vector3.up * (0.035f * s * big) - by * Vector3.forward * (0.022f * s), new Vector3(0.1f, 0.105f, 0.108f) * (s * big), by);
            Scene.Tapered(shawl, head - by * Vector3.forward * (0.06f * s), P(0f, hip + up - 0.05f, lean - 0.1f), 0.085f * s, 0.11f * s, 9);
        }
        for (int e = -1; e <= 1; e += 2)
        {
            var hipAt = P(0.08f * e, hip, 0f);
            Vector3 knee, foot;
            if (sits) (knee, foot) = (P(0.1f * e, hip, 0.42f), P(0.1f * e, 0.05f, 0.52f));
            else if (climbs) (knee, foot) = (P(0.1f * e, 0.5f + (e > 0 ? 0.22f : 0f), 0.2f), P(0.1f * e, e > 0 ? 0.36f : 0.05f, 0.12f));
            else (knee, foot) = (P(0.09f * e, 0.46f, e * stride * 0.7f + 0.03f), P(0.09f * e, 0.05f, e * stride));
            if (hem > 0.3f) Limb(brown, hipAt, knee, 0.07f, 0.052f);
            Limb(brown, knee, foot, 0.05f, 0.036f);
            Round(brown, foot + by * new Vector3(0f, -0.015f, 0.06f) * s, new Vector3(0.042f, 0.03f, 0.105f) * s, by, 6);
            var shoulder = P(0.17f * e, hip + up + 0.04f, lean);
            var (elbow, hand) = f.pose switch
            {
                SaltFolk.Pose.Carry => (P(0.34f * e, hip + up + 0.24f, lean), P(0.2f * e, hip + up + 0.5f, lean + 0.02f)),
                SaltFolk.Pose.Rake => (P(0.24f * e, hip + 0.22f, 0.3f), P(0.05f * e, hip + (e > 0 ? 0.2f : 0.02f), 0.42f + (e > 0 ? 0f : 0.16f))),
                SaltFolk.Pose.Bend => (P(0.24f * e, hip + 0.08f, 0.6f), P(0.13f * e, hip - 0.3f, 0.68f)),
                SaltFolk.Pose.Sit => (P(0.24f * e, hip + 0.2f, 0.12f), P(0.09f * e, hip + 0.12f, 0.34f)),
                SaltFolk.Pose.Climb => (P(0.26f * e, hip + up + 0.1f, 0.24f), P(0.2f * e, hip + up + (e > 0 ? 0.36f : 0.14f), 0.36f)),
                SaltFolk.Pose.Point when e > 0 => (P(0.32f, hip + up + 0.12f, 0.16f), P(0.36f, hip + up + 0.26f, 0.42f)),
                SaltFolk.Pose.Play => (P(0.34f * e, hip + up + 0.12f, 0.02f), P(0.52f * e, hip + up + 0.26f, 0.06f)),
                SaltFolk.Pose.Walk => (P(0.24f * e, hip + 0.22f, -e * 0.1f), P(0.22f * e, hip, -e * 0.17f + 0.05f)),
                _ => (P(0.24f * e, hip + 0.22f, 0.02f), P(0.14f * e, hip + 0.1f, 0.2f)),
            };
            Limb(robe, shoulder, elbow, 0.062f, 0.066f);
            Limb(brown, elbow, hand, 0.035f, 0.032f);
        }
        if (f.pose == SaltFolk.Pose.Carry)
        {
            var straw = skin("carried", "", new Color(0.74f, 0.62f, 0.42f), 0.05f, false);
            Scene.Tapered(straw, head + Vector3.up * (0.1f * s), head + Vector3.up * (0.34f * s), 0.19f * s, 0.27f * s, 14);
            bool water = f.what.Contains("water") || f.what.Contains("cistern");
            if (water)
            {
                var clay = skin("robe " + SaltParts.Rose, "", KitMesh.ColourOf(SaltParts.Rose), 0.1f, true);
                Round(clay, head + Vector3.up * (0.34f * s), new Vector3(0.22f, 0.24f, 0.22f) * s, by, 12);
                Scene.Tapered(clay, head + Vector3.up * (0.52f * s), head + Vector3.up * (0.66f * s), 0.09f * s, 0.11f * s, 10);
            }
            else Round(skin("salt in the basket", "", KitMesh.ColourOf(SaltParts.Pillar), 0.1f, false), head + Vector3.up * (0.33f * s), new Vector3(0.24f, 0.15f, 0.24f) * s, by, 12);
        }
        if (rakes)
        {
            var wood = skin("rake", "", new Color(0.55f, 0.46f, 0.34f), 0.05f, false);
            Scene.Tapered(wood, P(0.02f, hip + 0.42f, 0.2f), P(0f, 0.12f, 2.1f), 0.022f, 0.022f, 6);
            Scene.Tapered(wood, P(-0.45f, 0.12f, 2.1f), P(0.45f, 0.12f, 2.1f), 0.05f, 0.05f, 6);
        }
    }
}
