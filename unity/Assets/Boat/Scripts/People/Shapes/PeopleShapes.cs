using System.Collections.Generic;
using UnityEngine;

// The city's people as shapes (C57): a figure of the players' own round limbs (Play/Arms: round limbs, a ball of a head), 1 m tall at the feet's middle facing +z, scaled to each person, in five parts a submesh each (Skin; Cloth, the bone city's kelp cloth tunic to mid-thigh and leggings to the knee; Dark, the baleen belt and the hair; Bone, two bone toggles at the breast and an old one's white hair), posed by a few frames: walking and carrying (WalkFrames over a stride, the right hand before the chest), standing, at work (WorkFrames of both hands working before the body), buying (a hand out), keeping (both on the stall), sitting on a bench or on the ground, a child at play (running with the arms up); each drawn upright or stooped for the old; and a far shape of a few faces (a body, legs and a head) past FarFrom. A carried thing's shapes (Things: a pole, a basket, a pot, a baleen plate, a bone; C61: a bone cup, held out by one standing at the inn's evening) held at the right hand (HandOf).
public static class PeopleShapes
{
    public const int Skin = 0, Cloth = 1, Dark = 2, Bone = 3, Parts = 4, WalkFrames = 6, WorkFrames = 2, PlayFrames = 6, Sides = 6;
    public const float Stoop = 22f, FarFrom = SmallLevels.PeopleWholeTo;

    public enum Frame
    {
        Walk,
        Carry,
        Stand,
        Work,
        Buy,
        Keep,
        SitBench,
        SitGround,
        Play,
    }

    const float Hip = 0.54f, HipSide = 0.055f, Thigh = 0.26f, Shin = 0.245f, Ankle = 0.035f, Shoulder = 0.835f, ShoulderSide = 0.11f, Upper = 0.17f, Fore = 0.15f, Neck = 0.87f, Head = 0.935f, HeadR = 0.065f;

    public struct Joints
    {
        public Vector3 hipL, hipR, kneeL, kneeR, ankleL, ankleR, toeL, toeR, shoulderL, shoulderR, elbowL, elbowR, wristL, wristR, neck, head, waist;
        public float lift;
    }

    static Vector3 Swing(float forward, float length) => new Vector3(0f, -Mathf.Cos(forward) * length, Mathf.Sin(forward) * length);

