using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where every point of one outfit's cloak and hood lies at every moment of every act (#578, CloakLaid), as rows of a small picture a shader reads: a point a square, its place and, last, how freely it hangs there (Hang, what the wind may take) or, under nothing, how much of it goes with the head. The cloth itself is one sheet for all outfits; the hood is the outfit's own (Build.cloak). Made on a worker when the first of a city puts one on, act by act, so a dry town pays nothing. Its corners each know the other two of their face, since cloth that moves has a new way to face every moment (CloakSheet).
public sealed class CloakBake
{
    public const float Slowly = 5f, Quickly = 18f, Quick = 1.5f, Donning = 12f;
    const int Hats = CloakLaid.Points;

    readonly CityWardrobe.Build build;
    readonly PersonActing acting;
    readonly CloakLaid laid;
    readonly PersonPose pose;
    readonly int[] hood;
    readonly float[] heads;
    readonly Dictionary<PersonAct, CrowdBake.Clip> clips = new();
    public readonly List<ushort[]> rows = new();
    public ushort[] flat;

    public int Count { get; private set; }

    public void Flat()
    {
        var all = new ushort[rows.Count * Width * 4];
        for (int r = 0; r < rows.Count; r++) rows[r].CopyTo(all, r * Width * 4);
        Count = rows.Count;
        rows.Clear();
        flat = all;
    }

    public readonly CloakSheet near, middle;
    public int Width => Hats + hood.Length;

    static int[] HoodFaces(CityWardrobe.Build b) => Enumerable.Range(0, b.cloak.Triangles).Where(f => b.cloak.parts[f] == PersonPiece.Hat).ToArray();

    static int[] HoodPoints(CityWardrobe.Build b) => HoodFaces(b).SelectMany(f => b.cloak.corners.Skip(f * 3).Take(3)).Distinct().OrderBy(i => i).ToArray();

    public static int WidthOf(CityWardrobe.Build b) => Hats + HoodPoints(b).Length;

    public CloakBake(CityWardrobe.Build b, PersonMoves moves)
    {
        build = b;
        acting = new PersonActing(moves);
        laid = new CloakLaid(b.frame, b.shapes[(int)FolkLevel.Middle]);
        pose = new PersonPose(b.frame);
        var hats = HoodFaces(b);
        hood = HoodPoints(b);
        heads = hood.Select(i => Enumerable.Range(i * 4, 4).Where(k => b.cloak.bones[k] is PersonBones.Head).Sum(k => b.cloak.weights[k] / 255f)).ToArray();
        var own = hats.SelectMany(f => b.cloak.corners.Skip(f * 3).Take(3)).Select(i => Hats + System.Array.IndexOf(hood, i)).ToArray();
        near = new CloakSheet(CloakLaid.Faces(1), own);
        middle = new CloakSheet(CloakLaid.Faces(new[] { 0, 1, 3, 5, 6 }), own);
    }

    static (Posture, string, HandJob, float, bool, float) Bones(PersonAct a) => (a.posture, a.move, a.hands, a.seconds, a.once, a.movesSeat);

    readonly Dictionary<(Posture, string, HandJob, float, bool, float), CrowdBake.Clip> moved = new();

    public static bool Wears(PersonAct a) => a.posture is not (Posture.Lying or Posture.Curled or Posture.Back);

    public bool Has(PersonAct a) => clips.ContainsKey(a);

    public void Add(PersonAct a)
    {
        if (clips.ContainsKey(a)) return;
        if (moved.TryGetValue(Bones(a), out var same))
        {
            clips[a] = same;
            return;
        }
        float seconds = acting.SecondsOf(a), rate = a.hands == HandJob.Dons ? Donning : seconds < Quick ? Quickly : Slowly;
        bool loops = !a.once && a.hands != HandJob.Dons;
        int frames = Mathf.Max(2, Mathf.RoundToInt(seconds * rate)), row = rows.Count;
        laid.Lay(pose, acting, a, seconds, frames, loops, PersonActing.SeatHigh, (_, points) => rows.Add(Row(points)));
        clips[a] = moved[Bones(a)] = new CrowdBake.Clip(row, frames, loops, seconds);
    }

    ushort[] Row(Vector3[] cloth)
    {
        var all = new ushort[Width * 4];
        void Put(int i, Vector3 p, float w)
        {
            for (int k = 0; k < 3; k++) all[i * 4 + k] = CrowdBake.Halved(p[k]);
            all[i * 4 + 3] = CrowdBake.Halved(w);
        }
        for (int i = 0; i < Hats; i++) Put(i, cloth[i], CloakLaid.Hang(i));
        for (int i = 0; i < hood.Length; i++)
        {
            var sum = Vector3.zero;
            for (int k = hood[i] * 4; k < hood[i] * 4 + 4; k++)
                if (build.cloak.weights[k] > 0) sum += (pose.at[build.cloak.bones[k]] + pose.whole[build.cloak.bones[k]] * (build.cloak.points[hood[i]] - pose.frame.joints[build.cloak.bones[k]])) * (build.cloak.weights[k] / 255f);
            Put(Hats + i, sum, -heads[i]);
        }
        return all;
    }

