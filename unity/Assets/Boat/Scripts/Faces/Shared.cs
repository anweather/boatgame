using UnityEngine;

public interface ISharedWorld
{
    bool Joined { get; }
    bool Together { get; }
    bool Host { get; }
    int Me { get; }
    void Take(int id, int hand);
    void Drop(int id, Vector3 at, Quaternion turn, Vector3 going);
    void Lay(int id);
    void PutAboard(int id, ulong boat, Vector3 local, Quaternion turn);
    void Hang(int id);
    void Stand(int id, int slot, Vector3 at, Quaternion turn);
    void Fit(int id, ulong boat);
    void Pull(long island, int stand, int hand);
    void Resin(long island, int tree, int hand, Vector3 at);
    void Haul(int id, bool take, Vector3 at);
    void Tow(int id, ulong boat);
    void Wink(long told);
    void Scoop(Vector3 at);
    void Shelve(int mould, int place);
    void Stamp(int mould, int heap, Vector3 top, Vector3 beside, float yaw);
    void WashedUp(Vector3 cameTo);
    void TakeMast();
    void DropMast(Vector3 at, Quaternion turn);
    void StepMast(Vector3 from);
    void Strike(double stamp);
    void PostDeed(int post, int deed, double stamp);
    void PostState(int post, string state);
    void BellTolls(int tolls);
    void ChartText(string text);
    void SongText(string text);
    void NewHomeText(string text);
    void AboardText(string text);
    void RuinText(string text);
    void WingsText(string text);
    void WingAsked(int deed, int wing, Vector3 at, float yaw);
    void Patches(byte[] message);
    void PatchesAsk();
    void PatchDeed(int deed, Vector3 local, float reach);
    void ThingPatches(string thing, byte[] message);
    void ThingPatchesAsk(string thing);
    void ThingDeed(string thing, int deed, Vector3 local);
    void Chance(int kind, long place, double began, double settles, double quietUntil, int bitesHarmless);
    void LineState(string boat, bool trailed, bool baited, bool hooked);
    void HaulLine(string boat);
    void AnimalHand(long island, int herd, int which, int deed, bool take, int who, Vector2 at, double clock);
    void Pack(long island, byte[] told);
    void LineChafed(string boat, int mast, float chafe, bool parted, int knots);
    void KnotLine(string boat, int mast);
    void BellRung(bool brought);
    void PoleBlow(int kind, Vector3 at, float strength);
    void IcebergKnock(Vector3 at, float closing, float beam);
    void Switch(int kind);
    void SwitchSound(int kind);
    void Deed(int deed, float hour, Vector2 place);
    void Door(Vector2 city, int doorway, bool open, int under);
    void DoorSwung(Vector2 city, int doorway, bool open, int under);
    void Charm(int kind, Vector3 from, Vector3 aim, long tick, int landedOn, ulong boat);
    void Talk(int village, int person, int to, int kind, int about, bool read, double at);
    void AsksText(string text);
    void TradeDeed(string deed);
    void WhaleTurned(long group, double begins, Vector3 wayAndSide, float draught, double seen, Vector2 at, Vector2 going);
    void WhaleStruck(long group, double at);
    void ShoresText(string text);
    void ShoreDeed(int thing, string boat, Vector3 at);
    void ClothTaken(string player);
    void SailTaken(int mast);
    void ChairText(string text);
    void FarTownsText(string text);
    void FarTownDid(string word);
    void ChairHand(bool closes, Vector3 at, float yaw);
    void RopeSaid(float[] told);
    void RopeHand(int hands);
    void ThirdText(string text);
    void ThirdHummed(int hand, float ratio, float loud, double since);
    void BasketSaid(float[] told);
    void BasketHand(int basket, int hands);
    void DeepBellSaid(float[] told);
    void DeepBellPulled();
    void TownDid(Vector2 town, int[] what, double stamp, Vector3 at, float with);
    void PlaceText(string key, string text);
    void Between(float[] said);
    void BridgesText(string text);
    void BridgeHand(int gate, int hands);
    void SeaLionText(string text);
    void HensText(string text);
    void AlongText(string text);
    void LastBoatText(string text);
}

public interface ISharedDoors
{
    bool Holds(Vector2 city);
    void AskedHere(int doorway, bool open, int under);
    void Shown(int doorway, bool open, int under);
}

