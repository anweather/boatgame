using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's church (FjordTownKit).
public static class FjordChurchKit
{
    const string Trim = CityLooks.WhiteBoard;

    static void Tall(KitRecipe r, TimberFace f, TimberHole p)
    {
        TimberParts.Window(r, f, p, Trim, 2, 5);
        r.Add(SolidShape.Prism, Trim, f.At(p.Middle, p.Top + 0.38f, -0.04f), new Vector3(p.wide + 0.46f, 0.5f, 0.09f), f.turn);
    }

    internal static void ChurchOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, t = TimberParts.Thick, door = wide * 0.5f, lift = 0.4f, top = lift + FjordTownKit.FloorTop, eaves = h.eaves, side = FjordTownKit.ChurchTowerWide, chancelDeep = deep * 0.23f, inset = 1.45f;
        string wall = h.wall;
        int seed = h.seed;
        r.floor = top;
        float z0 = side - 0.1f, z1 = deep - chancelDeep;
        var nave = TimberFace.Round(0f, z0, wide, z1);
        var chancel = TimberFace.Round(inset, z1 - 0.1f, wide - inset, deep);
        FjordTownKit.Footing(r, nave, down, lift);
        FjordTownKit.Footing(r, chancel, down, lift);

        var way = new TimberHole(door, top, 1.5f, 2.35f);
        Nave(r, h, door, lift, top, nave, way);
        float low = eaves * 0.78f, lowRise = (wide - 2f * inset) * 0.5f * h.rise / (wide * 0.5f);
        Chancel(r, h, lift, chancel, low, lowRise);
        TimberParts.Roof(r, h.roof, Trim, 0f, z0, wide, z1, eaves, h.rise, true, seed);
        TimberParts.Roof(r, h.roof, Trim, inset, z1, wide - inset, deep, low, lowRise, true, seed + 1, 0f);

        float s = side * 0.5f, ridge = eaves + h.rise, to = FjordTownKit.ChurchBelfryTop, bells = to - 4.6f;
        var arch = new TimberHole(s, top, 1.6f, 2.35f);
        BellTower(r, h, down, door, lift, side, s, to, bells, arch);
        float tip = Spire(r, h, door, side, s, to);

