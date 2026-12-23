using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone city's landing quarter's own kinds of building (its guide: docs/design/cities/bone/), each a building kit recipe made from the settlement plan's building (its plot, its height, its form, its household's standing and its seed): the house of ribs, leaning, burrowed, a shop or the inn, and the heaped hut (BoneHouses); the rib hall and the whale's skull (BoneGreat); and here the vault of whole vertebrae (the bone store in two floors, the oil store under a jaw) and the try-works with its smoking chimney; and the stalls, counters and strings of lamps the streets share. The front, z = 0, is the side the plan's door is on; y = 0 is the plan's floor.
public static class BoneLandingKit
{
    public const string Id = "bone-landing", RibHouse = "ribbed house", KelpHut = "heaped hut", Vault = "bone vault", TryWorks = "try-house", RibHall = "great rib hall", Skull = "whale's skull";
    public static readonly string[] Kinds = { RibHouse, KelpHut, Vault, TryWorks, RibHall, Skull };
    const float Rod = 0.13f;

    public static bool Has(string kind) => kind != null && Array.IndexOf(Kinds, kind) >= 0;

    static float U(int seed, int k, int salt) => BoneParts.U(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { RibHall or Skull => BuildingRole.Great, RibHouse => BuildingRole.House, KelpHut => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit is RibHall or Skull or TryWorks, h.wide, h.deep, h.seed) { floor = BoneParts.Floor };
        switch (h.kit)
        {
            case RibHouse: BoneHouses.Make(r, h); break;
            case KelpHut: BoneHouses.Hut(r, h); break;
            case Vault: VaultOf(r, h); break;
            case TryWorks: Try(r, h); break;
            case RibHall: BoneGreat.Hall(r, h); break;
            case Skull: BoneGreat.Skull(r, h); break;
            default: throw new ArgumentException($"the bone city's landing has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string Said(SettlementBuilding h) => $"{h.household.name}: {h.household.use}{(h.household.standing == Standing.High ? ", well off" : h.household.standing == Standing.Low ? ", poor" : "")}";

    public static List<int> Shown(SettlementPlan plan, string kind, int count)
    {
        var all = Enumerable.Range(0, plan.buildings.Count).Where(i => plan.buildings[i].kit == kind).ToList();
        var shown = new List<int>();
        while (shown.Count < count && shown.Count < all.Count)
            shown.Add(all.Where(i => !shown.Contains(i)).OrderBy(i => shown.Count(s => plan.buildings[s].household.use == plan.buildings[i].household.use)).ThenBy(i => shown.Count(s => plan.buildings[s].household.standing == plan.buildings[i].household.standing)).First());
        return shown;
    }

    static string RibOf(Standing s) => s == Standing.High ? BoneParts.Oiled : s == Standing.Low ? BoneParts.OldRib : BoneParts.Rib;

    static void Stack(KitRecipe r, Vector3 foot, float wide, float high, int seed, int sooted = 2)
    {
        int n = Mathf.Max(3, Mathf.RoundToInt(high / (wide * 0.62f)));
        float y = foot.y;
        for (int i = 0; i < n; i++)
        {
            float w = wide * Mathf.Lerp(1f, 0.72f, i / (n - 1f)) * (0.94f + 0.12f * U(seed, i, 7311)), h = high / n;
            string look = i >= n - sooted ? BoneParts.Soot : i >= n - sooted - 1 ? BoneParts.OldBone : U(seed, i, 7313) < 0.3f ? BoneParts.OldBone : BoneParts.Vertebra;
            r.Begin(KitPart.Tower, look);
            r.near.Add(new KitSolid(SolidShape.Round, look, r.parts.Count - 1, new Vector3(foot.x + 0.04f * wide * KitNoise.Hash(seed, i, 7315), y + h * 0.5f, foot.z + 0.04f * wide * KitNoise.Hash(seed, i, 7317)), new Vector3(w, h * 1.03f, w), Quaternion.Euler(0f, 50f * i, 0f), 0, 0f, look == BoneParts.Soot ? BoneForm.AlongY : wide > 1f ? BoneForm.Whole : BoneForm.AlongY));
            y += h;
        }
        r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(foot.x, y + 0.02f, foot.z), new Vector3(wide * 0.42f, 0.03f, wide * 0.42f), Quaternion.identity);
    }

    public static void Bench(KitRecipe r, Vector3 at, float turn, int seed, float length = 2.1f)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        foreach (float s in new[] { -0.5f, 0.5f }) BoneParts.Drum(r, BoneParts.Vertebra, at + by * new Vector3(s * (length - 0.5f), -0.06f, 0f), 0.44f, 0.4f, turn, false);
        BoneParts.Bowed(r, BoneParts.Rib, at + by * new Vector3(-length * 0.5f, 0.5f, 0f), at + by * new Vector3(length * 0.5f, 0.52f, 0f), Vector3.down * 0.06f, 0.13f, 0.1f, 4, KitPart.Beam);
    }

    public static void Counter(KitRecipe r, Vector3 at, float turn, float length, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        foreach (float s in new[] { -0.36f, 0.36f })
            for (int k = 0; k < 2; k++) BoneParts.Drum(r, k == 0 ? BoneParts.OldBone : BoneParts.Vertebra, at + by * new Vector3(s * length, -0.04f + 0.39f * k, 0f), 0.5f - 0.05f * k, 0.41f, 60f * k + turn, k == 0);
        BoneParts.Slab(r, BoneParts.Rib, at + by * new Vector3(0f, 0.8f, 0f), new Vector3(length, 0.07f, 0.68f), by * Quaternion.Euler(1.5f, 0f, 1f), KitPart.Plank);
        BoneParts.Slab(r, BoneParts.OldRib, at + by * new Vector3(length * 0.12f, 0.82f, 0.02f), new Vector3(length * 0.62f, 0.06f, 0.82f), by * Quaternion.Euler(-1f, 5f, 0f), KitPart.Plank);
    }

    static void VaultOf(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        string form = b.household.use;
        var s = b.household.standing;
        bool store = form == "store", shop = form == "oil seller";
        float w = b.wide, d = b.deep, front = shop ? 0.35f : 0.3f, thick = 0.5f, high = store ? 4.7f : shop ? 2.75f : 2.28f, mid = w * 0.5f, left = shop ? 0.2f : 0.25f, right = w - left, back = d - 0.25f, bone = store ? 0.62f : 0.5f, wide = store ? 1.5f : 1f, doorTop = store ? 2.3f : 2.08f;
        float door = mid;
        bool Gap(float at, float y) => Mathf.Abs(left + at - door) < wide * 0.5f + bone * 0.58f && y < doorTop + bone * 0.66f;
        bool Loading(float at, float y) => store && Mathf.Abs(left + at - door) < 0.95f && y > 2.85f && y < 4.5f;
        float foot(float _) => -BoneParts.Sunk;
        float top(float x) => high - 0.06f * Mathf.Abs(KitNoise.Hash(seed, (int)(x * 2f), 7371));
        BoneParts.Wall(r, new Vector3(left, 0f, front + thick * 0.5f), new Vector3(right, 0f, front + thick * 0.5f), foot, top, thick, bone, seed, (x, y) => Gap(x, y) || Loading(x, y));
        BoneParts.Wall(r, new Vector3(right - thick * 0.5f, 0f, front + 0.1f), new Vector3(right - thick * 0.5f, 0f, back), foot, top, thick, bone, seed + 100, null, false);
        BoneParts.Wall(r, new Vector3(right, 0f, back - thick * 0.5f), new Vector3(left, 0f, back - thick * 0.5f), foot, top, thick, bone, seed + 200, null, false);
        BoneParts.Wall(r, new Vector3(left + thick * 0.5f, 0f, back), new Vector3(left + thick * 0.5f, 0f, front + 0.1f), foot, top, thick, bone, seed + 300, null, false);
        foreach (float x in new[] { left + 0.24f, right - 0.24f })
            for (float y = -BoneParts.Sunk; y < high - 0.1f; y += 0.52f) BoneParts.Drum(r, U(seed, (int)(x * 9f + y * 5f), 7373) < 0.3f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(x, y, front + 0.2f), 0.86f, 0.54f, 70f * y, true);
        float inner = front + thick;
        BoneParts.Doorway(r, door, front + 0.12f, inner + 1.2f, shop ? BoneDoors.Stuff.Plates : BoneDoors.Stuff.Planks, s, wide, store ? 2.2f : 1.98f, front - 0.2f, !store);
        BoneParts.InnerFloor(r, left + thick * 0.8f, front + 0.1f, right - thick * 0.8f, back - thick * 0.8f);
        r.Room(new Vector3(left + thick + 0.55f, BoneParts.Floor, inner + 1.2f), new Vector3(right - thick - 0.5f, 2f, back - thick - 0.5f));
        if (shop) Blades(r, left, right, front, back, high, seed);
        else
        {
            float rise = store ? 2.9f : 1.75f, half = mid - left + 0.12f;
            var hump = new BoneHump(half - 0.08f, rise);
            var roof = BoneParts.Piece("roof", seed);
            int pairs = store ? 4 : 3;
            for (int i = 0; i < pairs; i++)
            {
                bool end = i == 0 || i == pairs - 1;
                BoneParts.Pair(roof, mid, Mathf.Lerp(front + 0.12f, back - 0.12f, i / (pairs - 1f)), end ? hump : hump.Grown(-0.12f), end ? 0.15f : 0.11f, end ? 0.9f : 0f, seed + i, BoneParts.Rib, footHigh: 0f);
            }
            BoneParts.Roof(roof, mid, front + 0.28f, back - 0.28f, hump, seed + 7, s);
            foreach (float z in new[] { front + 0.42f, back - 0.42f })
            {
                bool ahead = z < d * 0.5f;
                BoneParts.Screen(roof, mid, z, hump.Grown(-0.04f), ahead ? -1 : 1, seed + (ahead ? 1 : 2), s);
            }
            BoneParts.Merge(r, roof, new Vector3(0f, high - 0.12f, 0f), 0f);
            if (store) Hoist(r, mid, front, high, seed);
            else Jaw(r, mid, left, right, front, back, high, rise, seed);
        }
        for (int i = 0; i < (shop ? 5 : 3); i++)
        {
            float x = shop ? right - 0.5f - 0.5f * (i % 2) : right - 0.55f - 0.62f * i, z = shop ? -0.05f - 0.42f * (i / 2) : -0.25f - 0.12f * (i % 2);
            if (Mathf.Abs(x - door) < wide * 0.5f + 0.5f) continue;
            BoneParts.Pot(r, new Vector3(x, -0.05f, z + 0.25f), 0.46f + 0.1f * U(seed, i, 7375), 0.5f + 0.25f * U(seed, i, 7377), seed + i, i % 2 == 0);
        }
        if (shop)
        {
            BoneParts.Awning(r, left - 0.1f, right + 0.1f, -0.62f, front + 0.2f, 2.32f, 2.6f, seed + 4, s, BoneParts.Dyed);
            foreach (float x in new[] { left + 0.05f, right - 0.05f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, 1.35f, front), new Vector3(x, 2.36f, -0.5f), Vector3.back * 0.12f, 0.05f, 0.035f, 3);
            BoneParts.Sign(r, new Vector3(left + 0.35f, 3.05f, front), 0f, "oil seller", seed);
        }
        r.Block(SolidShape.Box, BoneParts.Vertebra, new Vector3(left, 0f, front), new Vector3(right, high, back));
        if (!shop) r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(left, high, front), new Vector3(right, high + 2f, back));
    }

