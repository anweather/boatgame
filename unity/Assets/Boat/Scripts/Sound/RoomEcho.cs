using System.Collections.Generic;
using UnityEngine;

// The room round the ears (-ears): from the rays' hits, up to six first echoes (each off a wall that is there, late by the way there and back, duller and weaker by what the wall is made of, from its side) and a tail that lasts by the room's size and by all that swallows sound in it, its openings counted as swallowing everything (Eyring's sum); then the room played: the taps and eight crossed delays, two ears. A new room is faded in over the old, never moved under a sound. Runs on the audio thread, asks for no memory once made.
public sealed class RoomMade
{
    public const int Taps = 6;
    public const float TapNearest = 0.6f, TapFarthest = 45f, OpenReach = 8f, OpenAtMost = 60f, WetAtMost = 0.55f, Heard = 0.02f;

    public readonly float[] late = new float[Taps], gain = new float[Taps], hz = new float[Taps];
    public readonly Vector2[] from = new Vector2[Taps];
    public int taps;
    public float dies, tail, dull, across, volume;

    public static RoomMade Of(EarHit[] hits)
    {
        var room = new RoomMade();
        float volume = 0f, surface = 0f, swallowed = 0f, hz = 0f, shares = 0f;
        float reach = 0f, reached = 0f;
        for (int i = 0; i < EarRays.Count; i++)
        {
            if (!hits[i].Hit || !EarRays.Upward(i)) continue;
            reach += EarRays.Shares[i] * hits[i].far * hits[i].far;
            reached += EarRays.Shares[i];
        }
        reach = reached > 0f ? Mathf.Clamp(Mathf.Sqrt(reach / reached), OpenReach, OpenAtMost) : OpenReach;
        for (int i = 0; i < EarRays.Count; i++)
        {
            var hit = hits[i];
            float share = EarRays.Shares[i] * 4f * Mathf.PI, far = hit.Hit ? Mathf.Max(hit.far, 0.5f) : reach;
            float skin = share * far * far * 1.35f;
            volume += share * far * far * far / 3f;
            surface += skin;
            swallowed += skin * Stuffs.Swallows(hit.stuff);
            if (!hit.Hit) continue;
            hz += skin * Mathf.Log(Stuffs.BackHz(hit.stuff));
            shares += skin;
        }
        float mean = Mathf.Clamp(swallowed / surface, 0.02f, 0.99f);
        room.volume = volume;
        room.across = 4f * volume / surface;
        room.dies = Mathf.Min(0.161f * volume / (-surface * Mathf.Log(1f - mean)), 6f);
        room.dull = shares > 0f ? Mathf.Exp(hz / shares) : 1500f;
        room.tail = Mathf.Min(Mathf.Sqrt(16f * Mathf.PI * (1f - mean) / Mathf.Max(mean * surface, 1f)), WetAtMost);
        if (room.dies < 0.08f || room.tail < Heard) room.tail = 0f;
        var order = new List<int>();
        for (int i = 0; i < EarRays.Count; i++)
            if (EarRays.Upward(i) && hits[i].Hit && hits[i].far > TapNearest && hits[i].far < TapFarthest) order.Add(i);
        order.Sort((a, b) => Loud(hits[b]).CompareTo(Loud(hits[a])));
        foreach (int i in order)
        {
            if (room.taps == Taps) break;
            float late = 2f * hits[i].far / Farness.SoundSpeed, loud = Loud(hits[i]);
            if (loud < Heard) break;
            var way = EarRays.Ways[i];
            var flat = new Vector2(way.x, way.z);
            bool again = false;
            for (int k = 0; k < room.taps; k++) again |= Mathf.Abs(room.late[k] - late) < 0.0012f && Vector2.Dot(room.from[k], flat) > 0.5f;
            if (again) continue;
            room.late[room.taps] = late;
            room.gain[room.taps] = loud;
            room.hz[room.taps] = Farness.Both(Stuffs.BackHz(hits[i].stuff), Farness.Hz(2f * hits[i].far));
            room.from[room.taps++] = flat;
        }
        return room;
    }

    static float Loud(EarHit hit) => 0.8f * (1f - Stuffs.Swallows(hit.stuff)) / (1f + 0.9f * hit.far);

    public bool Like(RoomMade other)
    {
        if (other == null || other.taps != taps || Mathf.Abs(other.dies - dies) > 0.12f * dies + 0.03f || Mathf.Abs(other.tail - tail) > 0.03f) return false;
        for (int i = 0; i < taps; i++)
            if (Mathf.Abs(other.late[i] - late[i]) > 0.0025f || Mathf.Abs(other.gain[i] - gain[i]) > 0.05f || Vector2.Dot(other.from[i], from[i]) < 0.6f * from[i].sqrMagnitude) return false;
        return true;
    }

    public RoomMade Turned(Vector2 ahead)
    {
        var turned = new RoomMade { taps = taps, dies = dies, tail = tail, dull = dull, across = across, volume = volume };
        for (int i = 0; i < taps; i++)
        {
            turned.late[i] = late[i];
            turned.gain[i] = gain[i];
            turned.hz[i] = hz[i];
            turned.from[i] = Turn(from[i], ahead);
        }
        return turned;
    }

    public static Vector2 Turn(Vector2 world, Vector2 ahead) => new(world.x * ahead.y - world.y * ahead.x, world.x * ahead.x + world.y * ahead.y);
}

