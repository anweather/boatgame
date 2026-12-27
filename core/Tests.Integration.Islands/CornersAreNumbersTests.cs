// Everything the building kit makes is asked for a corner that is no number at all, or endless: every building of every great city in all its variants, its rooms furnished, its furniture, play things, fronts and settlement pieces; and every place of the list (PlaceList) whole as it is drawn, its houses, yards and things together. Such a corner draws nothing in one graphics card and a sheet across the sky in another.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CornersAreNumbersTests
{
    static readonly int[] Seeds = { 3, 1013 };

    static bool Number(float v) => !float.IsNaN(v) && !float.IsInfinity(v);

    static bool Number(Vector3 v) => Number(v.x) && Number(v.y) && Number(v.z);

    static bool Number(Vector2 v) => Number(v.x) && Number(v.y);

    static IEnumerable<string> Wrong(string what, KitMesh mesh)
    {
        IEnumerable<string> Of(string look, IReadOnlyCollection<Vector3> corners, IReadOnlyCollection<Vector3> normals, IReadOnlyCollection<Vector2> uvs)
        {
            int bad = corners.Count(v => !Number(v)), leaning = normals.Count(v => !Number(v)), painted = uvs.Count(v => !Number(v));
            if (bad + leaning + painted > 0) yield return $"{what}, {look}: {bad} corners, {leaning} normals and {painted} places on the painting of {corners.Count} are no number";
        }
        foreach (var k in mesh.skins)
            foreach (var w in Of(k.look, k.vertices, k.normals, k.uvs)) yield return w;
        foreach (var w in Of("thatch", mesh.thatch.vertices, mesh.thatch.normals, Array.Empty<Vector2>())) yield return w;
    }

    static IEnumerable<string> Wrong(string what, KitRecipe r)
    {
        if (r == null) return Array.Empty<string>();
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        return Wrong(what, mesh).ToList();
    }

    public static IEnumerable<string> Cities => KitBuildings.All.Select(c => c.id);

    [TestCaseSource(nameof(Cities))]
    public void EveryBuildingAndThingOfACity(string city)
    {
        var c = KitBuildings.Of(city);
        var wrong = new List<string>();
        int asked = 0;
        void Ask(string what, KitRecipe r)
        {
            asked += r == null ? 0 : 1;
            wrong.AddRange(Wrong($"{city}'s {what}", r));
        }
        foreach (var t in c.types)
            foreach (int seed in Seeds)
                for (int v = 0; v < KitVariant.Count; v++)
                {
                    var r = KitBuildings.Make(c, t, seed, v);
                    Ask($"{t.name} {v} of {seed}", r);
                    if (v % 7 == 0 && c.rooms != null && c.rooms.furnished(t.name) && c.rooms.furnish(r, new KitHousehold { people = 1 + v % 4, seed = seed + v }) is { } room) wrong.AddRange(Wrong($"{city}'s {t.name} {v} of {seed}, furnished", room.Mesh(true)));
                }
        foreach (var t in c.furniture) Ask(t.name, KitBuildings.Furniture(city, t.name));
        foreach (var t in c.play) Ask(t.name, KitBuildings.PlayThing(city, t.name));
        foreach (var t in KitBuildings.Fronts(city)) Ask(t.name, KitBuildings.Front(city, t, t.frontage, Seeds[0]));
        foreach (SettlementRole role in Enum.GetValues(typeof(SettlementRole))) Ask(role.ToString(), KitBuildings.Settlement(city, role, 6f, 6f, Seeds[0]));
        Ask("field wall", KitBuildings.FieldWall(city, new[] { 0f, 0.2f, 0.1f }, Seeds[0]));
        Ask("door lamp", KitBuildings.DoorLamp(city));
        Assert.Greater(asked, 100);
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    public static IEnumerable<string> Keys
    {
        get
        {
            IslandHomesHanded.Fill();
            return PlaceList.Keys;
        }
    }

    [TestCaseSource(nameof(Keys))]
    public void EveryHouseYardAndThingOfAPlace(string key)
    {
        var place = PlaceList.Find(key);
        var mesh = TownWalkMaker.Drawn(place);
        Assert.Greater(mesh.skins.Sum(k => k.vertices.Count), 1000);
        var wrong = Wrong(key, mesh).ToList();
        if (wrong.Count > 0 && place.kit != null)
            foreach (var h in place.Plan.buildings)
                wrong.AddRange(Wrong($"{h.kit} ({h.household.name})", place.kit.make(h, _ => 0f)));
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }
}
