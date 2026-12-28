using UnityEngine;

// How the people under the sea point (D67): one of their small lamps leaves the bell's rim under a hand held there and swims off a little way, straight towards what was asked for, and goes out; three times, as long as a hand would point.
public sealed class RimPoints
{
    public const float Goes_ = 14f, Takes = 3.2f, Again = 4f;
    public const int Times = 3;

    readonly Transform lamp;
    Vector3 from, way;
    float since = float.PositiveInfinity;

    public RimPoints(Transform root)
    {
        lamp = Lamp(root, "A lamp that points", 0.16f);
        lamp.gameObject.SetActive(false);
    }

    public static Transform Lamp(Transform root, string name, float wide)
    {
        var recipe = TradeThings.New(name);
        recipe.Add(SolidShape.Smooth, CityLooks.GrownLamp, Vector3.zero, Vector3.one * wide, Quaternion.identity);
        var mesh = KitMesh.Made();
        mesh.Add(recipe, Vector3.zero, Quaternion.identity);
        return KitDrawn.Draw(root, name, mesh, false);
    }

    public void Goes(DeepStand deep, CityBook book)
    {
        if (book.shown is not { } to) return;
        float a = SeaTook.Bearing(to, deep.Foot.x, deep.Foot.z) * Mathf.Deg2Rad;
        way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
        from = deep.Foot + way * DeepRide.Wide + Vector3.down * 0.2f;
        since = 0f;
    }

    public void Step(float dt)
    {
        since += dt;
        bool goes = since < Times * Again && Mathf.Repeat(since, Again) < Takes;
        if (lamp.gameObject.activeSelf != goes) lamp.gameObject.SetActive(goes);
        if (goes) lamp.position = from + way * (Goes_ * Mathf.SmoothStep(0f, 1f, Mathf.Repeat(since, Again) / Takes));
    }
}
