using UnityEngine;

// The starting village's huts and shore as chosen by hand on the starting island's ground (C149), in the village's own frame: u across (toward the canoe yard's side), v toward the sea, from the fire; the walk-in hut is the game's own and keeps its place; the fishers' long houses stand on stilts on the slope down to the bay, the boatwright's by the canoe yard with the canoe shed below it, the weaver's by the loom's shelter, the old folk's on the rise behind on a cut stone platform. A layout (HomeVillageLayout) is a village's huts, shore and pieces as one, so the same maker lays the starting village, the near village (NearVillage) and the new village (NewVillage), whose layout is found on the ground it is handed: a trail then says how a way goes over ground too steep for a straight one, every woven house stands on stilts and no way crosses another home's pad.
public readonly struct HomeHutPlace
{
    public readonly string name;
    public readonly HomeForm form;
    public readonly HomeWalls walls;
    public readonly float u, v, wide, deep, turn;
    public readonly HomeTrade trade;
    public readonly int grown, old, children;
    public readonly string who;

    public HomeHutPlace(string name, HomeForm form, HomeWalls walls, float u, float v, float wide, float deep, float turn, HomeTrade trade, int grown, int old, int children, string who)
    {
        this.name = name;
        this.form = form;
        this.walls = walls;
        this.u = u;
        this.v = v;
        this.wide = wide;
        this.deep = deep;
        this.turn = turn;
        this.trade = trade;
        this.grown = grown;
        this.old = old;
        this.children = children;
        this.who = who;
    }
}

public readonly struct HomeShorePlace
{
    public readonly HomeShoreKind kind;
    public readonly string name;
    public readonly float u, v, lng;
    public readonly int hut;
    public readonly bool upturned, alongShore;

    public HomeShorePlace(HomeShoreKind kind, string name, float u, float v, float lng, int hut, bool upturned = false, bool alongShore = false)
    {
        this.kind = kind;
        this.name = name;
        this.u = u;
        this.v = v;
        this.lng = lng;
        this.hut = hut;
        this.upturned = upturned;
        this.alongShore = alongShore;
    }
}

public sealed class HomeVillageLayout
{
    public readonly HomeHutPlace[] huts;
    public readonly HomeShorePlace[] shore;
    public readonly int kept, boatwright, shed;
    public readonly bool bay, handed, made;
    public readonly System.Func<Vector2, Vector2, Vector2[]> trail;
    public readonly System.Func<HomePieceKind, bool> ledTo;
    public readonly System.Func<HomeVillageSite, System.Collections.Generic.List<HomePiece>> pieces;

    public HomeVillageLayout(HomeHutPlace[] huts, HomeShorePlace[] shore, System.Func<HomeVillageSite, System.Collections.Generic.List<HomePiece>> pieces, int kept = -1, int boatwright = -1, int shed = -1, bool bay = false, System.Func<HomePieceKind, bool> ledTo = null, System.Func<Vector2, Vector2, Vector2[]> trail = null, bool made = false)
    {
        this.huts = huts;
        this.shore = shore;
        this.pieces = pieces;
        this.kept = kept;
        this.boatwright = boatwright;
        this.shed = shed;
        this.bay = bay;
        this.made = made;
        this.trail = trail;
        handed = trail != null;
        this.ledTo = ledTo ?? HomeVillage.WorkPlace;
    }

    public static readonly HomeVillageLayout Home = new(HomeVillageData.Huts, HomeVillageData.Shore, site => site.Pieces(), HomeVillageData.Kept, HomeVillageData.Boatwright, HomeVillageData.Shed, true);

    public static readonly HomeVillageLayout Made = new(HomeVillageData.MadeHuts, HomeVillageData.Shore, site => site.Pieces(), HomeVillageData.Kept, HomeVillageData.Boatwright, HomeVillageData.Shed, true, made: true);
}

public static class HomeVillageData
{
    public const int Kept = 0, Weaver = 1, NetMender = 2, FisherFamily = 3, FisherPair = 4, Boatwright = 5, Shed = 6, Elders = 7, ReefFamily = 8;

