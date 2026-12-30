using System.Collections.Generic;
using UnityEngine;

// Other people's feet (223, #1437, -ears), by Walter Murch's rule of two and a half: of everybody walking near the ears the two nearest are heard step by step where they are, and all the rest are one low shuffle from the middle of them; a walker once heard clearly keeps their place until another is clearly nearer, so the two never flicker; a crowd standing still makes none.
public sealed class WalkersHeard
{
    public const int Clearly = 2;
    public const float Within = 14f, ShuffleWithin = 22f, Keeps = 0.75f, Walking = 0.25f, Leapt = 3f, ShuffleEach = 0.34f;

    public sealed class Walker
    {
        public int id;
        public Vector3 at, place;
        public FootOn on;
        public float speed, walked, near;
        public int steps;
        public bool clear, seen, due;
    }

    readonly Dictionary<int, Walker> all = new();
    readonly List<int> gone = new();
    float shuffle;
    int shuffles;
    FootOn restOn;

    public Dictionary<int, Walker>.ValueCollection All => all.Values;
    public int Rest { get; private set; }
    public Vector3 RestAt { get; private set; }

    public void Begin()
    {
        foreach (var w in all.Values) w.seen = w.due = false;
    }

    public void Is(int id, Vector3 at, Vector3 place, FootOn on, Vector3 ear, float dt)
    {
        if (!all.TryGetValue(id, out var w))
        {
            if ((place - ear).sqrMagnitude > ShuffleWithin * ShuffleWithin) return;
            all[id] = w = new Walker { id = id, at = at, walked = 0.4f * TouchMixer.Share(id, 501) };
        }
        var moved = at - w.at;
        moved.y = 0f;
        float way = moved.magnitude;
        if (way > Leapt) way = 0f;
        w.speed = Mathf.Lerp(w.speed, way / Mathf.Max(dt, 1e-3f), 1f - Mathf.Exp(-dt / 0.15f));
        w.at = at;
        w.place = place;
        w.on = on;
        w.near = (place - ear).magnitude;
        w.seen = true;
        w.walked = w.speed > Walking ? w.walked + way : 0f;
        float stride = w.speed > StepsHeard.Runs * 0.7f ? DeedRecipes.RunStride : 0.72f;
        if (w.walked < stride) return;
        w.walked = Mathf.Min(w.walked - stride, 0.5f * stride);
        w.steps++;
        w.due = true;
    }

    public bool End(float dt)
    {
        gone.Clear();
        foreach (var w in all.Values) if (!w.seen || w.near > 1.2f * ShuffleWithin) gone.Add(w.id);
        foreach (int id in gone) all.Remove(id);
        Walker first = null, second = null;
        foreach (var w in all.Values)
        {
            if (w.speed <= Walking || w.near > Within) continue;
            float d = Rank(w);
            if (first == null || d < Rank(first)) (first, second) = (w, first);
            else if (second == null || d < Rank(second)) second = w;
        }
        Rest = 0;
        var sum = Vector3.zero;
        foreach (var w in all.Values)
        {
            w.clear = w == first || w == second;
            if (w.clear || w.speed <= Walking || w.near > ShuffleWithin) continue;
            Rest++;
            sum += w.place;
            if (Rest == 1) restOn = w.on;
        }
        if (Rest > 0) RestAt = sum / Rest;
        shuffle -= dt;
        if (Rest == 0 || shuffle > 0f) return false;
        shuffle = ShuffleEach * (1f + 0.4f * TouchMixer.Jig(shuffles, 503));
        return true;
    }

    static float Rank(Walker w) => w.near * (w.clear ? Keeps : 1f);

    public void Shuffle(List<TouchLaid> into)
    {
        int k = shuffles++;
        var set = StepsHeard.SetOf(new Footfall { on = restOn, depth = 0.1f });
        float loud = 0.3f * Mathf.Sqrt(Mathf.Min(Rest, 12));
        into.Add(new TouchLaid(set, TouchMixer.Take(set, k), 0f, loud, 0.9f + 0.08f * TouchMixer.Jig(k, 505), 1300f, FootPart.Toe));
        into.Add(new TouchLaid(TouchSet.ClothRub, TouchMixer.Take(TouchSet.ClothRub, k), 0.05f, 0.4f * loud, 0.9f, 1500f, FootPart.Whole, 0.4f));
    }
}
