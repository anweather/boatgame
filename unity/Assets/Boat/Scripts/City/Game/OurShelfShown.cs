using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The things at rest on the crew's wall drawn together, a mesh a look (-our-shelf, ShelfThings), so that forty of them cost no more draws than their looks: once nothing on the wall has changed for a moment their shapes are laid together on a low worker and take the place of each one's own; the moment one is taken down, put up or held by somebody of home they are each their own again. A torch, a lamp, a pole and a tub are always their own.
public sealed class OurShelfShown
{
    public const float WaitsFor = 1.2f;

    readonly Transform under;
    readonly List<(ShelfRest rest, float mark)> resting = new();
    readonly List<Loose> own = new(), hidden = new();
    Task<ShelfThings.Laid> laying;
    Transform together;
    int print, laidOf;
    float still;

    public OurShelfShown(Transform over)
    {
        under = new GameObject("What lies on the crew's wall").transform;
        under.SetParent(over, false);
    }

    public void Nothing()
    {
        if (print == 0) return;
        print = 0;
        Apart();
    }

    public void Look(LooseThings things, ShelfAtHome.Place at, HashSet<int> held)
    {
        int now = 17;
        own.Clear();
        foreach (var x in things.All)
        {
            if (x == null || x.Slot != WallRests.Slot || x.OnTheWall is not { } rest || (rest.at - at.foot).sqrMagnitude > LooseThings.WallHolds * LooseThings.WallHolds) continue;
            now = unchecked(now * 31 + x.Id * 7 + rest.at.GetHashCode() * 3 + rest.turn.GetHashCode() + (held.Contains(x.Id) ? 1 : 0) + x.Mark.GetHashCode());
            if (!held.Contains(x.Id) && ShelfThings.Together(x.Kind)) own.Add(x);
        }
        if (now != print)
        {
            print = now;
            under.SetPositionAndRotation(at.foot, at.Turn);
            still = GameClock.Time;
            Apart();
        }
        if (together != null || own.Count < 2 || GameClock.Time - still < WaitsFor) return;
        if (laying == null)
        {
            var wall = (at.foot, at.Turn);
            resting.Clear();
            foreach (var x in own) resting.Add((LooseThings.OwnRest(x, wall), x.Mark));
            var all = resting.ToArray();
            laidOf = print;
            laying = LowWork.Run(() => ShelfThings.Of(all));
            return;
        }
        if (!laying.IsCompleted) return;
        var done = laying;
        laying = null;
        if (done.IsFaulted) Debug.LogException(done.Exception);
        else if (laidOf == print) Together(done.Result);
    }

    void Together(ShelfThings.Laid laid)
    {
        together = new GameObject("What hangs on the crew's wall").transform;
        together.SetParent(under, false);
        foreach (var (paint, parts) in laid.parts)
        {
            var drawn = PartsDrawn.Draw(together, "Together", parts, KitDrawn.Paint(KitLook.Pole));
            if (paint != "" && KitDrawn.Material(paint) is { } look)
                foreach (var r in drawn.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = look;
        }
        KitDrawn.Skins(together, "Found, together", laid.found.skins, false);
        OwnMeshes.Keep(together);
        foreach (var x in own)
        {
            Shows(x, false);
            hidden.Add(x);
        }
    }

    void Apart()
    {
        foreach (var x in hidden)
            if (x != null) Shows(x, true);
        hidden.Clear();
        if (together != null) Object.Destroy(together.gameObject);
        together = null;
    }

    static void Shows(Loose x, bool on)
    {
        foreach (var r in x.GetComponentsInChildren<MeshRenderer>(true)) r.forceRenderingOff = !on;
    }
}
