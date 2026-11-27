using UnityEngine;

// The bone city's play things (C50, the owner: "a rib swing, vertebra stepping stones"), stood in each residential quarter's play green as the kit's recipes, of the city's own bone and sand and nothing bought: a rib swing (a rib arch on vertebra feet with a flat vertebra hung on two cords from its crown), vertebra stepping stones (seven vertebrae set in the sand in a bow, rising to the middle), a jaw-bone climbing arch (two low jaw arches side by side with rib rungs across them) and a sand ring (a round of beaten bone sand edged by a ring of vertebrae).
public static class BonePlay
{
    const string City = "bone", Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand";
    public const int Stones = 7, RingStones = 12, Rungs = 5;

    public static readonly KitType[] Things =
    {
        KitType.Piece("", "sand ring", 3.6f, 3.6f, SandRing, "a round of beaten bone sand edged by a ring of vertebrae",
            "in the play green", "wrestle or race round it inside the ring; dig and heap the sand with both hands"),
        KitType.Piece("", "rib swing", 2.8f, 1.6f, Swing, "a rib arch on vertebra feet, a flat vertebra hung on two cords from its crown for the seat; sit",
            "in the play green", "sit on the vertebra and swing, both hands on the cords; or push the one who sits"),
        KitType.Piece("", "vertebra stepping stones", 5f, 1.2f, SteppingStones, "seven vertebrae set in the sand in a bow, rising to the middle",
            "in the play green", "jump from bone to bone without touching the sand"),
        KitType.Piece("", "jaw-bone climbing arch", 3.4f, 1.4f, ClimbingArch, "two low jaw arches side by side with rib rungs across them",
            "in the play green", "climb over it hand over hand on the rungs; sit astride its top"),
    };

    public static KitType Thing(string name) => System.Array.Find(Things, t => t.name == name);

    public static KitRecipe Make(string name)
    {
        var t = Thing(name);
        if (t == null) return null;
        var r = new KitRecipe(City, t.name, BuildingRole.Furniture, false, t.frontage, t.depth, 0);
        t.make(r);
        return r;
    }

    static void Swing(KitRecipe r)
    {
        const float z = 0.8f, foot = 0.35f, rise = 2.2f, seatY = 0.5f;
        KitParts.Arch(r, Rib, Vertebra, 0.2f, 2.6f, z, 0.2f, 0f, foot, rise, 0.18f);
        float crown = foot + rise - 0.1f;
        KitParts.Beam(r, CityLooks.Rope, new Vector3(1.15f, crown, z), new Vector3(1.15f, seatY + 0.06f, z), 0.02f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(1.65f, crown, z), new Vector3(1.65f, seatY + 0.06f, z), 0.02f);
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(1.05f, seatY - 0.06f, z - 0.17f), new Vector3(1.75f, seatY + 0.06f, z + 0.17f));
        r.Rest(new Vector3(1.4f, seatY + 0.06f, z), 0f, false);
    }

    static void SteppingStones(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Vertebra);
        for (int i = 0; i < Stones; i++)
        {
            float t = i / (float)(Stones - 1), bow = Mathf.Sin(t * Mathf.PI);
            float high = 0.2f + 0.25f * bow;
            r.Add(SolidShape.Round, Vertebra, new Vector3(0.35f + t * 4.3f, high * 0.5f, 0.3f + 0.6f * bow), new Vector3(0.5f, high, 0.5f), Quaternion.identity);
        }
    }

    static void ClimbingArch(KitRecipe r)
    {
        const float x0 = 0.2f, x1 = 3.2f, rise = 1.5f, near = 0.3f, far = 1.1f;
        KitParts.Arch(r, Rib, null, x0, x1, near, 0.22f, 0f, 0f, rise, 0.22f);
        KitParts.Arch(r, Rib, null, x0, x1, far, 0.22f, 0f, 0f, rise, 0.22f);
        float mid = (x0 + x1) * 0.5f, half = (x1 - x0) * 0.5f;
        for (int i = 1; i <= Rungs; i++)
        {
            float a = Mathf.PI * i / (Rungs + 1);
            float x = mid - half * Mathf.Cos(a), y = rise * Mathf.Sin(a) + 0.12f;
            KitParts.Beam(r, Rib, new Vector3(x, y, near), new Vector3(x, y, far), 0.08f);
        }
        r.Rest(new Vector3(mid, rise + 0.12f, (near + far) * 0.5f), 90f, RestPose.Astride);
    }

    static void SandRing(KitRecipe r)
    {
        var c = new Vector3(1.8f, 0f, 1.8f);
        KitParts.RoundFloor(r, Sand, c, 1.55f, 0.06f);
        r.Begin(KitPart.Footing, Vertebra);
        for (int i = 0; i < RingStones; i++)
        {
            float a = Mathf.PI * 2f * i / RingStones;
            r.Add(SolidShape.Round, Vertebra, c + new Vector3(Mathf.Cos(a) * 1.6f, 0.14f, Mathf.Sin(a) * 1.6f), new Vector3(0.38f, 0.28f, 0.38f), Quaternion.identity);
        }
    }
}