    public CrowdBake.Rows At(PersonAct a, float t)
    {
        var c = clips[a];
        float f = c.loops ? (t / c.seconds - Mathf.Floor(t / c.seconds)) * c.frames : Mathf.Clamp01(t / c.seconds) * (c.frames - 1);
        int n = Mathf.Min((int)f, c.frames - 1), next = c.loops ? (n + 1) % c.frames : Mathf.Min(n + 1, c.frames - 1);
        return new CrowdBake.Rows(c.row + n, c.row + next, f - n);
    }

    public Vector4 Point(int row, int point)
    {
        float V(int k) => CrowdBake.Whole(rows[row][point * 4 + k]);
        return new Vector4(V(0), V(1), V(2), V(3));
    }
}

public sealed class CloakSheet
{
    public const int Tones = 6, Hem = Tones, Squares = Tones + 1;

    public readonly int cloth, triangles;
    public readonly Vector4[] corners;
    public readonly Vector2[] square;

    public CloakSheet(int[] faces, int[] hood)
    {
        cloth = faces.Length / 3;
        var all = faces.Concat(hood).ToArray();
        triangles = all.Length / 3;
        corners = new Vector4[all.Length];
        square = new Vector2[all.Length];
        for (int f = 0; f < triangles; f++)
        {
            int at = f * 3, tone = f < cloth ? Tone(all[at], all[at + 1], all[at + 2]) : f % 5 == 0 ? 1 : 0;
            for (int k = 0; k < 3; k++)
            {
                corners[at + k] = new Vector4(all[at + k], all[at + (k + 1) % 3], all[at + (k + 2) % 3], 0f);
                square[at + k] = new Vector2((tone + 0.5f) / Squares, f < cloth ? 0f : 1f);
            }
        }
    }

    static int Tone(int a, int b, int c)
    {
        int low = Mathf.Max(a, Mathf.Max(b, c)) / CloakLaid.Columns, column = Mathf.Min(a % CloakLaid.Columns, Mathf.Min(b % CloakLaid.Columns, c % CloakLaid.Columns));
        if (low == CloakLaid.Down - 1) return Hem;
        return Mathf.Clamp(low - 1 + (Seeded.Unit(column, 5781) > 0.6f ? 1 : 0), 0, Tones - 1);
    }
}

public struct CloakOne
{
    public CrowdBake.Rows now, was;
    public float share, seatUp, headTurn, wet;
    public bool hood;
    public Vector3 neck, wind;
    public float clock;
}

public static class CloakDrawn
{
    public const float Takes = 0.42f, Flutters = 0.05f;

    public static Vector3 Blown(Vector3 at, float hang, in CloakOne one)
    {
        if (hang <= 0f || one.wind == Vector3.zero) return at;
        float strong = one.wind.magnitude;
        var way = one.wind / strong;
        var out_ = new Vector3(at.x, 0f, at.z).normalized;
        float lee = Mathf.Clamp01(0.35f + 0.65f * Vector3.Dot(out_, way)), ripple = Mathf.Sin(one.clock * (4f + 3f * strong) - at.y * 6f + at.x * 5f + at.z * 4f);
        return at + way * (hang * strong * lee * Takes) + (way * 0.6f + out_ * 0.4f) * (ripple * hang * strong * Flutters) + Vector3.up * (hang * strong * lee * Takes * 0.3f * strong);
    }

    public static CloakOne Of(CloakBake b, CrowdBake bones, in FolkNow f, Vector3 wind, float clock, float eyes)
    {
        var n = f.now;
        bool was = n.was != null && n.share < 1f && b.Has(n.was);
        var body = CrowdDrawn.Of(bones, n, Vector3.up * eyes, false);
        var (turn, place, _) = bones.Bone(body.now.from, PersonBones.Neck);
        return new CloakOne
        {
            now = b.At(n.act, n.actTime), was = was ? b.At(n.was, n.wasTime) : default, share = was ? body.share : 1f, seatUp = body.seatUp, headTurn = body.headTurn, wet = f.wet, hood = f.hooded,
            neck = turn * bones.frame.joints[PersonBones.Neck] + place, wind = Quaternion.Inverse(n.Turned) * wind, clock = clock + f.who * 1.7f % 60f,
        };
    }

    static Vector4 Mixed(CloakBake b, CrowdBake.Rows r, int point) => Between(b.Point(r.from, point), b.Point(r.to, point), r.share);

    static Vector4 Between(Vector4 a, Vector4 b, float u) => a + (b - a) * u;

    public static Vector3 Point(CloakBake b, in CloakOne one, int point)
    {
        var p = Mixed(b, one.now, point);
        if (one.share < 1f) p = Between(Mixed(b, one.was, point), p, one.share);
        Vector3 at = p;
        if (p.w < 0f && one.headTurn != 0f)
        {
            var off = at - one.neck;
            float s = Mathf.Sin(one.headTurn * -p.w), c = Mathf.Cos(one.headTurn * -p.w);
            at = one.neck + new Vector3(off.x * c + off.z * s, off.y, off.z * c - off.x * s);
        }
        at = Blown(at, p.w, one);
        at.y += one.seatUp;
        return at;
    }
}
