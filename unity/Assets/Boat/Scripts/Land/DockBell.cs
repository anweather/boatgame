using UnityEngine;

// The bell at the village dock's end (B255): struck with an empty hand (look at it, close a hand: D7), it brings a new raft alongside the berth by the dock's head, tied to the berth's post (OwnRafts.Strike), when the berth is empty; while a raft lies there it sounds flat and brings nothing. The host (or a lone player) decides; a crew member's stroke goes to the host (NetWorld.StrikeRpc) and every machine hears the bell (NetWorld.BellRungRpc). Its look is the building kit's (D18): a post, a crossbar and a hanging wooden bell.
public class DockBell : MonoBehaviour
{
    public const float Reach = 1.6f, Round = 0.35f, BellLevel = 0.7f;

    public static DockBell Instance { get; private set; }

    public Vector3 Bell { get; set; }

    bool pointed, wasClosed;
    static AudioClip rung, flat;

    public int Rung { get; private set; }
    public int Flat { get; private set; }

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    bool LookedAt(Transform eye, float reach)
    {
        var to = Bell - eye.position;
        float t = Vector3.Dot(to, eye.forward);
        if (t < 0f || t > reach) return false;
        return (eye.position + eye.forward * t - Bell).magnitude < Round;
    }

    void Update()
    {
        using var cost = Cost.Of("DockBell.Update");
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
            s.LooseAt = Bell;
            pointed = true;
            if (closed && !wasClosed) Strike();
        }
        wasClosed = closed;
    }

    public void Strike()
    {
        var net = Unity.Netcode.NetworkManager.Singleton;
        bool together = net != null && net.IsListening;
        if (together && !net.IsServer)
        {
            if (NetWorld.Instance != null) NetWorld.Instance.StrikeRpc();
            return;
        }
        StruckHere();
    }

    public void StruckHere()
    {
        bool brought = OwnRafts.Instance != null && OwnRafts.Instance.Strike() != null;
        var net = Unity.Netcode.NetworkManager.Singleton;
        if (net != null && net.IsListening && NetWorld.Instance != null) NetWorld.Instance.BellRungRpc(brought);
        else Sound(brought);
    }

    public void Sound(bool brought)
    {
        if (brought) Rung++;
        else Flat++;
        rung ??= Noise.Once("Bell: rung", 2.6f, 431u, (ref Maker m) =>
            Noise.Knock(m.t, 392f, 1.1f) + 0.6f * Noise.Knock(m.t, 784f * 1.01f, 0.7f) + 0.35f * Noise.Knock(m.t, 1176f * 1.03f, 0.35f) + 0.2f * Noise.Knock(m.t, 1650f, 0.15f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f));
        flat ??= Noise.Once("Bell: flat", 0.35f, 433u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.05f) + 0.5f * Noise.Knock(m.t, 410f, 0.03f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f));
        Voices.Play("Bell", brought ? rung : flat, Bell, BellLevel, 1f, 3f, 150f);
        Debug.Log(brought ? "BELL rung: a raft comes to the berth" : "BELL flat: the berth is taken");
    }
}