    public static Joints Pose(Frame frame, float phase, bool stooped)
    {
        var j = new Joints();
        float t = phase * Mathf.PI * 2f, hipY = Hip;
        float legL = 0f, legR = 0f, kneeL = 0.05f, kneeR = 0.05f, armL = 0.05f, armR = 0.05f, elbowL = 0.15f, elbowR = 0.15f, lean = 0f, spread = 0f;
        switch (frame)
        {
            case Frame.Walk:
            case Frame.Carry:
            case Frame.Play:
                float big = frame == Frame.Play ? 0.6f : 0.42f;
                legL = big * Mathf.Sin(t);
                legR = -legL;
                kneeL = 0.1f + 0.55f * Mathf.Max(0f, Mathf.Sin(t + 1.6f)) * (frame == Frame.Play ? 1.4f : 1f);
                kneeR = 0.1f + 0.55f * Mathf.Max(0f, Mathf.Sin(t + 1.6f + Mathf.PI)) * (frame == Frame.Play ? 1.4f : 1f);
                armL = -0.6f * legL;
                armR = -armL;
                hipY = Hip - 0.012f + 0.012f * Mathf.Abs(Mathf.Cos(t));
                if (frame == Frame.Carry)
                {
                    armR = 0.35f;
                    elbowR = 1.3f;
                }
                if (frame == Frame.Play)
                {
                    armL = 2.4f + 0.3f * Mathf.Sin(t);
                    armR = 2.4f - 0.3f * Mathf.Sin(t);
                    elbowL = elbowR = 0.3f;
                    lean = 0.12f;
                }
                break;
            case Frame.Stand:
                spread = 0.02f;
                break;
            case Frame.Work:
                spread = 0.05f;
                lean = 0.25f;
                armL = armR = 0.9f + 0.45f * Mathf.Sin(t);
                elbowL = elbowR = 0.5f - 0.3f * Mathf.Sin(t);
                kneeL = kneeR = 0.2f;
                hipY = Hip - 0.015f;
                break;
            case Frame.Buy:
                armR = 0.9f;
                elbowR = 0.3f;
                break;
            case Frame.Keep:
                armL = armR = 0.75f;
                elbowL = elbowR = 0.6f;
                lean = 0.08f;
                break;
            case Frame.SitBench:
                hipY = 0.27f;
                legL = legR = Mathf.PI * 0.5f;
                kneeL = kneeR = Mathf.PI * 0.5f;
                armL = armR = 0.45f;
                elbowL = elbowR = 0.6f;
                break;
            case Frame.SitGround:
                hipY = 0.07f;
                legL = legR = 2.0f;
                kneeL = kneeR = 1.4f;
                armL = armR = 0.7f;
                elbowL = elbowR = 0.5f;
                lean = 0.1f;
                break;
        }
        j.waist = new Vector3(0f, hipY, 0f);
        j.hipL = new Vector3(-HipSide - spread, hipY, 0f);
        j.hipR = new Vector3(HipSide + spread, hipY, 0f);
        j.kneeL = j.hipL + Swing(legL, Thigh);
        j.kneeR = j.hipR + Swing(legR, Thigh);
        j.ankleL = j.kneeL + Swing(legL - kneeL, Shin);
        j.ankleR = j.kneeR + Swing(legR - kneeR, Shin);
        j.toeL = j.ankleL + new Vector3(0f, -Ankle * 0.5f, 0.07f);
        j.toeR = j.ankleR + new Vector3(0f, -Ankle * 0.5f, 0.07f);
        float bend = (stooped ? Stoop * Mathf.Deg2Rad : 0f) + lean;
        var tilt = Quaternion.AngleAxis(bend * Mathf.Rad2Deg, Vector3.right);
        Vector3 Up(Vector3 p) => j.waist + tilt * (p - j.waist);
        j.shoulderL = Up(new Vector3(-ShoulderSide, Shoulder, 0f));
        j.shoulderR = Up(new Vector3(ShoulderSide, Shoulder, 0f));
        j.neck = Up(new Vector3(0f, Neck, 0f));
        j.head = Up(new Vector3(0f, Head, stooped ? 0.02f : 0f));
        var arm = tilt;
        j.elbowL = j.shoulderL + arm * Swing(armL, Upper);
        j.elbowR = j.shoulderR + arm * Swing(armR, Upper);
        j.wristL = j.elbowL + arm * Swing(armL + elbowL, Fore);
        j.wristR = j.elbowR + arm * Swing(armR + elbowR, Fore);
        float lowest = Mathf.Min(j.toeL.y, j.toeR.y, j.ankleL.y - Ankle, j.ankleR.y - Ankle);
        j.lift = frame == Frame.SitBench || frame == Frame.SitGround ? 0f : -lowest;
        return j;
    }

    public static Vector3 HandOf(Frame frame, float phase, bool stooped)
    {
        var j = Pose(frame, phase, stooped);
        return j.wristR + Vector3.up * j.lift;
    }

    sealed class Builder
    {
        public readonly List<Vector3> v = new();
        public readonly List<int>[] tris = new List<int>[Parts];
        public float lift;

        public Builder()
        {
            for (int i = 0; i < Parts; i++) tris[i] = new List<int>();
        }

