using Unity.Netcode;
using UnityEngine;

// The world's time and the test's own weather, shared (D3): everything else about the world (the
// waves, the weather, the islands, the birds and fish) comes out of the seed and the clock the same
// on every machine, so only the clock is sent. The host's clock is the clock: how far it is from the
// network's own time, how far the world's time has been hurried ahead of it (F5), and how far the day
// has been moved (9, 0). And the wind when it has been taken over by hand ([ ] , .), which is the
// host's to set.
public class NetWorld : NetworkBehaviour
{
    readonly NetworkVariable<double> clockAhead = new();   // the sea's clock less the network's time
    readonly NetworkVariable<double> worldAhead = new();   // SeaClock.Ahead
    readonly NetworkVariable<float> hourShift = new();
    readonly NetworkVariable<bool> byHand = new();
    readonly NetworkVariable<Vector3> wind = new();        // strength, and the way it blows (x, z)
    readonly NetworkVariable<int> raftParts = new();       // the raft being built (Land/Castaway): logs laid, 256 its mast, 512 that it is this game's start, and from 1024 up how many times the host has jumped ahead

    readonly NetworkVariable<Vector4> seaByHand = new();   // with the wind by hand: its gusts, the swell's height and length, and 1 for the storm forced overhead

    public static NetWorld Instance { get; private set; }

    void Awake() => Instance = this;

    /// <summary>A crew member has laid a part at the raft (1 a log, 2 the mast).</summary>
    [Rpc(SendTo.Server)]
    public void LayRpc(int kind)
    {
        if (Castaway.Instance != null) Castaway.Instance.Lay(kind);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) SeaClock.Source = () => NetworkManager.ServerTime.Time + clockAhead.Value;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) SeaClock.Source = null;
    }

    void Update()
    {
        if (!IsSpawned) return;
        var sky = Sky.Instance;
        var sea = Sea.Instance;
        var cast = Castaway.Instance;
        if (IsServer)
        {
            if (cast != null && cast.Begun)
            {
                int parts = cast.LogsPlaced | (cast.MastPlaced ? 256 : 0) | 512 | ((cast.Jumps & 0xFF) << 10);
                if (raftParts.Value != parts) raftParts.Value = parts;
            }
            double ahead = SeaClock.Now - NetworkManager.ServerTime.Time;
            if (System.Math.Abs(ahead - clockAhead.Value) > 0.02) clockAhead.Value = ahead;
            if (System.Math.Abs(SeaClock.Ahead - worldAhead.Value) > 0.02) worldAhead.Value = SeaClock.Ahead;
            if (sky != null)
            {
                if (hourShift.Value != sky.HourShift) hourShift.Value = sky.HourShift;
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
        if (cast != null && (raftParts.Value & 512) != 0) cast.Follow(raftParts.Value & 255, (raftParts.Value & 256) != 0, (raftParts.Value >> 10) & 0xFF);
        // A crew member's machine: the host's time and weather. (It doesn't hurry time itself: it follows.)
        SeaClock.Speed = 1f;
        SeaClock.Ahead = worldAhead.Value;
        if (sky != null)
        {
            sky.HourShift = hourShift.Value;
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
