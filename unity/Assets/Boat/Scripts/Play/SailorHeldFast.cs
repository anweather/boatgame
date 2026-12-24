using UnityEngine;

// The player held fast gets free again, everywhere on foot and on a deck, by World/SetFree's rule: here the frame just gone is told to it (where one is, which way one pushed, whether one jumped, whether this is no trap but something one does or is held by), a firm place is looked at for room before one is set there, and the grey is drawn (HeldFastShown). On a deck the places are the boat's own, so they sail with her. -nobody-set-back turns it off.
public partial class Sailor
{
    const float FirmUnder = 0.5f, Surf = 0.05f, FreeAt = 0.02f, SlowestFrame = 0.1f;

    readonly SetFree setFree = new();
    static readonly bool nobodySetBack = CommandLine.Has("-nobody-set-back");
    System.Func<Vector3, bool> firmAshore;
    static readonly System.Func<Vector3, bool> firmAboard = _ => true;
    HeldFastShown grey;
    Boat triedOn;
    Vector3 deckStep;

    public SetFree SetsFree => setFree;

    void GetsFree(WayOfBeing way)
    {
        if (nobodySetBack) return;
        if (boat != triedOn) setFree.Elsewhere(boat != null ? feet : at);
        triedOn = boat;
        bool aboard = way is AboardNow && boat != null, afoot = way is OnItsFeet && boat == null;
        var tries = new Tries { at = boat != null ? feet : at, wished = Moving.magnitude < 0.2f ? Vector3.zero : aboard ? deckStep : fly * GameClock.StepAtMost(0.05f), jumps = jumped, rests = aboard || !InAir, apart = !(aboard && !BusyAboard || afoot && !BusyAfoot) || BusyAnywhere };
        if (setFree.Step(tries, aboard ? firmAboard : firmAshore ??= FirmAshore, Mathf.Min(GameClock.FrameTookSeconds, SlowestFrame), out var to)) SetBackOn(to);
        if (setFree.Falls) (grey ??= HeldFastShown.Make(setFree)).enabled = true;
    }

    bool BusyAnywhere => Knocked.Down || Rest.Seated(Pose) || MenuRows.Open || Helping != null || Pulling != null || WingHeld.Carries || CarriedElse.Now.Both || CarriedElse.Now.stands.HasValue || Hauls < 1f;

    bool BusyAfoot => Swimming || Diving || OnATownLadder || Shoving != null || Heaving || Digging || SettledDepth > Surf;

    bool BusyAboard => OnALadder || Sliding || Bailing || HasTiller || System.Array.Exists(Holding, h => h != null && !h.carried);

    bool FirmAshore(Vector3 place)
    {
        float ground = Ground(place, TownStride.Look);
        return Mathf.Abs(ground - place.y) < FirmUnder && !(theSea.Here && theSea.HeightAt(place) > ground + Surf) && RoomToStand(place);
    }

    void SetBackOn(Vector3 to)
    {
        var from = boat != null ? feet : at;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "HELD fast at {0:0.0} {1:0.0} {2:0.0}, set back on {3:0.0} {4:0.0} {5:0.0}{6}", from.x, from.y, from.z, to.x, to.y, to.z, boat != null ? " aboard" : ""));
        if (boat == null)
        {
            Stride.Settled();
            Strand(to + Vector3.up * FreeAt, yaw);
            return;
        }
        StandUp();
        feet = to;
        OnDeck();
    }
}
