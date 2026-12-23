// One of the home village's people drawn as a simple figure for the kit bench's scenes (HomeVillageFolk's places and poses): a head with its hair, a trunk, a wrapped cloth, arms and legs bent as the pose asks, some with a leaf hat; an old one's hair is grey. A stand-in for the game's own people, to judge how many there are, where and how big, never how they look.
using System;
using UnityEngine;

public sealed class FolkDrawn
{
    static readonly Color[] Browns = { new(0.45f, 0.29f, 0.19f), new(0.38f, 0.24f, 0.16f), new(0.52f, 0.35f, 0.23f) };

    readonly Func<string, string, Color, float, bool, Scene.Plain> skin;
    readonly float own;

    public FolkDrawn(Func<string, string, Color, float, bool, Scene.Plain> skin, float own)
    {
        this.skin = skin;
        this.own = own;
    }

    static void Round(Scene.Plain s, Vector3 at, Vector3 size, Quaternion by, int sides = 12)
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

    public void Draw(Vector3 foot, float turn, VillageFolk f)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float s = f.tall / 1.7f, big = f.tall < 1.3f ? 1.22f : 1f;
        int pick = Math.Abs(Mathf.RoundToInt(own)) % 3;
        var brown = skin($"skin {pick}", "", Browns[pick], 0.3f, false);
        var cloth = skin("wrap " + f.cloth, "", KitMesh.ColourOf(f.cloth), 0.05f, true);
        bool old = f.hut == HomeVillageData.Elders || f.hut == HomeVillageData.NetMender || f.what.Contains("mother");
        var hair = skin(old ? "grey hair" : "hair", "", old ? new Color(0.6f, 0.58f, 0.55f) : new Color(0.08f, 0.06f, 0.05f), 0.25f, false);
        Vector3 P(float x, float y, float z) => foot + by * new Vector3(x * s, y * s, z * s);
        void Limb(Scene.Plain k, Vector3 a, Vector3 b, float ra, float rb)
        {
            Scene.Tapered(k, a, b, ra * s, rb * s, 9);
            Round(k, b, Vector3.one * (rb * s), by, 8);
        }
        float hip = f.pose switch { FolkPose.Seat => 0.1f, FolkPose.Floor => 0.12f, FolkPose.Squat => 0.3f, _ => 0.88f };
        float lean = f.pose switch { FolkPose.Squat => 0.24f, FolkPose.Walk => 0.06f, FolkPose.Seat or FolkPose.Floor => 0.05f, _ => 0f };
        Vector3 pelvis = P(0f, hip, 0f), chest = P(0f, hip + 0.42f, lean), neck = P(0f, hip + 0.56f, lean * 1.2f), head = P(0f, hip + 0.56f + 0.17f * big, lean * 1.35f + 0.015f);
        Round(brown, Vector3.Lerp(pelvis, chest, 0.55f), new Vector3(0.155f, 0.27f, 0.105f) * s, by);
        Round(brown, chest + Vector3.down * (0.02f * s), new Vector3(0.19f, 0.13f, 0.11f) * s, by);
        Limb(brown, chest, neck, 0.055f, 0.05f);
        Round(brown, head, new Vector3(0.082f, 0.112f, 0.095f) * (s * big), by);
        Round(hair, head + Vector3.up * (0.03f * s * big) - by * Vector3.forward * (0.02f * s), new Vector3(0.093f, 0.1f, 0.1f) * (s * big), by);
        if (f.cloth is CityLooks.Saffron or CityLooks.FlameDeep || f.tall < 1.3f) Round(cloth, Vector3.Lerp(pelvis, chest, 0.8f), new Vector3(0.175f, 0.2f, 0.125f) * s, by);
        bool hat = !old && f.tall > 1.5f && pick == 1;
        if (hat) Scene.Tapered(skin("leaf hat", "", new Color(0.8f, 0.68f, 0.42f), 0.05f, true), head + Vector3.up * (0.045f * s), head + Vector3.up * (0.2f * s), 0.27f * s, 0.02f, 14);
        for (int e = -1; e <= 1; e += 2)
        {
            Vector3 hipAt = P(0.085f * e, hip, 0f), knee, ankle;
            float step = f.pose == FolkPose.Walk ? 0.2f * e : 0.03f * e;
            switch (f.pose)
            {
                case FolkPose.Seat: knee = P(0.12f * e, hip + 0.02f, 0.42f); ankle = P(0.12f * e, hip - 0.4f, 0.46f); break;
                case FolkPose.Floor: knee = P(0.36f * e, 0.12f, 0.26f); ankle = P(-0.1f * e, 0.05f, 0.34f); break;
                case FolkPose.Squat: knee = P(0.17f * e, 0.52f, 0.3f); ankle = P(0.13f * e, 0.06f, 0.06f); break;
                default: knee = P(0.09f * e, 0.47f, step * 0.7f + 0.03f); ankle = P(0.09f * e, 0.07f, step * 1.3f - (step < 0f ? 0.06f : 0f)); break;
            }
            Limb(brown, hipAt, knee, 0.078f, 0.056f);
            Limb(brown, knee, ankle, 0.052f, 0.036f);
            Round(brown, ankle + by * new Vector3(0f, -0.025f, 0.06f) * s, new Vector3(0.042f, 0.032f, 0.11f) * s, by, 8);
            if (f.pose is FolkPose.Seat or FolkPose.Floor or FolkPose.Squat) Limb(cloth, hipAt, Vector3.Lerp(hipAt, knee, 0.85f), 0.115f, 0.095f);
            Vector3 shoulder = P(0.185f * e, hip + 0.5f, lean), elbow, hand;
            switch (f.pose)
            {
                case FolkPose.Wave when e > 0: elbow = P(0.32f, hip + 0.72f, 0.02f); hand = P(0.27f, hip + 1.02f, 0.05f); break;
                case FolkPose.Reach: elbow = P(0.24f * e, hip + 0.56f, 0.24f); hand = P(0.15f * e, hip + 0.82f, 0.36f); break;
                case FolkPose.Carry: elbow = P(0.33f * e, hip + 0.66f, 0.04f); hand = P(0.17f * e, hip + 0.94f, 0.02f); break;
                case FolkPose.Seat or FolkPose.Floor: elbow = P(0.25f * e, hip + 0.24f, 0.1f); hand = P(0.12f * e, hip + 0.14f, 0.32f); break;
                case FolkPose.Squat: elbow = P(0.24f * e, hip + 0.3f, 0.42f); hand = P(0.1f * e, hip + 0.02f, 0.6f); break;
                default: elbow = P(0.25f * e, hip + 0.23f, -step * 0.6f); hand = P(0.24f * e, hip - 0.02f, -step * 1.1f + 0.08f); break;
            }
            Limb(brown, shoulder, elbow, 0.045f, 0.036f);
            Limb(brown, elbow, hand, 0.034f, 0.03f);
        }
        if (f.pose is not (FolkPose.Seat or FolkPose.Floor or FolkPose.Squat)) Scene.Tapered(cloth, P(0f, hip + 0.12f, 0f), P(0f, hip - (old || pick == 0 ? 0.68f : 0.36f), 0f), 0.15f * s, 0.215f * s, 14);
        else Round(cloth, pelvis + Vector3.up * (0.03f * s), new Vector3(0.2f, 0.14f, 0.19f) * s, by);
        if (f.pose != FolkPose.Carry) return;
        var mat = skin("carried", "", new Color(0.8f, 0.7f, 0.49f), 0.05f, false);
        Scene.Tapered(mat, P(0f, hip + 0.88f, lean), P(0f, hip + 1.1f, lean), 0.17f * s, 0.24f * s, 14);
        Round(skin("carried fruit", "", new Color(0.93f, 0.62f, 0.14f), 0.1f, false), P(0f, hip + 1.1f, lean), new Vector3(0.21f, 0.08f, 0.21f) * s, by, 10);
    }
}
