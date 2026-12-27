using UnityEngine;

// The lamp by a city's door (C64), made once from its kit's own piece with a flame and a light of the city's night, to be copied beside each doorway: null where the kit has none.
public static class CityDoorLamp
{
    const float High = 0.92f, Range = 4.5f, Bright = 1.4f;

    public static LampFit Fit(string theme) => GroundLamps.FittedTo(High, Range, Bright, GroundLamps.Seen(CityGround.PavedColour(theme)));

    public static GameObject Like(CityScene city, Transform root)
    {
        var piece = KitBuildings.DoorLamp(city.Plan?.theme?.kit);
        if (piece == null) return null;
        var m = new KitMesh();
        m.Add(piece, new Vector3(-piece.frontage * 0.5f, 0f, -piece.depth * 0.5f), Quaternion.identity);
        var lamp = KitDrawn.Draw(root, "Door lamp", m, false).gameObject;
        var go = new GameObject("Flame");
        go.transform.SetParent(lamp.transform, false);
        go.transform.localPosition = Vector3.up * High;
        var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.Destroy(flame.GetComponent<Collider>());
        flame.transform.SetParent(go.transform, false);
        flame.transform.localScale = new Vector3(CityLamps.FlameSize, CityLamps.FlameSize * 1.6f, CityLamps.FlameSize);
        var fr = flame.GetComponent<MeshRenderer>();
        fr.sharedMaterial = city.glow;
        fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = city.Night.look.light;
        light.range = Range;
        light.intensity = Bright;
        light.shadows = LightShadows.None;
        lamp.SetActive(false);
        return lamp;
    }
}
