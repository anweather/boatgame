using System.Collections.Generic;
using UnityEngine;

// The coal and the mast as one sees them (-between-two): a ring of stones with a small fire, the coal glowing in it and in the hand, a hand too hot to take it again glowing red, a bare cone of poles that burns once the coal is in it; the mast, its two crutches, the island's own palms shaking when it knocks them, and the nuts that have come down. Built from the kit's own posts and looks; nothing is written.
public sealed class BetweenDrawn : MonoBehaviour
{
    public const float CoalWide = 0.13f, SoreWide = 0.07f, CoalReach = 4f, CoalBright = 1.4f, BeaconReach = 26f, BeaconBright = 3.5f, FireSize = 0.55f, BeaconSize = 1.8f, ShakesBy = 5f, PostWide = 0.1f, Glowing = 0.3f;

    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor"), BaseId = Shader.PropertyToID("_BaseColor");
    static readonly Color Cold = new(0.07f, 0.06f, 0.055f);

    readonly MeshRenderer[] sore = new MeshRenderer[2];
    readonly List<Transform> nuts = new(), palms = new();
    readonly List<Quaternion> stood = new();
    readonly List<bool> shaking = new();
    MeshRenderer ember;
    Transform mastPole, burning;
    Light glow, beaconLight;
    MaterialPropertyBlock tint;
    Vector3 beacon;

    public Vector3 CoalSeen { get; private set; }

    static Material Look(string look) => KitDrawn.Material(look);

    Transform Post(Transform under, Vector3 foot, Vector3 top, float thick, string look)
    {
        var post = KitDrawn.Post(under, foot, top, thick, Look(look));
        if (post.TryGetComponent(out Collider solid)) Destroy(solid);
        return post;
    }

    MeshRenderer Ball(string name, float wide, string look)
    {
        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        Destroy(ball.GetComponent<Collider>());
        ball.transform.SetParent(transform, false);
        ball.transform.localScale = Vector3.one * wide;
        var drawn = ball.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = Look(look);
        return drawn;
    }