    public static readonly HomeHutPlace[] Huts =
    {
        new("the walk-in hut", HomeForm.Round, HomeWalls.Reed, 0f, 0f, 0f, 0f, 0f, HomeTrade.Grower, 2, 1, 2, "a grower's family and a grandmother"),
        new("the weaver's hut", HomeForm.Round, HomeWalls.Reed, -7.5f, -14.5f, 6.2f, 6.2f, 0f, HomeTrade.Weaver, 1, 1, 0, "a weaver and her mother"),
        new("the net-mender's hut", HomeForm.Round, HomeWalls.Reed, -15f, 1.5f, 5.2f, 5.2f, 0f, HomeTrade.NetMender, 0, 1, 0, "an old net-mender alone"),
        new("the fishers' long house", HomeForm.Long, HomeWalls.Woven, -22f, 4f, 6.6f, 4.2f, 0f, HomeTrade.Fisher, 2, 0, 3, "a fisher's family"),
        new("the young fishers' house", HomeForm.Long, HomeWalls.Woven, -10f, 14.5f, 6f, 4f, 0f, HomeTrade.Fisher, 2, 0, 0, "two young fishers"),
        new("the boatwright's house", HomeForm.Long, HomeWalls.Woven, 19.5f, 26.5f, 6.2f, 4.2f, 0f, HomeTrade.Boatwright, 2, 0, 1, "the boatwright's family"),
        new("the canoe shed", HomeForm.Shed, HomeWalls.Open, 24.5f, 37f, 3.6f, 8.6f, 0f, HomeTrade.Boatwright, 0, 0, 0, "the boatwright's"),
        new("the old folk's hut", HomeForm.Round, HomeWalls.Reed, 13.5f, -24.5f, 6f, 6f, 0f, HomeTrade.Elders, 0, 2, 0, "an old couple"),
        new("the reef fishers' hut", HomeForm.Round, HomeWalls.Reed, 15f, 4.5f, 6.4f, 6.4f, 0f, HomeTrade.Fisher, 2, 0, 2, "a family who fish the reef on foot"),
    };

    public static readonly HomeHutPlace[] MadeHuts =
    {
        new("the walk-in hut", HomeForm.Round, HomeWalls.Reed, 0f, 0f, 0f, 0f, 0f, HomeTrade.Grower, 2, 1, 2, "a grower's family and a grandmother"),
        new("the weaver's hut", HomeForm.Round, HomeWalls.Reed, 7.9f, 14.2f, 6.2f, 6.2f, 0f, HomeTrade.Weaver, 1, 1, 0, "a weaver and her mother"),
        new("the net-mender's hut", HomeForm.Round, HomeWalls.Reed, -15f, 1.5f, 5.2f, 5.2f, 0f, HomeTrade.NetMender, 0, 1, 0, "an old net-mender alone"),
        new("the fishers' long house", HomeForm.Long, HomeWalls.Woven, -22.8f, 2.2f, 9f, 4.2f, 0f, HomeTrade.Fisher, 2, 0, 3, "a fisher's family"),
        new("the young fishers' house", HomeForm.Long, HomeWalls.Woven, -9.2f, 15f, 8f, 4.2f, 0f, HomeTrade.Fisher, 2, 0, 0, "two young fishers"),
        new("the boatwright's house", HomeForm.Long, HomeWalls.Woven, 19.5f, 26.5f, 8f, 4.2f, 0f, HomeTrade.Boatwright, 2, 0, 1, "the boatwright's family"),
        new("the canoe shed", HomeForm.Shed, HomeWalls.Open, 24.5f, 37f, 3.6f, 8.6f, 0f, HomeTrade.Boatwright, 0, 0, 0, "the boatwright's"),
        new("the old folk's hut", HomeForm.Round, HomeWalls.Reed, 13.5f, -24.5f, 6f, 6f, 0f, HomeTrade.Elders, 0, 2, 0, "an old couple"),
        new("the reef fishers' hut", HomeForm.Round, HomeWalls.Reed, 15f, 4.5f, 6.4f, 6.4f, 0f, HomeTrade.Fisher, 2, 0, 2, "a family who fish the reef on foot"),
    };

    public static readonly HomeShorePlace[] Shore =
    {
        new(HomeShoreKind.Canoe, "the fishers' outrigger canoe", -34f, 5f, 6.4f, FisherFamily),
        new(HomeShoreKind.Canoe, "the fishers' small canoe", -28.5f, 13f, 4.6f, FisherFamily),
        new(HomeShoreKind.Canoe, "the young fishers' canoe", -22f, 26.5f, 6f, FisherPair),
        new(HomeShoreKind.Canoe, "the net-mender's old canoe, upturned for mending", -25.5f, 17.5f, 5f, NetMender, upturned: true),
        new(HomeShoreKind.Canoe, "the boatwright's finished canoe, in the shed", 24.5f, 37f, 6.6f, Boatwright),
        new(HomeShoreKind.NetRack, "a net rack above the bay", -26f, 8.5f, 4.5f, FisherFamily, alongShore: true),
        new(HomeShoreKind.NetRack, "a net rack by the dock", -9.5f, 27f, 4f, FisherPair, alongShore: true),
        new(HomeShoreKind.Floats, "a heap of floats and sinker stones", -23f, 13.5f, 1.2f, FisherFamily),
    };
}