    static void Blades(KitRecipe r, float left, float right, float front, float back, float high, int seed)
    {
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 4; j++)
            {
                float x = Mathf.Lerp(left, right, (i + 0.5f) / 2f), z = Mathf.Lerp(front, back, (j + 0.5f) / 4f);
                BoneParts.Slab(r, (i + j) % 3 == 0 ? BoneParts.OldRib : BoneParts.Rib, new Vector3(x, high + 0.04f + 0.03f * ((i + j) % 2), z), new Vector3((right - left) * 0.54f, 0.1f, (back - front) * 0.29f), Quaternion.Euler(2f * KitNoise.Hash(seed, i * 4 + j, 7381), 7f * KitNoise.Hash(seed, i * 4 + j, 7383), i == 0 ? -2.5f : 2.5f), KitPart.FlatRoof);
            }
        void Rim(Vector3 a, Vector3 b, int salt)
        {
            float l = Vector3.Distance(a, b);
            int n = Mathf.RoundToInt(l / 0.47f);
            for (int i = 0; i < n; i++)
            {
                if (U(seed, i + salt, 7385) < 0.12f) continue;
                float size = 0.38f + 0.14f * U(seed, i + salt, 7387);
                BoneParts.Drum(r, U(seed, i + salt, 7389) < 0.25f ? BoneParts.OldBone : BoneParts.Vertebra, Vector3.Lerp(a, b, (i + 0.5f) / n), size, size * 0.8f, 40f * i, true);
            }
        }
        float y = high + 0.06f;
        Rim(new Vector3(left + 0.2f, y, front + 0.22f), new Vector3(right - 0.2f, y, front + 0.22f), 0);
        Rim(new Vector3(right - 0.22f, y, front + 0.4f), new Vector3(right - 0.22f, y, back - 0.2f), 40);
        Rim(new Vector3(left + 0.22f, y, front + 0.4f), new Vector3(left + 0.22f, y, back - 0.2f), 80);
    }

    static void Hoist(KitRecipe r, float mid, float front, float high, int seed)
    {
        BoneParts.Slab(r, CityLooks.WornPlank, new Vector3(mid, 3.68f, front + 0.22f), new Vector3(1.6f, 1.55f, 0.08f), Quaternion.identity);
        foreach (float y in new[] { 3.2f, 4.15f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid - 0.8f, y, front + 0.12f), new Vector3(mid + 0.8f, y, front + 0.12f), Vector3.zero, 0.05f, 0.045f, 1, KitPart.Beam);
        foreach (float s in new[] { -1f, 1f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid + s * 0.92f, 2.7f, front - 0.02f), new Vector3(mid + s * 0.8f, 4.75f, front - 0.02f), Vector3.right * s * 0.06f, 0.1f, 0.07f, 3);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid - 1.2f, 2.78f, front - 0.06f), new Vector3(mid + 1.2f, 2.8f, front - 0.06f), Vector3.zero, 0.11f, 0.1f, 1, KitPart.Beam);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid, high + 0.7f, front + 1.4f), new Vector3(mid, high + 1.3f, front - 1.9f), Vector3.up * 0.4f, 0.16f, 0.08f, 5, KitPart.Beam);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid, high - 0.1f, front - 0.05f), new Vector3(mid, high + 1.32f, front - 1.1f), Vector3.back * 0.1f, 0.09f, 0.06f, 3);
        BoneParts.Cord(r, new Vector3(mid, high + 1.2f, front - 1.8f), new Vector3(mid, 3.05f, front - 1.8f), 0.05f);
        for (int i = 0; i < 5; i++) BoneParts.Slab(r, BoneParts.Baleen, new Vector3(mid - 0.16f + 0.08f * i, 2.6f - 0.04f * (i % 2), front - 1.8f), new Vector3(0.03f, 1.0f, 0.3f), Quaternion.Euler(0f, 9f * i, 2f * (i - 2)));
        BoneParts.Slab(r, CityLooks.Rope, new Vector3(mid, 2.75f, front - 1.8f), new Vector3(0.44f, 0.07f, 0.34f), Quaternion.identity);
    }

    static void Jaw(KitRecipe r, float mid, float left, float right, float front, float back, float high, float rise, int seed)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s < 0f ? left : right;
            BoneParts.Along(r, BoneParts.Rib, new[] { new Vector3(x, high - 0.45f, front - 0.25f), new Vector3(Mathf.Lerp(x, mid, 0.18f), high + rise * 0.62f, front + 1.5f), new Vector3(Mathf.Lerp(x, mid, 0.45f), high + rise * 0.98f, front + 3.4f), new Vector3(Mathf.Lerp(x, mid, 0.78f), high + rise + 0.16f, front + 5.6f), new Vector3(mid + s * 0.05f, high + rise + 0.32f, back - 0.9f) }, 0.27f, 0.1f);
        }
    }

    static void Try(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        var s = b.household.standing;
        float w = b.wide, mid = w * 0.5f, front = 0.9f, back = 9.4f, rise = 5f;
        var hump = new BoneHump(mid - 0.75f, rise);
        for (int i = 0; i < 4; i++)
        {
            bool end = i == 0 || i == 3;
            BoneParts.Pair(r, mid, Mathf.Lerp(front, back, i / 3f), end ? hump : hump.Grown(-0.1f), end ? 0.24f : 0.19f, end ? 1.3f : 0f, seed + i, i == 1 ? BoneParts.OldRib : BoneParts.Rib, footHigh: 0.6f);
        }
        BoneParts.Roof(r, mid, front + 0.25f, back - 0.25f, hump, seed, s, 0.33f);
        foreach (float side in new[] { -1f, 1f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid + side * hump.At(0.33f).x, hump.At(0.33f).y + 0.02f, front - 0.2f), new Vector3(mid + side * hump.At(0.33f).x, hump.At(0.33f).y + 0.02f, back + 0.2f), Vector3.zero, 0.08f, 0.06f, 1, KitPart.Beam);
        float hearth = 7.1f;
        BoneParts.Block(r, KitPart.Wall, BoneParts.Shingle + KitMesh.Worn, new Vector3(mid - 2.6f, -0.1f, hearth - 1.05f), new Vector3(mid + 2.6f, 0.95f, hearth + 1.1f));
        BoneParts.Wall(r, new Vector3(mid - 2.65f, 0f, hearth - 1.1f), new Vector3(mid + 2.65f, 0f, hearth - 1.1f), _ => -0.1f, _ => 1.12f, 0.36f, 0.42f, seed + 20, (x, y) => (Mathf.Abs(x - 1.35f) < 0.5f || Mathf.Abs(x - 3.95f) < 0.5f) && y < 0.72f, true, 0.4f, false);
        foreach (float x in new[] { mid - 1.3f, mid + 1.3f })
        {
            BoneParts.Slab(r, CityLooks.Opening, new Vector3(x, 0.35f, hearth - 1.02f), new Vector3(0.95f, 0.7f, 0.12f), Quaternion.identity);
            for (int i = 0; i < 4; i++) r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(x - 0.3f + 0.2f * i, 0.24f, hearth - 1.05f), new Vector3(0.18f, 0.3f + 0.16f * U(seed, i, 7391), 0.12f), Quaternion.identity);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x - 0.62f, 0f, hearth - 1.3f), new Vector3(x + 0.62f, 0f, hearth - 1.3f), Vector3.up * 0.95f, 0.09f, 0.08f, 5);
            r.Begin(KitPart.Tub, BoneParts.Soot);
            r.near.Add(new KitSolid(SolidShape.Round, BoneParts.Soot, r.parts.Count - 1, new Vector3(x, 1.25f, hearth), new Vector3(2.1f, 0.85f, 2.1f), Quaternion.identity, 0, 0f, BoneForm.AlongY));
            r.Add(SolidShape.Smooth, BoneParts.Dyed, new Vector3(x, 1.63f, hearth), new Vector3(1.36f, 0.04f, 1.36f), Quaternion.identity);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x + 0.5f, 1.72f, hearth - 1.1f), new Vector3(x - 0.3f, 1.8f, hearth + 1f), Vector3.zero, 0.04f, 0.03f, 1);
        }
        Stack(r, new Vector3(mid, 0f, 10.4f), 1.75f, 9.4f, seed + 5, 3);
        BoneParts.Block(r, KitPart.Wall, BoneParts.Shingle + KitMesh.Worn, new Vector3(mid - 0.7f, -0.1f, hearth + 1f), new Vector3(mid + 0.7f, 1.2f, 9.8f));
        Counter(r, new Vector3(1.75f, 0f, 3f), 90f, 2.6f, seed + 6);
        for (int i = 0; i < 5; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.SplitFish : BoneParts.Rib, new Vector3(1.75f, 0.9f + 0.05f * i, 2.1f + 0.4f * i), new Vector3(0.55f, 0.13f, 0.34f), Quaternion.Euler(0f, 22f * KitNoise.Hash(seed, i, 7393), 0f));
        for (int i = 0; i < 6; i++) BoneParts.Pot(r, new Vector3(w - 1.5f - 0.6f * (i % 2), 0f, 1.7f + 0.55f * (i / 2) + 0.2f * (i % 2)), 0.5f + 0.08f * U(seed, i, 7395), 0.55f + 0.2f * U(seed, i, 7397), seed + i, i % 3 != 0);
        r.Door(mid, 4f, 3.5f, front);
        r.Threshold(new Vector3(mid - 1.2f, BoneParts.Floor, front - 0.4f), new Vector3(mid + 1.2f, 2f, front + 0.7f), front);
        r.Room(new Vector3(mid - 1.9f, BoneParts.Floor, front + 0.6f), new Vector3(mid + 1.9f, 2f, hearth - 1.9f), false);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(0.7f, 1.8f, front), new Vector3(w - 0.7f, rise, back));
    }

    public static void Festoon(KitRecipe r, Vector3 a, Vector3 b, float sag, int seed, int lamps)
    {
        const int steps = 6;
        Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int i = 0; i < steps; i++) BoneParts.Cord(r, At(i / (float)steps), At((i + 1f) / steps), 0.03f);
        for (int i = 0; i < lamps; i++) BoneParts.Hung(r, At((i + 1f) / (lamps + 1f)), 0.22f + 0.1f * U(seed, i, 7403));
        BoneParts.Fronds(r, At(0.06f), At(0.2f), 0.6f, seed, Standing.Middle, 0.8f);
        BoneParts.Fronds(r, At(0.8f), At(0.93f), 0.7f, seed + 3, Standing.Middle, 0.8f);
    }

    public static void Stall(KitRecipe r, Vector3 at, float turn, int kind, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        Counter(r, at, turn, 1.9f, seed);
        Vector3 On(float x, float y, float z) => at + by * new Vector3(x, 0.86f + y, z);
        switch (kind)
        {
            case 0:
                for (int i = 0; i < 9; i++) BoneParts.Slab(r, BoneParts.SplitFish, On(-0.8f + 0.19f * i, 0.02f + 0.03f * (i % 3), 0f), new Vector3(0.13f, 0.05f, 0.46f), by * Quaternion.Euler(0f, 16f * KitNoise.Hash(seed, i, 7411), 0f));
                break;
            case 1:
                for (int i = 0; i < 7; i++) BoneParts.Pot(r, On(-0.75f + 0.25f * i, 0f, i % 2 == 0 ? 0.12f : -0.14f), 0.2f + 0.05f * U(seed, i, 7413), 0.2f + 0.14f * U(seed, i, 7415), seed + i, i % 3 == 0);
                break;
            case 2:
                for (int i = 0; i < 8; i++) BoneParts.Slab(r, BoneParts.Baleen, On(-0.8f + 0.22f * i, 0.24f, 0.05f), new Vector3(0.16f, 0.46f, 0.02f), by * Quaternion.Euler(12f, 10f * KitNoise.Hash(seed, i, 7417), 0f));
                break;
            case 3:
                for (int i = 0; i < 5; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Dyed : BoneParts.Rye, On(-0.7f + 0.35f * i, 0.09f, 0f), new Vector3(0.3f, 0.16f + 0.05f * (i % 2), 0.5f), by);
                break;
            case 4:
                for (int i = 0; i < 6; i++) BoneParts.Bowed(r, i % 2 == 0 ? BoneParts.Rib : BoneParts.Oiled, On(-0.75f + 0.28f * i, 0.04f, -0.25f), On(-0.7f + 0.3f * i, 0.05f, 0.28f), Vector3.up * 0.05f, 0.035f, 0.02f, 2);
                BoneParts.Drum(r, BoneParts.Rib, On(0.8f, 0f, 0f), 0.24f, 0.2f, 0f, true);
                break;
            default:
                BoneParts.Fronds(r, On(-0.85f, 0.03f, -0.36f), On(0.85f, 0.03f, -0.36f), 0.55f, seed, Standing.Middle, 0.9f);
                for (int i = 0; i < 4; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.NewKelp, On(-0.6f + 0.4f * i, 0.09f, 0f), new Vector3(0.42f, 0.16f, 0.5f), by * Quaternion.Euler(0f, 14f * i, 0f));
                break;
        }
        for (int i = 0; i < 6; i++)
        {
            var hung = at + by * new Vector3(-0.85f + 0.34f * i, 2.12f, 0.34f);
            if (kind is 0 or 1) BoneParts.Split(r, hung, 0.5f + 0.14f * U(seed, i, 7441), turn, seed + i);
            else if (kind is 2 or 4) BoneParts.Slab(r, BoneParts.Baleen, hung + Vector3.down * 0.3f, new Vector3(0.11f, 0.6f, 0.02f), by * Quaternion.Euler(0f, 0f, 5f * KitNoise.Hash(seed, i, 7443)));
            else BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Dyed : BoneParts.Rye, hung + Vector3.down * 0.32f, new Vector3(0.24f, 0.62f + 0.12f * (i % 3), 0.02f), by);
        }
        BoneParts.Bowed(r, BoneParts.OldRib, at + by * new Vector3(-1.2f, 2.14f, 0.34f), at + by * new Vector3(1.2f, 2.14f, 0.34f), Vector3.zero, 0.035f, 0.03f, 1, KitPart.Beam);
        BoneParts.Basket(r, at + by * new Vector3(-0.75f, 0f, -0.68f), 0.5f, 0.34f, seed, kind == 0 ? BoneParts.SplitFish : kind == 5 ? BoneParts.NewKelp : null);
        BoneParts.Pot(r, at + by * new Vector3(0.7f, 0f, -0.66f), 0.42f, 0.4f, seed + 1);
    }
}
