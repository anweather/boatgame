using System.Collections.Generic;
using UnityEngine;

// The village's huts and the smokehouse: their walls, roofs and what is inside, the rooms, the hearths and lamps, and the daylight in each long house (Village).
public partial class Village
{
    readonly List<HutPlan.Hut> huts = new();

    readonly List<VillageRoom> rooms = new();
    readonly List<(Light light, ParticleSystem flames, float size)> hearths = new();
    readonly List<Light> daylit = new();
    public const float HearthBright = 3.2f, LampBright = 1.4f, HearthSize = 0.28f, LampSize = 0.12f, HearthUp = 0.25f, LampUp = 0.3f;
    public const float DaylightBright = 2.4f, DaylightUp = 1.6f, DaylightReach = 1.15f, DaylightFrom = 6.4f, DaylightTo = 17.6f, DaylightRises = 1.2f;
    public static readonly Color DaylightColour = new(1f, 0.93f, 0.8f);

    public IReadOnlyList<VillageRoom> Rooms => rooms;
    public int HomeHearths => hearths.Count;

    public bool Indoors(Vector3 p)
    {
        foreach (var h in huts)
            if (HutPlan.Inside(h, p)) return true;
        foreach (var r in rooms)
            if (r.Inside(p)) return true;
        return false;
    }

    void HomeFires()
    {
        if (VillageHomes.Laid == null) return;
        foreach (var h in huts) AddHearth(h.middle + Vector3.up * (HutPlan.FloorUp + HearthUp), HearthSize, h.r + 0.4f);
        if (VillageHomes.Laid.Rooms(seed) is not { } laid) return;
        rooms.AddRange(laid);
        foreach (var r in rooms)
        {
            if (r.hearth || r.lamp) AddHearth(r.fire + Vector3.up * (r.hearth ? HearthUp : LampUp), r.hearth ? HearthSize : LampSize, r.Reach);
            AddDaylight(r);
        }
    }

    public const float HearthEmbers = 0.12f, DoorIn = 0.3f, DoorEye = 1f, HutWallIn = 0.04f, RoomsLitWithin = 150f;
    readonly Vector4[] roomAt = new Vector4[IndoorLight.Rooms], roomSize = new Vector4[IndoorLight.Rooms], roomDoor = new Vector4[IndoorLight.Rooms], roomDoorTwo = new Vector4[IndoorLight.Rooms], roomFire = new Vector4[IndoorLight.Rooms], roomLamp = new Vector4[IndoorLight.Rooms];
    int roomsLit;
    bool roomsShown;

    void Roomed()
    {
        foreach (var shown in GetComponentsInChildren<Renderer>(true)) shown.renderingLayerMask |= IndoorLight.Roomed;
        foreach (var h in huts)
        {
            if (roomsLit >= IndoorLight.Rooms) break;
            float floor = h.middle.y + HutPlan.FloorUp;
            var inward = (h.middle - h.Door).normalized;
            var door = h.Door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(h.middle.x, floor, h.middle.z, 1f);
            roomSize[roomsLit] = new Vector4(h.r - HutWallIn, h.peak + 0.5f, -1f, 0f);
            roomDoor[roomsLit] = new Vector4(door.x, floor + DoorEye, door.z, h.wall - HutPlan.FloorUp);
            roomFire[roomsLit] = new Vector4(h.middle.x, floor + HearthUp, h.middle.z, HearthEmbers);
            roomsLit++;
        }
        foreach (var r in rooms)
        {
            if (roomsLit >= IndoorLight.Rooms) break;
            float a = r.turn * Mathf.Deg2Rad;
            var inward = new Vector3(r.floor.x - r.door.x, 0f, r.floor.z - r.door.z).normalized;
            var door = r.door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(r.floor.x, r.floor.y, r.floor.z, Mathf.Cos(a));
            roomSize[roomsLit] = new Vector4(r.halfWide + HutWallIn, r.high + 0.5f, r.halfDeep + HutWallIn, -Mathf.Sin(a));
            roomDoor[roomsLit] = new Vector4(door.x, r.floor.y + DoorEye, door.z, r.wall);
            roomFire[roomsLit] = r.hearth ? new Vector4(r.fire.x, r.fire.y + HearthUp, r.fire.z, HearthEmbers) : Vector4.zero;
            roomsLit++;
        }
    }

