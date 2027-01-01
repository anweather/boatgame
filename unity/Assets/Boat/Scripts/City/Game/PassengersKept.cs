using System.Collections.Generic;

// Who of the two villages is along on the raft or has been put ashore over the water (-somebody-comes; PassengerTold), kept here for whoever draws the villages, writes the save or opens one: whoever is not at home is not seen or spoken to there (Away), and whoever they came for looks at them while they meet (LooksAt), lifts them or takes them by the arms (MetBy), as whoever paddles them does what they do then (paddles) and their canoe lies where she is by then (rides); and a hand raised to one who asks is theirs and nobody else's until it is let down (HandsMeant). Without the switch nobody is along, and what a save said of them is written again as it was. What was brought home may hang on a wall of the crew's own: whoever keeps one says so here (wall, by want and day), and it does not lie by the loom then.
public sealed class PassengersKept
{
    public static readonly PassengersKept Now = new();
    static readonly int[] own = { NearVillageFolk.Keo, HomeCast.Famer, HomeCast.Nek, HomeCast.Sukir }, kin = { HomeCast.Rar, NearVillageFolk.Isako, HomeCast.Riramu, HomeCast.Loth }, waits = { NearVillageFolk.Hano, HomeCast.Zer, HomeCast.Riramu, HomeCast.Loth };

    public PassengerTold told = PassengerTold.Fresh();
    public string loaded;
    public readonly UnityEngine.Vector3?[] faces = new UnityEngine.Vector3?[PassengerWords.Many];
    public readonly bool[] meets = new bool[PassengerWords.Many];
    public readonly LiveNow?[] held = new LiveNow?[PassengerWords.Many];
    public readonly (int person, LiveNow now)?[] paddles = new (int, LiveNow)?[PassengerShores.Told];
    public readonly Dictionary<string, (UnityEngine.Vector3 at, UnityEngine.Quaternion turn)> rides = new();
    public readonly HandsMeant hands = new();
    public bool on = SomebodyComesSwitch.On;
    public System.Func<string, int, bool> wall;

    public string Saved => !on ? loaded ?? "" : loaded ?? told.Text();

    public static int IndexOf(int who) => own[who];

    public static int[] NotYet() => System.Array.ConvertAll(new int[PassengerWords.Many], _ => -1);

    public static int MeetsThem(int who, int shore) => shore == PassengerTold.KinShore(who) ? kin[who] : waits[who];

    public int OwnOf(int village, int person)
    {
        for (int who = 0; who < PassengerWords.Many; who++)
            if (village == PassengerTold.OwnShore(who) && own[who] == person) return who;
        return -1;
    }

    public bool Away(LiveVillage village, int person) => on && village is HomeVillageAlive or NearVillageAlive && OwnOf(village.Number, person) is var who and >= 0 && told.AwayFromHome(who);

    public UnityEngine.Vector3? LooksAt(LiveVillage village, int person)
    {
        for (int who = 0; on && who < PassengerWords.Many; who++)
            if (meets[who] && village.Number == told.all[who].shore && MeetsThem(who, told.all[who].shore) == person) return faces[who];
        return null;
    }

    public bool Paddles(LiveVillage village, int person) => on && village.Number is PassengerShores.Home or PassengerShores.Near && paddles[village.Number] is { } paddler && paddler.person == person;

    public bool Elsewhere(LiveVillage village, int person) => Away(village, person) || Paddles(village, person);

    public LiveNow? MetBy(LiveVillage village, int person)
    {
        if (Paddles(village, person)) return paddles[village.Number].Value.now;
        for (int who = 0; on && who < PassengerWords.Many; who++)
            if (held[who] is { } n && village.Number == told.all[who].shore && MeetsThem(who, told.all[who].shore) == person) return n;
        return null;
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        (Now.told, Now.loaded) = (PassengerTold.Fresh(), null);
        System.Array.Clear(Now.faces, 0, Now.faces.Length);
        System.Array.Clear(Now.meets, 0, Now.meets.Length);
        System.Array.Clear(Now.held, 0, Now.held.Length);
        System.Array.Clear(Now.paddles, 0, Now.paddles.Length);
        Now.rides.Clear();
        Now.hands.Forget();
    }
}
