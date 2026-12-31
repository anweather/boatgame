using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A settlement laid light (TownLight) drawn round an eye, for the small places and the near village alike (SmallPlaceShown, NearVillageShown): each cell of it at the level the light step gives the eye (TownSeen), whole near by in the looks' own paints, farther off in one draw a cell, past the last line one block. A piece's mesh is made the first time it is wanted, in the frame's share its owner joined, the nearest first; until all are made what was shown stays.
public sealed class TownPieces
{
    public const float AsksPast = 1.5f, NoShadowFrom = 3;

    sealed class Piece
    {
        public string name;
        public List<KitMesh.Skin> skins;
        public bool painted, shadows, made;
        public Vector3 middle;
        public GameObject go;
    }

    readonly TownLight town;
    readonly TownSeen seen;
    readonly Transform drawn;
    readonly string turn;
    readonly bool letsSkinsGo;
    readonly Piece[][] cells, wide;
    readonly Piece[] rooms, shut;
    readonly Piece block;
    readonly List<Piece> wanted = new(), shown = new(), toMake = new();
    readonly HashSet<Piece> wants = new();
    Task<float> asking;
    Vector3 askedAt = Vector3.positiveInfinity;
    float lines = 1f;
    bool pending;

    public bool Ready => !pending && seen.Any;

    public bool Block => seen.Block;

    public int Made { get; private set; }

    public int Triangles => seen.Triangles();

    public TownPieces(TownLight town, Transform drawn, string turn, bool letsSkinsGo)
    {
        FrameShare.Now.Join(turn);
        (this.town, this.drawn, this.turn, this.letsSkinsGo) = (town, drawn, turn, letsSkinsGo);
        seen = new TownSeen(town);
        cells = new Piece[town.groups.Count][];
        for (int i = 0; i < cells.Length; i++) cells[i] = Levels($"Cell {i}", town.groups[i].Laid, town.groups[i].middle, true);
        wide = new Piece[town.wider.Count][];
        for (int i = 0; i < wide.Length; i++)
        {
            var levels = town.wider[i].levels;
            wide[i] = Levels($"Wide cell {i}", l => levels[l], town.wider[i].middle, false);
        }
        rooms = new Piece[town.homes.Count];
        shut = new Piece[town.homes.Count];
        for (int i = 0; i < rooms.Length; i++)
        {
            rooms[i] = new Piece { name = $"Rooms {i}", skins = town.homes[i].rooms, painted = true, middle = town.homes[i].Middle };
            shut[i] = new Piece { name = $"Shut doors {i}", skins = town.homes[i].shut, middle = town.homes[i].Middle };
        }
        block = new Piece { name = "Far block", skins = town.block, middle = (town.lo + town.hi) * 0.5f };
    }

    static Piece[] Levels(string name, Func<int, List<KitMesh.Skin>> of, Vector3 middle, bool cell)
    {
        var all = new Piece[TownLight.To.Length];
        for (int l = 0; l < all.Length; l++) all[l] = new Piece { name = $"{name}, level {l}", skins = of(l), painted = cell && l == 0, shadows = cell && l < NoShadowFrom, middle = middle };
        return all;
    }

    public void Look(Vector3 eye)
    {
        Lines(eye);
        if (!pending && seen.Look(eye, lines) > 0) Want(eye);
        if (pending) Make();
    }

    void Lines(Vector3 eye)
    {
        if (asking != null)
        {
            if (!asking.IsCompleted) return;
            if (asking.IsFaulted) Debug.LogException(asking.Exception);
            else lines = asking.Result;
            asking = null;
        }
        if ((eye - askedAt).sqrMagnitude < AsksPast * AsksPast) return;
        askedAt = eye;
        asking = LowWork.Run(() => town.AsBlock(eye) ? 1f : town.DrawnIn(eye));
    }

    void Want(Vector3 eye)
    {
        wanted.Clear();
        wants.Clear();
        void Take(Piece p)
        {
            wanted.Add(p);
            wants.Add(p);
        }
        if (seen.Block) Take(block);
        for (int i = 0; i < cells.Length; i++)
            if (seen.cells[i] != TownSeen.None) Take(cells[i][seen.cells[i]]);
        for (int i = 0; i < wide.Length; i++)
            if (seen.wide[i] != TownSeen.None) Take(wide[i][seen.wide[i]]);
        if (!seen.Block)
            for (int i = 0; i < rooms.Length; i++) Take(seen.rooms[i] ? rooms[i] : shut[i]);
        toMake.Clear();
        foreach (var p in wanted)
            if (!p.made) toMake.Add(p);
        toMake.Sort((a, b) => (b.middle - eye).sqrMagnitude.CompareTo((a.middle - eye).sqrMagnitude));
        pending = true;
    }

    void Make()
    {
        if (toMake.Count > 0)
        {
            if (!FrameShare.Now.Begin(turn, GameClock.Frame, GameClock.WorkerSeconds)) return;
            while (toMake.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds))
            {
                MakeOne(toMake[^1]);
                toMake.RemoveAt(toMake.Count - 1);
            }
            FrameShare.Now.End(GameClock.WorkerSeconds);
            if (toMake.Count > 0) return;
        }
        foreach (var p in shown)
            if (!wants.Contains(p) && p.go != null) p.go.SetActive(false);
        foreach (var p in wanted)
            if (p.go != null && !p.go.activeSelf) p.go.SetActive(true);
        shown.Clear();
        shown.AddRange(wanted);
        pending = false;
    }

    void MakeOne(Piece p)
    {
        p.made = true;
        Made++;
        bool any = false;
        foreach (var k in p.skins) any |= k.vertices.Count > 0;
        if (!any) return;
        var root = KitDrawn.Root(drawn, p.name);
        p.go = root.gameObject;
        p.go.SetActive(false);
        if (p.painted)
            KitDrawn.Skins(root, p.name, p.skins, false);
        else
        {
            var mesh = new KitMesh();
            mesh.skins.AddRange(p.skins);
            KitDrawn.Paletted(root, p.name, mesh);
        }
        if (!p.shadows && !p.painted)
            foreach (var r in p.go.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!letsSkinsGo) return;
        foreach (var k in p.skins)
        {
            k.vertices.Clear();
            k.vertices.TrimExcess();
            k.normals.Clear();
            k.normals.TrimExcess();
            k.uvs.Clear();
            k.uvs.TrimExcess();
        }
    }
}
