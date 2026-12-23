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
    Transform lid;
    float next, nextMove, nextHiss;
    int struck = -1;
    HomeStorm state = HomeStorm.Calm;

    public static HomeStorm State(LiveVillage alive, float t) =>
        alive?.Due is { } due && due.At(t).Any ? due.At(t) : alive?.weather is { } day ? HomeStorm.Shower(id => day.Put(id, t)) : HomeStorm.Calm;

    public static HomeVillageWeatherShown Begin(Transform root, HomeVillagePlan plan, HomeVillageParts parts)
    {
        var shown = root.gameObject.AddComponent<HomeVillageWeatherShown>();
        (shown.plan, shown.parts) = (plan, parts);
        foreach (var p in parts.Made(HomeStorm.Calm, parts.changes)) shown.Stand(p, Meshed(p));
        shown.drawn = HomeVillageParts.Said(HomeStorm.Calm);
        var (recipe, corner, turn) = HomeVillageWorks.TheLid(plan);
        var mesh = KitMesh.Made();
        mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        shown.lid = KitDrawn.Draw(root, "The fire's lid", mesh, false);
        shown.lid.gameObject.SetActive(false);
        return shown;
    }

    static KitMesh Meshed(HomeVillageParts.Part p)
    {
        var mesh = KitMesh.Made();
        mesh.Add(p.recipe, p.corner, p.turn, p.mirrored);
        return mesh;
    }

    void Stand(HomeVillageParts.Part p, KitMesh mesh)
    {
        if (stands.TryGetValue(p.key, out var was)) Gone(was.drawn);
        stands[p.key] = (KitDrawn.Draw(transform, p.key, mesh, p.stops), p.sum);
    }

    static void Gone(Transform t)
    {
        if (t == null) return;
        foreach (var f in t.GetComponentsInChildren<MeshFilter>(true)) Destroy(f.sharedMesh);
        Destroy(t.gameObject);
    }

    void OnDestroy()
    {
        foreach (var s in stands.Values) Gone(s.drawn);
        foreach (var b in boats.Values) Gone(b.drawn);
        Gone(lid);
        Village.Lid = 0f;
        Village.InFog = false;
    }

    void Update()
    {
        using var cost = Cost.Of("HomeVillageWeatherShown.Update");
        var (alive, t) = VillagePeople.Home;
        if (alive?.weather == null) return;
        state = State(alive, t);
        Moved();
        Bell(alive.weather, t);
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        float put = state.Put(HomeStorm.Fire);
        lid.gameObject.SetActive(put > 0.5f);
        Village.Lid = put;
        Village.InFog = alive.weather.sky.Foggy(t);
        if (put > 0.5f && alive.weather.sky.Wet(t) && GameClock.Reached(nextHiss) && Village.Instance != null)
        {
            nextHiss = GameClock.Next(HissEvery);
            Sounds.Once("Fire: hiss", Village.Instance.Hearth, 0.35f, 1f, 1.5f, 22f);
        }
        Changed();
        if (state.Any) Moves(t);
        else if (boats.Count > 0) Ashore();
    }

    void Changed()
    {
        if (making is { IsCompleted: true })
        {
            if (making.Exception != null) Debug.LogException(making.Exception);
            else foreach (var (part, mesh) in making.Result) Stand(part, mesh);
            making = null;
        }
        string said = HomeVillageParts.Said(state);
        if (making != null || said == drawn) return;
        drawn = said;
        var now = state;
        var had = new Dictionary<string, long>();
        foreach (var kv in stands) had[kv.Key] = kv.Value.sum;
        making = LowWork.Run(() =>
        {
            var made = new List<(HomeVillageParts.Part, KitMesh)>();
            foreach (var p in parts.Made(now, parts.changes))
            {
                bool same = had.TryGetValue(p.key, out long sum) && sum == p.sum;
                had.Remove(p.key);
                if (!same) made.Add((p, Meshed(p)));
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

    void Bell(VillageDay day, float t)
    {
        int now = day.fog.strokes.FindLastIndex(s => s <= t);
        if (struck >= 0 && now == struck + 1 && t - day.fog.strokes[now] < 1f && DockBell.Instance != null) DockBell.Instance.Toll(1);
        struck = Mathf.Max(0, now);
    }
}
