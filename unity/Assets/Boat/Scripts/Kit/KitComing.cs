using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// A thing of the building kit on its way into the picture (brief 638): a worker makes its recipe, its corners, its grain and what is drawn together, and the thread that draws takes one mesh a picture, one for all things that share the same Pictures, so that a board, a stall or a heap of coins that changes never holds a picture. What stood stays till the new is whole. Asked for again meanwhile, the newest asking is made next and those between are never made.
public sealed class KitComing
{
    public sealed class Pictures
    {
        int taken = int.MinValue;

        public bool Turn(int picture)
        {
            if (picture == taken) return false;
            taken = picture;
            return true;
        }
    }

    readonly Pictures pictures;
    Func<KitMesh> asked;
    Task<List<KitTogether.Group>> making;
    List<KitTogether.Group> groups;
    int next;

    public Exception Failure { get; private set; }

    public KitComing(Pictures pictures) => this.pictures = pictures;

    public bool Waits => asked != null || making != null || groups != null;

    public bool Whole => groups != null && next >= groups.Count;

    public static List<KitTogether.Group> Made(Func<KitMesh> make)
    {
        var laid = new List<KitMesh.Skin>();
        foreach (var skin in make().skins) laid.Add(HomeGrain.Laid(skin));
        return KitTogether.Of(laid, RainyTowns.On);
    }

    public void Ask(Func<KitMesh> make) => asked = make;

    public KitTogether.Group Next(int picture)
    {
        Failure = null;
        if (groups == null && making == null && asked != null)
        {
            var make = asked;
            asked = null;
            making = LowWork.Run(() => Made(make));
        }
        if (making is { IsCompleted: true })
        {
            if (making.IsFaulted) Failure = making.Exception;
            else (groups, next) = (making.Result, 0);
            making = null;
        }
        if (groups == null || next >= groups.Count || !pictures.Turn(picture)) return null;
        return groups[next++];
    }

    public void Taken() => groups = null;

    public void Forget() => (asked, making, groups, next) = (null, null, null, 0);
}