public sealed class RoomEcho
{
    public const float FadeSeconds = 0.09f;
    const int Lines = 8, Held = 1 << 14, Mask = Held - 1;
    static readonly float[] seconds = { 0.0297f, 0.0371f, 0.0411f, 0.0437f, 0.0503f, 0.0571f, 0.0613f, 0.0683f };
    static readonly float[] sizes = { 0.16f, 0.4f, 1f, 2.4f };

    sealed class Playing
    {
        public readonly float[] ring = new float[Held], tapLow = new float[RoomMade.Taps];
        public readonly float[][] held = new float[Lines][];
        public readonly float[] damped = new float[Lines], keep = new float[Lines], read = new float[Lines];
        public readonly float[] left = new float[RoomMade.Taps], right = new float[RoomMade.Taps], pole = new float[RoomMade.Taps];
        public readonly int[] late = new int[RoomMade.Taps], length = new int[Lines], place = new int[Lines];
        public int taps, at, before;
        public float tail, dull, low, loud, to;
        public bool used;

        public Playing(int rate)
        {
            for (int l = 0; l < Lines; l++) held[l] = new float[(int)(seconds[l] * sizes[^1] * rate) + 8];
        }

        public void Take(RoomMade room, int rate)
        {
            System.Array.Clear(ring, 0, Held);
            System.Array.Clear(tapLow, 0, tapLow.Length);
            taps = room.taps;
            for (int i = 0; i < taps; i++)
            {
                late[i] = Mathf.Min((int)(room.late[i] * rate), Mask);
                float across = Mathf.Clamp(room.from[i].x, -1f, 1f);
                left[i] = room.gain[i] * Mathf.Sqrt(0.5f - 0.42f * across);
                right[i] = room.gain[i] * Mathf.Sqrt(0.5f + 0.42f * across);
                pole[i] = Muffle.Pole(room.hz[i], rate);
            }
            before = Mask;
            for (int i = 0; i < taps; i++) before = Mathf.Min(before, late[i]);
            if (taps == 0) before = 0;
            float want = room.across / Farness.SoundSpeed / 0.0486f, size = sizes[0];
            foreach (float s in sizes) if (Mathf.Abs(Mathf.Log(s / want)) < Mathf.Abs(Mathf.Log(size / want))) size = s;
            float energy = 0f;
            for (int l = 0; l < Lines; l++)
            {
                length[l] = (int)(seconds[l] * size * rate);
                System.Array.Clear(held[l], 0, length[l]);
                place[l] = 0;
                damped[l] = 0f;
                keep[l] = Mathf.Pow(10f, -3f * seconds[l] * size / Mathf.Max(room.dies, 0.05f));
                energy += keep[l] * keep[l] / Lines;
            }
            tail = room.tail * Mathf.Sqrt(Mathf.Max(1f - energy, 0.02f));
            dull = Muffle.Pole(room.dull, rate);
            low = 0f;
            used = true;
        }
    }

    readonly Playing[] two;
    readonly int rate;
    int now;
    RoomMade next;

    public RoomEcho(int rate)
    {
        this.rate = rate;
        two = new[] { new Playing(rate), new Playing(rate) };
    }

    public void Now(RoomMade room) => System.Threading.Volatile.Write(ref next, room);

    public void Run(float[] send, int count, float[] into, int channels)
    {
        if (two[1 - now].loud <= 0f && System.Threading.Interlocked.Exchange(ref next, null) is { } room)
        {
            two[now].to = 0f;
            now = 1 - now;
            two[now].Take(room, rate);
            two[now].to = 1f;
        }
        foreach (var p in two)
            if (p.used) Play(p, send, count, into, channels);
    }

    void Play(Playing p, float[] send, int count, float[] into, int channels)
    {
        float step = 1f / (FadeSeconds * rate);
        for (int i = 0; i < count; i++)
        {
            p.loud = Mathf.MoveTowards(p.loud, p.to, step);
            float x = send[i], outL = 0f, outR = 0f;
            p.ring[p.at & Mask] = x;
            for (int t = 0; t < p.taps; t++)
            {
                p.tapLow[t] += (p.ring[(p.at - p.late[t]) & Mask] - p.tapLow[t]) * p.pole[t];
                outL += p.tapLow[t] * p.left[t];
                outR += p.tapLow[t] * p.right[t];
            }
            if (p.tail > 0f)
            {
                p.low += (p.ring[(p.at - p.before) & Mask] - p.low) * p.dull;
                float all = 0f;
                for (int l = 0; l < Lines; l++)
                {
                    float back = p.held[l][p.place[l]];
                    p.damped[l] += (back - p.damped[l]) * Mathf.Min(1f, p.dull * 1.6f);
                    p.read[l] = p.damped[l] * p.keep[l];
                    all += p.read[l];
                }
                all *= 2f / Lines;
                float even = 0f, odd = 0f;
                for (int l = 0; l < Lines; l++)
                {
                    p.held[l][p.place[l]] = ((l & 2) == 0 ? p.low : -p.low) * 0.35355f + p.read[l] - all;
                    if (++p.place[l] == p.length[l]) p.place[l] = 0;
                    if ((l & 1) == 0) even += p.read[l];
                    else odd += p.read[l];
                }
                outL += even * p.tail;
                outR += odd * p.tail;
            }
            into[i * channels] += outL * p.loud;
            if (channels > 1) into[i * channels + 1] += outR * p.loud;
            p.at++;
        }
        if (p.loud <= 0f && p.to <= 0f) p.used = false;
    }
}
