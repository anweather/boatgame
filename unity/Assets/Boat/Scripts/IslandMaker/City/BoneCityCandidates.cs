using UnityEngine;
using static BoneCityParts;
using static BoneKit;

// The shapes the bone city's rib house and kelp hut were chosen from, each named and told in a line, drawn side by side by the island tools.
public static class BoneCityCandidates
{
    public static readonly string[] HouseCandidates = { "low end-on", "tall end-on", "side-on", "loft", "double", "lean-to", "pair end to end", "half dug" };
    public static readonly string[] HutCandidates = { "single", "pair sharing a porch", "store heap behind", "half dug" };

    public static readonly string[] HouseCandidateLines =
    {
        "the guide: a low house of two arches with its roof laid to the ground and screens at the ends",
        "the guide: three arches for a taller one (3.6 m against 3 m)",
        "needs a new line: where a plot is wide and shallow the house lies along its street, its door in the long side under the kelp lifted on a short rib",
        "needs a new line: a house of a household that keeps its stores dry stands taller over a loft floor of rib slats, with a ladder to a door in its gable",
        "needs a new line: two households build their two rows of ribs side by side and share the middle row, one roof humped twice",
        "needs a new line: a lean-to of half ribs against one side of the house, kelp laid down to the ground over them, for nets and oil",
        "needs a new line: a long house is built as two short ones in a row, the gap between them roofed with a kelp mat on two short ribs",
        "against the guide's 'nothing is dug in': a house half sunk in the bone sand, only its upper ribs standing, steps of vertebrae down to its door",
    };

    public static readonly string[] HutCandidateLines =
    {
        "the guide: a round hut, six short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low porch of two little rib arches",
        "needs a new line: two huts side by side share one porch between their doors",
        "needs a new line: a smaller heap of kelp over ribs joined to the back of the hut keeps the household's stores",
        "against the guide's 'nothing is dug in': a hut half dug into the sand, only its point and its porch standing",
    };

    public static string[] Candidates(string type) => type == "kelp hut" ? HutCandidates : HouseCandidates;

    public static string CandidateLine(string type, int k) => type == "kelp hut" ? HutCandidateLines[k] : HouseCandidateLines[k];

    public static KitRecipe Candidate(string type, int k, int seed)
    {
        bool hut = type == "kelp hut";
        float frontage = hut ? (k == 1 ? 8f : 4f) : (k == 4 ? 7.6f : k == 2 ? 9f : 5f), depth = hut ? 6f : (k == 2 ? 5f : 9f);
        var r = new KitRecipe(Id, type + ": " + (hut ? HutCandidates[k] : HouseCandidates[k]), hut ? BuildingRole.PoorHouse : BuildingRole.House, false, frontage, depth, seed, new KitVariant(0));
        if (hut) HutCandidate(r, k);
        else HouseCandidate(r, k);
        return r;
    }