    void LightRooms(Vector3 eye)
    {
        if (roomsLit == 0) return;
        bool near = (eye - Fire).sqrMagnitude < RoomsLitWithin * RoomsLitWithin;
        if (near) IndoorLight.Lit(roomAt, roomSize, roomDoor, roomDoorTwo, roomFire, roomLamp, roomsLit);
        else if (roomsShown) IndoorLight.None();
        roomsShown = near;
    }

    void AddDaylight(VillageRoom r)
    {
        var go = new GameObject("Daylight in");
        go.transform.SetParent(transform, false);
        go.transform.position = r.floor + Vector3.up * Mathf.Min(r.high * 0.6f, DaylightUp);
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = DaylightColour;
        light.range = Mathf.Max(r.halfWide, r.halfDeep) * DaylightReach;
        light.shadows = LightShadows.None;
        daylit.Add(light);
    }

    void AddHearth(Vector3 at, float size, float reach)
    {
        var (light, flames) = Flames("Hearth", at, size);
        light.range = reach;
        hearths.Add((light, flames, size));
    }

    public IReadOnlyList<HutPlan.Hut> Huts => huts;

    public HutPlan.Hut? Smokehouse { get; private set; }

    public const float SmokehousePuffs = 2.4f;

    void BuildSmokehouse(HutPlan.Hut h)
    {
        var house = new GameObject("Smokehouse").transform;
        house.SetParent(transform, false);
        house.position = h.middle;
        Wall(house, h);
        var floor = BuildingKit.Floor(house, h.middle, h.r - 0.02f, HutPlan.FloorUp, look: KitLook.Earth);
        floor.gameObject.AddComponent<MeshCollider>().convex = true;
        BuildingKit.Pitch(house, h.middle + Vector3.up * h.eaves, new Vector3(h.RoofReach, h.roofHigh, h.RoofReach), Quaternion.Euler(0f, 17f, 0f), true);
        if (Block(BuildingKit.Of(KitLook.Mat)) is { } walls) VillageLevels.Hut(walls, h);
        var floorAt = h.middle + Vector3.up * HutPlan.FloorUp;
        BuildingKit.Footing(house, floorAt + Vector3.up * 0.04f, 0.45f, 7, seed * 13 + 5, size: 0.7f);
        var across = Quaternion.Euler(0f, h.doorTo + 90f, 0f) * Vector3.forward;
        var along = Quaternion.Euler(0f, h.doorTo, 0f) * Vector3.forward;
        float rackHigh = h.wall - 0.35f, rackHalf = h.r - 0.25f;
        for (int k = -1; k <= 1; k++)
        {
            var mid = floorAt + Vector3.up * (rackHigh - HutPlan.FloorUp) + along * (k * 0.55f);
            BuildingKit.Beam(house, mid - across * rackHalf, mid + across * rackHalf, 0.05f, name: "Smoking rack");
            for (int f = 0; f < 5; f++)
            {
                var hang = mid + across * ((f - 2f) * 0.32f + k * 0.08f);
                BuildingKit.Beam(house, hang, hang + Vector3.down * 0.16f, 0.012f, look: KitLook.Rope, name: "Hanging line");
                var fish = BuildingKit.Plank(house, hang + Vector3.down * 0.36f, Quaternion.LookRotation(across, Vector3.up) * Quaternion.Euler(0f, 0f, 90f), 0.4f, 0.11f, 0.03f, (k + 1) * 5 + f);
                fish.name = "Fish smoking";
            }
        }
        AddHearth(floorAt + Vector3.up * HearthUp, HearthSize * 0.6f, h.r + 0.6f);
        Smoke("Smokehouse smoke", h.middle + Vector3.up * (h.peak - 0.2f), SmokehousePuffs, 17);
        Debug.Log($"VILLAGE the smokehouse at {h.middle.x:0.0}, {h.middle.z:0.0}, {h.Across:0.0} m across");
    }

