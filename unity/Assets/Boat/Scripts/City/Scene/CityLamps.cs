using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The inn's light at dusk (C61, K36's Unity half): each inn lamp or inn fire the plan lays by an inn's door (CityPlan.furniture, as CityFurniture placed it) gets a warm point light and a small glowing flame at its cup, lit from LitFrom to LitUntil by the sky's hour of the game's world time (CityFaces.Hour), the same on every machine, flickering a little by the game's clock; a fire stands lower and burns brighter than a lamp; and a small lamp on each inn table within TableFrom of an inn's light (C64: the tables sat outside the door's lamp's light, their sitters dark figures).
public class CityLamps : MonoBehaviour
{
    public const float LitFrom = 17.6f, LitUntil = 6.4f, LampHigh = 0.92f, FireHigh = 0.5f, LampRange = 12f, FireRange = 16f, LampBright = 2.6f, FireBright = 4f, FlameSize = 0.11f, TableFrom = 14f, TableHigh = 0.86f, TableRange = 5f, TableBright = 1.4f;
    public static readonly Color Flame = new Color(1f, 0.72f, 0.36f), Warm = new Color(1f, 0.62f, 0.3f);

    readonly List<(Light light, GameObject flame, float bright)> lamps = new();

    public int Count => lamps.Count;
    public bool Lit { get; private set; }

    public static bool LitAt(float hour) => hour > LitFrom || hour < LitUntil;

    public void Lay(Transform root, IEnumerable<CityFurniture.Placed> placed, System.Func<Vector2, float> ground, Material glow)
    {
        var lit = new List<Vector2>();
        foreach (var p in placed)
            if (p.kind == "inn fire" || p.kind == "inn lamp") lit.Add(p.at);
        foreach (var p in placed)
        {
            bool fire = p.kind == "inn fire", table = p.kind == "inn table" && lit.Exists(a => (a - p.at).sqrMagnitude < TableFrom * TableFrom);
            if (!fire && !table && p.kind != "inn lamp") continue;
            var go = new GameObject(fire ? "Inn fire" : table ? "Inn table's lamp" : "Inn lamp");
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(p.at.x, ground(p.at) + (fire ? FireHigh : table ? TableHigh : LampHigh), p.at.y);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Warm;
            light.range = fire ? FireRange : table ? TableRange : LampRange;
            light.shadows = LightShadows.None;
            light.enabled = false;
            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(flame.GetComponent<Collider>());
            flame.name = "Flame";
            flame.transform.SetParent(go.transform, false);
            flame.transform.localScale = new Vector3(FlameSize, FlameSize * 1.6f, FlameSize) * (fire ? 2.5f : table ? 0.7f : 1f);
            var r = flame.GetComponent<MeshRenderer>();
            r.sharedMaterial = glow;
            r.shadowCastingMode = ShadowCastingMode.Off;
            flame.SetActive(false);
            lamps.Add((light, flame, fire ? FireBright : table ? TableBright : LampBright));
        }
        Debug.Log("CITY inn lights: " + lamps.Count);
    }

    void Update()
    {
        using var cost = Cost.Of("CityLamps.Update");
        bool lit = LitAt(CityFaces.Hour);
        Lit = lit;
        float t = (float)(GameClock.Now % 1000.0);
        for (int i = 0; i < lamps.Count; i++)
        {
            var (light, flame, bright) = lamps[i];
            if (light.enabled != lit)
            {
                light.enabled = lit;
                flame.SetActive(lit);
            }
            if (!lit) continue;
            light.intensity = bright * (0.88f + 0.08f * Mathf.Sin(t * 9f + i * 2f) + 0.04f * Mathf.Sin(t * 21.3f + i));
        }
    }
}
