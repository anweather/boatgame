using System.Collections.Generic;
using UnityEngine;

// One move read from its own small file (People/Moves/<name>.bytes, written by making/ingame.py): the turns of the bones that turn, each with its own few keys, the hips' way in shares of their height, the face's part of it, which groups of bones it is a move of, and where a hand must meet something and by how much at each moment. Played at any time in it, on anyone.
public enum PersonMoveKind { Gesture, Rest, Work, Going, Child, Sailor, City }

public enum MeetsAt { World, Hip, Knee, Belly, Chest, Mouth, Eye, Ear, Brow }

public sealed class MoveNow
{
    public readonly Quaternion[] turned = new Quaternion[PersonBones.Count], whole = new Quaternion[PersonBones.Count];
    public readonly float[] face = new float[PersonFace.InMoves];
    public Vector3 hips;
    public Vector2 gaze;

    public void Wholly()
    {
        for (int b = 0; b < PersonBones.Count; b++)
        {
            int up = PersonBones.Parents[b];
            whole[b] = up < 0 ? turned[b] : whole[up] * turned[b];
        }
    }

    public void Take(MoveNow o)
    {
        System.Array.Copy(o.turned, turned, turned.Length);
        System.Array.Copy(o.whole, whole, whole.Length);
        System.Array.Copy(o.face, face, face.Length);
        hips = o.hips;
        gaze = o.gaze;
    }
}

public sealed class PersonMove
{
    public const string Stamp = "BPM1";
    public const float Rate = 20f, Grain = 8192f;

    readonly struct Track
    {
        public readonly int of;
        public readonly byte[] frames;
        public readonly Quaternion[] turns;

        public Track(int of, byte[] frames, Quaternion[] turns)
        {
            this.of = of;
            this.frames = frames;
            this.turns = turns;
        }
    }

    public sealed class Meeting
    {
        public int hand;
        public MeetsAt on;
        public bool palm;
        internal byte[] frames;
        internal Vector3[] places;
        internal float[] shares;

        public Vector3 Place(float frame, out float share)
        {
            int i = Key(frames, frame, out float u), j = Mathf.Min(i + 1, frames.Length - 1);
            share = Mathf.Lerp(shares[i], shares[j], u);
            return Vector3.Lerp(places[i], places[j], u);
        }
    }

    public readonly string name;
    public readonly float seconds;
    public readonly bool loops, standsFree, child;
    public readonly PersonMoveKind kind;
    public readonly int frames;
    readonly int owns;
    readonly Track[] tracks;
    readonly byte[] hipFrames;
    readonly Vector3[] hipPlaces;
    readonly (int of, byte[] frames, sbyte[] values)[] looks;
    public readonly Meeting[] meetings;

    public PersonMove(string name, byte[] d)
    {
        this.name = name;
        if (d.Length < 14 || d[0] != Stamp[0] || d[1] != Stamp[1] || d[2] != Stamp[2] || d[3] != Stamp[3]) throw new System.FormatException(name + " is not a move");
        loops = (d[4] & 1) != 0;
        standsFree = (d[4] & 2) != 0;
        child = (d[4] & 4) != 0;
        kind = (PersonMoveKind)(d[4] >> 4);
        owns = d[5];
        frames = d[6];
        seconds = PersonBytes.Float(d, 7);
        tracks = new Track[d[11]];
        looks = new (int, byte[], sbyte[])[d[12]];
        meetings = new Meeting[d[13]];
        int at = 14;
        byte[] Frames(int n)
        {
            var f = new byte[n];
            System.Array.Copy(d, at, f, 0, n);
            at += n;
            return f;
        }
        Vector3 Place()
        {
            var v = new Vector3(PersonBytes.Short(d, at), PersonBytes.Short(d, at + 2), PersonBytes.Short(d, at + 4)) / Grain;
            at += 6;
            return v;
        }
        for (int i = 0; i < tracks.Length; i++)
        {
            int of = d[at++], n = d[at++];
            var f = Frames(n);
            var turns = new Quaternion[n];
            for (int k = 0; k < n; k++, at += 6) turns[k] = Unpacked(d, at);
            tracks[i] = new Track(of, f, turns);
        }
        hipFrames = Frames(d[at++]);
        hipPlaces = new Vector3[hipFrames.Length];
        for (int k = 0; k < hipPlaces.Length; k++) hipPlaces[k] = Place();
        for (int i = 0; i < looks.Length; i++)
        {
            int of = d[at++], n = d[at++];
            var f = Frames(n);
            var values = new sbyte[n];
            for (int k = 0; k < n; k++) values[k] = unchecked((sbyte)d[at++]);
            looks[i] = (of, f, values);
        }
        for (int i = 0; i < meetings.Length; i++)
        {
            var m = new Meeting { hand = d[at], on = (MeetsAt)d[at + 1], palm = d[at + 2] != 0 };
            int n = d[at + 3];
            at += 4;
            m.frames = Frames(n);
            m.places = new Vector3[n];
            m.shares = new float[n];
            for (int k = 0; k < n; k++) m.places[k] = Place();
            for (int k = 0; k < n; k++) m.shares[k] = d[at++] / 255f;
            meetings[i] = m;
        }
        if (at != d.Length) throw new System.FormatException(name + " ends at " + at + " of " + d.Length);
    }