    Light Lit(string name, float reach)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(transform, false);
        (light.type, light.range, light.color, light.shadows, light.enabled) = (LightType.Point, reach, new Color(1f, 0.56f, 0.22f), LightShadows.None, false);
        return light;
    }

    public void Lays(BetweenSites s, CoalByHand coal, MastByTwo mast)
    {
        tint = new MaterialPropertyBlock();
        if (coal != null) LaysTheBeach(s);
        if (mast != null) LaysTheGrove(s, mast);
    }

    void LaysTheBeach(BetweenSites s)
    {
        var bed = s.fire + Vector3.down * BetweenSites.CoalHigh;
        for (int i = 0; i < 9; i++)
        {
            float a = i * 2f * Mathf.PI / 9f;
            var stone = Ball("Stone of the fire", 0.34f, CityLooks.Stone);
            stone.transform.position = bed + new Vector3(Mathf.Sin(a) * 0.62f, 0.08f, Mathf.Cos(a) * 0.62f);
            stone.transform.localScale = new Vector3(0.36f, 0.26f, 0.3f);
        }
        for (int i = 0; i < 5; i++)
        {
            float a = i * 2f * Mathf.PI / 5f;
            Post(transform, bed + new Vector3(Mathf.Sin(a) * 0.45f, 0.04f, Mathf.Cos(a) * 0.45f), bed + new Vector3(0f, BetweenSites.CoalHigh - 0.06f, 0f), 0.09f, CityLooks.DarkWood);
        }
        Burns(bed + Vector3.up * 0.15f, FireSize, 1782);
        beacon = s.beacon + Vector3.down * BetweenSites.BeaconHigh;
        for (int i = 0; i < 9; i++)
        {
            float a = i * 2f * Mathf.PI / 9f;
            Post(transform, beacon + new Vector3(Mathf.Sin(a) * 0.95f, -0.05f, Mathf.Cos(a) * 0.95f), beacon + new Vector3(Mathf.Sin(a + 0.5f) * 0.14f, 2.9f, Mathf.Cos(a + 0.5f) * 0.14f), 0.13f, i % 2 == 0 ? CityLooks.Pole : CityLooks.DarkWood);
        }
        ember = Ball("The coal", CoalWide, CityLooks.LampGlass);
        ember.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for (int h = 0; h < 2; h++)
        {
            sore[h] = Ball("A hand too hot", SoreWide, CityLooks.LampGlass);
            sore[h].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            sore[h].enabled = false;
        }
        glow = Lit("The coal's light", CoalReach);
        beaconLight = Lit("The beacon's light", BeaconReach);
        beaconLight.transform.position = beacon + Vector3.up * 2f;
    }

    ParticleSystem Burns(Vector3 at, float size, uint seed)
    {
        var flames = FireOption.Licks(transform, at, null, "bonfire", size, seed);
        flames.Play();
        return flames;
    }

    void LaysTheGrove(BetweenSites s, MastByTwo mast)
    {
        mastPole = new GameObject("The long mast").transform;
        mastPole.SetParent(transform, false);
        float half = MastByTwo.Long * 0.5f;
        Post(mastPole, Vector3.back * half, Vector3.forward * half, MastByTwo.Thick * 2f, CityLooks.FreshPlank);
        var across = new Vector3(s.along.z, 0f, -s.along.x);
        for (int e = -1; e <= 1; e += 2)
            for (int side = -1; side <= 1; side += 2)
            {
                var foot = s.crutches + s.along * (e * 1.7f);
                Post(transform, foot + across * (side * 0.55f) + Vector3.down * 0.15f, foot - across * (side * 0.2f) + Vector3.up * (MastByTwo.CrutchHigh + 0.2f), PostWide, CityLooks.Pole);
            }
        foreach (var _ in mast.nuts)
        {
            var nut = Ball("A nut", MastByTwo.Nut.lies * 2f, CityLooks.DarkWood);
            nut.enabled = false;
            nuts.Add(nut.transform);
            palms.Add(null);
            stood.Add(Quaternion.identity);
            shaking.Add(false);
        }
    }

    public bool Begins(int palm, bool shakes)
    {
        bool begins = shakes && !shaking[palm];
        shaking[palm] = shakes;
        return begins;
    }

    public void Shows(double now, CoalByHand coal, MastByTwo mast, in HandsOfOne own)
    {
        if (coal != null) ShowsTheCoal(now, coal, own);
        if (mast != null) ShowsTheMast(now, mast);
    }

    void Glows(MeshRenderer what, Color colour, float bright)
    {
        tint.SetColor(BaseId, colour);
        tint.SetColor(EmissionId, colour * bright);
        what.SetPropertyBlock(tint);
    }

    void ShowsTheCoal(double now, CoalByHand coal, in HandsOfOne own)
    {
        var x = coal.coal;
        var g = x.grips[0];
        CoalSeen = x.a + (g.Held ? coal.Trembles(g.who, g.hand, now) : Vector3.zero);
        float share = x.Sunk ? 0f : Mathf.Clamp01(x.mark);
        ember.enabled = !coal.Lit;
        ember.transform.position = CoalSeen;
        Glows(ember, Color.Lerp(Cold, FireHeat.Seen(Glowing), share), 0.2f + 2.4f * share);
        glow.enabled = !coal.Lit && share > 0.05f;
        glow.transform.position = CoalSeen + Vector3.up * 0.15f;
        glow.intensity = CoalBright * share;
        for (int h = 0; h < 2; h++)
        {
            float heat = coal.Heat(Shared.Me, h);
            sore[h].enabled = heat > CoalByHand.Sore && !(g.Held && g.who == Shared.Me && g.hand == h);
            if (!sore[h].enabled) continue;
            sore[h].transform.position = own.Palm(h) + coal.Trembles(Shared.Me, h, now);
            Glows(sore[h], FireHeat.Seen(Glowing * heat), heat);
        }
        if (coal.Lit && burning == null) burning = Burns(beacon + Vector3.up * 0.5f, BeaconSize, 1783).transform;
        if (!coal.Lit && burning != null)
        {
            Destroy(burning.gameObject);
            burning = null;
        }
        beaconLight.enabled = coal.Lit;
        beaconLight.intensity = BeaconBright * (0.9f + 0.1f * Mathf.Sin((float)(now % 1000.0) * 9f));
    }

    void ShowsTheMast(double now, MastByTwo mast)
    {
        var way = mast.mast.b - mast.mast.a;
        mastPole.SetPositionAndRotation(mast.mast.Middle, way.sqrMagnitude > 1e-6f ? Quaternion.LookRotation(way) : Quaternion.identity);
        for (int i = 0; i < mast.nuts.Count; i++)
        {
            nuts[i].GetComponent<MeshRenderer>().enabled = !mast.nuts[i].stays;
            nuts[i].position = mast.nuts[i].a;
            float shakes = mast.Shaking(i, now);
            if (shakes != 0f && palms[i] == null)
            {
                palms[i] = PalmStand.Lift(mast.palms[i], 0f);
                if (palms[i] != null) stood[i] = palms[i].rotation;
            }
            if (palms[i] != null) palms[i].rotation = Quaternion.Euler(shakes * ShakesBy, 0f, shakes * ShakesBy * 0.6f) * stood[i];
        }
    }
}
