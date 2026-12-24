using System;
using System.IO;
using System.Text;
using UnityEngine;

// The people of the city under the sea as their file beside the game holds them (Towns/the-deep.folk, written by tools/deep-page/folk.mjs out of the page's own cast, brief 361): each build's shape at three levels and its acts as rows of bones, every person's skin, and who is where by day, by night, on an errand or carried by the currents. Read on a worker.
public sealed class DeepFolkKept
{
    public const string Named = "the deep, its people", File_ = "the-deep.folk";
    public const int Format = 2, Levels = 3, CornerBytes = 28, Texels = 2;

    public struct Clip
    {
        public string act;
        public int row, frames;
        public bool loops, held;
        public float seconds;
    }

    public struct Level
    {
        public int corners, ends, body;
        public byte[] at, faces;
    }

    public sealed class Build
    {
        public string name;
        public bool ours;
        public float height, eyeHigh;
        public Vector3 neck, left, right, hips;
        public Clip[] clips;
        public int rows;
        public ushort[] bones;
        public Level[] levels;

        public int Of(string act)
        {
            for (int i = 0; i < clips.Length; i++) if (clips[i].act == act) return i;
            return -1;
        }
    }

    public int bones, columns;
    public Build[] builds;
    public float[] looks;
    public DeepCast cast;

    static Vector3 V(BinaryReader r) => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    static string Word(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));

    static byte[] Block(BinaryReader r) => r.ReadBytes(r.ReadInt32());

    static ushort[] Halves(BinaryReader r)
    {
        var bytes = Block(r);
        var all = new ushort[bytes.Length / 2];
        Buffer.BlockCopy(bytes, 0, all, 0, bytes.Length);
        return all;
    }

    static T[] Many<T>(int n, Func<int, T> one)
    {
        var all = new T[n];
        for (int i = 0; i < n; i++) all[i] = one(i);
        return all;
    }

    static T[] Many<T>(BinaryReader r, Func<int, T> one) => Many(r.ReadInt32(), one);

    public static DeepFolkKept Read(string file)
    {
        using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(file)));
        if (Word(r) != Named || r.ReadInt32() != Format) throw new InvalidDataException($"{file} is not of this build's making: node tools/make/deep.mjs file writes it anew");
        var k = new DeepFolkKept { bones = r.ReadInt32(), columns = r.ReadInt32() };
        k.builds = Many(r, _ => BuildOf(r));
        int people = r.ReadInt32();
        k.looks = Many(people * k.columns * 4, _ => r.ReadSingle());
        k.cast = Cast(r);
        return k;
    }

    static Build BuildOf(BinaryReader r)
    {
        var b = new Build { name = Word(r), ours = r.ReadInt32() == 1 };
        int clips = r.ReadInt32();
        (b.height, b.eyeHigh, b.neck, b.left, b.right, b.hips) = (r.ReadSingle(), r.ReadSingle(), V(r), V(r), V(r), V(r));
        b.clips = Many(clips, _ => new Clip { act = Word(r), row = r.ReadInt32(), frames = r.ReadInt32(), loops = r.ReadInt32() == 1, held = r.ReadInt32() == 1, seconds = r.ReadSingle() });
        b.rows = r.ReadInt32();
        b.bones = Halves(r);
        b.levels = Many(Levels, _ => new Level { corners = r.ReadInt32(), ends = r.ReadInt32(), body = r.ReadInt32(), at = Block(r), faces = Block(r) });
        return b;
    }

    static DeepPerson PersonOf(BinaryReader r, int number)
    {
        var p = new DeepPerson { number = number, build = r.ReadInt32(), rests = r.ReadInt32(), usual = (DeepFeeling)r.ReadInt32(), pose = (DeepPose)r.ReadInt32(), sits = r.ReadInt32() == 1, off = r.ReadSingle() };
        p.day = new DeepLying { at = V(r), yaw = r.ReadSingle(), tilt = r.ReadSingle() };
        return p;
    }

    static DeepCast Cast(BinaryReader r)
    {
        int n = 0;
        var c = new DeepCast();
        c.souls = Many(r, _ => Soul(r, n++));
        c.carried = Many(r, _ =>
        {
            var p = PersonOf(r, n++);
            (p.line, p.from, p.aside, p.above) = (r.ReadInt32(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            return p;
        });
        (c.round, c.playing) = Ringed(r, ref n);
        (c.errands, c.walking) = Ringed(r, ref n);
        c.feeder = PersonOf(r, n++);
        c.driver = PersonOf(r, n++);
        c.helper = PersonOf(r, n++);
        c.bows = Many(r, _ => new DeepBow
        {
            whose = r.ReadInt32(),
            one = new DeepOne { at = new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), lean = new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()), colour = new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), 1f) },
        });
        c.pens = Many(r, _ => new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()));
        c.third = Many(r, _ => PersonOf(r, n++));
        return c;
    }

    static (Vector3[], DeepPerson[]) Ringed(BinaryReader r, ref int n)
    {
        var ring = Many(r, _ => V(r));
        int first = n;
        var some = Many(r, i =>
        {
            var p = PersonOf(r, first + i);
            (p.from, p.aside) = (r.ReadSingle(), r.ReadSingle());
            return p;
        });
        n += some.Length;
        return (ring, some);
    }

    static DeepPerson Soul(BinaryReader r, int number)
    {
        var p = PersonOf(r, number);
        p.thing = Word(r);
        (p.hasBed, p.hasErrand) = (r.ReadInt32() == 1, r.ReadInt32() == 1);
        if (p.hasBed) p.bed = new DeepLying { at = V(r), yaw = r.ReadSingle(), tilt = r.ReadSingle() };
        if (p.hasErrand) p.errand = new DeepErrand { from = V(r), to = V(r), long_ = r.ReadSingle(), off = r.ReadSingle() };
        return p;
    }

    public Vector3 Joint(Build b, int row, int bone, Vector3 joint)
    {
        int at = (row * bones + bone) * Texels * 4;
        float H(int i) => CrowdBake.Whole(b.bones[at + i]);
        return new Quaternion(H(0), H(1), H(2), H(3)) * joint + new Vector3(H(4), H(5), H(6));
    }
}
