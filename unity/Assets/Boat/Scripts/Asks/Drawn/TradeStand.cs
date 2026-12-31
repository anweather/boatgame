using System.Collections.Generic;
using UnityEngine;

// A place where a crew trades as it stands in the world (#1560, #1564, #1571): a stall's frame and its mat, and the ask board's too where there is one, with what is drawn of them at the moment (TradeThings by the kit's own drawing) and the solids a body meets. A stall anywhere is one of these handed to TradeInPlay.Stand: its place's number, where it stands and how high the ground lies under its mat.
public sealed class TradeStand
{
    public readonly int place;
    public readonly TradeFrame stall;
    public readonly TradeMat trading;
    public readonly TradeFrame? board;
    public readonly TradeMat giving;
    public Transform root;
    Transform things, mats;
    readonly KitComes thingsCome, matsCome;
    string shown;

    public TradeStand(int place, TradeFrame stall, TradeMat trading, TradeFrame? board = null, TradeMat giving = default, KitComing.Pictures pictures = null)
    {
        pictures ??= new KitComing.Pictures();
        (thingsCome, matsCome) = (new KitComes("Things", pictures), new KitComes("Mats", pictures));
        this.place = place;
        this.stall = stall;
        this.trading = trading;
        this.board = board;
        this.giving = giving;
    }

    public void Raise(Transform parent)
    {
        root = new GameObject($"Trade at place {place}").transform;
        root.SetParent(parent, false);
        var (on, off, up, down) = (stall, trading, board, giving);
        matsCome.Ask(() => TradeShapes.Mats(on, off, up, down));
        if (board is { } b) Solid(b, new Vector3(0f, 1.16f, 0.05f), new Vector3(1.75f, 1.1f, 0.1f));
        float deep = TradePlaces.StallFront - TradePlaces.StallBack;
        Solid(stall, new Vector3(0f, TradePlaces.CounterUp * 0.5f, TradePlaces.StallBack + deep * 0.5f), new Vector3(TradePlaces.StallHalf * 2f, TradePlaces.CounterUp, deep));
    }

    void Solid(TradeFrame frame, Vector3 middle, Vector3 size)
    {
        var go = new GameObject("Solid");
        go.transform.SetParent(root, false);
        go.transform.SetPositionAndRotation(frame.Point(middle), frame.Way);
        go.AddComponent<BoxCollider>().size = size;
    }

    public bool Changes(string key) => key != shown;

    public void Show(string key, System.Func<KitMesh> make)
    {
        if (key == shown) return;
        shown = key;
        thingsCome.Ask(make);
    }

    public void Step()
    {
        if (root == null) return;
        if (matsCome.Step(root) is { } laid) mats = laid;
        if (thingsCome.Step(root) is not { } come) return;
        if (things != null) Dropped(things);
        things = come;
    }

    public static void Dropped(Transform drawn)
    {
        foreach (var f in drawn.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
        Object.Destroy(drawn.gameObject);
    }

    public void Fall()
    {
        thingsCome.Gone();
        matsCome.Gone();
        if (things != null) Dropped(things);
        if (mats != null) Dropped(mats);
        if (root != null) Object.Destroy(root.gameObject);
        things = mats = root = null;
        shown = null;
    }
}