    static void HouseCandidate(KitRecipe r, int k)
    {
        float w = r.frontage - Inset * 2f, mid = r.frontage * 0.5f;
        switch (k)
        {
            case 0:
                Hump(r, Inset + 0.25f, Inset, w - 0.5f, 6.2f, 3f, 2, mid);
                break;
            case 1:
                Hump(r, Inset, Inset, w, 8.4f, 3.6f, 3, mid);
                break;
            case 2:
            {
                SideToTheStreet(r);
                KitParts.Arch(r, Rib, Vertebra, mid - 0.75f, mid + 0.75f, Inset + 0.15f, 0.2f, 0f, 0.3f, 1.9f, 0.16f);
                KitParts.ShingleRoof(r, Kelp, null, new Vector3(mid - 0.85f, 0f, Inset + 0.1f), 1.7f, 1.6f, 2.4f, true, 1f, 4);
                Doorway(r, mid, Inset + 0.35f, 0.9f, 1.9f);
                break;
            }
            case 3:
            {
                Hump(r, Inset, Inset, w, 8.4f, 4.8f, 3, mid);
                LoftOpening(r, mid);
                break;
            }
            case 4:
            {
                float half = (w + 0.6f) * 0.5f;
                Hump(r, Inset, Inset, half, 7.6f, 3.2f, 2, Inset + half * 0.5f);
                Hump(r, Inset + half - 0.6f, Inset, half, 7.6f, 3.2f, 2, Inset + half * 1.5f - 0.6f);
                break;
            }
            case 5:
            {
                LeanToBeside(r, w);
                break;
            }
            case 6:
            {
                Hump(r, Inset + 0.2f, Inset, w - 0.4f, 3.8f, 2.9f, 2, mid);
                Hump(r, Inset + 0.2f, Inset + 4.8f, w - 0.4f, 3.6f, 2.9f, 2, float.NaN);
                KitParts.Arch(r, Rib, Vertebra, Inset + 0.9f, Inset + w - 0.9f, Inset + 4.3f, 0.15f, 0f, 0.3f, 1.8f, 0.12f);
                KitParts.Panel(r, Kelp, new Vector3(Inset + 0.7f, 2.05f, Inset + 3.6f), new Vector3(Inset + w - 0.7f, 2.2f, Inset + 5f));
                break;
            }
            default:
            {
                Hump(r, Inset, Inset + 0.8f, w, 6.8f, 3f, 2, mid, 1f);
                for (int s = 0; s < 3; s++)
                    KitBuildings.Slab(r, KitPart.Stair, Vertebra, new Vector3(mid - 0.5f, -0.3f * s, Inset + 0.1f + 0.35f * s), new Vector3(mid + 0.5f, -0.3f * s + 0.05f, Inset + 0.45f + 0.35f * s));
                KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.45f, 0f, Inset + 1.02f), new Vector3(mid + 0.45f, 0.9f, Inset + 1.06f));
                KitParts.Arch(r, Rib, null, mid - 0.6f, mid + 0.6f, Inset + 1f, 0.15f, 0f, 0f, 1.1f, 0.12f);
                break;
            }
        }
        r.Door(mid, 0.9f, 1.9f, Inset);
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, 0f, Inset), new Vector3(r.frontage - Inset, 3f, r.depth - Inset));
    }

    static void SideToTheStreet(KitRecipe r)
    {
        float len = r.frontage - Inset * 2f, deep = r.depth - Inset * 2f, rise = 3f;
        for (int i = 0; i < 3; i++)
        {
            float x = Inset + EndArchIn + (len - EndArchIn * 2f) * i / 2f;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, Inset), new Vector3(x + 0.3f, 0.4f, Inset + 0.6f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, Inset + deep - 0.6f), new Vector3(x + 0.3f, 0.4f, Inset + deep));
            KitParts.Arch(r, Rib, null, Inset + 0.3f, Inset + deep - 0.3f, x, 0.3f, 0.4f, 0f, rise - 0.4f - (i == 1 ? UnderKelp : 0f), 0.28f, false);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset + EndArchIn, 0f, Inset + 0.05f), len - EndArchIn * 2f, deep - 0.1f, rise + 0.2f, false, 1f, 6);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.25f, 0f, Inset + 0.6f), false, deep - 1.2f, 2.2f, 8, 1, 0.08f);
        KitParts.Screen(r, null, Baleen, new Vector3(Inset + len - 0.35f, 0f, Inset + 0.6f), false, deep - 1.2f, 2.2f, 8, 1, 0.08f);
    }

    static void LoftOpening(KitRecipe r, float mid)
    {
        float z = Inset + EndArchIn + 0.2f;
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.4f, 2.6f, z - 0.1f), new Vector3(mid + 0.4f, 3.6f, z - 0.06f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, 2.45f, z - 0.2f), new Vector3(mid + 0.6f, 2.6f, z - 0.06f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, 3.6f, z - 0.2f), new Vector3(mid + 0.6f, 3.72f, z - 0.06f));
        for (int s = -1; s <= 1; s += 2)
            KitParts.Beam(r, Rib, new Vector3(mid + s * 0.3f, 0f, z - 1.1f), new Vector3(mid + s * 0.3f, 2.6f, z - 0.15f), 0.08f);
        for (float y = 0.4f; y < 2.5f; y += 0.4f)
        {
            float t = y / 2.6f;
            KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.3f, y, Mathf.Lerp(z - 1.1f, z - 0.15f, t) - 0.03f), new Vector3(mid + 0.3f, y + 0.05f, Mathf.Lerp(z - 1.1f, z - 0.15f, t) + 0.03f));
        }
    }

    static void LeanToBeside(KitRecipe r, float w)
    {
        float body = w - 1.6f;
        Hump(r, Inset, Inset, body, 6.8f, 3f, 2, Inset + body * 0.5f);
        float x0 = Inset + body - 0.4f, x1 = Inset + w;
        for (float z = Inset + 0.6f; z < Inset + 6.5f; z += 2.8f)
        {
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x1 - 0.4f, 0f, z - 0.2f), new Vector3(x1, 0.3f, z + 0.2f));
            KitParts.Beam(r, Rib, new Vector3(x1 - 0.2f, 0.3f, z), new Vector3(x0, 2.3f, z), 0.12f);
        }
        float run = x1 - x0, fall = 2.3f, len = Mathf.Sqrt(run * run + fall * fall), angle = Mathf.Atan2(fall, run) * Mathf.Rad2Deg;
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Add(SolidShape.Box, Kelp, new Vector3((x0 + x1) * 0.5f, fall * 0.5f + 0.1f, Inset + 3.5f), new Vector3(len, 0.1f, 6.6f), Quaternion.Euler(0f, 0f, -angle));
        KitParts.Screen(r, null, Baleen, new Vector3(x0 + 0.2f, 0f, Inset + 0.4f), true, run - 0.5f, 1.2f, 4, 1, 0.08f);
    }

    static void HutCandidate(KitRecipe r, int k)
    {
        if (k == 1)
        {
            HutAt(r, 2f, 3.8f, 1.7f, 2.4f, 0f, false);
            HutAt(r, r.frontage - 2f, 3.8f, 1.7f, 2.4f, 0f, false);
            float mid = r.frontage * 0.5f;
            KitParts.Arch(r, Rib, Vertebra, mid - 1.6f, mid + 1.6f, Inset + 0.3f, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
            KitParts.Arch(r, Rib, Vertebra, mid - 1.6f, mid + 1.6f, Inset + 1.8f, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
            KitParts.Panel(r, Kelp, new Vector3(mid - 1.8f, 1.62f, Inset + 0.2f), new Vector3(mid + 1.8f, 1.8f, Inset + 2f));
        }
        else if (k == 2)
        {
            HutAt(r, r.frontage * 0.5f, 3.2f, 1.6f, 2.4f, 0f, true);
            HutAt(r, r.frontage * 0.5f, 4.9f, 1f, 1.5f, 0f, false);
        }
        else HutAt(r, r.frontage * 0.5f, k == 3 ? 3.6f : 3.6f, 1.7f, k == 3 ? 2.8f : 2.4f, k == 3 ? 1.1f : 0f, true);
        r.Door(r.frontage * 0.5f, 0.9f, 1.6f, Inset);
        r.Block(SolidShape.Cone, Kelp, new Vector3(Inset, 0f, Inset), new Vector3(r.frontage - Inset, 2.7f, r.depth - Inset));
    }

    static void HutAt(KitRecipe r, float cx, float cz, float reach, float high, float sunk, bool porch)
    {
        float heap = high + 0.3f;
        var top = new Vector3(cx, high - sunk, cz);
        KitParts.Footing(r, Vertebra, new Vector3(cx, -sunk, cz), reach - 0.25f, 0.45f, r.seed, 8);
        for (int i = 0; i < HutRibs; i++)
        {
            float a = Mathf.PI * 2f * (i + 0.5f) / HutRibs;
            var foot = new Vector3(cx + Mathf.Cos(a) * (reach - 0.3f), 0.2f - sunk, cz + Mathf.Sin(a) * (reach - 0.3f));
            KitParts.Beam(r, Rib, foot, top + (top - foot).normalized * RibTipsOver, 0.14f);
        }
        r.Begin(KitPart.Panel, Kelp);
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, heap * 0.5f - sunk, cz), new Vector3(reach * 2f, heap, reach * 2f), Quaternion.identity);
        float from = heap * HeapLayerFrom, apex = heap - HeapLayerUnder, wide = (reach * (1f - from / heap) + HeapLayerOut) * 2f;
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, (from + apex) * 0.5f - sunk, cz), new Vector3(wide, apex - from, wide), Quaternion.identity);
        if (!porch) return;
        float faceAt = cz - reach + DoorInFromFoot, pz = Mathf.Max(Inset + 0.15f, faceAt - PorchDeep), pd = faceAt - pz;
        KitParts.Arch(r, Rib, Vertebra, cx - 0.6f, cx + 0.6f, pz, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
        KitParts.Arch(r, Rib, Vertebra, cx - 0.6f, cx + 0.6f, pz + pd, 0.15f, 0f, 0.3f, 1.4f, 0.12f);
        KitParts.Panel(r, Kelp, new Vector3(cx - PorchMat, 1.62f, pz - 0.1f), new Vector3(cx + PorchMat, 1.8f, pz + pd));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(cx - 0.45f, 0f, faceAt - 0.02f), new Vector3(cx + 0.45f, HutDoorHigh, faceAt + 0.02f));
    }

    const float HeapLayerOut = 0.1f, HeapLayerUnder = 0.08f;
}
