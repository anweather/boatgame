using System.Collections.Generic;
using UnityEngine;

// Every act a villager can be seen doing laid once on one build and kept as rows a shader reads (#149): a frame a row, for each of twenty-three bones its turn and its place, eight numbers of two bytes. Bones and not points were chosen by the count (CrowdCost): a point a frame for three thousand points is some sixty times as much, and a drawn point reads eight small squares either way. Ten frames a second, twenty for a walk or a run, mixed between. Once the card has it (Handed, 660) only the neck is kept, which a cloak hangs from.
public sealed class CrowdBake
{
    public const float Rate = 10f, Quick = 1.5f;
    public const int Numbers = 8, BytesEach = 2;

    public readonly struct Clip
    {
        public readonly int row, frames;
        public readonly bool loops;
        public readonly float seconds;

        public Clip(int row, int frames, bool loops, float seconds)
        {
            this.row = row;
            this.frames = frames;
            this.loops = loops;
            this.seconds = seconds;
        }
    }

    public readonly struct Rows
    {
        public readonly int from, to;
        public readonly float share;

        public Rows(int from, int to, float share)
        {
            this.from = from;
            this.to = to;
            this.share = share;
        }
    }

    public readonly PersonFrame frame;
    public readonly Dictionary<PersonAct, Clip> clips = new();
    public ushort[] halves { get; private set; }
    ushort[] neck;
    public readonly int rows;

    public int Width => CrowdMesh.Bones * 2;
    public int Bytes => rows * Width * 4 * BytesEach;

    public CrowdBake(PersonFrame frame, PersonActing acting, IEnumerable<PersonAct> acts = null, ushort[] known = null)
    {
        this.frame = frame;
        var moved = new Dictionary<(Posture, string, HandJob, float, bool, float), Clip>();
        foreach (var a in acts ?? PersonActs.All)
        {
            if (clips.ContainsKey(a)) continue;
            var bones = (a.posture, a.move, a.hands, a.seconds, a.once, a.movesSeat);
            if (moved.TryGetValue(bones, out var same))
            {
                clips[a] = same;
                continue;
            }
            float seconds = a.once ? acting.SecondsOf(a) + PersonActing.Eases : acting.SecondsOf(a);
            int frames = Mathf.Max(2, Mathf.RoundToInt(seconds * (seconds < Quick ? Rate * 2f : Rate)) + (a.once ? 1 : 0));
            clips[a] = moved[bones] = new Clip(rows, frames, !a.once, seconds);
            rows += frames;
        }
        if (known != null && known.Length == rows * Width * 4)
        {
            halves = known;
            return;
        }
        halves = new ushort[rows * Width * 4];
        var pose = new PersonPose(frame);
        var laid = new HashSet<int>();
        foreach (var kv in clips)
        {
            if (!laid.Add(kv.Value.row)) continue;
            for (int f = 0; f < kv.Value.frames; f++)
            {
                float t = kv.Value.loops ? f * kv.Value.seconds / kv.Value.frames : f * kv.Value.seconds / (kv.Value.frames - 1);
                acting.Lay(pose, kv.Key, t);
                float seated = PersonShape.SeatedShare(pose);
                int at = (kv.Value.row + f) * Width * 4;
                for (int b = 0; b < CrowdMesh.Bones; b++)
                {
                    var q = pose.whole[b];
                    var p = pose.at[b] - q * frame.joints[b];
                    halves[at++] = Halved(q.x);
                    halves[at++] = Halved(q.y);
                    halves[at++] = Halved(q.z);
                    halves[at++] = Halved(q.w);
                    halves[at++] = Halved(p.x);
                    halves[at++] = Halved(p.y);
                    halves[at++] = Halved(p.z);
                    halves[at++] = Halved(seated);
                }
            }
        }
    }

    public static ushort Halved(float v)
    {
        int bits = System.BitConverter.SingleToInt32Bits(v), sign = bits >> 16 & 0x8000, power = (bits >> 23 & 0xFF) - 112, rest = bits & 0x7FFFFF;
        if (power <= 0)
        {
            if (power < -10) return (ushort)sign;
            rest |= 0x800000;
            int shift = 14 - power;
            return (ushort)(sign | rest + (1 << shift - 1) >> shift);
        }
        if (power >= 31) return (ushort)(sign | 0x7BFF);
        int whole = sign | power << 10 | rest >> 13;
        return (ushort)(whole + (rest >> 12 & 1));
    }

    public static float Whole(ushort h)
    {
        int power = h >> 10 & 31, rest = h & 1023;
        float v = power == 0 ? rest / 1024f * 6.103515625e-5f : (1f + rest / 1024f) * Mathf.Pow(2f, power - 15);
        return (h & 0x8000) != 0 ? -v : v;
    }

    public Rows At(PersonAct a, float t)
    {
        var c = clips[a.moves ?? a];
        float f = c.loops ? (t / c.seconds - Mathf.Floor(t / c.seconds)) * c.frames : Mathf.Clamp(t / c.seconds, 0f, 1f) * (c.frames - 1);
        int k = Mathf.Min((int)f, c.frames - 1), next = c.loops ? (k + 1) % c.frames : Mathf.Min(k + 1, c.frames - 1);
        return new Rows(c.row + k, c.row + next, f - k);
    }

    public void Handed()
    {
        if (halves == null) return;
        neck = new ushort[rows * Numbers];
        for (int row = 0; row < rows; row++) System.Array.Copy(halves, (row * Width + PersonBones.Neck * 2) * 4, neck, row * Numbers, Numbers);
        halves = null;
    }

    public (Quaternion turn, Vector3 place, float seated) Bone(int row, int bone)
    {
        if (halves == null && bone != PersonBones.Neck) throw new System.InvalidOperationException("this build's moves are the card's now: only its neck is kept");
        var of = halves ?? neck;
        int at = halves != null ? (row * Width + bone * 2) * 4 : row * Numbers;
        float V(int i) => Whole(of[at + i]);
        return (new Quaternion(V(0), V(1), V(2), V(3)), new Vector3(V(4), V(5), V(6)), V(7));
    }
}
