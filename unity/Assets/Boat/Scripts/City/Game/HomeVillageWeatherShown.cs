using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The home village drawn as its weather leaves it (-village-weather): the parts that a shower or a storm changes (HomeVillageParts) each made again on a worker when its state has changed and swapped in when ready; the lid on the fire with its hiss, the lamps lit and the fire oily in fog; the six boats hauled and the great sail let down before a storm; the bell struck by hand in fog. It reads where the village's people are in their day (VillagePeople.Home) and changes nothing of it.
public sealed class HomeVillageWeatherShown : MonoBehaviour
{
    public const float LooksEvery = 0.25f, MovesEvery = 0.5f, DripsLast = 150f, HissEvery = 2.6f, Near = 400f;

    public HomeVillagePlan plan;
    public HomeVillageParts parts;

    readonly Dictionary<string, (Transform drawn, long sum)> stands = new();
    readonly Dictionary<string, (Transform drawn, HomeBoatNow then, float lng)> boats = new();
    Task<List<(HomeVillageParts.Part part, KitMesh mesh)>> making;
    Task<(List<(string type, KitMesh mesh)> all, float since)> moving;
    string drawn;
    Transform lid, ashes;
    Transform[] joined;
    readonly Queue<(HomeVillageParts.Part part, KitMesh mesh)> arrives = new();
    bool apart;
    float next, nextMove, nextHiss;
    int struck = -1;
    HomeStorm state = HomeStorm.Calm;

    public static HomeStorm State(LiveVillage alive, float t) =>
        alive?.Due is { } due && due.At(t).Any ? due.At(t) : alive?.weather is { } day ? HomeStorm.Shower(id => day.Put(id, t)) : HomeStorm.Calm;

    public static HomeVillageWeatherShown Begin(Transform root, HomeVillagePlan plan, HomeVillageShapes shapes, params Transform[] joined)
    {
        var shown = root.gameObject.AddComponent<HomeVillageWeatherShown>();
        (shown.plan, shown.parts, shown.joined) = (plan, shapes.parts, joined);
        foreach (var (part, mesh) in shapes.apart) shown.Stand(part, mesh);
        shown.drawn = HomeVillageParts.Said(HomeStorm.Calm);
        shown.lid = Lidded(root, plan, false);
        shown.ashes = Lidded(root, plan, true);
        return shown;
    }

    static Transform Lidded(Transform root, HomeVillagePlan plan, bool ashes)
    {
        var (recipe, corner, turn) = HomeVillageWorks.TheLid(plan, ashes);
        var mesh = KitMesh.Made();
        mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        var lid = KitDrawn.Draw(root, ashes ? "The fire under its ashes" : "The fire's lid", mesh, false);
        lid.gameObject.SetActive(false);
        return lid;
    }

    void Stand(HomeVillageParts.Part p, KitMesh mesh)
    {
        if (stands.TryGetValue(p.key, out var was)) Gone(was.drawn);
        if (p.sum == -1)
        {
            stands.Remove(p.key);
            return;
        }
        stands[p.key] = (p.stops ? HomeVillageMadeShown.Stands(transform, p.key, mesh) : KitDrawn.Draw(transform, p.key, mesh, false), p.sum);
    }

    public Transform Drawn(string key) => stands.TryGetValue(key, out var s) ? s.drawn : null;

    public bool Stormy => state.Any || aside;

    static void Gone(Transform t)
    {
        if (t == null) return;
        foreach (var f in t.GetComponentsInChildren<MeshFilter>(true)) Destroy(f.sharedMesh);
        foreach (var c in t.GetComponentsInChildren<MeshCollider>(true)) Destroy(c.sharedMesh);
        Destroy(t.gameObject);
    }

    void OnDestroy()
    {
        foreach (var s in stands.Values) Gone(s.drawn);
        foreach (var b in boats.Values) Gone(b.drawn);
        Gone(lid);
        Gone(ashes);
        Village.Lid = 0f;
        Village.InFog = false;
    }

    void Update()
    {
        using var cost = Cost.Of("HomeVillageWeatherShown.Update");
        var (alive, t) = VillagePeople.Home;
        if (alive == null || alive.weather == null && alive.Due == null) return;
        state = State(alive, t);
        Moved();
        if (alive.weather != null) Bell(alive.weather, t);
        Gong();
        if (arrives.Count > 0)
        {
            var (part, mesh) = arrives.Dequeue();
            Stand(part, mesh);
        }
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        float put = state.Put(HomeStorm.Fire);
        lid.gameObject.SetActive(put > 0.5f && !state.Any);
        ashes.gameObject.SetActive(put > 0.5f && state.Any);
        Village.Lid = put;
        Village.InFog = alive.weather != null && alive.weather.sky.Foggy(t);
        if (put > 0.5f && alive.weather != null && alive.weather.sky.Wet(t) && GameClock.Reached(nextHiss) && Village.Instance != null)
        {
            nextHiss = GameClock.Next(HissEvery);
            Sounds.Once("Fire: hiss", Village.Instance.Hearth, 0.35f, 1f, 1.5f, 22f);
        }
        Changed();
        if (state.Any) Moves(t);
        else if (boats.Count > 0) Ashore();
    }

    bool aside;

