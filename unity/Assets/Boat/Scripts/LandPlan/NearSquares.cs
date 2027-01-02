using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What of a big island is held only round the eye (#1727), a square at a time: Look says where the eye is, the squares within reach that are not held are made on a worker, the nearest first, and one the eye has left past the farther line is given back; the frame takes them one at a time (Arrived, Left) and raises or lets go. With atOnce all that is wanted is made before Look returns, as the scripted runs and the Editor want it. What a square holds is its maker's to say and hangs only on which square it is.
public sealed class NearSquares<T> where T : class
{
    public const int MostAtWork = 2;

    sealed class Square
    {
        public Task<T> work;
        public T made;
        public bool here;
    }

    readonly Dictionary<(int x, int z), Square> held = new();
    readonly List<(float away, int x, int z)> wanted = new();
    readonly Queue<((int x, int z) at, T made)> left = new();
    readonly List<(int x, int z)> past = new();
    readonly float wide, within, till;
    readonly int most;
    readonly Func<int, int, T> make;
    Vector2 looked = new(float.MaxValue, float.MaxValue);

    public NearSquares(float wide, float within, float till, float half, Func<int, int, T> make)
    {
        this.wide = wide;
        this.within = within;
        this.till = till;
        this.make = make;
        most = Mathf.CeilToInt(half / wide);
    }

    public Exception Why { get; private set; }

    public int Held => held.Count;

    public bool Holds((int x, int z) at) => held.ContainsKey(at);

    public bool Waiting { get; private set; } = true;

    public bool Ready
    {
        get
        {
            foreach (var s in held.Values)
                if (!s.here && s.work is not { IsCompleted: false }) return true;
            return false;
        }
    }

    public float Away(Vector2 eye, int x, int z)
    {
        float dx = Mathf.Max(0f, Mathf.Max(x * wide - eye.x, eye.x - (x + 1) * wide)), dz = Mathf.Max(0f, Mathf.Max(z * wide - eye.y, eye.y - (z + 1) * wide));
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public void Look(Vector2 eye, bool atOnce)
    {
        if ((eye - looked).sqrMagnitude > wide * wide / 64f)
        {
            looked = eye;
            Want(eye);
        }
        if (atOnce) MakeAll();
        int working = 0;
        foreach (var s in held.Values)
            if (s.work is { IsCompleted: false }) working++;
        for (; wanted.Count > 0 && working < MostAtWork; working++)
        {
            var (_, x, z) = wanted[wanted.Count - 1];
            wanted.RemoveAt(wanted.Count - 1);
            held[(x, z)] = new Square { work = LowWork.Run(() => make(x, z)) };
        }
        Waiting = wanted.Count > 0 || working > 0;
    }

    void MakeAll()
    {
        var made = new T[wanted.Count];
        LowWork.For(0, made.Length, k => made[k] = make(wanted[k].x, wanted[k].z));
        for (int k = 0; k < made.Length; k++) held[(wanted[k].x, wanted[k].z)] = new Square { made = made[k] };
        wanted.Clear();
        foreach (var s in held.Values) s.work?.Wait();
    }

    void Want(Vector2 eye)
    {
        wanted.Clear();
        past.Clear();
        foreach (var at in held.Keys)
            if (Away(eye, at.x, at.z) > till) past.Add(at);
        foreach (var at in past)
        {
            if (held[at].here && held[at].made != null) left.Enqueue((at, held[at].made));
            held.Remove(at);
        }
        int x0 = Mathf.Max(-most, Mathf.FloorToInt((eye.x - within) / wide)), x1 = Mathf.Min(most - 1, Mathf.FloorToInt((eye.x + within) / wide));
        int z0 = Mathf.Max(-most, Mathf.FloorToInt((eye.y - within) / wide)), z1 = Mathf.Min(most - 1, Mathf.FloorToInt((eye.y + within) / wide));
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                float away = Away(eye, x, z);
                if (away <= within && !held.ContainsKey((x, z))) wanted.Add((away, x, z));
            }
        wanted.Sort((a, b) => b.away.CompareTo(a.away));
    }

    public bool Arrived(out (int x, int z) at, out T made)
    {
        at = default;
        made = null;
        Square nearest = null;
        float least = float.MaxValue;
        foreach (var pair in held)
        {
            var s = pair.Value;
            if (s.here || s.work is { IsCompleted: false }) continue;
            float away = Away(looked, pair.Key.x, pair.Key.z);
            if (away >= least) continue;
            least = away;
            nearest = s;
            at = pair.Key;
        }
        if (nearest == null) return false;
        if (nearest.work is { IsFaulted: true }) Why = nearest.work.Exception;
        else if (nearest.work != null) nearest.made = nearest.work.Result;
        nearest.work = null;
        nearest.here = true;
        made = nearest.made;
        return true;
    }

    public bool Left(out (int x, int z) at, out T made)
    {
        (at, made) = left.Count > 0 ? left.Dequeue() : default;
        return made != null;
    }
}
