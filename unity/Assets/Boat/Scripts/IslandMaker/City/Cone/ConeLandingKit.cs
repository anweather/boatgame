using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cone's landing quarter's kinds of building behind one door: each building of the plan made from its line in ConeLandingData by the kit that knows its kind (ConeHouseKit, ConeWorkKit, ConeTempleKit).
public static class ConeLandingKit
{
    public static bool Has(string kit) => Array.IndexOf(ConeLandingData.Kinds, kit) >= 0;

    public static KitRecipe Make(SettlementBuilding b)
    {
        var h = ConeLandingData.All[b.seed];
        var role = h.kit switch { ConeLandingData.Hut => BuildingRole.PoorHouse, ConeLandingData.House => ConeHouseKit.Shop(h) ? BuildingRole.Shop : BuildingRole.House, ConeLandingData.Temple => BuildingRole.Great, _ => BuildingRole.Works };
        var r = new KitRecipe("plain", h.kit, role, false, h.wide, h.deep, b.seed) { floor = 0f };
        int seed = b.seed + 11;
        switch (h.kit)
        {
            case ConeLandingData.Hut: ConeHouseKit.Hut(r, h, seed); break;
            case ConeLandingData.Works: ConeWorkKit.Vault(r, h, seed); break;
            case ConeLandingData.Kilns: ConeWorkKit.Kilns(r, h, seed); break;
            case ConeLandingData.Store: ConeWorkKit.Store(r, h, seed); break;
            case ConeLandingData.Bath: ConeWorkKit.Bath(r, h, seed); break;
            case ConeLandingData.Temple: ConeTempleKit.Temple(r, h, seed); break;
            case ConeLandingData.Tower: ConeTempleKit.Tower(r, h, seed); break;
            default: ConeHouseKit.House(r, h, seed); break;
        }
        KitRoomed.Light(r, CityLooks.Linen);
        Smoked(r, h);
        return r;
    }

    public static string[] Features(SettlementBuilding b)
    {
        var h = ConeLandingData.All[b.seed];
        return new[] { h.front.ToString(), h.trade.ToString(), h.flipped ? "+flipped" : "straight", $"{Mathf.RoundToInt(h.wide)} wide", $"terrace {h.terrace}" };
    }

    const float Hearth = 0.35f;

    static void Smoked(KitRecipe r, ConeHome h)
    {
        void Smoke(float x, float y, float z, float size) => r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(x, y, z), Vector3.one * size, Quaternion.identity);
        switch (h.name)
        {
            case "the great glasshouse": Smoke(h.wide * 0.5f, 14.4f, h.deep * 0.62f, 1.5f); break;
            case "the forge": Smoke(h.wide * 0.5f + 1.2f, 9.9f, h.deep * 0.7f, 0.9f); break;
            case "the pottery": Smoke(2.1f, 8.1f, h.deep * 0.5f, 1.1f); break;
            case "the hot spring": Smoke(12.5f, 8.6f, 4.2f, 0.8f); break;
            case "Man's bakery" or "the weaver's house" or "the healer's house" or "the potter's daughter's house" or "the fire-keepers' house": Smoke(h.wide - 1.15f, 7f, h.deep - 1.05f, Hearth); break;
        }
    }
}