public sealed class Alone : ISharedWorld
{
    public static readonly Alone Here = new();

    public bool Joined => false;
    public bool Together => false;
    public bool Host => true;
    public int Me => 0;
    public void Take(int id, int hand) { }
    public void Drop(int id, Vector3 at, Quaternion turn, Vector3 going) { }
    public void Lay(int id) { }
    public void PutAboard(int id, ulong boat, Vector3 local, Quaternion turn) { }
    public void Hang(int id) { }
    public void Stand(int id, int slot, Vector3 at, Quaternion turn) { }
    public void Fit(int id, ulong boat) { }
    public void Pull(long island, int stand, int hand) { }
    public void Resin(long island, int tree, int hand, Vector3 at) { }
    public void Haul(int id, bool take, Vector3 at) { }
    public void Tow(int id, ulong boat) { }
    public void Wink(long told) { }
    public void Scoop(Vector3 at) { }
    public void Shelve(int mould, int place) { }
    public void Stamp(int mould, int heap, Vector3 top, Vector3 beside, float yaw) { }
    public void WashedUp(Vector3 cameTo) { }
    public void TakeMast() { }
    public void DropMast(Vector3 at, Quaternion turn) { }
    public void StepMast(Vector3 from) { }
    public void Strike(double stamp) { }
    public void PostDeed(int post, int deed, double stamp) { }
    public void PostState(int post, string state) { }
    public void BellTolls(int tolls) { }
    public void ChartText(string text) { }
    public void SongText(string text) { }
    public void NewHomeText(string text) { }
    public void AboardText(string text) { }
    public void RuinText(string text) { }
    public void WingsText(string text) { }
    public void WingAsked(int deed, int wing, Vector3 at, float yaw) { }
    public void Patches(byte[] message) { }
    public void PatchesAsk() { }
    public void PatchDeed(int deed, Vector3 local, float reach) { }
    public void ThingPatches(string thing, byte[] message) { }
    public void ThingPatchesAsk(string thing) { }
    public void ThingDeed(string thing, int deed, Vector3 local) { }
    public void Chance(int kind, long place, double began, double settles, double quietUntil, int bitesHarmless) { }
    public void LineState(string boat, bool trailed, bool baited, bool hooked) { }
    public void HaulLine(string boat) { }
    public void AnimalHand(long island, int herd, int which, int deed, bool take, int who, Vector2 at, double clock) { }
    public void Pack(long island, byte[] told) { }
    public void LineChafed(string boat, int mast, float chafe, bool parted, int knots) { }
    public void KnotLine(string boat, int mast) { }
    public void BellRung(bool brought) { }
    public void PoleBlow(int kind, Vector3 at, float strength) { }
    public void IcebergKnock(Vector3 at, float closing, float beam) { }
    public void Switch(int kind) { }
    public void SwitchSound(int kind) { }
    public void Deed(int deed, float hour, Vector2 place) { }
    public void Door(Vector2 city, int doorway, bool open, int under) { }
    public void DoorSwung(Vector2 city, int doorway, bool open, int under) { }
    public void Charm(int kind, Vector3 from, Vector3 aim, long tick, int landedOn, ulong boat) { }
    public void Talk(int village, int person, int to, int kind, int about, bool read, double at) { }
    public void AsksText(string text) { }
    public void TradeDeed(string deed) { }
    public void WhaleTurned(long group, double begins, Vector3 wayAndSide, float draught, double seen, Vector2 at, Vector2 going) { }
    public void WhaleStruck(long group, double at) { }
    public void ShoresText(string text) { }
    public void ShoreDeed(int thing, string boat, Vector3 at) { }
    public void ClothTaken(string player) { }
    public void SailTaken(int mast) { }
    public void PlaceText(string key, string text) { }
    public void Between(float[] said) { }
    public void BridgesText(string text) { }
    public void BridgeHand(int gate, int hands) { }
    public void SeaLionText(string text) { }
    public void HensText(string text) { }
    public void AlongText(string text) { }
    public void LastBoatText(string text) { }
    public void BasketSaid(float[] told) { }
    public void BasketHand(int basket, int hands) { }
    public void DeepBellSaid(float[] told) { }
    public void DeepBellPulled() { }
    public void TownDid(Vector2 town, int[] what, double stamp, Vector3 at, float with) { }
    public void ChairText(string text) { }
    public void FarTownsText(string text) { }
    public void FarTownDid(string word) { }
    public void ChairHand(bool closes, Vector3 at, float yaw) { }
    public void RopeSaid(float[] told) { }
    public void RopeHand(int hands) { }
    public void ThirdText(string text) { }
    public void ThirdHummed(int hand, float ratio, float loud, double since) { }
}

