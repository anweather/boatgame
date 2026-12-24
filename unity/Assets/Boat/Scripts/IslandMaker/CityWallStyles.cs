using System.Collections.Generic;
using UnityEngine;

// What each theme's landward edge is built as (C52, C55): the bone city's rib wall, the chalk town's bank and ditch, and none.
public static class CityWallStyles
{
    public const string Coastal = "coastal tower", Turret = "turret";
    public static readonly WallStyle Bone = new WallStyle
    {
        kind = WallKind.Wall,
        name = "rib wall",
        gate = "jaw gate",
        pier = "vertebra pier",
        high = BoneWall.RibTop,
        thick = BoneWall.Deep,
        clear = 4f,
        gateHigh = BoneWall.JawRise,
        pierWide = BoneWall.PierWide,
        postEvery = BoneWall.RibEvery,
        tower = BoneWall.TowerName,
        towerHigh = BoneWall.TowerHigh,
        towerWide = BoneWall.TowerWide,
        turret = BoneWall.TurretName,
        turretHigh = BoneWall.TurretHigh,
        turretWide = BoneWall.TurretWide,
        watchtower = BoneWall.WatchtowerName,
        watchHigh = BoneWall.WatchHigh,
        watchWide = BoneWall.WatchWide,
    };
    public static readonly WallStyle Chalk = new WallStyle
    {
        kind = WallKind.Bank,
        name = "bank and ditch",
        gate = "bank gate",
        pier = "flint gate pier",
        high = 2.4f,
        thick = 4f,
        outer = 3f,
        outerDeep = 1.2f,
        clear = 4f,
        gateHigh = 2.8f,
        pierWide = 1.2f,
        tower = Coastal,
        towerHigh = 7.5f,
        towerWide = 4.5f,
        turret = Turret,
        turretHigh = 3.8f,
        turretWide = 4.2f,
    };
    public static readonly WallStyle Open = new WallStyle { kind = WallKind.Open, name = "open" };

    public static WallStyle Of(CityTheme theme) => theme.Rules.wall ?? Open;
}
