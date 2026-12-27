using UnityEngine;

// The lamps people carry home after dark in a great city (#1790): a small flame in the hand of each one near the eye who has one, so many and no more, and the light of the nearest falling round their feet; the lantern itself is the thing in the hand (PeopleShapes.Thing.Lamp).
public sealed class LampsCarried
{
    public const int Most = 5;
    const float FlameWide = 0.05f, FlameHigh = 0.09f, Bright = 1.1f, Reach = 6f, Within = 45f;

    readonly GameObject[] flames = new GameObject[Most];
    readonly Light light;
    int used;
    float nearest;

    public LampsCarried(Transform root, Material glow, Color colour)
    {
        for (int k = 0; k < Most; k++)
        {
            var flame = flames[k] = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.Destroy(flame.GetComponent<Collider>());
            flame.name = "A carried lamp's flame";
            flame.transform.SetParent(root, false);
            flame.transform.localScale = new Vector3(FlameWide, FlameHigh, FlameWide);
            var drawn = flame.GetComponent<MeshRenderer>();
            drawn.sharedMaterial = glow;
            drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            flame.SetActive(false);
        }
        light = new GameObject("The nearest carried lamp's light").AddComponent<Light>();
        light.transform.SetParent(root, false);
        light.type = LightType.Point;
        light.color = colour;
        light.range = Reach;
        light.intensity = Bright;
        light.shadows = LightShadows.None;
        light.enabled = false;
    }

    public void Begin()
    {
        used = 0;
        nearest = Within;
    }

    public void Put(Vector3 at, float away)
    {
        if (away > Within || used == Most) return;
        flames[used].transform.position = at;
        if (!flames[used].activeSelf) flames[used].SetActive(true);
        used++;
        if (away >= nearest) return;
        nearest = away;
        light.transform.position = at;
    }

    public void End()
    {
        for (int k = used; k < Most; k++)
            if (flames[k].activeSelf) flames[k].SetActive(false);
        if (light.enabled != used > 0) light.enabled = used > 0;
    }
}