public sealed class ThirdSaid
{
    public System.Action<string> told;
    public System.Action<int, int, float, float, double> heard;
}

public sealed class DeepBellSaid
{
    public System.Action<float[]> told;
    public System.Action pulled;
}

public static class Shared
{
    static ISharedWorld session;

    public static ISharedWorld Send
    {
        get => Crews.Alive(session) ? session : Alone.Here;
        set => session = value;
    }

    public static bool Joined => Send.Joined;

    public static bool Keeper => SharedRoles.Keeper(Send.Joined, Send.Host);

    public static int Me => Send.Joined ? Send.Me : 0;

    public static bool Together => SharedRoles.Together(Send.Joined, Send.Together);

    public static bool Crew => SharedRoles.Crew(Send.Joined, Send.Together, Send.Host);

    public static ISharedDoors Doors;

    public static readonly KeptDoors DoorsKept = new();

    public static readonly PlacesSeen Places = new();

    public static void TellPlace(string key, string text)
    {
        Places.Hear(key, text);
        if (Crew && Places.ToTell(key, text, GameClock.RealSeconds)) Send.PlaceText(key, text);
    }

    public static void DoorAsked(Vector2 city, int doorway, bool open, int under)
    {
        if (Doors != null && Doors.Holds(city))
        {
            Doors.AskedHere(doorway, open, under);
            return;
        }
        DoorsKept.Keep(city, doorway, open, under);
        Send.DoorSwung(city, doorway, open, under);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR {0} swung {1} by a crew member at the city by ({2:0}, {3:0}), kept by the host, whose doors there are not made ({4} kept)", doorway, open ? "open" : "shut", city.x, city.y, DoorsKept.Count));
    }

    public static void TellKeptAgain()
    {
        if (Together && Keeper) DoorsKept.TellAgain(GameClock.Now, k => Send.DoorSwung(k.city, k.doorway, k.open, k.under));
    }

    public static void DoorShown(Vector2 city, int doorway, bool open, int under)
    {
        if (Doors != null && Doors.Holds(city)) Doors.Shown(doorway, open, under);
        else DoorsKept.Keep(city, doorway, open, under);
    }

    public static System.Func<long, int, int, int, bool, int, Vector2, double, bool> AnimalSaid;
    public static System.Action<(int village, int person, int to, int kind, int about, bool read), double> TalkSaid;
    public static System.Action<string> AsksTold;
    public static System.Action<int, string> TradeAsked;
    public static System.Action<long, double, Vector3, float, (double world, Vector2 at, Vector2 going)> WhaleTurnedTold;
    public static System.Action<long, double> WhaleStruckTold;
    public static System.Action<string> ShoresTold;
    public static System.Action<int, string, Vector3> ShoreDone;
    public static System.Action<string> ClothAsked;
    public static System.Action<int> SailAsked;
    public static System.Action<string> ChairTold;
    public static System.Action<string> FarTownsTold;
    public static System.Action<string> FarTownHeard;
    public static System.Action<int, bool, Vector3, float> ChairAsked;
    public static System.Action<float[]> RopeTold;
    public static System.Action<int, int> RopeAsked;
    public static readonly ThirdSaid Third = new();
    public static readonly DeepBellSaid DeepBell = new();
    public static readonly BetweenHeard Between = new();
    public static readonly BridgesSaid Bridges = new();
    public static readonly TownSaid Town = new();
    public static readonly SeaLionTold SeaLion = new(), Hens = new(), Along = new(), LateBoat = new();
    public static System.Action<float[]> BasketTold;
    public static System.Action<int, int, int> BasketAsked;
    public static System.Func<Vector3, (Vector3 on, Vector3 within)?> Rides;
    public static System.Func<long> IslandsHere;
    public static System.Action<long> IslandsFollow;
    public static System.Action<double, Vector2[], System.Action> LeapTogether;
}

public enum CharmKind
{
    Meteor,
    Wave,
    Lightning,
    Iceberg,
}
