using System.Collections.Generic;
using UnityEngine;

// Every shape the island of dinosaurs draws many of (K44): the animals at their three distances, a pulled bough, the prints and the dung; how many rows of bones one of them takes in the shader's list, and each made once, when first asked for, on whatever thread asks.
public enum BeastLook
{
    LongNeckNear,
    LongNeckMiddle,
    LongNeckFar,
    CalfNear,
    CalfMiddle,
    CalfFar,
    RaptorNear,
    RaptorMiddle,
    RaptorFar,
    BoughNear,
    BoughFar,
    HindPrint,
    ForePrint,
    PackPrint,
    Dung,
}

public static class BeastLooks
{
    public const int Count = 15;

    public static int Bones(BeastLook look) => look <= BeastLook.CalfFar ? LongNeckBody.Count : look <= BeastLook.RaptorFar ? RaptorBody.Count : look <= BeastLook.BoughFar ? BeastProps.BoughBones : look == BeastLook.Dung ? BeastProps.DungBones : 1;

    public static int Rows(BeastLook look) => Bones(look) + 1;

    public static bool Shades(BeastLook look) => look < BeastLook.HindPrint || look == BeastLook.Dung;

    static readonly BeastMesh[] made = new BeastMesh[Count];
    static readonly object[] making = Locks();

    static object[] Locks()
    {
        var locks = new object[Count];
        for (int k = 0; k < Count; k++) locks[k] = new object();
        return locks;
    }

    public static BeastMesh Shape(BeastLook look)
    {
        lock (making[(int)look]) return made[(int)look] ??= Make(look);
    }

    public static IEnumerable<BeastLook> All
    {
        get
        {
            for (int k = 0; k < Count; k++) yield return (BeastLook)k;
        }
    }

    static BeastMesh Make(BeastLook look) => look switch
    {
        <= BeastLook.LongNeckFar => LongNeckBody.Make((LongNeckBody.Level)(look - BeastLook.LongNeckNear)),
        <= BeastLook.CalfFar => LongNeckBody.Make((LongNeckBody.Level)(look - BeastLook.CalfNear), true),
        <= BeastLook.RaptorFar => RaptorBody.Make((LongNeckBody.Level)(look - BeastLook.RaptorNear)),
        BeastLook.BoughNear => BeastProps.Bough(true),
        BeastLook.BoughFar => BeastProps.Bough(false),
        BeastLook.HindPrint => BeastProps.Print(true),
        BeastLook.ForePrint => BeastProps.Print(false),
        BeastLook.PackPrint => BeastProps.PackPrint(),
        _ => BeastProps.Dung(),
    };
}
