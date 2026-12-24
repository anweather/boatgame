// The great city's houses nearest the eye given to the dark places (-dark-places, DarkPlaces, HouseDark): the nearest few within reach, each laid on a worker as one comes near and kept for as long as one stays; when a door is swung its house is laid again with the door so, and the light as it was stays until the new is ready.
using System.Collections.Generic;
using UnityEngine;

public sealed class HousesDark
{
    public const int Most = 3;
    public const float From = 20f, Till = 34f;

    sealed class Given
    {
        public int doors;
        public DarkPlace now, next;
        public readonly Dictionary<int, DarkBox> kept = new();
    }

    readonly CityIndoors indoors;
    readonly System.Func<int, KitRoom, bool> openAt;
    readonly Dictionary<int, Given> given = new();
    readonly List<int> gone = new();
    readonly List<(float far, int kit)> near = new();

    public HousesDark(CityIndoors indoors, System.Func<int, KitRoom, bool> openAt) => (this.indoors, this.openAt) = (indoors, openAt);

    public void Near(Vector3 eye, List<CityRoomsFurnished.Shown> rooms, Vector3 city)
    {
        if (!DarkPlaces.On) return;
        gone.Clear();
        gone.AddRange(given.Keys);
        near.Clear();
        foreach (var r in rooms)
        {
            float far = (r.at - eye).magnitude;
            if (r.size.x > 0f && far < (given.ContainsKey(r.kit) ? Till : From) && !near.Exists(o => o.kit == r.kit)) near.Add((far, r.kit));
        }
        near.Sort((a, b) => a.far.CompareTo(b.far));
        for (int i = 0; i < near.Count && i < Most; i++)
        {
            gone.Remove(near[i].kit);
            Laid(near[i].kit, city);
        }
        foreach (int kit in gone) Take(kit);
    }

    public void None()
    {
        gone.Clear();
        gone.AddRange(given.Keys);
        foreach (int kit in gone) Take(kit);
    }

    void Take(int kit)
    {
        var g = given[kit];
        if (g.now != null) DarkPlaces.Take(g.now.key);
        if (g.next != null) DarkPlaces.Take(g.next.key);
        given.Remove(kit);
    }

    int Doors(int kit)
    {
        int bits = 0, i = 0;
        foreach (var t in indoors.kits[kit].recipe.thresholds) bits |= (openAt(kit, t) ? 1 : 0) << i++;
        return bits;
    }

    void Laid(int kit, Vector3 city)
    {
        if (!given.TryGetValue(kit, out var g)) given[kit] = g = new Given { doors = -1 };
        if (g.next?.Box is { } ready)
        {
            g.kept[g.doors] = ready;
            if (g.now != null) DarkPlaces.Take(g.now.key);
            (g.now, g.next) = (g.next, null);
        }
        int doors = Doors(kit);
        if (g.next != null || doors == g.doors) return;
        g.doors = doors;
        g.kept.TryGetValue(doors, out var kept);
        var house = kept == null ? HouseDark.Of(indoors.kits[kit], city, t => openAt(kit, t)) : null;
        if (kept == null && house == null) return;
        g.next = DarkPlaces.Give((indoors, kit, doors), () => kept ?? house.Laid(), p => p);
    }
}