        FjordTownKit.Steps(r, door, arch.wide, -0.05f, top, down, ground);
        FjordTownKit.Floored(r, t, z0 + t, wide - t, z1 - t, top);
        FjordTownKit.Floored(r, door - s + t, t, door + s - t, z0 + t, top);
        FjordTownKit.Ceiled(r, door - s + t, t, door + s - t, z0 + t, lift + 3.4f);
        FjordTownKit.Floored(r, inset + t, z1 - t, wide - inset - t, deep - t, top);
        FjordTownKit.Entered(r, 0f, z0, wide, z1, door, arch.wide - 0.2f, way.high, z0, top);
        r.thresholds.Clear();
        r.Threshold(new Vector3(door - 0.65f, top, 0f), new Vector3(door + 0.65f, top + way.high - 0.08f, r.rooms[0].lo.z), 0f);
        TimberParts.Hang(r, CityLooks.OchreBoard, door, z0 + t + 0.01f + TimberParts.LeafThick, way.wide, way.high, top, z0, 1, true);
        TimberParts.Cased(r, nave[0], way, Trim, false);
        r.Block(SolidShape.Box, wall, new Vector3(0f, 0f, z0), new Vector3(wide, eaves, z1));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(-0.3f, eaves, z0 - 0.3f), new Vector3(wide + 0.3f, ridge, z1 + 0.3f));
        r.Block(SolidShape.Box, wall, new Vector3(inset, 0f, z1), new Vector3(wide - inset, low, deep));
        FjordTownKit.FarRoof(r, h.roof, new Vector3(inset, low, z1), new Vector3(wide - inset, low + lowRise, deep + 0.3f));
        r.Block(SolidShape.Box, wall, new Vector3(door - s, 0f, 0f), new Vector3(door + s, to, side));
        r.Block(SolidShape.Pyramid, h.roof, new Vector3(door - s, to, 0f), new Vector3(door + s, tip, side));
    }

    static void Nave(KitRecipe r, SettlementBuilding h, float door, float lift, float top, TimberFace[] nave, TimberHole way)
    {
        float wide = h.wide, eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        for (int k = 0; k < 4; k++)
        {
            var f = nave[k];
            var panes = new List<TimberHole>();
            if (k % 2 == 1) for (int i = 0; i < 3; i++) panes.Add(new TimberHole(f.length * (i + 0.5f) / 3f, lift + 1.35f, 1.15f, 2.75f));
            if (k == 0) foreach (float x in new[] { 1.7f, wide - 1.7f }) panes.Add(new TimberHole(x, lift + 1.6f, 0.85f, 1.9f));
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, lift, eaves, k % 2 == 0 ? h.rise : 0f, k == 0 ? panes.Append(way).ToList() : k == 2 ? new List<TimberHole> { new(door, top, 3.2f, 3.6f) } : panes, seed + 3 + k);
            foreach (var p in panes) Tall(r, f, p);
            if (k != 2) TimberParts.Band(r, f, Trim, lift - 0.04f, 0.2f, 0.09f, 0.06f, k == 0 ? way : null);
            TimberParts.Band(r, f, Trim, eaves - 0.12f, 0.2f);
        }
        TimberParts.Corners(r, nave, Trim, lift, eaves);
    }

    static void Chancel(KitRecipe r, SettlementBuilding h, float lift, TimberFace[] chancel, float low, float lowRise)
    {
        string wall = h.wall;
        int seed = h.seed;
        for (int k = 1; k < 4; k++)
        {
            var f = chancel[k];
            var panes = new List<TimberHole> { new(f.length * 0.5f, lift + 1.35f, 1.05f, 2.2f) };
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, lift, low, k == 2 ? lowRise : 0f, panes, seed + 9 + k);
            foreach (var p in panes) Tall(r, f, p);
            TimberParts.Band(r, f, Trim, lift - 0.04f, 0.2f, 0.09f);
            TimberParts.Band(r, f, Trim, low - 0.12f, 0.2f);
        }
        TimberParts.Corners(r, new[] { chancel[1], chancel[2], chancel[3] }, Trim, lift, low);
    }

    static void BellTower(KitRecipe r, SettlementBuilding h, float down, float door, float lift, float side, float s, float to, float bells, TimberHole arch)
    {
        float eaves = h.eaves;
        string wall = h.wall;
        int seed = h.seed;
        var tower = TimberFace.Round(door - s, 0f, door + s, side);
        FjordTownKit.Footing(r, tower, down, lift);
        for (int k = 0; k < 4; k++)
        {
            var f = tower[k];
            var louvre = new TimberHole(s, bells + 0.95f, 1.7f, 2.35f);
            var panes = new List<TimberHole>();
            if (k == 0) panes.Add(new TimberHole(s, lift + 4f, 0.95f, 1.8f));
            if (k % 2 == 1) panes.Add(new TimberHole(s, lift + 1.35f, 0.85f, 1.9f));
            if (k != 2) panes.Add(new TimberHole(s, lift + 9.6f, 0.8f, 1.5f));
            float foot = k == 2 ? eaves - 0.2f : lift;
            var cut = panes.Append(louvre);
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, foot, to, 0f, (k == 0 ? cut.Append(arch) : cut).ToList(), seed + 30 + k);
            foreach (var p in panes) Tall(r, f, p);
            r.Begin(KitPart.Tower, Trim);
            f.Box(r, CityLooks.Opening, louvre.x, louvre.Right, louvre.y, louvre.Top, 0.09f, 0.11f);
            for (int j = 0; j < 11; j++) f.Box(r, CityLooks.OldLimewash, louvre.x, louvre.Right, louvre.y + j * 0.213f, louvre.y + j * 0.213f + 0.17f, 0f, 0.03f, 35f);
            TimberParts.Cased(r, f, louvre, Trim, true);
            if (k != 2) TimberParts.Band(r, f, Trim, lift - 0.04f, 0.2f, 0.09f, 0.06f, k == 0 ? arch : null);
            if (k != 2) TimberParts.Band(r, f, Trim, eaves - 0.12f, 0.22f, 0.1f, 0.09f);
            TimberParts.Band(r, f, Trim, bells, 0.24f, 0.13f, 0.11f);
            TimberParts.Band(r, f, Trim, to - 0.24f, 0.32f, 0.2f, 0.18f);
        }
        TimberParts.Corners(r, tower, Trim, lift, to);
        TimberParts.Cased(r, tower[0], arch, Trim, false);
    }

    static float Spire(KitRecipe r, SettlementBuilding h, float door, float side, float s, float to)
    {
        r.Begin(KitPart.Tower, h.roof);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + 1.05f, s), new Vector3(side + 1.1f, 2.2f, side + 1.1f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + FjordTownKit.ChurchSpire * 0.5f, s), new Vector3(side * 0.74f, FjordTownKit.ChurchSpire, side * 0.74f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + FjordTownKit.ChurchSpire * 0.5f, s), new Vector3(side * 0.74f, FjordTownKit.ChurchSpire, side * 0.74f), Quaternion.Euler(0f, 45f, 0f));
        float tip = to + FjordTownKit.ChurchSpire;
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(door, tip - 0.4f, s), new Vector3(door, tip + 1.7f, s), 0.1f);
        r.Begin(KitPart.Beam, CityLooks.OchreBoard);
        r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(door, tip + 0.15f, s), new Vector3(0.5f, 0.44f, 0.5f), Quaternion.identity);
        r.Box(CityLooks.Tarred, new Vector3(door - 0.5f, tip + 1.05f, s - 0.05f), new Vector3(door + 0.5f, tip + 1.15f, s + 0.05f));
        return tip;
    }
}