    public void StandsAside(bool on)
    {
        if (aside == on) return;
        aside = on;
        enabled = !on;
        foreach (var s in stands.Values) Shows(s.drawn, !on);
        foreach (var b in boats.Values) Shows(b.drawn, !on);
        foreach (var j in joined) Shows(j, !on && !apart);
        Shows(lid, false);
        if (!on) Shows(ashes, false);
        Village.Lid = 0f;
        Village.InFog = false;
    }

    public void AshesBlown() => Shows(ashes, false);

    static void Shows(Transform t, bool on)
    {
        if (t != null) t.gameObject.SetActive(on);
    }

    void Joined(bool all)
    {
        apart = !all;
        foreach (var j in joined)
            if (j != null) j.gameObject.SetActive(all);
    }

    void Changed()
    {
        if (making is { IsCompleted: true })
        {
            if (making.Exception != null) Debug.LogException(making.Exception);
            else foreach (var one in making.Result) arrives.Enqueue(one);
            making = null;
        }
        if (!state.Any && apart) Joined(true);
        if (arrives.Count > 0) return;
        if (state.Any && !apart && making == null && drawn.Contains('s')) Joined(false);
        string said = HomeVillageParts.Said(state);
        if (making != null || said == drawn) return;
        drawn = said;
        var now = state;
        var had = new Dictionary<string, long>();
        foreach (var kv in stands) had[kv.Key] = kv.Value.sum;
        making = LowWork.Run(() =>
        {
            var made = new List<(HomeVillageParts.Part, KitMesh)>();
            foreach (var p in parts.Made(now, parts.Apart(now)))
            {
                bool same = had.TryGetValue(p.key, out long sum) && sum == p.sum;
                had.Remove(p.key);
                if (!same) made.Add((p, HomeVillageShapes.Meshed(p)));
            }
            foreach (string gone in had.Keys) made.Add((new HomeVillageParts.Part { key = gone, sum = -1 }, new KitMesh()));
            return made;
        });
    }

    void Moves(float t)
    {
        if (moving is { IsCompleted: true })
        {
            if (moving.Exception != null) Debug.LogException(moving.Exception);
            else Laid(moving.Result.all, moving.Result.since);
            moving = null;
        }
        if (moving != null || !GameClock.Reached(nextMove)) return;
        nextMove = GameClock.Next(MovesEvery);
        var now = state;
        string shape = HomeVillageParts.Shaped(plan, now);
        if (shape == shaped && boats.Count > 0) return;
        shaped = shape;
        moving = LowWork.Run(() =>
        {
            var all = new List<(string, KitMesh)>();
            foreach (var (recipe, corner, turn) in HomeVillageWorks.Moving(plan, now))
            {
                var mesh = KitMesh.Made();
                mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
                all.Add((recipe.type, mesh));
            }
            return (all, now.since);
        });
    }

    string shaped;

    void Laid(List<(string type, KitMesh mesh)> all, float since)
    {
        var ways = HomeStormBoats.Of(plan);
        var then = new HomeStorm(since, state.lasts);
        var left = new HashSet<string>(boats.Keys);
        foreach (var (type, mesh) in all)
        {
            left.Remove(type);
            if (boats.TryGetValue(type, out var was)) Gone(was.drawn);
            int boat = type.StartsWith("a boat") ? int.Parse(type.Substring(type.LastIndexOf(' ') + 1)) : -1;
            boats[type] = (KitDrawn.Draw(transform, type, mesh, false), boat < 0 ? default : ways.At(then, boat), boat < 0 ? 0f : ways.Ways[boat].lng);
        }
        foreach (string type in left)
        {
            Gone(boats[type].drawn);
            boats.Remove(type);
        }
    }

    void Moved()
    {
        if (boats.Count == 0 || !state.Any) return;
        var ways = HomeStormBoats.Of(plan);
        foreach (var kv in boats)
        {
            if (kv.Value.lng <= 0f) continue;
            var now = ways.At(state, int.Parse(kv.Key.Substring(kv.Key.LastIndexOf(' ') + 1)));
            var (from, was) = HomeVillageParts.Stood(plan, kv.Value.then, kv.Value.lng);
            var (to, turn) = HomeVillageParts.Stood(plan, now, kv.Value.lng);
            var by = turn * Quaternion.Inverse(was);
            kv.Value.drawn.localPosition = to - by * from;
            kv.Value.drawn.localRotation = by;
        }
    }

    void Ashore()
    {
        foreach (var b in boats.Values) Gone(b.drawn);
        boats.Clear();
    }

    public const float GongEvery = 3.2f;
    int beaten = int.MinValue;

    void Gong()
    {
        if (!state.Any || state.Before is not (< HomeStorm.WordAt and > 548f or < 136f and > 116f)) return;
        int beat = Mathf.FloorToInt(state.Before / GongEvery);
        if (beat == beaten) return;
        beaten = beat;
        var at = plan.site.At(-6.9f, 1.5f);
        Sounds.Once("Gong", new Vector3(at.x, plan.Ground(at) + 1.25f, at.y), 1f, 1f, 9f, 1200f);
    }

    void Bell(VillageDay day, float t)
    {
        int now = day.fog.strokes.FindLastIndex(s => s <= t);
        if (struck >= 0 && now == struck + 1 && t - day.fog.strokes[now] < 1f && DockBell.Instance != null) DockBell.Instance.Toll(1);
        struck = Mathf.Max(0, now);
    }
}
