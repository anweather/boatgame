using System.Collections.Generic;
using UnityEngine;

// A city's rooms lit from within (C64): every room near the eye that it is in or sees into, nearest first, at most LitRooms, its hearth and lamp burning as its first doorway's state says (Burning: by day embers, after dark high with its lamp lit, low when asleep, banked in an empty house), handed to the shaders by IndoorLight, a flame at each; the nearest of them as dark as they are (HousesDark).
public sealed class CityRoomsLit
{
    const int LitRooms = IndoorLight.Rooms;
    public const float FireEvening = 2.4f, FireAsleep = 1.2f, LampNight = 3.6f;
    const float LitReach = 32f, FireDay = 0.9f, FireBanked = 0.25f, LampLow = 0.9f, FireFlameFrom = 1f, FireFlame = 1.5f;

    readonly CityIndoors indoors;
    readonly CityRoomsFurnished rooms;
    readonly HousesDark dark;
    readonly Transform parent;
    readonly Material glow;
    readonly System.Func<int, KitRoom, bool> openAt;
    readonly System.Func<int, float, (float fire, float lamp)> burning;
    readonly Vector4[] litAt = new Vector4[LitRooms], litSize = new Vector4[LitRooms], litDoor = new Vector4[LitRooms], litDoorTwo = new Vector4[LitRooms], litFire = new Vector4[LitRooms], litLamp = new Vector4[LitRooms];
    readonly List<(float far, CityRoomsFurnished.Shown room)> lighting = new();
    readonly GameObject[] fireFlames = new GameObject[LitRooms], lampFlames = new GameObject[LitRooms];

    public CityRoomsLit(CityIndoors indoors, CityRoomsFurnished rooms, Transform parent, Material glow, System.Func<int, KitRoom, bool> openAt, System.Func<int, float, (float fire, float lamp)> burning)
    {
        (this.indoors, this.rooms, this.parent, this.glow) = (indoors, rooms, parent, glow);
        (this.openAt, this.burning) = (openAt, burning);
        dark = new HousesDark(indoors, openAt);
    }

    public static (float fire, float lamp) Burning(CityNight night, DoorNow under, bool known, float hour, bool emptyInn = false)
    {
        if (!known) return (FireDay, 0f);
        if (emptyInn) return (FireBanked, night.LampsLit(hour) ? LampLow : 0f);
        if (under.Locked && under.sign == LockSign.Bar) return (FireBanked, 0f);
        if (!night.LampsLit(hour)) return (FireDay, 0f);
        return under.Locked ? (FireAsleep, 0f) : (FireEvening, LampNight);
    }

    public void Gone() => dark.None();

    public void Light(Vector3 eye, float hour, Vector3 city)
    {
        lighting.Clear();
        foreach (var r in rooms.rooms)
        {
            if (r.size.x <= 0f) continue;
            float far = (r.at - eye).magnitude;
            if (far > LitReach) continue;
            var k = indoors.kits[r.kit];
            var eyeL = k.Local(eye);
            bool inside = CityIndoors.InsideOf(k.recipe, eyeL);
            bool seen = inside || r.any;
            if (!seen)
                foreach (var t in k.recipe.thresholds)
                    if (eyeL.z < t.Face && openAt(r.kit, t))
                    {
                        seen = true;
                        break;
                    }
            if (seen) lighting.Add((inside ? -1f : far, r));
        }
        lighting.Sort((a, b) => a.far.CompareTo(b.far));
        dark.Near(eye, rooms.rooms, city);
        int n = Mathf.Min(LitRooms, lighting.Count);
        for (int i = 0; i < LitRooms; i++)
        {
            bool on = i < n;
            var r = on ? lighting[i].room : null;
            float fire = 0f, lamp = 0f;
            if (on)
            {
                (fire, lamp) = burning(r.doorway, hour);
                if (!r.hasFire) fire = 0f;
                if (!r.hasLamp) lamp = 0f;
            }
            litAt[i] = on ? r.box : Vector4.zero;
            litSize[i] = on ? r.size : Vector4.zero;
            litDoor[i] = on ? r.door : Vector4.zero;
            litDoorTwo[i] = on ? r.doorTwo : Vector4.zero;
            litFire[i] = on ? new Vector4(r.fire.x, r.fire.y, r.fire.z, fire) : Vector4.zero;
            litLamp[i] = on ? new Vector4(r.lamp.x, r.lamp.y, r.lamp.z, lamp) : Vector4.zero;
            Flame(fireFlames, i, fire >= FireFlameFrom, litFire[i], FireFlame);
            Flame(lampFlames, i, lamp > 0f, litLamp[i], 1f);
        }
        IndoorLight.Lit(litAt, litSize, litDoor, litDoorTwo, litFire, litLamp, n);
    }

    void Flame(GameObject[] pool, int i, bool on, Vector4 at, float size)
    {
        if (!on)
        {
            if (pool[i] != null && pool[i].activeSelf) pool[i].SetActive(false);
            return;
        }
        if (pool[i] == null)
        {
            pool[i] = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pool[i].name = "Flame indoors";
            Object.Destroy(pool[i].GetComponent<Collider>());
            var fr = pool[i].GetComponent<MeshRenderer>();
            fr.sharedMaterial = glow;
            fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pool[i].transform.SetParent(parent, false);
        }
        pool[i].transform.position = new Vector3(at.x, at.y, at.z);
        pool[i].transform.localScale = new Vector3(CityLamps.FlameSize * size, CityLamps.FlameSize * 1.6f * size, CityLamps.FlameSize * size);
        if (!pool[i].activeSelf) pool[i].SetActive(true);
    }
}
