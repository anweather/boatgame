using System.Collections.Generic;
using UnityEngine;

// One of the world's own switches (B254), worked with an empty hand as the dock's bell is (look at it, close a hand: D7): the village's gong moves the day on to the next of dawn, noon, dusk and night; the offering bowl at the hill's shrine calls a storm, there in ten minutes; the calm stone beside it sends the storm on (WorldDeeds). The host (or a lone player) does it; a crew member's stroke goes to the host (NetWorld.SwitchRpc) and every machine hears it (NetWorld.SwitchSoundRpc). Built by Village from the building kit's parts (D18).
public class WorldSwitch : MonoBehaviour
{
    public enum Kind { Gong, Storm, Calm }

    public const float Reach = 1.6f, Round = 0.45f, Level = 0.8f;

    public Kind kind;

    public Vector3 At { get; set; }

    public int Heard { get; private set; }

    static readonly List<WorldSwitch> all = new();

    public static WorldSwitch Of(Kind k) => all.Find(w => w != null && w.kind == k);

    bool pointed, wasClosed;

    void OnEnable() => all.Add(this);

    void OnDisable() => all.Remove(this);

    bool LookedAt(Transform eye, float reach)
    {
        var to = At - eye.position;
        float t = Vector3.Dot(to, eye.forward);
        if (t < 0f || t > reach) return false;
        return (eye.position + eye.forward * t - At).magnitude < Round;
    }

    void Update()
    {
        using var cost = Cost.Of("WorldSwitch.Update");
        var s = Sailor.Mine;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (s == null || cam == null) return;
        bool afoot = !s.Aboard && s.HangingOn == null && !s.Diving && !s.Swimming;
        bool empty = s.Carrying == 0 && !s.Laden[0] && !s.Laden[1] && s.Holding[0] == null && s.Holding[1] == null;
        bool closed = s.HandClosed;
        if (afoot && empty && LookedAt(cam.transform, s.reach + Reach))
        {
            s.LooseAt = At;
            pointed = true;
            if (closed && !wasClosed) Work();
        }
        wasClosed = closed;
    }

    public void Work()
    {
        var net = Unity.Netcode.NetworkManager.Singleton;
        if (net != null && net.IsListening && !net.IsServer)
        {
            if (NetWorld.Instance != null) NetWorld.Instance.SwitchRpc((int)kind);
            return;
        }
        WorkHere();
    }

    public void WorkHere()
    {
        var deed = kind switch { Kind.Gong => WorldDeeds.Deed.Gong, Kind.Storm => WorldDeeds.Deed.Storm, _ => WorldDeeds.Deed.Calm };
        WorldDeeds.Here(deed, 0f, new Vector2(At.x, At.z));
        var net = Unity.Netcode.NetworkManager.Singleton;
        if (net != null && net.IsListening && NetWorld.Instance != null) NetWorld.Instance.SwitchSoundRpc((int)kind);
        else Sound();
    }

    public void Sound()
    {
        Heard++;
        Sounds.Once(kind switch { Kind.Gong => "Gong", Kind.Storm => "Offering", _ => "Calm stone" }, At, Level, 1f, 3f, kind == Kind.Gong ? 400f : 150f);
        Debug.Log(kind switch { Kind.Gong => "SWITCH the gong struck", Kind.Storm => "SWITCH an offering at the storm shrine", _ => "SWITCH the calm stone touched" });
    }
}