    public bool Owns(LimbGroup g) => (owns >> (int)g & 1) != 0;

    static Quaternion Unpacked(byte[] d, int at)
    {
        ulong n = 0;
        for (int i = 5; i >= 0; i--) n = n << 8 | d[at + i];
        int most = (int)(n >> 45);
        var v = new float[4];
        float sum = 0f;
        for (int j = 3; j >= 0; j--)
        {
            if (j == most) continue;
            v[j] = ((n & 0x7FFF) / 32767f - 0.5f) * 1.41421356f;
            sum += v[j] * v[j];
            n >>= 15;
        }
        v[most] = Mathf.Sqrt(Mathf.Max(0f, 1f - sum));
        return new Quaternion(v[0], v[1], v[2], v[3]);
    }

    static int Key(byte[] frames, float frame, out float u)
    {
        int i = 0;
        while (i < frames.Length - 1 && frames[i + 1] <= frame) i++;
        u = i >= frames.Length - 1 ? 0f : Mathf.Clamp01((frame - frames[i]) / (frames[i + 1] - frames[i]));
        return i;
    }

    public float FrameAt(float t) => (loops ? t - Mathf.Floor(t / seconds) * seconds : Mathf.Clamp(t, 0f, seconds)) * Rate;

    public void At(float t, MoveNow now)
    {
        float frame = FrameAt(t);
        for (int b = 0; b < PersonBones.Count; b++) now.turned[b] = Quaternion.identity;
        foreach (var k in tracks)
        {
            int i = Key(k.frames, frame, out float u);
            now.turned[k.of] = u > 0f ? PersonTurns.Mix(k.turns[i], k.turns[i + 1], u) : k.turns[i];
        }
        now.Wholly();
        int h = Key(hipFrames, frame, out float uh);
        now.hips = uh > 0f ? Vector3.Lerp(hipPlaces[h], hipPlaces[h + 1], uh) : hipPlaces[h];
        System.Array.Clear(now.face, 0, now.face.Length);
        now.gaze = Vector2.zero;
        foreach (var (of, f, values) in looks)
        {
            int i = Key(f, frame, out float u);
            float v = (u > 0f ? Mathf.Lerp(values[i], values[i + 1], u) : values[i]) / 100f;
            if (of < PersonFace.InMoves) now.face[of] = v;
            else if (of == PersonFace.InMoves) now.gaze.x = v;
            else now.gaze.y = v;
        }
    }
}

public sealed class PersonMoves
{
    readonly Dictionary<string, PersonMove> all = new();
    readonly SortedDictionary<string, byte[]> files = new(System.StringComparer.Ordinal);

    public int Count => all.Count;
    public IEnumerable<PersonMove> All => all.Values;

    public PersonMove Add(string name, byte[] data)
    {
        files[name] = data;
        return all[name] = new PersonMove(name, data);
    }

    public IEnumerable<(string name, byte[] data)> Files
    {
        get
        {
            foreach (var file in files) yield return (file.Key, file.Value);
        }
    }

    public PersonMove this[string name] => all.TryGetValue(name, out var m) ? m : null;
}
