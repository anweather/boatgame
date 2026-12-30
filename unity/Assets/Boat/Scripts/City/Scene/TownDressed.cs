using System.Collections.Generic;
using UnityEngine;

// Whoever of the towns kept in files is near, drawn in one city's own clothes (-city-clothes, #566): every part of such a town (TownFolkShown), the yard a ship is built in and a ship's own hands (OthersDressed) say each frame who stands and walks there, and here they are drawn together by the city's own drawing (CityFolkDrawn), nobody past Reach. Made by the first part that wears that city and gone with the last. Where a place keeps the sun's shade to a few (shades), only they ask for one. What weather it is, since when it rains and what hour it is, the game says (Weather); nobody said, it is fair and noon.
public sealed class TownDressed : MonoBehaviour
{
    public const float Reach = SmallLevels.PeopleShownTo;
    const int Again = 1000003;

    public sealed class Air
    {
        public System.Func<Vector3, FolkWeather> felt;
        public System.Func<Vector2> wind;
        public System.Func<Vector3, RainOver> rains;
        public System.Func<Vector3, float> hour;
        public System.Func<float, float> seconds;
    }

    public static readonly Air Weather = new();

    static readonly Dictionary<string, TownDressed> all = new();

    readonly List<(FolkAsked one, System.Func<Bounds, bool> shades, float shown)> asked = new();
    readonly Dictionary<Component, (Transform hour, List<FolkAsked> standing)> parts = new();
    readonly Dictionary<int, float> whole = new();
    readonly HashSet<int> taken = new();
    readonly List<Component> gone = new();
    CityFolkDrawn drawn;
    string city;
    int changed, cutAt;

    public void Lies(HeldShape shape, Vector3 at, Quaternion turn, bool casts) => drawn?.Lies(shape, at, turn, casts);

    public static TownDressed For(string city, Component part, List<FolkAsked> standing)
    {
        if (!all.TryGetValue(city, out var one) || one == null)
        {
            all[city] = one = new GameObject("The people's clothes: " + city).AddComponent<TownDressed>();
            one.city = city;
            one.drawn = CityFolkDrawn.Kept(city, true);
        }
        if (one.parts.ContainsKey(part)) return one;
        one.parts[part] = (part is TownFolkShown && part.transform.parent != null ? part.transform.parent : part.transform, standing);
        one.changed++;
        return one;
    }

    public void Leaves(Component part)
    {
        if (!parts.Remove(part)) return;
        changed++;
        if (parts.Count > 0) return;
        all.Remove(city);
        Destroy(gameObject);
    }

    void OnDestroy() => drawn?.Dispose();

    public void Ask(in FolkAsked one, System.Func<Bounds, bool> shades, float shown = 1f) => asked.Add((one, shades, shown));

    static int Apart(HashSet<int> taken, int who)
    {
        while (!taken.Add(who)) who += Again;
        return who;
    }

    List<List<FolkAsked>> Hours()
    {
        var hours = new Dictionary<Transform, List<FolkAsked>>();
        foreach (var (hour, standing) in parts.Values)
        {
            if (standing.Count == 0) continue;
            if (!hours.TryGetValue(hour, out var here)) hours[hour] = here = new List<FolkAsked>();
            here.AddRange(standing);
        }
        var own = new HashSet<int>();
        foreach (var here in hours.Values)
        {
            own.Clear();
            for (int i = 0; i < here.Count; i++)
            {
                var p = here[i];
                p.who = Apart(own, p.who);
                here[i] = p;
            }
        }
        return new List<List<FolkAsked>>(hours.Values);
    }

    void LetGoOfTheGone()
    {
        gone.Clear();
        foreach (var part in parts.Keys)
            if (part == null) gone.Add(part);
        foreach (var part in gone) Leaves(part);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("TownDressed.LateUpdate");
        LetGoOfTheGone();
        var eye = Camera.main;
        if (drawn == null || eye == null)
        {
            asked.Clear();
            return;
        }
        if (cutAt != changed)
        {
            cutAt = changed;
            var hours = Hours();
            drawn.Cut(changed, () => hours);
        }
        var from = eye.transform.position;
        drawn.weather = Weather.felt?.Invoke(from) ?? default;
        drawn.wind = FolkWeather.OnCloth(Weather.wind?.Invoke() ?? Vector2.zero);
        drawn.Begin();
        taken.Clear();
        bool shaded = false;
        foreach (var (one, shades, shown) in asked)
        {
            float metres = (one.at - from).magnitude;
            if (metres > Reach) continue;
            var own = one;
            own.who = Apart(taken, one.who);
            bool near = metres <= CityFolk.LessTo;
            whole[own.who] = whole.TryGetValue(own.who, out float was) ? SmallLevels.Toward(was, near, GameClock.Step) : near ? 1f : 0f;
            shaded |= shades == null || metres < CityFolk.LessTo && shades(new Bounds(one.at + Vector3.up * (one.tall * 0.5f), new Vector3(1f, one.tall, 1f)));
            drawn.Ask(own, shown, whole[own.who], metres);
        }
        asked.Clear();
        drawn.shades = shaded;
        drawn.Draw(GameClock.World, eye, gameObject.layer, null);
    }
}