        public void Tube(int part, Vector3 a, Vector3 b, float ra, float rb, int sides = Sides)
        {
            a += Vector3.up * lift;
            b += Vector3.up * lift;
            var axis = b - a;
            if (axis.sqrMagnitude < 1e-8f) return;
            var n = axis.normalized;
            var u = Vector3.Cross(n, Mathf.Abs(n.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var w = Vector3.Cross(n, u);
            int s0 = v.Count;
            for (int i = 0; i < sides; i++)
            {
                float ang = i * Mathf.PI * 2f / sides;
                var d = u * Mathf.Cos(ang) + w * Mathf.Sin(ang);
                v.Add(a + d * ra);
                v.Add(b + d * rb);
            }
            int ca = v.Count;
            v.Add(a - n * ra * 0.4f);
            int cb = v.Count;
            v.Add(b + n * rb * 0.4f);
            var t = tris[part];
            for (int i = 0; i < sides; i++)
            {
                int i0 = s0 + i * 2, i1 = s0 + (i + 1) % sides * 2;
                t.Add(i0); t.Add(i0 + 1); t.Add(i1);
                t.Add(i1); t.Add(i0 + 1); t.Add(i1 + 1);
                t.Add(ca); t.Add(i0); t.Add(i1);
                t.Add(cb); t.Add(i1 + 1); t.Add(i0 + 1);
            }
        }

        public void Ball(int part, Vector3 c, float r, int rings = 4, int sides = Sides, float squash = 1f)
        {
            c += Vector3.up * lift;
            int s0 = v.Count;
            v.Add(c + Vector3.up * r * squash);
            for (int k = 1; k < rings; k++)
            {
                float la = Mathf.PI * k / rings;
                for (int i = 0; i < sides; i++)
                {
                    float ang = i * Mathf.PI * 2f / sides;
                    v.Add(c + new Vector3(Mathf.Sin(la) * Mathf.Cos(ang) * r, Mathf.Cos(la) * r * squash, Mathf.Sin(la) * Mathf.Sin(ang) * r));
                }
            }
            int bottom = v.Count;
            v.Add(c - Vector3.up * r * squash);
            var t = tris[part];
            for (int i = 0; i < sides; i++)
            {
                int a = s0 + 1 + i, b = s0 + 1 + (i + 1) % sides;
                t.Add(s0); t.Add(b); t.Add(a);
            }
            for (int k = 0; k < rings - 2; k++)
                for (int i = 0; i < sides; i++)
                {
                    int a = s0 + 1 + k * sides + i, b = s0 + 1 + k * sides + (i + 1) % sides;
                    int c2 = a + sides, d = b + sides;
                    t.Add(a); t.Add(b); t.Add(c2);
                    t.Add(b); t.Add(d); t.Add(c2);
                }
            int last = s0 + 1 + (rings - 2) * sides;
            for (int i = 0; i < sides; i++)
            {
                int a = last + i, b = last + (i + 1) % sides;
                t.Add(bottom); t.Add(a); t.Add(b);
            }
        }

        public Mesh Mesh(string name)
        {
            var m = new Mesh { name = name, subMeshCount = Parts };
            m.SetVertices(v);
            for (int i = 0; i < Parts; i++) m.SetTriangles(tris[i], i);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }
    }

    public static Mesh Figure(Frame frame, float phase, bool stooped, string name)
    {
        var j = Pose(frame, phase, stooped);
        var b = new Builder { lift = j.lift };
        b.Tube(Cloth, j.hipL, j.kneeL, 0.05f, 0.04f);
        b.Tube(Cloth, j.hipR, j.kneeR, 0.05f, 0.04f);
        b.Tube(Skin, j.kneeL, j.ankleL, 0.036f, 0.026f);
        b.Tube(Skin, j.kneeR, j.ankleR, 0.036f, 0.026f);
        b.Tube(Dark, j.ankleL, j.toeL, 0.03f, 0.024f, 4);
        b.Tube(Dark, j.ankleR, j.toeR, 0.03f, 0.024f, 4);
        var hem = j.waist + (j.waist - j.neck).normalized * 0.13f;
        b.Tube(Cloth, hem, j.waist, 0.12f, 0.1f);
        var chest = Vector3.Lerp(j.waist, j.neck, 0.82f);
        b.Tube(Cloth, j.waist, chest, 0.1f, 0.115f);
        b.Tube(Cloth, chest, j.neck, 0.115f, 0.05f);
        b.Tube(Dark, j.waist + (j.neck - j.waist).normalized * 0.01f, j.waist + (j.neck - j.waist).normalized * 0.045f, 0.106f, 0.106f, 8);
        var front = Vector3.Cross(j.shoulderR - j.shoulderL, j.neck - j.waist).normalized;
        if (Vector3.Dot(front, Vector3.forward) < 0f) front = -front;
        foreach (float k in new[] { 0.55f, 0.72f })
            b.Ball(Bone, Vector3.Lerp(j.waist, j.neck, k) + front * 0.105f, 0.013f, 3, 4);
        b.Tube(Cloth, j.shoulderL, j.elbowL, 0.037f, 0.032f);
        b.Tube(Cloth, j.shoulderR, j.elbowR, 0.037f, 0.032f);
        b.Tube(Skin, j.elbowL, j.wristL, 0.028f, 0.022f);
        b.Tube(Skin, j.elbowR, j.wristR, 0.028f, 0.022f);
        b.Ball(Skin, j.wristL, 0.026f, 3, 5);
        b.Ball(Skin, j.wristR, 0.026f, 3, 5);
        b.Tube(Skin, j.neck - (j.neck - j.waist).normalized * 0.01f, j.head, 0.028f, 0.03f, 5);
        b.Ball(Skin, j.head, HeadR, 5, 7, 1.12f);
        b.Ball(stooped ? Bone : Dark, j.head + new Vector3(0f, 0.022f, -0.012f), HeadR * 1.06f, 4, 7, 0.85f);
        return b.Mesh(name);
    }

    public static Mesh Far(string name)
    {
        var b = new Builder();
        b.Tube(Cloth, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.55f, 0f), 0.08f, 0.11f, 4);
        b.Tube(Cloth, new Vector3(0f, 0.55f, 0f), new Vector3(0f, 0.86f, 0f), 0.12f, 0.08f, 4);
        b.Ball(Skin, new Vector3(0f, 0.935f, 0f), HeadR, 3, 4, 1.1f);
        return b.Mesh(name);
    }

