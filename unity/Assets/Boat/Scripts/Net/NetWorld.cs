using Unity.Netcode;
using UnityEngine;

// The world's time and the test's own weather, shared (D3): everything else about the world (the
// waves, the weather, the islands, the birds and fish) comes out of the seed and the clock the same
// on every machine, so only the clock is sent. The host's clock is the clock: how far it is from the
// network's own time and how fast it runs against it (the game clock's multiplier, Shift F5), how far the
// world's time has been hurried ahead of it (F5), how far the day has been moved (9, 0), and the world's pace (Pace). And the wind when it
// has been taken over by hand ([ ] , .), which is the host's to set.
public struct HostClock : INetworkSerializeByMemcpy, System.IEquatable<HostClock>
{
    public double now, server;
    public float times;

    public double At(double serverNow) => now + (serverNow - server) * times;

    public bool Equals(HostClock o) => now == o.now && server == o.server && times == o.times;
}

public struct HourNext : INetworkSerializeByMemcpy, System.IEquatable<HourNext>
{
    public float to;
    public double at;

    public bool Equals(HourNext o) => to == o.to && at == o.at;
}

public class NetWorld : NetworkBehaviour, ISharedWorld
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    const string TheHost = "the host";

    readonly NetworkVariable<HostClock> hostClock = new(new HostClock { times = 1f });
    readonly NetworkVariable<double> hostHeard = new();
    readonly HostClockFollow following = new();
    readonly NetworkVariable<double> worldAhead = new();
    readonly NetworkVariable<float> hourShift = new(), dayWaits = new(), nightWaits = new();
    readonly NetworkVariable<HourNext> hourNext = new(new HourNext { at = double.PositiveInfinity });
    readonly NetworkVariable<ForceNetworkSerializeByMemcpy<HoursHad>> hoursHad = new();
    HoursHad? hoursHeard;
    readonly NetworkVariable<ForceNetworkSerializeByMemcpy<PaceSettings>> pace = new(new ForceNetworkSerializeByMemcpy<PaceSettings>(PaceSettings.Default));
    readonly NetworkVariable<bool> byHand = new();
    readonly NetworkVariable<bool> playersHurt = new();
    readonly NetworkVariable<Vector3> wind = new();
    readonly NetworkVariable<int> raftParts = new();

    readonly NetworkVariable<Vector4> seaByHand = new();
    readonly NetworkVariable<double> breezeUntil = new(double.NegativeInfinity);
    readonly NetworkVariable<Vector2> fairToward = new(Vector2.zero);
    readonly NetworkVariable<long> islands = new();
    long islandsFollowed;
    readonly ToldOnce islandsTold = new();
    readonly NetworkVariable<double> gustStrikes = new(double.NaN);
    readonly NetworkVariable<Vector2> gustPlace = new();
    readonly NetworkVariable<double> smallGust = new(double.NaN);
    readonly NetworkVariable<Vector2> smallGustPlace = new();
    readonly NetworkVariable<Vector4> mastPlace = new();
    readonly NetworkVariable<Quaternion> mastTurn = new(Quaternion.identity);
    readonly NetworkVariable<double> loomSince = new();
    readonly NetworkVariable<int> loomWoven = new();
    readonly NetworkVariable<int> canoeHave = new();
    readonly NetworkVariable<double> canoeLogsAt = new(double.NaN);
    readonly NetworkVariable<double> canoeLumpsAt = new(double.NaN);
    readonly NetworkVariable<Unity.Collections.FixedString512Bytes> raftOwners = new();
    Unity.Collections.FixedString512Bytes raftOwnersHeard;
    readonly ToldOnce raftOwnersTold = new();

    NetworkList<ForceNetworkSerializeByMemcpy<LooseShared>> loose;
    NetworkList<ForceNetworkSerializeByMemcpy<FlaxPull>> pulls;
    NetworkList<ForceNetworkSerializeByMemcpy<HeapShared>> heaps;
    System.Func<int, HeapShared> heapAt;
    int heapsShared = -1;
    readonly System.Collections.Generic.HashSet<int> listed = new();

    public static NetWorld Instance { get; private set; }

    public double HostHeardAgo => IsServer ? 0.0 : NetworkManager.ServerTime.Time - hostHeard.Value;

    void Awake()
    {
        Instance = this;
        Shared.Send = this;
        loose = new NetworkList<ForceNetworkSerializeByMemcpy<LooseShared>>();
        pulls = new NetworkList<ForceNetworkSerializeByMemcpy<FlaxPull>>();
        heaps = new NetworkList<ForceNetworkSerializeByMemcpy<HeapShared>>();
        heapAt = i => heaps[i].Value;
    }

    public bool Joined => IsSpawned;
    public bool Together => Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsListening;
    public bool Host => Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsServer;
    public int Me => (int)NetworkManager.LocalClientId;

    NetBoat BoatOf(ulong id) =>
        NetworkManager != null && NetworkManager.SpawnManager != null && NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(id, out var o) && o.TryGetComponent(out NetBoat b) ? b : null;

    public void Take(int id, int hand) => TakeRpc(id, hand);
    public void Drop(int id, Vector3 at, Quaternion turn, Vector3 going) => DropRpc(id, at, turn, going);
    public void Lay(int id) => LayRpc(id);
    public void PutAboard(int id, ulong boat, Vector3 local, Quaternion turn) => PutAboardRpc(id, BoatOf(boat), local, turn);
    public void Hang(int id) => HangRpc(id);
    public void Stand(int id, int slot, Vector3 at, Quaternion turn) => StandRpc(id, slot, at, turn);
    public void Fit(int id, ulong boat) => FitRpc(id, BoatOf(boat));
    public void Pull(long island, int stand, int hand) => PullRpc(island, stand, hand);
    public void Resin(long island, int tree, int hand, Vector3 at) => ResinRpc(island, tree, hand, at);
    public void Haul(int id, bool take, Vector3 at) => HaulRpc(id, take, at);
    public void Tow(int id, ulong boat) => TowRpc(id, BoatOf(boat));
    public void Wink(long told) => WinkRpc(told);
    public void Scoop(Vector3 at) => ScoopRpc(at);
    public void Shelve(int mould, int place) => ShelveRpc(mould, place);
    public void Stamp(int mould, int heap, Vector3 top, Vector3 beside, float yaw) => StampRpc(mould, heap, top, beside, yaw);
    public void WashedUp(Vector3 cameTo) => WashedUpRpc(cameTo);
    public void TakeMast() => TakeMastRpc();
    public void DropMast(Vector3 at, Quaternion turn) => DropMastRpc(at, turn);
    public void StepMast(Vector3 from) => StepMastRpc(from);
    public void Strike(double stamp) => StrikeRpc(stamp);
    public void PostDeed(int post, int deed, double stamp) => PostDeedRpc(post, deed, stamp);
    public void PostState(int post, string state) => PostStateRpc(post, state);
    public void BellTolls(int tolls) => BellTollsRpc(tolls);
    public void ChartText(string text) => ChartTextRpc(TextPacked.Pack(text));
    public void SongText(string text) => SongTextRpc(text);
    public void NewHomeText(string text) => NewHomeTextRpc(text);
    public void AboardText(string text) => AboardTextRpc(text);
    public void RuinText(string text) => RuinTextRpc(text);
    public void WingsText(string text) => WingsTextRpc(text);
    public void WingAsked(int deed, int wing, Vector3 at, float yaw) => WingAskedRpc(deed, wing, at, yaw);
    public void Patches(byte[] message) => PatchesRpc(message);
    public void PatchesAsk() => PatchesAskRpc();
    public void PatchDeed(int deed, Vector3 local, float reach) => PatchDeedRpc(deed, local, reach);
    public void ThingPatches(string thing, byte[] message) => ThingPatchesRpc(thing, message);
    public void ThingPatchesAsk(string thing) => ThingPatchesAskRpc(thing);
    public void ThingDeed(string thing, int deed, Vector3 local) => ThingDeedRpc(thing, deed, local);
    public void Chance(int kind, long place, double began, double settles, double quietUntil, int bitesHarmless) => ChanceRpc(kind, place, began, settles, quietUntil, bitesHarmless);
    public void LineState(string boat, bool trailed, bool baited, bool hooked) => LineStateRpc(boat, trailed, baited, hooked);
    public void HaulLine(string boat) => HaulLineRpc(boat);
    public void AnimalHand(long island, int herd, int which, int deed, bool take, int who, Vector2 at, double clock) => AnimalHandRpc(island, herd, which, deed, take, who, at, clock);
    public void WhaleTurned(long group, double begins, Vector3 wayAndSide, float draught, double seen, Vector2 at, Vector2 going) => WhaleTurnedRpc(group, begins, wayAndSide, draught, seen, at, going);
    public void WhaleStruck(long group, double at) => WhaleStruckRpc(group, at);
    public void ShoresText(string text) => ShoresTextRpc(text);
    public void ShoreDeed(int thing, string boat, Vector3 at) => ShoreDeedRpc(thing, boat, at);
    public void Pack(long island, byte[] told) => PackRpc(island, told);
    public void ClothTaken(string player) => ClothTakenRpc(player);
    public void SailTaken(int mast) => SailTakenRpc(mast);
    public void ChairText(string text) => ChairTextRpc(text);
    public void FarTownsText(string text) => FarTownsTextRpc(text);
    public void FarTownDid(string word) => FarTownDidRpc(word);
    public void ChairHand(bool closes, Vector3 at, float yaw) => ChairHandRpc(closes, at, yaw);
    public void RopeSaid(float[] told) => RopeSaidRpc(told);
    public void RopeHand(int hands) => RopeHandRpc(hands);
    public void ThirdText(string text) => ThirdTextRpc(text);
    public void ThirdHummed(int hand, float ratio, float loud, double since) => ThirdHummedRpc(hand, ratio, loud, since);
    public void Between(float[] said)
    {
        if (IsServer) BetweenToldRpc(said);
        else BetweenAskedRpc(said);
    }

    public void BasketSaid(float[] told) => BasketSaidRpc(told);
    public void BasketHand(int basket, int hands) => BasketHandRpc(basket, hands);
    public void DeepBellSaid(float[] told) => DeepBellSaidRpc(told);
    public void DeepBellPulled() => DeepBellPulledRpc();
    public void TownDid(Vector2 town, int[] what, double stamp, Vector3 at, float with) => TownDidRpc(town, what, stamp, at, with);
    public void PlaceText(string key, string text) => PlaceTextRpc(key, text);
    public void DamText(string text) => DamTextRpc(text);
    public void DamHand(int way) => DamHandRpc(way);
    public void BridgesText(string text) => BridgesTextRpc(text);
    public void BridgeHand(int gate, int hands) => BridgeHandRpc(gate, hands);
    public void SeaLionText(string text) => SeaLionTextRpc(text);
    public void HensText(string text) => HensTextRpc(text);
    public void AlongText(string text) => AlongTextRpc(text);
    public void LastBoatText(string text) => LastBoatTextRpc(text);
    public void AshoreText(string text) => AshoreTextRpc(TextPacked.Pack(text));
    public void WallText(string text) => WallTextRpc(text);
    public void LineChafed(string boat, int mast, float chafe, bool parted, int knots) => LineChafedRpc(boat, mast, chafe, parted, knots);
    public void KnotLine(string boat, int mast) => KnotLineRpc(boat, mast);
    public void BellRung(bool brought) => BellRungRpc(brought);
    public void PoleBlow(int kind, Vector3 at, float strength) => PoleBlowRpc(kind, at, strength);
    public void IcebergKnock(Vector3 at, float closing, float beam) => IcebergKnockRpc(at, closing, beam);
    public void Switch(int kind) => SwitchRpc(kind);
    public void SwitchSound(int kind) => SwitchSoundRpc(kind);
    public void Deed(int deed, float hour, Vector2 place) => DeedRpc(deed, hour, place);
    public void Door(Vector2 city, int doorway, bool open, int under) => DoorRpc(city, doorway, open, under);
    public void Talk(int village, int person, int to, int kind, int about, bool read, double at) => TalkRpc(TalkPacked.Pack(village, person, to, kind, about, read), at);
    public void AsksText(string text) => AsksTextRpc(TextPacked.Pack(text));
    public void TradeDeed(string deed) => TradeDeedRpc(deed);
    public void DoorSwung(Vector2 city, int doorway, bool open, int under) => DoorSwungRpc(city, doorway, open, under);

    public void Charm(int kind, Vector3 from, Vector3 aim, long tick, int landedOn, ulong boat)
    {
        if (IsServer) CharmRpc(kind, from, aim, tick, landedOn, boat);
        else CharmAskRpc(kind, from, aim, tick, landedOn, boat);
    }

    [Rpc(SendTo.Server)] public void CharmAskRpc(int kind, Vector3 from, Vector3 aim, long tick, int landedOn, ulong boat) => CharmRpc(kind, from, aim, tick, landedOn, boat);

    [Rpc(SendTo.Everyone)]
    public void CharmRpc(int kind, Vector3 from, Vector3 aim, long tick, int landedOn, ulong boat) => Meteors.Heard((CharmKind)kind, from, aim, tick, landedOn, boat);

    [Rpc(SendTo.NotServer)]
    public void TalkRpc(ulong told, double at) => Shared.TalkSaid?.Invoke(TalkPacked.Open(told), at);

    [Rpc(SendTo.NotServer)]
    public void AsksTextRpc(byte[] told) => Shared.AsksTold?.Invoke(TextPacked.Open(told));

    [Rpc(SendTo.Server)]
    public void TradeDeedRpc(string deed, RpcParams rpc = default) => Shared.TradeAsked?.Invoke((int)rpc.Receive.SenderClientId, deed);

    [Rpc(SendTo.Server)]
    public void DoorRpc(Vector2 city, int doorway, bool open, int under) => CityDoorsTold.Asked(city, doorway, open, under);

    [Rpc(SendTo.NotServer)]
    public void DoorSwungRpc(Vector2 city, int doorway, bool open, int under) => CityDoorsTold.Kept.Shown(city, doorway, open, under);

    [Rpc(SendTo.Server)]
    public void StrikeRpc(double stamp, RpcParams rpc = default)
    {
        if (DockBell.Instance != null) DockBell.Instance.StruckHere((int)rpc.Receive.SenderClientId, stamp);
    }

    [Rpc(SendTo.Server)]
    public void PostDeedRpc(int post, int deed, double stamp, RpcParams rpc = default)
    {
        var p = GamePost.Of(post);
        if (p != null) p.DoHere((int)rpc.Receive.SenderClientId, deed, stamp);
    }

    [Rpc(SendTo.NotServer)]
    public void PostStateRpc(int post, string state)
    {
        var p = GamePost.Of(post);
        if (p != null) p.Show(state);
    }

    [Rpc(SendTo.NotServer)]
    public void PatchesRpc(byte[] message)
    {
        if (PatchesShown.Instance != null) PatchesShown.Instance.Take(message);
    }

    [Rpc(SendTo.Server)]
    public void PatchesAskRpc()
    {
        if (PatchesShown.Instance != null) PatchesShown.Instance.Asked();
    }

    [Rpc(SendTo.NotServer)]
    public void ThingPatchesRpc(string thing, byte[] message) => PatchThings.Of(thing)?.take?.Invoke(message);

    [Rpc(SendTo.Server)]
    public void ThingPatchesAskRpc(string thing) => PatchThings.Of(thing)?.asked?.Invoke();

    [Rpc(SendTo.Server)]
    public void ThingDeedRpc(string thing, int deed, Vector3 local) => PatchThings.Of(thing)?.deed?.Invoke(deed, local);

    [Rpc(SendTo.NotServer)]
    public void ChanceRpc(int kind, long place, double began, double settles, double quietUntil, int bitesHarmless) => ChancesInPlay.Heard(new ChanceShared { waiting = new ChanceMoment { kind = kind, place = place, began = began, settles = settles }, quietUntil = quietUntil, bitesHarmless = bitesHarmless }, GameClock.World, Shared.Keeper);

    [Rpc(SendTo.NotServer)]
    public void LineStateRpc(string boat, bool trailed, bool baited, bool hooked) => TrailedLines.Shown(boat, trailed, baited, hooked);

    [Rpc(SendTo.NotServer)]
    public void WhaleTurnedRpc(long group, double begins, Vector3 wayAndSide, float draught, double seen, Vector2 at, Vector2 going) => Shared.WhaleTurnedTold?.Invoke(group, begins, wayAndSide, draught, (seen, at, going));

    [Rpc(SendTo.NotMe)]
    public void WhaleStruckRpc(long group, double at) => Shared.WhaleStruckTold?.Invoke(group, at);

    [Rpc(SendTo.NotServer)]
    public void BetweenToldRpc(float[] said) => Shared.Between.heard?.Invoke(0, said);

    [Rpc(SendTo.Server)]
    public void BetweenAskedRpc(float[] said, RpcParams rpc = default) => Shared.Between.heard?.Invoke((int)rpc.Receive.SenderClientId, said);

    [Rpc(SendTo.NotServer)]
    public void BasketSaidRpc(float[] told) => Shared.BasketTold?.Invoke(told);

    [Rpc(SendTo.Server)]
    public void BasketHandRpc(int basket, int hands, RpcParams rpc = default) => Shared.BasketAsked?.Invoke((int)rpc.Receive.SenderClientId, basket, hands);

    [Rpc(SendTo.NotServer)]
    public void DeepBellSaidRpc(float[] told) => Shared.DeepBell.told?.Invoke(told);

    [Rpc(SendTo.Server)]
    public void DeepBellPulledRpc() => Shared.DeepBell.pulled?.Invoke();

    [Rpc(SendTo.NotMe)]
    public void TownDidRpc(Vector2 town, int[] what, double stamp, Vector3 at, float with) => Shared.Town.did?.Invoke(town, what, stamp, at, with);

    [Rpc(SendTo.NotServer)]
    public void ShoresTextRpc(string text) => Shared.ShoresTold?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void ShoreDeedRpc(int thing, string boat, Vector3 at) => Shared.ShoreDone?.Invoke(thing, boat, at);

    [Rpc(SendTo.Server)]
    public void ClothTakenRpc(string player) => Shared.ClothAsked?.Invoke(player);

    [Rpc(SendTo.Server)]
    public void SailTakenRpc(int mast) => Shared.SailAsked?.Invoke(mast);

    [Rpc(SendTo.NotServer)]
    public void FarTownsTextRpc(string text) => Shared.FarTownsTold?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void FarTownDidRpc(string word) => Shared.FarTownHeard?.Invoke(word);

    [Rpc(SendTo.NotServer)]
    public void ChairTextRpc(string text) => Shared.ChairTold?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void RopeSaidRpc(float[] told) => Shared.RopeTold?.Invoke(told);

    [Rpc(SendTo.Server)]
    public void RopeHandRpc(int hands, RpcParams rpc = default) => Shared.RopeAsked?.Invoke((int)rpc.Receive.SenderClientId, hands);

    [Rpc(SendTo.Server)]
    public void ChairHandRpc(bool closes, Vector3 at, float yaw, RpcParams rpc = default) => Shared.ChairAsked?.Invoke((int)rpc.Receive.SenderClientId, closes, at, yaw);

    [Rpc(SendTo.NotServer)]
    public void ThirdTextRpc(string text) => Shared.Third.told?.Invoke(text);

    [Rpc(SendTo.NotMe)]
    public void ThirdHummedRpc(int hand, float ratio, float loud, double since, RpcParams rpc = default) => Shared.Third.heard?.Invoke((int)rpc.Receive.SenderClientId, hand, ratio, loud, since);

    [Rpc(SendTo.NotServer)]
    public void SeaLionTextRpc(string text) => Shared.SeaLion.told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void HensTextRpc(string text) => Shared.Hens.told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void AlongTextRpc(string text) => Shared.Along.told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void LastBoatTextRpc(string text) => Shared.LateBoat.told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void AshoreTextRpc(byte[] told) => AnimalsAtHand.AsTold(TextPacked.Open(told));

    [Rpc(SendTo.NotServer)]
    public void WallTextRpc(string text) => Shared.Wall.told?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void PlaceTextRpc(string key, string text) => Shared.Places.Hear(key, text);

    [Rpc(SendTo.NotServer)]
    public void DamTextRpc(string text) => Shared.Dam.told?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void DamHandRpc(int way, RpcParams rpc = default) => Shared.Dam.asked?.Invoke((int)rpc.Receive.SenderClientId, way);

    [Rpc(SendTo.NotServer)]
    public void BridgesTextRpc(string text) => Shared.Bridges.told?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void BridgeHandRpc(int gate, int hands, RpcParams rpc = default) => Shared.Bridges.asked?.Invoke((int)rpc.Receive.SenderClientId, gate, hands);

    [Rpc(SendTo.Server)]
    public void HaulLineRpc(string boat) => TrailedLines.HauledHere(boat);
    [Rpc(SendTo.Everyone)] public void AnimalHandRpc(long island, int herd, int which, int deed, bool take, int who, Vector2 at, double clock)
    {
        if (Shared.AnimalSaid?.Invoke(island, herd, which, deed, take, who, at, clock) != true) AnimalsAtHand.Heard(island, herd, which, deed, take, who, at, clock);
    }

    [Rpc(SendTo.NotMe)] public void WinkRpc(long told) => LidLamps.Heard(told);

    [Rpc(SendTo.NotMe)] public void PackRpc(long island, byte[] told) => PackAtHand.Heard(island, told);

    [Rpc(SendTo.NotServer)]
    public void LineChafedRpc(string boat, int mast, float chafe, bool parted, int knots) => ChafedSheets.Shown(new ChafeSaved { boat = boat, mast = mast, chafe = chafe, parted = parted, knots = knots });

    [Rpc(SendTo.Server)] public void KnotLineRpc(string boat, int mast) => ChafedSheets.KnottedHere(boat, mast);

    [Rpc(SendTo.Server)]
    public void PatchDeedRpc(int deed, Vector3 local, float reach)
    {
        if (PatchesShown.Instance != null) PatchesShown.Instance.DeedHere(deed, local, reach);
    }

    [Rpc(SendTo.NotServer)]
    public void SongTextRpc(string text) => KeptText.Song.Told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void WordsTextRpc(byte[] told) => KeptText.Words.Told?.Invoke(TextPacked.Open(told));

    public const float WordsEvery = 5f, WordsAgainEvery = 20f;
    float nextWords, nextWordsAgain;
    string wordsSent = "";

    void TellWords()
    {
        if (!GameClock.Reached(nextWords)) return;
        nextWords = GameClock.Next(WordsEvery);
        string words = KeptText.Words.Saved;
        if (words == wordsSent && !GameClock.Reached(nextWordsAgain)) return;
        nextWordsAgain = GameClock.Next(WordsAgainEvery);
        wordsSent = words;
        WordsTextRpc(TextPacked.Pack(words));
    }

    [Rpc(SendTo.NotServer)]
    public void NewHomeTextRpc(string text) => KeptText.NewHomeDeeds.Told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void AboardTextRpc(string text) => KeptText.Aboard.Told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void RuinTextRpc(string text) => KeptText.Ruin.Told?.Invoke(text);

    [Rpc(SendTo.NotServer)]
    public void WingsTextRpc(string text) => WingHeld.Told?.Invoke(text);

    [Rpc(SendTo.Server)]
    public void WingAskedRpc(int deed, int wing, Vector3 at, float yaw, RpcParams rpc = default) => WingHeld.Asked?.Invoke((int)rpc.Receive.SenderClientId, (WingHeld.Deed)deed, wing, at, yaw);

    [Rpc(SendTo.NotServer)]
    public void ChartTextRpc(byte[] told)
    {
        if (CrewChart.Instance != null) CrewChart.Instance.Take(TextPacked.Open(told), false);
    }

    [Rpc(SendTo.Everyone)]
    public void BellTollsRpc(int tolls)
    {
        if (DockBell.Instance != null) DockBell.Instance.Toll(tolls);
    }

    [Rpc(SendTo.Everyone)]
    public void PoleBlowRpc(int kind, Vector3 at, float strength) => PolesHeld.Heard((PoleSound)kind, at, strength);

    [Rpc(SendTo.Everyone)]
    public void IcebergKnockRpc(Vector3 at, float closing, float beam) => Icebergs.Knocked(at, closing, beam);

    [Rpc(SendTo.Everyone)]
    public void BellRungRpc(bool brought)
    {
        if (DockBell.Instance != null) DockBell.Instance.Sound(brought);
    }

    [Rpc(SendTo.Server)]
    public void SwitchRpc(int kind)
    {
        var w = WorldSwitch.Of((WorldSwitch.Kind)kind);
        if (w != null) w.WorkHere();
    }

    [Rpc(SendTo.Everyone)]
    public void SwitchSoundRpc(int kind)
    {
        var w = WorldSwitch.Of((WorldSwitch.Kind)kind);
        if (w != null) w.Sound();
    }

    [Rpc(SendTo.Server)]
    public void DeedRpc(int deed, float hour, Vector2 place) => WorldDeeds.Here((WorldDeeds.Deed)deed, hour, place);

    [Rpc(SendTo.Server)]
    public void TakeRpc(int id, int hand, RpcParams from = default)
    {
        if (LooseThings.Instance != null) LooseThings.Instance.TakeBy(id, (int)from.Receive.SenderClientId, hand);
    }

    static Loose HeldBySender(int id, RpcParams from, string what)
    {
        var things = LooseThings.Instance;
        if (things == null) return null;
        var x = things.Find(id);
        int who = (int)from.Receive.SenderClientId;
        if (x != null && x.State == LooseState.Held && x.Who == who) return x;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET refused: player {0} asked to {1} thing {2}, which {3}", who, what, id, x == null ? "is not there" : x.State == LooseState.Held ? "player " + x.Who + " holds" : "nobody holds (" + x.State + ")"));
        return null;
    }

    [Rpc(SendTo.Server)]
    public void DropRpc(int id, Vector3 at, Quaternion turn, Vector3 going, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "drop");
        if (x != null) LooseThings.Instance.DropAt(x, at, turn, going);
    }

    [Rpc(SendTo.Server)]
    public void LayRpc(int id, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "lay");
        if (x != null && Castaway.Instance != null) Castaway.Instance.LayPart(x);
    }

    [Rpc(SendTo.Server)]
    public void PutAboardRpc(int id, NetworkBehaviourReference onto, Vector3 local, Quaternion turn, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "put aboard");
        if (x != null && onto.TryGet(out NetBoat net)) LooseThings.Instance.PutAboard(x, net.Boat, local, turn);
    }

    [Rpc(SendTo.Server)]
    public void HangRpc(int id, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "hang");
        if (x != null) LooseThings.Instance.Hang(x);
    }

    [Rpc(SendTo.Server)]
    public void StandRpc(int id, int slot, Vector3 at, Quaternion turn, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "stand");
        if (x != null) LooseThings.Instance.Stand(x, slot, at, turn);
    }

    [Rpc(SendTo.Server)]
    public void FitRpc(int id, NetworkBehaviourReference onto, RpcParams from = default)
    {
        var x = HeldBySender(id, from, "fit");
        if (x != null && onto.TryGet(out NetBoat net)) LooseThings.Instance.Fit(x, net.Boat);
    }

    [Rpc(SendTo.Server)]
    public void PullRpc(long island, int stand, int hand, RpcParams from = default)
    {
        if (LooseThings.Instance != null) LooseThings.Instance.Pull(island, stand, (int)from.Receive.SenderClientId, hand);
    }

    [Rpc(SendTo.Server)]
    public void ResinRpc(long island, int tree, int hand, Vector3 at, RpcParams from = default)
    {
        if (LooseThings.Instance != null) LooseThings.Instance.Gather(island, tree, at, (int)from.Receive.SenderClientId, hand);
    }

    [Rpc(SendTo.Server)]
    public void HaulRpc(int id, bool take, Vector3 at, RpcParams from = default)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        int who = (int)from.Receive.SenderClientId;
        if (take) things.TakeTimberBy(things.Find(id), who, at);
        else things.ReleaseTimberBy(things.Find(id), who);
    }

    [Rpc(SendTo.Server)]
    public void TowRpc(int id, NetworkBehaviourReference onto)
    {
        if (LooseThings.Instance != null && onto.TryGet(out NetBoat net)) LooseThings.Instance.TowBy(LooseThings.Instance.Find(id), net.Boat);
    }

    [Rpc(SendTo.Server)]
    public void ScoopRpc(Vector3 at)
    {
        if (Sandcastles.Instance != null) Sandcastles.Instance.Scoop(at);
    }

    [Rpc(SendTo.Server)]
    public void ShelveRpc(int mould, int place, RpcParams from = default)
    {
        var x = HeldBySender(mould, from, "shelve");
        if (x != null) LooseThings.Instance.Shelve(x, place);
    }

    [Rpc(SendTo.Server)]
    public void StampRpc(int mould, int heap, Vector3 top, Vector3 beside, float yaw, RpcParams from = default)
    {
        var x = HeldBySender(mould, from, "stamp with");
        if (x != null) LooseThings.Instance.Stamp(x, heap, top, beside, yaw);
    }

    void ShareHeaps()
    {
        var castles = Sandcastles.Instance;
        if (castles == null || castles.Book.Version == heapsShared) return;
        heapsShared = castles.Book.Version;
        heaps.Clear();
        foreach (var h in castles.Book.heaps) heaps.Add(new ForceNetworkSerializeByMemcpy<HeapShared>(HeapShared.Of(h)));
    }

    [Rpc(SendTo.Server)]
    public void WashedUpRpc(Vector3 cameTo, RpcParams from = default)
    {
        if (LooseThings.Instance != null) LooseThings.Instance.WashAshore((int)from.Receive.SenderClientId, cameTo);
    }

    [Rpc(SendTo.Server)]
    public void TakeMastRpc(RpcParams from = default)
    {
        if (VillageMast.Instance != null) VillageMast.Instance.TakeBy((int)from.Receive.SenderClientId);
    }

    [Rpc(SendTo.Server)]
    public void DropMastRpc(Vector3 at, Quaternion turn, RpcParams from = default)
    {
        if (MastHeldBySender(from, "put down")) VillageMast.Instance.DropAt(at, turn);
    }

    [Rpc(SendTo.Server)]
    public void StepMastRpc(Vector3 near, RpcParams from = default)
    {
        if (MastHeldBySender(from, "step")) VillageMast.Instance.StepBy(near);
    }

    static bool MastHeldBySender(RpcParams from, string what)
    {
        var mast = VillageMast.Instance;
        if (mast == null) return false;
        int who = (int)from.Receive.SenderClientId;
        if (mast.State == 2 + who) return true;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET refused: player {0} asked to {1} the village's new mast, which {2}", who, what, mast.State == 0 ? "lies free" : mast.State == 1 ? "is stepped" : "player " + (mast.State - 2) + " holds"));
        return false;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer) Shared.LeapTogether = LeapPlannedEverywhere;
        islandsTold.Joined();
        raftOwnersTold.Joined();
        hoursHeard = null;
        if (!IsServer) CityDoorsTold.Kept.AnotherWorld();
        if (!IsServer) AnimalsAtHand.AsTold("");
        if (!IsServer) StartCoroutine(JoiningPlanned());
        if (!IsServer) IceAskRpc();
    }

    public const float JoinersWaitedFor = 5f;

    bool joinPlanned;
    readonly System.Collections.Generic.HashSet<ulong> leapWaitsFor = new();

    double HostClockNow() => following.At(hostClock.Value.now, hostClock.Value.server, hostClock.Value.times, hostHeard.Value, NetworkManager.ServerTime.Time);

    System.Collections.IEnumerator JoiningPlanned()
    {
        int join = following.Join();
        double hostWorld = HostClockNow() + worldAhead.Value;
        yield return LeapPlanned.Until(LeapPlanned.Plan(hostWorld, LeapPlanned.PlacesNow(), new[] { LeapPlanned.EyeNow() }, hourShift.Value, hoursHad.Value.Value), "joining the host");
        if (!following.StillJoined(join)) yield break;
        GameClock.UseHost(HostClockNow);
        joinPlanned = true;
    }

    public void LeapPlannedEverywhere(double world, Vector2[] landing, System.Action leap)
    {
        if (!IsServer) return;
        StartCoroutine(PlannedEverywhere(world, landing, leap));
    }

    System.Collections.IEnumerator PlannedEverywhere(double world, Vector2[] landing, System.Action leap)
    {
        leapWaitsFor.Clear();
        foreach (ulong id in NetworkManager.ConnectedClientsIds)
            if (id != NetworkManager.ServerClientId) leapWaitsFor.Add(id);
        LeapComingRpc(world, landing);
        var places = LeapPlanned.PlacesNow();
        places.AddRange(landing);
        var mine = LeapPlanned.Plan(world, places, landing);
        float began = GameClock.RealSeconds;
        while (!mine.Ready || leapWaitsFor.Count > 0 && GameClock.RealSeconds - began < JoinersWaitedFor) yield return null;
        mine.Say("by the host");
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "NET leap: {0} after {1:0.000} s", leapWaitsFor.Count == 0 ? "every joiner had planned it" : leapWaitsFor.Count + " joiner(s) had not answered, leapt without them", GameClock.RealSeconds - began));
        leap();
    }

    [Rpc(SendTo.NotServer)]
    void LeapComingRpc(double world, Vector2[] landing)
    {
        StartCoroutine(JoinerPlansTheLeap(world, landing));
    }

    System.Collections.IEnumerator JoinerPlansTheLeap(double world, Vector2[] landing)
    {
        var places = LeapPlanned.PlacesNow();
        places.AddRange(landing);
        var eyes = new System.Collections.Generic.List<Vector2>(landing) { LeapPlanned.EyeNow() };
        yield return LeapPlanned.Until(LeapPlanned.Plan(world, places, eyes), "by the joiner, the host's leap coming");
        LeapReadyRpc();
    }

    [Rpc(SendTo.Server)]
    void LeapReadyRpc(RpcParams rpc = default)
    {
        leapWaitsFor.Remove(rpc.Receive.SenderClientId);
    }

    [Rpc(SendTo.Server)]
    void IceAskRpc(RpcParams rpc = default)
    {
        AshoreText(AnimalsAtHand.Kept);
        string text = IceBreaks.Text();
        Debug.Log($"NET ice: player {rpc.Receive.SenderClientId} joined, sent the broken ice ({IceBreaks.Bites.Count} bites, {IceBreaks.Shatters.Count} shattered)");
        string bergs = Icebergs.Afloat();
        Debug.Log($"NET ice: and the bergs afloat, {(bergs.Length == 0 ? 0 : bergs.Split('\n').Length)}");
        string rogues = Meteors.Running();
        Debug.Log($"NET ice: and the rogue waves running, {(rogues.Length == 0 ? 0 : rogues.Split('\n').Length)}");
        IceHeardRpc(text, bergs, rogues, RpcTarget.Single(rpc.Receive.SenderClientId, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams)]
    void IceHeardRpc(string text, string bergs, string rogues, RpcParams rpc)
    {
        Debug.Log($"NET waves: the host's rogue waves running heard on joining, {Meteors.TakeRunning(rogues)} raised");
        int added = IceBreaks.AsTheHosts(text);
        Debug.Log($"NET ice: the host's broken ice heard on joining, {added} new ({IceBreaks.Bites.Count} bites, {IceBreaks.Shatters.Count} shattered held)");
        int raised = Icebergs.TakeAfloat(bergs);
        Debug.Log($"NET ice: the host's bergs afloat heard on joining, {raised} raised");
    }

    public override void OnNetworkDespawn()
    {
        if (Shared.LeapTogether == (System.Action<double, Vector2[], System.Action>)LeapPlannedEverywhere) Shared.LeapTogether = null;
        if (!IsServer)
        {
            following.Leave();
            joinPlanned = false;
            double world = GameClock.World;
            GameClock.GiveUpSpeed(TheHost);
            GameClock.GiveUpAhead(TheHost);
            GameClock.UseReal();
            GameClock.SetMultiplier(1f);
            GameClock.MoveWorldTo(world);
            Pace.Use(Pace.Mine);
            HostRules.Heard(null);
        }
    }

    void ShareLoose()
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        if (things.Rule != null)
        {
            if (loose.Count > 0) loose.Clear();
            SharePulls();
            return;
        }
        int n = things.All.Count;
        bool same = loose.Count == n;
        for (int i = 0; same && i < n; i++) same = things.All[i] != null && loose[i].Value.id == things.All[i].Id;
        if (!same)
        {
            loose.Clear();
            foreach (var x in things.All) if (x != null) loose.Add(new ForceNetworkSerializeByMemcpy<LooseShared>(things.ShareOf(x)));
        }
        else
            for (int i = 0; i < n; i++)
            {
                var now = things.ShareOf(things.All[i]);
                var was = loose[i].Value;
                if (now.state != was.state || now.who != was.who || now.hand != was.hand || now.slot != was.slot || now.on != was.on
                    || (now.at - was.at).sqrMagnitude > 0.0009f || Quaternion.Angle(now.turn, was.turn) > 1.5f
                    || Mathf.Abs(now.flame - was.flame) > 0.02f || (now.flame > 0f) != (was.flame > 0f)) loose[i] = new ForceNetworkSerializeByMemcpy<LooseShared>(now);
            }
        SharePulls();
    }

    void ShareRaftOwners()
    {
        if (OwnRafts.Instance == null) return;
        Unity.Collections.FixedString512Bytes now = OwnRafts.Instance.Book.Text;
        if (!raftOwners.Value.Equals(now)) raftOwners.Value = now;
    }

    void FollowRaftOwners()
    {
        if (OwnRafts.Instance == null || raftOwners.Value.Length == 0 || !raftOwnersTold.New(!raftOwners.Value.Equals(raftOwnersHeard))) return;
        OwnRafts.Instance.Book.Hears((raftOwnersHeard = raftOwners.Value).ToString());
    }

    void SharePulls()
    {
        bool pulled = pulls.Count == Flax.Pulls.Count;
        for (int i = 0; pulled && i < pulls.Count; i++) pulled = pulls[i].Value.Equals(Flax.Pulls[i]);
        if (pulled) return;
        pulls.Clear();
        foreach (var p in Flax.Pulls) pulls.Add(p);
    }

    void FollowLoose()
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        listed.Clear();
        for (int i = 0; i < loose.Count && things.Rule == null; i++)
        {
            listed.Add(loose[i].Value.id);
            things.Follow(loose[i].Value);
        }
        if (things.Rule == null) things.FollowGone(listed);
        bool pulled = pulls.Count == Flax.Pulls.Count;
        for (int i = 0; pulled && i < pulls.Count; i++) pulled = pulls[i].Value.Equals(Flax.Pulls[i]);
        if (pulled) return;
        Flax.Pulls.Clear();
        foreach (var p in pulls) Flax.Pulls.Add(p.Value);
    }

    void Update()
    {
        using var cost = Cost.Of("NetWorld.Update");
        if (!IsSpawned) return;
        CityDoorsTold.TellKeptAgain();
        var sky = theSky.InScene;
        var sea = theSea.InScene;
        var cast = Castaway.Instance;
        if (IsServer)
        {
            NetDomains.Step();
            TellWords();
            if (playersHurt.Value != HostRules.PlayersHurtPlayers) playersHurt.Value = HostRules.PlayersHurtPlayers;
            if (cast != null && cast.Begun)
            {
                int parts = cast.LogsPlaced | (cast.MastPlaced ? 256 : 0) | 512 | ((cast.Jumps & 0xFF) << 10);
                if (raftParts.Value != parts) raftParts.Value = parts;
                if (!breezeUntil.Value.Equals(cast.BreezeUntil)) breezeUntil.Value = cast.BreezeUntil;
                if (fairToward.Value != cast.FairToward) fairToward.Value = cast.FairToward;
                if (!gustStrikes.Value.Equals(cast.GustStrikes)) gustStrikes.Value = cast.GustStrikes;
                if (gustPlace.Value != cast.GustPlace) gustPlace.Value = cast.GustPlace;
                if (!smallGust.Value.Equals(cast.SmallGust)) smallGust.Value = cast.SmallGust;
                if (smallGustPlace.Value != cast.SmallGustPlace) smallGustPlace.Value = cast.SmallGustPlace;
            }
            ShareLoose();
            ShareHeaps();
            ShareRaftOwners();
            var loom = Loom.Instance;
            if (loom != null)
            {
                if (!loomSince.Value.Equals(loom.Since)) loomSince.Value = loom.Since;
                if (loomWoven.Value != loom.Woven) loomWoven.Value = loom.Woven;
            }
            var yard = CanoeYard.Instance;
            if (yard != null)
            {
                int have = yard.LogsIn | (yard.LumpsIn << 4);
                if (canoeHave.Value != have) canoeHave.Value = have;
                if (!canoeLogsAt.Value.Equals(yard.LogsAt)) canoeLogsAt.Value = yard.LogsAt;
                if (!canoeLumpsAt.Value.Equals(yard.LumpsAt)) canoeLumpsAt.Value = yard.LumpsAt;
            }
            var mast = VillageMast.Instance;
            if (mast != null)
            {
                var place = mast.Place;
                if (place.w != mastPlace.Value.w || ((Vector3)place - (Vector3)mastPlace.Value).sqrMagnitude > 0.0009f) mastPlace.Value = place;
                if (Quaternion.Angle(mast.Turn, mastTurn.Value) > 1.5f) mastTurn.Value = mast.Turn;
            }
            double server = NetworkManager.ServerTime.Time;
            hostHeard.Value = server;
            if (hostClock.Value.times != GameClock.Multiplier || System.Math.Abs(GameClock.Now - hostClock.Value.At(server)) > 0.02)
                hostClock.Value = new HostClock { now = GameClock.Now, server = server, times = GameClock.Multiplier };
            if (System.Math.Abs(GameClock.Ahead - worldAhead.Value) > 0.02) worldAhead.Value = GameClock.Ahead;
            if (!pace.Value.Value.Equals(Pace.Settings)) pace.Value = new ForceNetworkSerializeByMemcpy<PaceSettings>(Pace.Settings);
            long made = Shared.IslandsHere != null ? Shared.IslandsHere() : 0L;
            if (islands.Value != made) islands.Value = made;
            if (sky != null)
            {
                if (hourShift.Value != sky.HourShift) hourShift.Value = sky.HourShift;
                if (dayWaits.Value != sky.DayWaits) dayWaits.Value = sky.DayWaits;
                if (nightWaits.Value != sky.NightWaits) nightWaits.Value = sky.NightWaits;
                var next = new HourNext { to = sky.NextShift.to, at = sky.NextShift.at };
                if (!hourNext.Value.Equals(next)) hourNext.Value = next;
                var had = sky.HoursHad;
                if (!hoursHad.Value.Value.Equals(had)) hoursHad.Value = new ForceNetworkSerializeByMemcpy<HoursHad>(had);
                if (byHand.Value == sky.driveSea) byHand.Value = !sky.driveSea;
            }
            if (sea != null && byHand.Value)
            {
                var w = new Vector3(sea.weather.windStrength, sea.weather.windToward.x, sea.weather.windToward.y);
                if ((w - wind.Value).sqrMagnitude > 1e-6f) wind.Value = w;
                var more = new Vector4(sea.weather.gusts, sea.weather.swellHeight, sea.weather.swellLength, cast != null && cast.Storming ? 1f : 0f);
                if ((more - seaByHand.Value).sqrMagnitude > 1e-6f) seaByHand.Value = more;
            }
            return;
        }
        if (islands.Value != 0 && Shared.IslandsFollow != null && islandsTold.New(islands.Value != islandsFollowed)) Shared.IslandsFollow(islandsFollowed = islands.Value);
        if (cast != null && (raftParts.Value & 512) != 0) cast.FairWindFollow(breezeUntil.Value, fairToward.Value);
        if (cast != null && (raftParts.Value & 512) != 0)
        {
            cast.GustFollow(gustStrikes.Value, gustPlace.Value);
            cast.SmallGustFollow(smallGust.Value, smallGustPlace.Value);
        }
        if (VillageMast.Instance != null && mastPlace.Value != Vector4.zero) VillageMast.Instance.Show(mastPlace.Value, mastTurn.Value);

        if (cast != null && (raftParts.Value & 512) != 0) cast.Follow(raftParts.Value & 255, (raftParts.Value & 256) != 0, (raftParts.Value >> 10) & 0xFF);
        FollowLoose();
        FollowRaftOwners();
        if (Sandcastles.Instance != null) Sandcastles.Instance.Follow(heaps.Count, heapAt);
        if (Loom.Instance != null) Loom.Instance.Follow(loomSince.Value, loomWoven.Value);
        if (CanoeYard.Instance != null) CanoeYard.Instance.Follow(canoeHave.Value & 15, canoeHave.Value >> 4, canoeLogsAt.Value, canoeLumpsAt.Value);
        GameClock.AskSpeed(TheHost, GameClock.Rank.Network, 1f);
        if (joinPlanned) GameClock.AskAhead(TheHost, GameClock.Rank.Network, worldAhead.Value);
        if (!Pace.Settings.Equals(pace.Value.Value)) Pace.UseOfAnotherWorld(pace.Value.Value);
        if (!HostRules.HeardFromHost || HostRules.PlayersHurtPlayers != playersHurt.Value) HostRules.Heard(playersHurt.Value);
        if (GameClock.Multiplier != hostClock.Value.times) GameClock.SetMultiplier(hostClock.Value.times);
        if (sky != null)
        {
            sky.HourShift = hourShift.Value;
            sky.DayWaits = dayWaits.Value;
            sky.NightWaits = nightWaits.Value;
            sky.ShiftTo(hourNext.Value.to, hourNext.Value.at);
            if (hoursHeard is not { } heard || !heard.Equals(hoursHad.Value.Value)) sky.HadHours((hoursHeard = hoursHad.Value.Value).Value);
            sky.driveSea = !byHand.Value;
        }
        if (cast != null && cast.Begun) cast.Storm(byHand.Value && seaByHand.Value.w > 0.5f);
        if (sea != null && byHand.Value)
        {
            var w = sea.weather;
            w.windStrength = wind.Value.x;
            w.windToward = new Vector2(wind.Value.y, wind.Value.z);
            w.gusts = seaByHand.Value.x;
            w.swellHeight = seaByHand.Value.y;
            w.swellLength = seaByHand.Value.z;
            w.swellToward = w.windToward;
            sea.weather = w;
        }
    }
}
