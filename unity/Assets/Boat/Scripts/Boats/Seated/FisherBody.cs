using System.Collections.Generic;
using UnityEngine;

// Somebody seated in a dugout as a body, the fisher at anchor (-sea-on-the-way): one of the game's people (SeaFolk, PersonWhole) seated on the dugout's thwart, a line over the side in the right hand, the left on the knee; what they do at a moment (SeatedNow) is laid on the bones by the villages' own acts (PersonActing, PersonHands) and the skin moved with them, into corners the rocks' shader paints, in the boat's own metres. The staff with the lamp, the line and the catch in its basket are laid with the body, for hands move them. All plain sums: a worker lays the next moment while the last is drawn.
public sealed class FisherBody
{
    public const float SeatHigh = 0.29f, MostTurned = 1.95f, HeadTurns = 1.05f, LineThick = 0.004f, StaffGrip = 0.62f;
    public static readonly Vector3 LineFrom = new(0.4f, 0.64f, 0.92f), LineIn = new(1.7f, 0f, 1.35f);
    const int LinePieces = 7;

    static readonly PersonAct act = PersonActs.Of("hands on the knees, on a seat");

    readonly SeaFolk folk;
    readonly PersonActing acting;
    readonly PersonPose pose;
    readonly PersonWhole.Part[] skins;
    readonly Vector3[][] shapes;
    readonly Vector3[][] moved;
    readonly HeldShape lamp = PersonThings.Of(PersonThing.Lamp), basket = PersonThings.Of(PersonThing.Basket), fish = PersonThings.Of(PersonThing.Fish);
    readonly float[] row = new float[PersonBones.Count * 12];
    readonly int body, hangs, lines, all;
    readonly bool near;

    public readonly int[] tris;
    public readonly CliffPiece.Corner[] first;

    public FisherBody(SeaFolk folk, int seed, bool near)
    {
        (this.folk, this.near) = (folk, near);
        acting = new PersonActing(folk.moves);
        pose = new PersonPose(folk.frame);
        var shape = near ? folk.near : folk.far;
        var whole = new PersonWhole(shape);
        var paints = folk.rows.Squares(folk.Of(seed), shape);
        skins = whole.parts;
        moved = new Vector3[skins.Length][];
        shapes = new Vector3[skins.Length][];
        var corners = new List<CliffPiece.Corner>();
        var order = new List<int>();
        for (int k = 0; k < skins.Length; k++)
        {
            moved[k] = Resting(skins[k], folk, folk.Of(seed));
            skins[k].shapes.TryGetValue(PersonShape.Seated, out shapes[k]);
            foreach (int v in skins[k].triangles) order.Add(corners.Count + v);
            foreach (int s in skins[k].squares) corners.Add(new CliffPiece.Corner { look = Own(paints[s]) });
        }
        body = corners.Count;
        Hung(lamp, corners, order);
        if (near)
        {
            Hung(basket, corners, order);
            Hung(fish, corners, order);
            Hung(fish, corners, order);
        }
        hangs = corners.Count;
        Tube(1, new Color32(120, 92, 62, 255), corners, order);
        lines = corners.Count;
        Tube(LinePieces, new Color32(214, 206, 184, 255), corners, order);
        all = corners.Count;
        first = corners.ToArray();
        tris = order.ToArray();
    }

