using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone city's landing quarter's own kinds of building (its guide: docs/design/cities/bone/), each a building kit recipe made from the settlement plan's building (its plot, its height, its form, its household's standing and its seed): the rib house (low, loft, side-on, double; a shop's or a workshop's with its forecourt under kelp; the inn, long, with its smoke stack), the kelp hut (single or a pair under one porch), the vault of whole vertebrae (the bone store in two floors, the oil store under a jaw, the oil seller's under shoulder blades), the try-works with its chimney, the rib bay where the market stands and the rib hall. The front, z = 0, is the side the plan's door is in the middle of; y = 0 is the plan's floor; each stands on the yard its own pad makes, so its feet go only a hand down.
public static class BoneLandingKit
{
    public const string Id = "bone-landing", RibHouse = "ribbed house", KelpHut = "heaped hut", Vault = "bone vault", TryWorks = "try-house", RibBay = "rib bay", RibHall = "great rib hall";
    public static readonly string[] Kinds = { RibHouse, KelpHut, Vault, TryWorks, RibBay, RibHall };
    const float Rod = 0.13f;

    public static bool Has(string kind) => kind != null && Array.IndexOf(Kinds, kind) >= 0;

    static float U(int seed, int k, int salt) => BoneParts.U(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { RibHall => BuildingRole.Great, RibHouse => BuildingRole.House, KelpHut => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit is RibHall or RibBay or TryWorks, h.wide, h.deep, h.seed) { floor = BoneParts.Floor };
        switch (h.kit)
        {
            case RibHouse: House(r, h); break;
            case KelpHut: Hut(r, h); break;
            case Vault: VaultOf(r, h); break;
            case TryWorks: Try(r, h); break;
            case RibBay: Bay(r, h); break;
            case RibHall: Hall(r, h); break;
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

    static void Humped(KitRecipe r, float mid, float z0, float z1, BoneHump h, int ribs, Standing standing, int seed, BoneGap? gap = null, float thick = Rod, float past = 0.75f)
    {
        for (int i = 0; i < ribs; i++)
        {
            float z = Mathf.Lerp(z0, z1, i / (ribs - 1f));
            bool end = i == 0 || i == ribs - 1;
            BoneParts.Pair(r, mid, z, end ? h : h.Grown(-0.12f), end ? thick : thick * 0.8f, end ? past : 0f, seed + i * 3, RibOf(standing));
        }
        BoneParts.Roof(r, mid, z0 + thick * 0.9f, z1 - thick * 0.9f, h, seed, standing, 0f, gap);
    }

    static float Clear(BoneHump h) => h.HalfAt(KitRecipe.HeadRoom + 0.16f) - KitRecipe.Body - 0.3f;

    static void House(KitRecipe r, SettlementBuilding b)
    {
        string form = b.household.use;
        switch (form)
        {
            case "side-on": SideOn(r, b); break;
            case "double": Double(r, b); break;
            case "inn": Inn(r, b); break;
            case "fishmonger" or "carver" or "baleen maker" or "workshop": Shop(r, b); break;
            default: EndOn(r, b, form == "loft"); break;
        }
    }

    static void EndOn(KitRecipe r, SettlementBuilding b, bool loft)
    {
        int seed = b.seed;
        float w = b.wide, mid = w * 0.5f, front = loft ? 0.95f : 0.35f, back = b.deep - 0.35f, high = b.eaves - 0.35f;
        var hump = new BoneHump(mid - 0.35f, high);
        var s = b.household.standing;
        Humped(r, mid, front, back, hump, loft ? 4 : 3, s, seed);
        float screen = front + 0.32f, hatch = loft ? 2.55f : float.NaN;
        BoneParts.Screen(r, mid, screen, hump.Grown(-0.03f), -1, seed + 1, s, mid, hatch: hatch, swags: s == Standing.High && !loft);
        BoneParts.Screen(r, mid, back - 0.3f, hump.Grown(-0.03f), 1, seed + 2, s);
        float room = Clear(hump), z0 = screen + 1.0f, z1 = back - 0.3f - 0.5f;
        BoneParts.Doorway(r, mid, screen, z0, BoneDoors.Stuff.Plates, s, face: front - 0.05f);
        BoneParts.InnerFloor(r, mid - hump.half + 0.1f, screen, mid + hump.half - 0.1f, back - 0.3f);
        r.Room(new Vector3(mid - room, BoneParts.Floor, z0), new Vector3(mid + room, 2f, z1));
        if (loft)
        {
            float level = 2.3f, half = hump.HalfAt(level) - 0.1f;
            r.Within = true;
            r.Begin(KitPart.Decking, BoneParts.Rib);
            for (float z = screen + 0.3f; z < back - 0.4f; z += 0.32f)
                r.within.Add(new KitSolid(SolidShape.Box, BoneParts.OldRib, r.parts.Count - 1, new Vector3(mid, level + 0.04f, z), new Vector3(half * 2f, 0.08f, 0.24f), Quaternion.identity, 0, 0f, BoneForm.Plain));
            r.Within = false;
            float side = U(seed, 4, 7301) < 0.5f ? -1f : 1f;
            Vector3 foot = new(mid + side * 1.0f, 0f, 0.12f), top = new(mid + side * 0.42f, 3.0f, screen - 0.2f);
            for (int k = -1; k <= 1; k += 2) BoneParts.Bowed(r, BoneParts.Rib, foot + Vector3.right * k * 0.17f, top + Vector3.right * k * 0.17f, Vector3.zero, 0.04f, 0.03f, 1);
            for (int k = 1; k < 9; k++)
            {
                var at = Vector3.Lerp(foot, top, k / 9f);
                BoneParts.Bowed(r, BoneParts.OldRib, at - Vector3.right * 0.2f, at + Vector3.right * 0.2f, Vector3.zero, 0.022f, 0.02f, 1);
            }
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid, 4.05f, screen), new Vector3(mid, 4.35f, front - 0.75f), Vector3.up * 0.1f, 0.06f, 0.035f, 3, KitPart.Beam);
            BoneParts.Cord(r, new Vector3(mid, 4.3f, front - 0.68f), new Vector3(mid, 2.75f, front - 0.68f));
            BoneParts.EndOn(r, BoneParts.Vertebra, new Vector3(mid, 2.68f, front - 0.68f), 0.26f, 0.2f, Quaternion.identity);
        }
        else if (U(seed, 6, 7303) < 0.6f) SmokeHood(r, mid, Mathf.Lerp(front, back, 0.6f), hump.rise, seed);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(0.2f, 0f, front), new Vector3(w - 0.2f, high + 0.2f, back));
    }

    static void SmokeHood(KitRecipe r, float x, float z, float ridge, int seed)
    {
        BoneParts.Slab(r, CityLooks.Opening, new Vector3(x, ridge + 0.13f, z), new Vector3(0.42f, 0.14f, 0.6f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f })
        {
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x + s * 0.36f, ridge - 0.02f, z - 0.4f), new Vector3(x + s * 0.2f, ridge + 0.5f, z - 0.4f), Vector3.right * s * 0.05f, 0.04f, 0.03f, 2);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x + s * 0.36f, ridge - 0.02f, z + 0.4f), new Vector3(x + s * 0.2f, ridge + 0.5f, z + 0.4f), Vector3.right * s * 0.05f, 0.04f, 0.03f, 2);
            BoneParts.Slab(r, BoneParts.OldKelp, new Vector3(x + s * 0.24f, ridge + 0.56f, z), new Vector3(0.62f, 0.07f, 1.15f), Quaternion.Euler(0f, 0f, -s * 32f), KitPart.ShingleRoof);
        }
    }

    static float Porch(KitRecipe r, float door, float z, float to, float half, float rise, Standing s, int seed, BoneDoors.Stuff stuff, float roomFrom)
    {
        var hump = new BoneHump(half, rise);
        BoneParts.Pair(r, door, z, hump, 0.085f, 0.4f, seed, RibOf(s), footHigh: 0.2f, steps: 5);
        BoneParts.Roof(r, door, z + 0.08f, to, hump, seed + 1, s, 0f, null, false, 5);
        float screen = z + 0.36f;
        BoneParts.Screen(r, door, screen, hump.Grown(-0.02f), -1, seed + 2, s, door, 0.84f);
        BoneParts.Doorway(r, door, screen, roomFrom, stuff, s, 0.84f, DoorUnder(hump), z - 0.02f, false);
        return screen;
    }

    static float DoorUnder(BoneHump h) => Mathf.Min(BoneParts.DoorHigh, h.HighAt(0.5f) - 0.12f);

    static void SideOn(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        float w = b.wide, porch = 0.55f, half = (b.deep - porch - 0.35f) * 0.5f, mid = porch + half + 0.15f, high = b.eaves - 0.35f, door = w * 0.5f;
        var hump = new BoneHump(half, high);
        var s = b.household.standing;
        var body = BoneParts.Piece("row", seed);
        float long0 = 0.35f, long1 = w - 0.35f;
        Humped(body, 0f, long0, long1, hump, 4, s, seed, new BoneGap(-1, w - door - 0.8f, w - door + 0.8f, 2.95f));
        foreach (float end in new[] { long0 + 0.3f, long1 - 0.3f }) BoneParts.Screen(body, 0f, end, hump.Grown(-0.03f), end < w * 0.5f ? -1 : 1, seed + (int)end, s);
        BoneParts.Merge(r, body, new Vector3(w, 0f, mid), -90f);
        float room = Clear(hump), z0 = mid - Mathf.Max(0.32f, room), z1 = mid + Mathf.Max(0.32f, room);
        Porch(r, door, 0.18f, Mathf.Min(mid - half * 0.45f, z0 - KitRecipe.Body - 0.28f), 0.98f, 2.72f, s, seed + 9, BoneDoors.Stuff.Plates, z0);
        BoneParts.InnerFloor(r, long0 + 0.2f, mid - half + 0.1f, long1 - 0.2f, mid + half - 0.1f);
        r.Room(new Vector3(long0 + 0.95f, BoneParts.Floor, z0), new Vector3(long1 - 0.95f, 2f, z1));
        var hood = BoneParts.Piece("hood", seed);
        SmokeHood(hood, 0f, w * (U(seed, 8, 7305) < 0.5f ? 0.28f : 0.72f), hump.rise, seed);
        BoneParts.Merge(r, hood, new Vector3(w, 0f, mid), -90f);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(long0, 0f, mid - half), new Vector3(long1, high + 0.2f, mid + half), 90f);
    }

    static void Double(KitRecipe r, SettlementBuilding b)
    {
        var s = b.household.standing;
        float half = (b.wide - 0.7f) * 0.25f, middle = b.wide * 0.5f;
        for (int k = 0; k < 2; k++)
        {
            int seed = b.seed + k * 57;
            float mid = middle + (k == 0 ? -half : half), front = k == 0 ? 0.35f : 0.35f + 0.9f * U(b.seed, 3, 7307), back = b.deep - 0.35f - (k == 0 ? 0.6f * U(b.seed, 4, 7307) : 0f), high = b.eaves - 0.35f - (k == 0 ? 0f : 0.35f);
            var hump = new BoneHump(half, high);
            Humped(r, mid, front, back, hump, 3, s, seed);
            float screen = front + 0.32f, z0 = screen + 1.0f, z1 = back - 0.8f, room = Clear(hump);
            BoneParts.Screen(r, mid, screen, hump.Grown(-0.03f), -1, seed + 1, s, mid);
            BoneParts.Screen(r, mid, back - 0.3f, hump.Grown(-0.03f), 1, seed + 2, s);
            BoneParts.Doorway(r, mid, screen, z0, BoneDoors.Stuff.Plates, s, face: front - 0.05f);
            BoneParts.InnerFloor(r, mid - half + 0.1f, screen, mid + half - 0.1f, back - 0.3f);
            r.Room(new Vector3(mid - room, BoneParts.Floor, z0), new Vector3(mid + room, 2f, z1));
            if (U(seed, 6, 7303) < 0.5f) SmokeHood(r, mid, Mathf.Lerp(front, back, 0.62f), hump.rise, seed);
            r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(mid - half, 0f, front), new Vector3(mid + half, high + 0.2f, back));
        }
    }

    static void Eyebrow(KitRecipe r, float mid, int side, float z, BoneHump h, int seed)
    {
        const float low = 1.0f, high = 1.85f;
        float at = mid + side * (h.HalfAt(low) + 0.12f), inner = mid + side * (h.HalfAt(high + 0.5f) - 0.1f);
        BoneParts.Slab(r, CityLooks.Opening, new Vector3((at + inner) * 0.5f - side * 0.06f, (low + high) * 0.5f, z), new Vector3(Mathf.Abs(at - inner), high - low, 0.8f), Quaternion.identity);
        for (int i = 0; i < 4; i++) BoneParts.Slab(r, BoneParts.Baleen, new Vector3(at, (low + high) * 0.5f, z - 0.3f + 0.2f * i), new Vector3(0.04f, high - low, 0.1f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(at + side * 0.03f, low - 0.1f, z + s * 0.48f), new Vector3(at + side * 0.02f, high + 0.2f, z + s * 0.14f), Vector3.forward * s * 0.07f, 0.05f, 0.03f, 3);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(at + side * 0.05f, low, z - 0.56f), new Vector3(at + side * 0.05f, low, z + 0.56f), Vector3.zero, 0.05f, 0.045f, 1, KitPart.Beam);
        float flap = Mathf.Abs(at - inner) + 0.75f;
        BoneParts.Slab(r, BoneParts.NewKelp, new Vector3(inner + side * flap * 0.47f, high + 0.27f, z), new Vector3(flap, 0.08f, 1.25f), Quaternion.Euler(0f, 0f, side * -8f), KitPart.ShingleRoof);
        for (int i = 0; i < 4; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.OldKelp, new Vector3(inner + side * (flap * 0.52f + 0.05f * (i % 2)), high + 0.33f, z - 0.48f + 0.32f * i), new Vector3(flap, 0.05f, 0.3f), Quaternion.Euler(0f, 0f, side * (-8f - 2f * (i % 2))), KitPart.ShingleRoof);
    }

    static void Inn(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        float w = b.wide, mid = w * 0.5f, front = 2.6f, back = b.deep - 0.4f, high = b.eaves - 0.4f;
        var hump = new BoneHump(mid - 0.5f, high);
        var s = b.household.standing;
        Humped(r, mid, front, back, hump, 5, s, seed, null, 0.19f, 1.15f);
        float screen = front + 0.4f, z0 = screen + 1.0f, room = Mathf.Min(2.1f, Clear(hump));
        BoneParts.Screen(r, mid, screen, hump.Grown(-0.03f), -1, seed + 1, s, mid, 1.1f, swags: false);
        BoneParts.Screen(r, mid, back - 0.35f, hump.Grown(-0.03f), 1, seed + 2, s);
        BoneParts.Doorway(r, mid, screen, z0, BoneDoors.Stuff.Plates, s, 1.1f, face: front - 0.1f);
        BoneParts.InnerFloor(r, mid - hump.half + 0.2f, screen, mid + hump.half - 0.2f, back - 0.35f);
        r.Room(new Vector3(mid - room, BoneParts.Floor, z0), new Vector3(mid + room, 2f, back - 0.85f));
        foreach (float z in new[] { 5.2f, 9.6f })
            foreach (int side in new[] { -1, 1 }) Eyebrow(r, mid, side, z, hump, seed);
        Stack(r, new Vector3(mid, high - 0.35f, front + 6.2f), 0.72f, 2.3f, seed);
        foreach (float x in new[] { 0.45f, w - 0.45f })
        {
            BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(x, -BoneParts.Sunk, 0.35f), 0.5f, 0.4f, 40f * x, true);
            BoneParts.Bowed(r, BoneParts.Oiled, new Vector3(x, 0.15f, 0.35f), new Vector3(x + (x < mid ? 0.35f : -0.35f), 2.95f, 0.5f), Vector3.right * (x < mid ? -0.2f : 0.2f), 0.1f, 0.05f, 4);
        }
        BoneParts.Bowed(r, BoneParts.Oiled, new Vector3(0.5f, 2.75f, 0.45f), new Vector3(w - 0.5f, 2.75f, 0.45f), Vector3.up * 0.28f, 0.08f, 0.06f, 4, KitPart.Beam);
        BoneParts.Awning(r, 0.35f, w - 0.35f, 0.25f, front + 0.25f, 2.82f, 3.35f, seed + 5, s, BoneParts.Dyed, 0.25f);
        foreach (float x in new[] { 1.35f, w - 1.35f }) Bench(r, new Vector3(x, 0f, 1.5f), 90f, seed);
        BoneParts.Pot(r, new Vector3(0.75f, 0f, 2.25f), 0.6f, 0.75f, seed + 1, true);
        BoneParts.Pot(r, new Vector3(w - 0.8f, 0f, 2.2f), 0.5f, 0.55f, seed + 2);
        BoneParts.Hung(r, new Vector3(mid - 1f, 2.95f, 0.9f), 0.45f);
        BoneParts.Sign(r, new Vector3(w - 0.55f, 2.55f, 0.3f), 0f, "inn", seed);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(0.5f, 0f, front), new Vector3(w - 0.5f, high + 0.2f, back));
    }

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

    static void Shop(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        string form = b.household.use;
        var s = b.household.standing;
        bool tall = form == "baleen maker";
        float w = b.wide, mid = w * 0.5f, front = 3.3f, back = b.deep - 0.35f, high = b.eaves - 0.35f;
        var hump = new BoneHump(mid - 0.4f, high);
        Humped(r, mid, front, back, hump, tall ? 4 : 3, s, seed);
        float screen = front + 0.32f, z0 = screen + 1.0f, room = Clear(hump);
        BoneParts.Screen(r, mid, screen, hump.Grown(-0.03f), -1, seed + 1, s, mid);
        BoneParts.Screen(r, mid, back - 0.3f, hump.Grown(-0.03f), 1, seed + 2, s);
        BoneParts.Doorway(r, mid, screen, z0, BoneDoors.Stuff.Plates, s, face: front - 0.05f, crossed: false);
        BoneParts.InnerFloor(r, mid - hump.half + 0.1f, screen, mid + hump.half - 0.1f, back - 0.3f);
        r.Room(new Vector3(mid - room, BoneParts.Floor, z0), new Vector3(mid + room, 2f, back - 0.8f));
        foreach (int k in new[] { -1, 1 })
        {
            float x = mid + k * (mid - 0.2f);
            BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(x, -BoneParts.Sunk, 0.3f), 0.42f, 0.34f, 70f * k, true);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, 0.1f, 0.3f), new Vector3(x - k * 0.2f, 2.5f, 0.42f), Vector3.right * k * 0.12f, 0.075f, 0.045f, 4);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x - k * 0.2f, 2.42f, 0.25f), new Vector3(x - k * 0.35f, 2.72f, front + 0.2f), Vector3.up * 0.08f, 0.055f, 0.045f, 3, KitPart.Beam);
        }
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(0.25f, 2.46f, 0.42f), new Vector3(w - 0.25f, 2.46f, 0.42f), Vector3.up * 0.16f, 0.06f, 0.05f, 3, KitPart.Beam);
        BoneParts.Awning(r, 0.15f, w - 0.15f, 0.2f, front + 0.2f, 2.52f, 2.9f, seed + 4, s, form is "fishmonger" or "workshop" ? null : BoneParts.Dyed, 0.12f);
        float side = U(seed, 7, 7321) < 0.5f ? 1f : -1f;
        Goods(r, form, mid, side, w, front, seed);
        if (form != "workshop") BoneParts.Sign(r, new Vector3(mid - side * (mid - 0.3f), 2.35f, 0.32f), 0f, form == "carver" ? "bone carver" : form, seed);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(0.3f, 0f, front), new Vector3(w - 0.3f, high + 0.2f, back));
    }

    public static void Counter(KitRecipe r, Vector3 at, float turn, float length, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        foreach (float s in new[] { -0.36f, 0.36f })
            for (int k = 0; k < 2; k++) BoneParts.Drum(r, k == 0 ? BoneParts.OldBone : BoneParts.Vertebra, at + by * new Vector3(s * length, -0.04f + 0.39f * k, 0f), 0.5f - 0.05f * k, 0.41f, 60f * k + turn, k == 0);
        BoneParts.Slab(r, BoneParts.Rib, at + by * new Vector3(0f, 0.8f, 0f), new Vector3(length, 0.07f, 0.68f), by * Quaternion.Euler(1.5f, 0f, 1f), KitPart.Plank);
        BoneParts.Slab(r, BoneParts.OldRib, at + by * new Vector3(length * 0.12f, 0.82f, 0.02f), new Vector3(length * 0.62f, 0.06f, 0.82f), by * Quaternion.Euler(-1f, 5f, 0f), KitPart.Plank);
    }

    static void Goods(KitRecipe r, string form, float mid, float side, float w, float front, int seed)
    {
        float x = mid + side * (mid - 1.0f), other = mid - side * (mid - 0.62f);
        switch (form)
        {
            case "fishmonger":
                Counter(r, new Vector3(x, 0f, 1.25f), 90f, 1.9f, seed);
                for (int i = 0; i < 9; i++) BoneParts.Slab(r, BoneParts.SplitFish, new Vector3(x + 0.2f * KitNoise.Hash(seed, i, 7331), 0.87f + 0.012f * i, 0.5f + 0.17f * i), new Vector3(0.44f, 0.05f, 0.13f), Quaternion.Euler(0f, 24f * KitNoise.Hash(seed, i, 7333), 0f));
                foreach (float z in new[] { 1.7f, 2.4f })
                {
                    BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(other - 0.35f, 2.3f, z), new Vector3(other + 0.45f, 2.3f, z), Vector3.zero, 0.035f, 0.03f, 1, KitPart.Beam);
                    for (int i = 0; i < 4; i++) BoneParts.Split(r, new Vector3(other - 0.3f + 0.22f * i, 2.27f, z), 0.6f + 0.15f * U(seed, i, 7335), 0f, seed + i);
                }
                BoneParts.Pot(r, new Vector3(other, 0f, 0.75f), 0.55f, 0.6f, seed);
                BoneParts.Basket(r, new Vector3(x - side * 0.9f, 0f, 2.5f), 0.55f, 0.36f, seed, BoneParts.SplitFish);
                break;
            case "carver":
                Counter(r, new Vector3(x, 0f, 1.5f), 90f, 2f, seed);
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, 0.96f, 0.4f), new Vector3(x, 0.98f, 2.5f), Vector3.up * 0.14f, 0.09f, 0.05f, 4);
                for (int i = 0; i < 5; i++) BoneParts.Bowed(r, i % 2 == 0 ? BoneParts.Rib : BoneParts.OldRib, new Vector3(other + side * 0.1f * i, 0f, 1.0f + 0.32f * i), new Vector3(other - side * 0.24f, 2.2f + 0.1f * i, 1.15f + 0.34f * i), Vector3.right * -side * 0.16f, 0.075f, 0.035f, 4);
                for (int i = 0; i < 3; i++) BoneParts.Drum(r, i == 1 ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(x - side * 0.85f, 0f, 0.7f + 0.55f * i), 0.4f + 0.06f * i, 0.3f, 50f * i, true);
                break;
            case "baleen maker" or "workshop":
                Counter(r, new Vector3(x, 0f, 1.5f), 90f, 1.9f, seed);
                for (int i = 0; i < 4; i++) BoneParts.Slab(r, BoneParts.Baleen, new Vector3(x, 0.88f + 0.03f * i, 1.0f + 0.3f * i), new Vector3(0.5f, 0.02f, 0.18f), Quaternion.Euler(0f, 30f * KitNoise.Hash(seed, i, 7337), 0f));
                for (int i = 0; i < 9; i++) BoneParts.Slab(r, U(seed, i, 7339) < 0.3f ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(other - side * (0.1f + 0.03f * (i % 3)), 0.95f + 0.12f * U(seed, i, 7341), 0.75f + 0.26f * i), new Vector3(0.03f, 1.9f + 0.24f * U(seed, i, 7341), 0.24f), Quaternion.Euler(0f, 0f, side * (7f + 5f * U(seed, i, 7343))));
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(other - side * 0.04f, 1.2f, 0.55f), new Vector3(other - side * 0.04f, 1.25f, 3f), Vector3.zero, 0.05f, 0.04f, 1, KitPart.Beam);
                break;
        }
    }

    static BoneHump HeapOf(float reach, float high) => new(reach, high);

    static float HeapAt(float reach, float apex, float y) => reach * Mathf.Max(0.02f, 1f - Mathf.Pow(Mathf.Clamp01(y / apex), 2.2f));

    static void Heap(KitRecipe r, float cx, float cz, float reach, float apex, Standing s, int seed, float doorHalf, float doorHigh)
    {
        const int layers = 9, sides = 26;
        r.Begin(KitPart.Pitch, BoneParts.Kelp);
        int k = 0;
        for (int l = 0; l < layers; l++)
        {
            float y0 = apex * Mathf.Pow(l / (float)layers, 0.92f), y1 = apex * Mathf.Pow((l + 1f) / layers, 0.92f), a = HeapAt(reach, apex, y0), b = HeapAt(reach, apex, y1), slope = Mathf.Atan2(y1 - y0, a - b) * Mathf.Rad2Deg, length = Mathf.Sqrt((y1 - y0) * (y1 - y0) + (a - b) * (a - b));
            int n = Mathf.Max(6, Mathf.RoundToInt(sides * Mathf.Lerp(1f, 0.5f, l / (float)layers)));
            for (int i = 0; i < n; i++, k++)
            {
                float turn = 360f * (i + 0.5f * (l % 2) + 0.2f * KitNoise.Hash(seed, k, 7351)) / n, m = (a + b) * 0.5f;
                var way = Quaternion.Euler(0f, turn, 0f) * Vector3.back;
                float cross = Mathf.Abs(way.x * m), wide = 2f * Mathf.PI * m / n * 1.3f;
                if (way.z < 0f && y0 < doorHigh - 0.1f && cross < doorHalf + wide * (y0 > 1.2f ? 0.1f : 0.55f)) continue;
                bool overDoor = way.z < 0f && cross < doorHalf + wide;
                float hang = overDoor && y0 < doorHigh + 0.6f ? 0f : 0.06f + 0.5f * U(seed, k, 7353) * U(seed, k, 7354);
                string look = U(seed, k, 7355) < 0.26f ? BoneParts.OldKelp : U(seed, k, 7355) > 0.8f ? BoneParts.NewKelp : BoneParts.Kelp;
                var tilt = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(90f - slope - 2f - 5f * U(seed, k, 7357), 0f, 6f * KitNoise.Hash(seed, k, 7358));
                var mid = new Vector3(cx, (y0 + y1) * 0.5f, cz) + way * m;
                r.near.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, mid + tilt * new Vector3(0f, -hang * 0.5f, -0.05f), new Vector3(wide, length + hang + 0.08f, 0.09f), tilt, 0));
                if (i % 2 == 0 && !(way.z < 0f && y0 < doorHigh - 0.1f && cross < doorHalf + wide * (y0 > 1.2f ? 0.75f : 1.1f))) r.near.Add(new KitSolid(SolidShape.Box, BoneParts.NewKelp, r.parts.Count - 1, mid + tilt * new Vector3(0f, 0f, 0.03f), new Vector3(wide * 2f, length + 0.12f, 0.07f), tilt, 0));
            }
        }
    }

    static void HutAt(KitRecipe r, float cx, float cz, float reach, float apex, Standing s, int seed, float doorHalf, float doorHigh)
    {
        Heap(r, cx, cz, reach, apex, s, seed, doorHalf, doorHigh);
        const int ribs = 6;
        for (int i = 0; i < ribs; i++)
        {
            float turn = 360f * (i + 0.5f) / ribs + 8f * KitNoise.Hash(seed, i, 7361);
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.back;
            float over = 0.55f + 0.6f * U(seed, i, 7363);
            BoneParts.Along(r, BoneParts.OldRib, new[] { new Vector3(cx, apex - 0.55f, cz) + way * HeapAt(reach, apex, apex - 0.55f), new Vector3(cx, apex - 0.02f, cz) + way * 0.05f, new Vector3(cx, apex + over, cz) - way * (0.22f + 0.25f * over) }, 0.07f, 0.035f);
        }
        for (int i = 0; i < 7; i++)
        {
            float turn = 360f * (i + 0.5f) / 7f;
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.back;
            if (way.z < 0f && Mathf.Abs(way.x) * reach < doorHalf + 0.3f) continue;
            float lie = reach * 0.86f, y = apex * 0.42f, out_ = HeapAt(reach, apex, y) + 0.14f;
            var hung = new Vector3(cx, y, cz) + way * out_;
            var last = hung;
            for (int k = 1; k <= 4; k++)
            {
                float yy = Mathf.Lerp(y, apex * 0.93f, k / 4f);
                var next = new Vector3(cx, yy, cz) + way * (HeapAt(reach, apex, yy) + 0.12f);
                BoneParts.Cord(r, last, next, 0.03f);
                last = next;
            }
            BoneParts.EndOn(r, U(seed, i, 7365) < 0.5f ? BoneParts.OldBone : BoneParts.Vertebra, hung - Vector3.up * 0.1f, 0.28f, 0.2f, Quaternion.Euler(0f, turn, 0f));
            BoneParts.Drum(r, BoneParts.OldBone, new Vector3(cx, -0.1f, cz) + way * (lie + reach * 0.2f), 0.42f + 0.12f * U(seed, i, 7367), 0.3f, turn);
        }
    }

    static void Hut(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        var s = b.household.standing;
        bool pair = b.household.use == "pair";
        float each = pair ? b.wide * 0.5f : b.wide, apex = b.eaves - 0.55f;
        for (int k = 0; k < (pair ? 2 : 1); k++)
        {
            float reach = each * 0.5f - 0.18f - (k == 1 ? 0.14f : 0f), cx = each * (k + 0.5f), cz = b.deep - reach - 0.25f, high = apex - (k == 1 ? 0.25f : 0f);
            HutAt(r, cx, cz, reach, high, s, seed + k * 31, 0.62f, 2.12f);
            float front = cz - reach - (pair ? 0.35f : 0.42f), room = Mathf.Max(0.3f, (HeapAt(reach, high, KitRecipe.HeadRoom + 0.08f) - 0.24f) * 0.707f - KitRecipe.Body);
            Porch(r, cx, Mathf.Max(0.15f, front), cz - reach * 0.62f, 0.88f, 2.62f, s, seed + 11 + k, BoneDoors.Stuff.Mat, cz - room);
            BoneParts.InnerFloor(r, cx - reach * 0.7f, cz - reach * 0.7f, cx + reach * 0.7f, cz + reach * 0.7f, BoneParts.Sand);
            r.Room(new Vector3(cx - room, BoneParts.Floor, cz - room), new Vector3(cx + room, 2f, cz + room));
        }
        if (pair) BoneParts.Fronds(r, new Vector3(each * 0.5f + 0.9f, 2.2f, 0.75f), new Vector3(each * 1.5f - 0.9f, 2.15f, 0.75f), 0.8f, seed, s);
        if (pair) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(each * 0.5f + 0.6f, 2.25f, 0.75f), new Vector3(each * 1.5f - 0.6f, 2.2f, 0.75f), Vector3.down * 0.05f, 0.04f, 0.035f, 2, KitPart.Beam);
        r.Block(SolidShape.Cone, BoneParts.Kelp, new Vector3(0.1f, 0f, b.deep - each), new Vector3(b.wide - 0.1f, apex, b.deep));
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

    static void Bay(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        float w = b.wide, d = b.deep, mid = w * 0.5f;
        const int bays = 5;
        foreach (int side in new[] { -1, 1 })
        {
            float row = mid + side * (mid - 2.05f);
            for (int i = 0; i <= bays; i++)
            {
                float z = Mathf.Lerp(0.5f, d - 0.5f, i / (float)bays), high = 3.35f + 0.35f * Mathf.Sin(Mathf.PI * i / bays) + 0.15f * KitNoise.Hash(seed, i + side, 7401);
                BoneParts.Pair(r, row, z, new BoneHump(1.72f, high), i == 0 || i == bays ? 0.13f : 0.105f, 0.7f, seed + i * 5 + side, BoneParts.Rib, footHigh: 0.32f, steps: 6);
            }
            for (int i = 0; i < bays; i++)
            {
                float z0 = Mathf.Lerp(0.5f, d - 0.5f, i / (float)bays) + 0.12f, z1 = Mathf.Lerp(0.5f, d - 0.5f, (i + 1f) / bays) - 0.12f;
                if (i == (side > 0 ? 3 : 1)) continue;
                var hump = new BoneHump(1.72f, 3.4f + 0.2f * (i % 2));
                BoneParts.Roof(r, row, z0, z1, hump, seed + i * 7 + side, Standing.Middle, 0.46f, null, false, 4);
                if (i % 2 == 0)
                    for (int k = 0; k < 4; k++) BoneParts.Slab(r, BoneParts.Dyed, new Vector3(row - side * 1.42f, 1.98f - 0.05f * (k % 2), Mathf.Lerp(z0 + 0.2f, z1 - 0.2f, k / 3f)), new Vector3(0.03f, 0.55f, 0.42f), Quaternion.Euler(0f, 0f, 3f * (k % 2)));
                Stall(r, new Vector3(row - side * 0.45f, 0f, (z0 + z1) * 0.5f), side > 0 ? -90f : 90f, (i * 2 + (side > 0 ? 1 : 0)) % 6, seed + i * 11 + side);
            }
        }
        foreach (int i in new[] { 1, 3 })
        {
            float z = Mathf.Lerp(0.5f, d - 0.5f, i / (float)bays);
            Vector3 a = new(mid - (mid - 2.05f) + 0.1f, 3.9f, z), e = new(mid + (mid - 2.05f) - 0.1f, 3.9f, z);
            Festoon(r, a, e, 0.55f, seed + i, 3);
        }
        BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(mid, -0.05f, d - 0.9f), 0.85f, 0.7f, 20f, true);
        r.Door(mid, w - 8.4f, 3f, 0.4f);
        r.Threshold(new Vector3(mid - 1.6f, BoneParts.Floor, 0f), new Vector3(mid + 1.6f, 2f, 1.4f), 0.4f);
        r.Room(new Vector3(mid - 1.7f, BoneParts.Floor, 1.2f), new Vector3(mid + 1.7f, 2f, d - 2f), false);
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(0.3f, 1.6f, 0.4f), new Vector3(3.8f, 3.5f, d - 0.4f));
        r.Block(SolidShape.Prism, BoneParts.Kelp, new Vector3(w - 3.8f, 1.6f, 0.4f), new Vector3(w - 0.3f, 3.5f, d - 0.4f));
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

    public const int HallPairs = 12;

    public static BoneHump HallHump(int i, float half)
    {
        float t = i / (HallPairs - 1f), swell = Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.2f + 0.7f * t));
        return new BoneHump(half * Mathf.Lerp(0.72f, 1f, swell), Mathf.Lerp(9.6f, 17.2f, swell));
    }

    static void Hall(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        var s = b.household.standing;
        float w = b.wide, d = b.deep, mid = w * 0.5f, first = 2.2f, step = (d - 6f) / (HallPairs - 1);
        for (int i = 0; i < 74; i++)
        {
            float z = Mathf.Lerp(0.6f, d - 0.6f, i / 74f), deep = (d - 1.2f) / 74f;
            BoneParts.Block(r, KitPart.Floor, i % 2 == 0 ? BoneParts.Shingle : BoneParts.OldBone, new Vector3(0.6f, 0f, z), new Vector3(w - 0.6f, BoneParts.Floor - 0.004f * (i % 2), z + deep));
        }
        for (int i = 0; i < 9; i++) BoneParts.Slab(r, i % 3 == 1 ? BoneParts.Rye : BoneParts.Dyed, new Vector3(mid + 0.12f * KitNoise.Hash(seed, i, 7451), 0.035f, 5f + 4.6f * i), new Vector3(2.3f, 0.03f, 3.9f), Quaternion.Euler(0f, 2f * KitNoise.Hash(seed, i, 7453), 0f), KitPart.Floor);
        var crown = new List<Vector3>();
        for (int i = 0; i < HallPairs; i++)
        {
            float z = first + step * i;
            var hump = HallHump(i, mid - 1.1f);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = mid + side * hump.half;
                BoneParts.Drum(r, U(seed, i + side, 7421) < 0.3f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(x, -0.4f, z), 1.9f, 1.5f, 30f * i, true);
                foreach (float o in new[] { -0.36f, 0.36f })
                    BoneParts.Along(r, i % 4 == 2 ? BoneParts.OldRib : BoneParts.Rib, BoneParts.RibLine(mid, z + o * (0.9f + 0.2f * U(seed, i, 7423)) + side * 0.12f, hump, side, 0.95f, o < 0f ? 1.6f + 0.7f * U(seed, i + side, 7425) : 0.9f, 0f, 10), 0.43f, 0.2f);
            }
            crown.Add(new Vector3(mid, hump.rise + 0.42f, z));
        }
        crown.Insert(0, crown[0] + new Vector3(0f, -1.1f, -1.9f));
        var last = crown[crown.Count - 1];
        crown.Add(last + new Vector3(0f, -1.5f, 2.2f));
        int n = 0;
        for (int i = 1; i < crown.Count; i++)
        {
            float l = Vector3.Distance(crown[i - 1], crown[i]);
            int each = Mathf.Max(1, Mathf.RoundToInt(l / 1.12f));
            for (int k = 0; k < each; k++, n++)
            {
                var at = Vector3.Lerp(crown[i - 1], crown[i], (k + 0.5f) / each);
                float size = 1.05f + 0.28f * U(seed, n, 7427);
                r.Begin(KitPart.Footing, BoneParts.Vertebra);
                var lie = Quaternion.LookRotation((crown[i] - crown[i - 1]).normalized, Vector3.up);
                r.near.Add(new KitSolid(SolidShape.Round, U(seed, n, 7429) < 0.25f ? BoneParts.OldBone : BoneParts.Vertebra, r.parts.Count - 1, at, new Vector3(size, size, 1.02f), lie, 44, 0f, BoneForm.AlongZ));
                BoneParts.Bowed(r, BoneParts.Vertebra, at + Vector3.up * 0.3f, at + new Vector3(0f, 1.15f + 0.4f * U(seed, n, 7431), 0.35f), Vector3.zero, 0.17f, 0.07f, 1);
            }
        }
        BoneParts.Canal(r, crown[0], 1.2f, Quaternion.LookRotation((crown[1] - crown[0]).normalized, Vector3.up));
        var far = HallHump(HallPairs - 1, mid - 1.1f);
        float end = first + step * (HallPairs - 1) - 0.9f;
        GreatScreen(r, mid, end, far.Grown(-0.45f), seed);
        for (int i = 1; i < HallPairs - 1; i += 1)
        {
            var hump = HallHump(i, mid - 1.1f);
            float z = first + step * i, high = hump.rise * 0.62f, half = hump.HalfAt(high) - 0.25f;
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid - half, high, z), new Vector3(mid + half, high, z), Vector3.up * 0.7f, 0.17f, 0.14f, 5, KitPart.Beam);
            if (i % 2 == 0)
            {
                foreach (float x in new[] { -0.5f, 0.5f }) BoneParts.Hung(r, new Vector3(mid + x * half, high + 0.5f, z), high - 4.2f);
                continue;
            }
            foreach (float x in new[] { -0.62f, 0f, 0.62f })
                for (int k = 0; k < 3; k++) BoneParts.Slab(r, BoneParts.Dyed, new Vector3(mid + x * half + (k - 1) * 0.3f, high - 0.75f - 0.18f * (k % 2), z + 0.1f), new Vector3(0.28f, 2.6f + 0.35f * (k % 2), 0.04f), Quaternion.Euler(2f * KitNoise.Hash(seed, i * 3 + k, 7433), 0f, 1.5f * (k - 1)));
        }
        foreach (int side in new[] { -1, 1 })
            for (int i = 0; i < HallPairs - 2; i++)
            {
                float z = first + step * (i + 0.5f), half = Mathf.Min(HallHump(i, mid - 1.1f).half, HallHump(i + 1, mid - 1.1f).half);
                if (i % 3 != 1) BoneParts.Wall(r, new Vector3(mid + side * half, 0f, z - step * 0.5f + 1f), new Vector3(mid + side * half, 0f, z + step * 0.5f - 1f), _ => -0.3f, x => 0.62f, 0.55f, 0.52f, seed + i * 9 + side, null, true, 0.3f, false);
                if (i is > 1 and < 9) Bench(r, new Vector3(mid + side * 2.6f, 0f, z), 90f + side * 6f, seed + i, 3f);
                if (i is > 1 and < 9 && half > 6.5f) Bench(r, new Vector3(mid + side * 4.4f, 0f, z + 0.6f), 90f - side * 4f, seed + i, 2.6f);
            }
        float fire = end - 6.5f;
        BoneParts.Drum(r, BoneParts.OldBone, new Vector3(mid, -0.1f, fire), 2.6f, 0.55f, 0f, true);
        BoneParts.Drum(r, BoneParts.Soot, new Vector3(mid, 0.4f, fire), 1.7f, 0.7f);
        for (int i = 0; i < 6; i++) r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(mid + 0.45f * Mathf.Cos(i), 1.3f, fire + 0.45f * Mathf.Sin(i)), new Vector3(0.3f, 0.6f + 0.3f * U(seed, i, 7435), 0.3f), Quaternion.identity);
        foreach (int side in new[] { -1, 1 })
            for (int i = 0; i < 3; i++) BoneParts.Slab(r, BoneParts.Rib, new Vector3(mid + side * (4.4f + 0.05f * i), 1.5f, end - 1.6f - 1.7f * i), new Vector3(0.09f, 1.9f, 1.4f), Quaternion.Euler(0f, 0f, side * -9f));
        for (int i = 0; i < HallPairs; i += 3)
        {
            var hump = HallHump(i, mid - 1.1f);
            BoneParts.Gull(r, new Vector3(mid, hump.rise + 0.9f, first + step * i + 1.1f), 140f + 60f * i, seed + i);
        }
        r.Door(mid, 8f, 6f, first);
        r.Threshold(new Vector3(mid - 1.6f, BoneParts.Floor, first - 1.6f), new Vector3(mid + 1.6f, 2f, first + 1.6f), first);
        r.Room(new Vector3(mid - 1.7f, BoneParts.Floor, first + 1.5f), new Vector3(mid + 1.7f, 2f, fire - 2.2f), false);
        r.Block(SolidShape.Prism, BoneParts.Rib, new Vector3(1f, 0f, first), new Vector3(w - 1f, 17.2f, end + 1f));
    }

    static void GreatScreen(KitRecipe r, float mid, float z, BoneHump h, int seed)
    {
        r.Begin(KitPart.Screen, BoneParts.Baleen);
        int k = 0;
        for (float x = -h.half; x < h.half - 0.1f; k++)
        {
            float wide = 0.42f + 0.22f * U(seed, k, 7441), end = Mathf.Min(h.half, x + wide), top = Mathf.Min(h.HighAt(x), h.HighAt(end)) - 0.7f * U(seed, k, 7443);
            if (top > 0.5f) r.Box(U(seed, k, 7445) < 0.2f ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(mid + x + 0.03f, 0f, z - 0.06f + 0.09f * (k % 2)), new Vector3(mid + end - 0.03f, top, z + 0.04f + 0.09f * (k % 2)));
            x = end;
        }
        r.Begin(KitPart.Panel, BoneParts.Dyed);
        const int strips = 18;
        for (int i = 0; i < strips; i++)
        {
            float x0 = -h.half + 2f * h.half * i / strips, x1 = x0 + 2f * h.half / strips, top = Mathf.Min(h.HighAt(x0), h.HighAt(x1)) - 0.3f;
            if (top > 0.5f) r.Box(BoneParts.Dyed, new Vector3(mid + x0, 0f, z + 0.16f), new Vector3(mid + x1, top, z + 0.21f));
        }
        foreach (float y in new[] { 1.6f, 4.6f, 7.6f })
        {
            float half = h.HalfAt(y) - 0.1f;
            if (half > 0.5f) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(mid - half, y, z - 0.18f), new Vector3(mid + half, y, z - 0.18f), Vector3.up * 0.25f, 0.13f, 0.1f, 5, KitPart.Beam);
        }
    }
}