    public enum Thing
    {
        None,
        Pole,
        Basket,
        Pot,
        Plate,
        BoneStick,
        Cup,
        Lamp,
    }

    public static readonly Vector3 LampFlame = new(0f, -0.12f, 0.05f);

    public static Thing ThingOf(string thing)
    {
        if (string.IsNullOrEmpty(thing)) return Thing.None;
        string t = thing.ToLowerInvariant();
        if (t == "cup") return Thing.Cup;
        if (t == "lamp") return Thing.Lamp;
        if (t.Contains("whal") || t.Contains("harpoon") || t.Contains("flens") || t.Contains("hunt") || t.Contains("spear") || t.Contains("watch")) return Thing.Pole;
        if (t.Contains("oil") || t.Contains("try") || t.Contains("ambergris")) return Thing.Pot;
        if (t.Contains("baleen")) return Thing.Plate;
        if (t.Contains("bone") || t.Contains("carv")) return Thing.BoneStick;
        return Thing.Basket;
    }

    public static Mesh ThingMesh(Thing thing)
    {
        var b = new Builder();
        switch (thing)
        {
            case Thing.Pole:
                b.Tube(Bone, new Vector3(0f, -0.35f, 0f), new Vector3(0f, 0.75f, 0.06f), 0.014f, 0.01f, 5);
                b.Tube(Dark, new Vector3(0f, 0.75f, 0.06f), new Vector3(0f, 0.86f, 0.07f), 0.016f, 0.002f, 4);
                break;
            case Thing.Basket:
                b.Tube(Cloth, new Vector3(0f, -0.1f, 0.05f), new Vector3(0f, -0.01f, 0.05f), 0.07f, 0.09f, 7);
                break;
            case Thing.Pot:
                b.Ball(Bone, new Vector3(0f, -0.08f, 0.04f), 0.07f, 4, 6);
                break;
            case Thing.Plate:
                b.Tube(Dark, new Vector3(0f, -0.25f, 0.04f), new Vector3(0f, 0.2f, 0.04f), 0.04f, 0.02f, 4);
                break;
            case Thing.Cup:
                b.Tube(Bone, new Vector3(0f, -0.03f, 0.05f), new Vector3(0f, 0.06f, 0.05f), 0.035f, 0.045f, 6);
                break;
            case Thing.Lamp:
                b.Tube(Dark, new Vector3(0f, -0.01f, 0.05f), new Vector3(0f, -0.06f, 0.05f), 0.008f, 0.04f, 4);
                b.Tube(Dark, new Vector3(0f, -0.17f, 0.05f), new Vector3(0f, -0.19f, 0.05f), 0.045f, 0.045f, 6);
                for (int k = 0; k < 4; k++)
                {
                    var post = Quaternion.Euler(0f, 90f * k, 0f) * new Vector3(0.036f, 0f, 0f) + new Vector3(0f, 0f, 0.05f);
                    b.Tube(Dark, post + Vector3.down * 0.18f, post + Vector3.down * 0.06f, 0.005f, 0.005f, 3);
                }
                break;
            case Thing.BoneStick:
                b.Tube(Bone, new Vector3(-0.12f, 0f, 0.04f), new Vector3(0.12f, 0.01f, 0.04f), 0.02f, 0.015f, 5);
                break;
        }
        return b.Mesh("Thing " + thing);
    }
}