    static Vector3[] Resting(PersonWhole.Part skin, SeaFolk folk, PersonRow who)
    {
        var at = (Vector3[])skin.points.Clone();
        void Add(string shape, float share)
        {
            if (share == 0f || !skin.shapes.TryGetValue(shape, out var by)) return;
            for (int v = 0; v < at.Length; v++) at[v] += by[v] * share;
        }
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) Add(PeopleRows.FaceNumbers[i], folk.rows.FaceMoved(who, i));
        Add(PersonShape.UnderHat, 1f);
        Add(nameof(FaceShape.Smile), 0.2f);
        return at;
    }

    static Color32 Own(Color32 c) => new(c.r, c.g, SeatedAt.OwnColour, c.b);

    static void Hung(HeldShape thing, List<CliffPiece.Corner> corners, List<int> order)
    {
        for (int v = 0; v < thing.points.Count; v++)
        {
            order.Add(corners.Count);
            corners.Add(new CliffPiece.Corner { look = Own(thing.colours[v]) });
        }
    }

    static void Tube(int pieces, Color32 colour, List<CliffPiece.Corner> corners, List<int> order)
    {
        int o = corners.Count;
        for (int k = 0; k < (pieces + 1) * 3; k++) corners.Add(new CliffPiece.Corner { look = Own(colour) });
        for (int p = 0; p < pieces; p++)
            for (int s = 0; s < 3; s++)
            {
                int a = o + p * 3 + s, b = o + p * 3 + (s + 1) % 3;
                order.AddRange(new[] { a, a + 3, b, b, a + 3, b + 3 });
            }
    }

    static Vector3 Lamp(float lifted) => SeatedAt.LampAt + Vector3.up * (SeatedAt.LiftsBy * lifted);

    void Poses(in SeatedNow now)
    {
        acting.Lay(pose, act, now.t, SeatHigh);
        float turn = Mathf.Clamp(now.watches, -MostTurned, MostTurned) * now.minds, head = Mathf.Clamp(turn * 0.6f, -HeadTurns, HeadTurns), back = turn - head;
        foreach (var (bone, share) in new[] { (PersonBones.Spine, 0.3f), (PersonBones.Chest, 0.4f), (PersonBones.UpperChest, 0.3f) }) pose.Turn(bone, PersonTurns.About(Vector3.up, back * share));
        pose.Turn(PersonBones.Neck, PersonTurns.About(Vector3.up, head * 0.35f));
        pose.Turn(PersonBones.Head, PersonTurns.About(Vector3.up, head * 0.65f) * PersonTurns.About(Vector3.right, Mathf.Lerp(0.16f, -now.up, now.minds)));
        pose.Solve();
        float tugs = 0.025f * Mathf.Sin(now.t * 1.3f) + 0.05f * Mathf.Max(0f, Mathf.Sin(now.t * 0.41f) - 0.8f) * Mathf.Sin(now.t * 7f);
        PersonHands.Put(pose, 1, LineFrom - SeatedAt.Sits + Vector3.up * tugs, new Vector3(0.1f, 0.05f, 1f), new Vector3(-0.35f, -1f, 0f), 1.15f, 0.006f);
        if (now.grips <= 0f) return;
        var knee = pose.PalmAt(0);
        var staff = new Vector3(SeatedAt.LampAt.x, StaffGrip + SeatedAt.LiftsBy * now.lifted, SeatedAt.LampAt.z) - SeatedAt.Sits;
        PersonHands.Put(pose, 0, Vector3.Lerp(knee, staff, now.grips), Vector3.Lerp(new Vector3(0.2f, -0.3f, 1f), new Vector3(0.75f, 0.1f, 0.65f), now.grips), Vector3.Lerp(Vector3.down, new Vector3(0.6f, 0f, -0.8f), now.grips), Mathf.Lerp(0.3f, 1.1f, now.grips), 0.018f);
    }

    void Skin(CliffPiece.Corner[] into)
    {
        for (int b = 0; b < PersonBones.Count; b++)
        {
            var q = pose.whole[b];
            Vector3 x = q * Vector3.right, y = q * Vector3.up, z = q * Vector3.forward, o = pose.at[b] - q * pose.frame.joints[b] + SeatedAt.Sits;
            int r = b * 12;
            (row[r], row[r + 1], row[r + 2], row[r + 3]) = (x.x, y.x, z.x, o.x);
            (row[r + 4], row[r + 5], row[r + 6], row[r + 7]) = (x.y, y.y, z.y, o.y);
            (row[r + 8], row[r + 9], row[r + 10], row[r + 11]) = (x.z, y.z, z.z, o.z);
        }
        float seated = PersonShape.SeatedShare(pose);
        int at = 0;
        for (int k = 0; k < skins.Length; k++)
        {
            var skin = skins[k];
            var points = moved[k];
            var sits = shapes[k];
            for (int v = 0; v < points.Length; v++, at++)
            {
                into[at].at = Moved(skin, v, sits == null ? points[v] : points[v] + sits[v] * seated, out var way);
                into[at].way = CliffPiece.Packed(way);
            }
        }
    }

    Vector3 Moved(PersonWhole.Part skin, int v, Vector3 p, out Vector3 way)
    {
        var n = skin.normals[v];
        float px = 0f, py = 0f, pz = 0f, nx = 0f, ny = 0f, nz = 0f;
        for (int w = v * 4; w < v * 4 + 4; w++)
        {
            if (skin.weights[w] == 0) continue;
            float share = skin.weights[w] / 255f;
            int r = skin.bones[w] * 12;
            px += share * (row[r] * p.x + row[r + 1] * p.y + row[r + 2] * p.z + row[r + 3]);
            py += share * (row[r + 4] * p.x + row[r + 5] * p.y + row[r + 6] * p.z + row[r + 7]);
            pz += share * (row[r + 8] * p.x + row[r + 9] * p.y + row[r + 10] * p.z + row[r + 11]);
            nx += share * (row[r] * n.x + row[r + 1] * n.y + row[r + 2] * n.z);
            ny += share * (row[r + 4] * n.x + row[r + 5] * n.y + row[r + 6] * n.z);
            nz += share * (row[r + 8] * n.x + row[r + 9] * n.y + row[r + 10] * n.z);
        }
        way = new Vector3(nx, ny, nz).normalized;
        return new Vector3(px, py, pz);
    }

    static int Put(HeldShape thing, CliffPiece.Corner[] into, int at, Vector3 place, Quaternion turn)
    {
        for (int v = 0; v < thing.points.Count; v++, at++)
        {
            into[at].at = place + turn * thing.points[v];
            into[at].way = CliffPiece.Packed(turn * thing.normals[v]);
        }
        return at;
    }

    static void Ring(CliffPiece.Corner[] into, int at, Vector3 middle, Vector3 along, float thick)
    {
        Vector3 u = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.forward : Vector3.up).normalized, w = Vector3.Cross(along, u).normalized;
        for (int s = 0; s < 3; s++)
        {
            var way = u * Mathf.Cos(s * 2.0944f) + w * Mathf.Sin(s * 2.0944f);
            into[at + s].at = middle + way * thick;
            into[at + s].way = CliffPiece.Packed(way);
        }
    }

    public void Lay(in SeatedNow now, CliffPiece.Corner[] into, float pixel = 0f)
    {
        Poses(now);
        Skin(into);
        var glows = Lamp(now.lifted);
        int at = Put(lamp, into, body, glows + Vector3.up * 0.24f, Quaternion.identity);
        if (near)
        {
            at = Put(basket, into, at, new Vector3(0.02f, -0.06f, -0.28f), Quaternion.identity);
            at = Put(fish, into, at, new Vector3(0.05f, 0.12f, -0.3f), Quaternion.Euler(70f, 20f, 0f));
            Put(fish, into, at, new Vector3(-0.04f, 0.13f, -0.24f), Quaternion.Euler(100f, -40f, 0f));
        }
        var foot = new Vector3(glows.x, SeatedAt.StaffFoot + SeatedAt.LiftsBy * now.lifted, glows.z);
        Ring(into, hangs, foot, Vector3.up, 0.02f);
        Ring(into, hangs + 3, glows + Vector3.up * 0.26f, Vector3.up, 0.014f);
        Vector3 hand = pose.BarAt(1, 0.006f) + SeatedAt.Sits, wet = new(LineIn.x, now.water, LineIn.z);
        for (int p = 0; p <= LinePieces; p++)
        {
            float s = p / (float)LinePieces;
            Ring(into, lines + p * 3, Vector3.Lerp(hand, wet, s) + Vector3.down * (0.16f * Mathf.Sin(Mathf.PI * s)), wet - hand, Mathf.Max(LineThick, 0.4f * pixel));
        }
    }

    public CliffPiece.Part At(in SeatedNow now, float pixel = 0f)
    {
        var corners = (CliffPiece.Corner[])first.Clone();
        Lay(now, corners, pixel);
        return new CliffPiece.Part { corners = corners, tris = tris, curtain = tris.Length };
    }

    public int Corners => all;
}