    void Hut(HutPlan.Hut h, int i)
    {
        huts.Add(h);
        var hut = new GameObject("Hut").transform;
        hut.SetParent(transform, false);
        hut.position = h.middle;
        Wall(hut, h);
        var floor = BuildingKit.Floor(hut, h.middle, h.r - 0.02f, HutPlan.FloorUp, look: KitLook.Earth);
        var underfoot = floor.gameObject.AddComponent<MeshCollider>();
        underfoot.convex = true;
        BuildingKit.Pitch(hut, h.middle + Vector3.up * h.eaves, new Vector3(h.RoofReach, h.roofHigh, h.RoofReach), Quaternion.Euler(0f, i * 37f, 0f), true);
        if (Block(BuildingKit.Of(KitLook.Mat)) is { } walls) VillageLevels.Hut(walls, h);
        Inside(hut, h, i);
    }

    static float RoofAt(HutPlan.Hut h, float from)
    {
        float f = 1f - from / h.RoofReach;
        return h.middle.y + h.eaves + h.roofHigh * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
    }

    static void Wall(Transform hut, HutPlan.Hut h)
    {
        var at = h.middle;
        int n = HutPlan.Panels(h.r);
        float step = 360f / n, half = step * 0.5f * Mathf.Deg2Rad;
        float chord = 2f * h.r * Mathf.Sin(half), inset = h.r * Mathf.Cos(half);
        for (int k = 0; k < n; k++)
        {
            var turn = Quaternion.Euler(0f, h.doorTo + k * step, 0f);
            var middle = at + turn * Vector3.forward * inset;
            if (k == 0)
            {
                var doorway = new GameObject("Doorway").transform;
                doorway.SetParent(hut, false);
                doorway.SetPositionAndRotation(middle, turn);
                BuildingKit.Beam(hut, middle + turn * new Vector3(-chord * 0.5f - 0.05f, HutPlan.DoorHigh, 0f), middle + turn * new Vector3(chord * 0.5f + 0.05f, HutPlan.DoorHigh, 0f), 0.09f, name: "Lintel");
                BuildingKit.Panel(hut, middle + Vector3.up * ((HutPlan.DoorHigh + h.wall) * 0.5f), new Vector3(chord + 0.06f, h.wall - HutPlan.DoorHigh, 0.08f), turn);
                float rise = HutPlan.FloorUp + 0.02f, run = 0.9f;
                var ramp = BuildingKit.Plank(hut, middle + turn * new Vector3(0f, rise * 0.5f - 0.04f, run * 0.5f - 0.12f), turn * Quaternion.Euler(0f, 90f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg), run + 0.1f, chord - 0.1f, 0.04f, 3);
                ramp.name = "Threshold";
                ramp.gameObject.AddComponent<BoxCollider>();
            }
            else BuildingKit.Panel(hut, middle + Vector3.up * (h.wall * 0.5f), new Vector3(chord + 0.06f, h.wall, 0.08f), turn).gameObject.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, HutPlan.WallSolid / 0.08f);
            if (k % 2 == 0 || k == n - 1)
            {
                var foot = at + Quaternion.Euler(0f, h.doorTo + k * step + step * 0.5f, 0f) * Vector3.forward * (h.r + 0.1f);
                BuildingKit.Post(hut, foot + Vector3.down * 0.2f, foot + Vector3.up * (h.wall + 0.05f), 0.11f).gameObject.AddComponent<CapsuleCollider>();
                BuildingKit.Lashing(hut, foot + Vector3.up * (h.wall - 0.15f), Vector3.up, 0.11f);
            }
        }
    }

    void Inside(Transform hut, HutPlan.Hut h, int i)
    {
        var at = h.middle;
        float floor = at.y + HutPlan.FloorUp;
        const int rafters = 8;
        var hung = new Vector3[rafters];
        for (int k = 0; k < rafters; k++)
        {
            var way = Quaternion.Euler(0f, h.doorTo + (k + 0.5f) * 360f / rafters, 0f) * Vector3.forward;
            float mid = h.RoofReach * 0.5f;
            var foot = at + way * (h.r - 0.08f);
            foot.y = RoofAt(h, h.r - 0.08f) - 0.1f;
            var knee = at + way * mid;
            knee.y = RoofAt(h, mid) - 0.12f;
            var top = at + way * 0.15f;
            top.y = RoofAt(h, 0.15f) - 0.15f;
            BuildingKit.Beam(hut, foot, knee, 0.09f, name: "Rafter");
            BuildingKit.Beam(hut, knee, top, 0.08f, name: "Rafter");
            BuildingKit.Lashing(hut, knee, knee - foot, 0.09f);
            hung[k] = Vector3.Lerp(foot, knee, 0.5f);
        }
        BuildingKit.Footing(hut, new Vector3(at.x, floor + 0.04f, at.z), 0.45f, 7, seed * 17 + i, size: 0.8f);
        for (int m = 0; h.beds == null && m < VillageLayout.BedsAHut; m++)
        {
            float a = VillageLayout.BedAngle(seed, h.doorTo, i, m);
            var place = VillageLayout.BedMiddle(h, a);
            place.y = floor + VillageLayout.BedUp;
            BuildingKit.Panel(hut, place, new Vector3(VillageLayout.BedLong, VillageLayout.BedThick, VillageLayout.BedWide), Quaternion.Euler(0f, a + 90f, 0f));
        }
        var netAt = hung[(i + 2) % rafters];
        var outward = netAt - new Vector3(at.x, netAt.y, at.z);
        var along = Vector3.Cross(Vector3.up, outward).normalized;
        var stick = netAt + Vector3.down * 0.3f;
        BuildingKit.Beam(hut, netAt, stick, 0.012f, look: KitLook.Rope, name: "Net's cord");
        BuildingKit.Beam(hut, stick - along * 0.5f, stick + along * 0.5f, 0.035f, name: "Net's stick");
        for (int k = 0; k <= 6; k++)
        {
            var from = stick + along * (-0.42f + k * 0.14f);
            float sag = 0.06f * Mathf.Sin(k / 6f * Mathf.PI);
            BuildingKit.Beam(hut, from, from + Vector3.down * (0.75f + sag), 0.01f, look: KitLook.Rope, name: "Net");
        }
        for (int k = 1; k <= 5; k++)
        {
            var row = stick + Vector3.down * (k * 0.14f);
            BuildingKit.Beam(hut, row - along * 0.42f, row + along * 0.42f, 0.01f, look: KitLook.Rope, name: "Net");
        }
        var flaxAt = hung[(i + 5) % rafters];
        var tie = flaxAt + Vector3.down * 0.12f;
        BuildingKit.Beam(hut, flaxAt, tie, 0.012f, look: KitLook.Rope, name: "Flax's cord");
        BuildingKit.Lashing(hut, tie + Vector3.down * 0.06f, Vector3.up, 0.08f);
        for (int k = 0; k < 9; k++)
        {
            float turn = k * 40f + i * 13f, spread = 0.04f + 0.05f * Hash(i * 11 + k + 200), length = 0.65f + 0.2f * Hash(i * 11 + k + 220);
            var lean = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * spread;
            BuildingKit.Beam(hut, tie, tie + lean * 2f + Vector3.down * length, 0.028f, look: KitLook.Flax, name: "Flax leaf");
        }
    }
}
