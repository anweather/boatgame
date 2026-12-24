using System.Collections.Generic;
using UnityEngine;

// A boat striking an iceberg of the charm's (X25, out of Icebergs): on the machine that runs her she is holed by her closing speed as on rock and stopped dead, coming off it at a share of that speed; on the keeper her patches are broken nearest the contact, the knock goes to every peer, and what became of her is told in a line.
public sealed class IcebergStrikes
{
    readonly Icebergs of;

    public IcebergStrikes(Icebergs of) { this.of = of; }

    readonly Dictionary<Boat, float> struckAt = new();
    public readonly List<string> Lines = new();
    public IcebergsPlan.StruckLine Last { get; private set; }

    public bool Since(Boat boat, float since) => struckAt.TryGetValue(boat, out float at) && at >= since;

    public void Struck(IcebergBody berg, Collision hit)
    {
        if (hit.rigidbody == null || hit.contactCount == 0) return;
        var boat = hit.rigidbody.GetComponent<Boat>();
        if (boat == null || boat.remote) return;
        if (struckAt.TryGetValue(boat, out float last) && GameClock.Time - last < IcebergsPlan.StruckAgainAfter) return;
        struckAt[boat] = GameClock.Time;
        var contact = hit.GetContact(0);
        var going = hit.relativeVelocity;
        float closing = IcebergsPlan.Closing(going, berg.Place - contact.point);
        if (boat.Body != null && closing > Bilge.HullHolds)
            boat.Body.AddForce(IcebergsPlan.Bounce(contact.normal, going, boat.transform.position - contact.point, boat.Body.linearVelocity, closing, Meteors.Here.Play.Rules.IcebergBounce), ForceMode.VelocityChange);
        if (!Patched(boat)) boat.Bilge?.Fought(Bilge.HoledBy(closing));
        if (Shared.Keeper) Harmed(boat, berg, closing, contact.point);
        else if (boat.Sharing.Shared is { IsSpawned: true } runner) runner.TellIcebergStruck(contact.point, closing);
    }

    public void Heard(Boat boat, Vector3 at, float closing)
    {
        if (boat == null) return;
        IcebergBody nearest = null;
        float best = float.MaxValue;
        foreach (var b in of.Bergs)
        {
            if (b == null) continue;
            float d = (b.Place - at).sqrMagnitude;
            if (d < best) { best = d; nearest = b; }
        }
        if (nearest != null) Harmed(boat, nearest, closing, at);
    }

    static bool Patched(Boat boat) => boat.TryGetComponent(out PatchesShown shown) && shown.Set != null;

    void Harmed(Boat boat, IcebergBody berg, float closing, Vector3 at)
    {
        float litres = Bilge.HoledBy(closing);
        int broken = 0;
        var shownPatches = boat.GetComponent<PatchesShown>();
        if (litres > 0f && Patched(boat))
            broken = BoatPatches.BreakNearest(shownPatches.Set, boat.transform.InverseTransformPoint(at), Iceberg.BrokenPatches(litres, Bilge.HoledBy(BoatFire.HoleIsABlowOf)));
        berg.Strikes++;
        float beam = boat.design.beam;
        if (Shared.Together) Shared.Send.IcebergKnock(at, closing, beam);
        else Icebergs.Knocked(at, closing, beam);
        of.StartCoroutine(After(boat, berg, closing, litres, broken, at));
    }

    System.Collections.IEnumerator After(Boat boat, IcebergBody berg, float closing, float litres, int broken, Vector3 at)
    {
        float until = GameClock.Time + 1.2f, after = 0f;
        while (GameClock.Time < until)
        {
            yield return null;
            if (boat == null || boat.Body == null) yield break;
            var v = boat.Body.linearVelocity;
            var away = new Vector3(boat.transform.position.x - berg.Place.x, 0f, boat.transform.position.z - berg.Place.z).normalized;
            after = Mathf.Max(after, Vector3.Dot(new Vector3(v.x, 0f, v.z), away));
        }
        Last = new IcebergsPlan.StruckLine(boat.name, closing, litres, broken, at, after);
        string line = $"ICEBERG struck by {boat.name} at {closing * 1.944f:0.0} knots ({closing:0.00} m/s) at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}): {litres:0.00} L/s, {broken} patches broken, her holes now leaking {Leaking(boat):0.00} L/s; she comes off it at {after:0.00} m/s";
        Lines.Add(line);
        Debug.Log(line);
    }

    public static float Leaking(Boat boat)
    {
        if (boat == null || boat.Bilge == null) return 0f;
        var shown = boat.GetComponent<PatchesShown>();
        return boat.Bilge.fought + (shown != null ? shown.LeakLitres : 0f);
    }
}
