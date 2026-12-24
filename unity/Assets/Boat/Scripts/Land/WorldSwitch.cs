using System.Collections.Generic;
using UnityEngine;

// One of the world's own switches (B254), worked with an empty hand as the dock's bell is (look at it, close a hand: D7): the village's gong moves the day on to the next of dawn, noon, dusk and night; the offering bowl at the hill's shrine calls a storm, there in ten minutes; the calm stone beside it sends the storm on (WorldDeeds); a switch given work of its own (worked: the wright's wedge held out, #1655) does that on the machine of whoever works it, and nothing of the world's. The host (or a lone player) does it; a crew member's stroke goes to the host (NetWorld.SwitchRpc) and every machine hears it (NetWorld.SwitchSoundRpc). Built by Village from the building kit's parts (D18).
public class WorldSwitch : MonoBehaviour
{
    public enum Kind { Gong, Storm, Calm, Wedge }

    public const float Reach = 1.6f, Round = 0.45f, Level = 0.8f;

    public Kind kind;

    public Vector3 At { get; set; }

    public System.Action worked;

    public int Heard { get; private set; }

    static readonly List<WorldSwitch> all = new();

    public static WorldSwitch Of(Kind k) => all.Find(w => w != null && w.kind == k);

    bool pointed, wasClosed;

    void OnEnable() => all.Add(this);

    void OnDisable() => all.Remove(this);

    bool LookedAt(Transform eye, float reach) => Pointing.AtPoint(eye.position, eye.forward, reach, At, Round);

    void Update()
    {
        using var cost = Cost.Of("WorldSwitch.Update");
        var s = Crews.Here;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (s == null || cam == null) return;
        bool afoot = !s.Aboard && !s.Hanging && !s.Diving && !s.Swimming;
        bool empty = s.HandsEmpty;
        bool closed = s.HandClosed;
        if (afoot && empty && LookedAt(cam.transform, s.ArmsReach + Reach))
        {
            s.LooseAt = At;
            pointed = true;
            if (closed && !wasClosed) Work();
        }
        wasClosed = closed;
    }

    public void Work()
    {
        if (worked != null)
        {
            worked();
            return;
        }
        if (Shared.Crew)
        {
            Shared.Send.Switch((int)kind);
            return;
        }
        WorkHere();
    }

    public void WorkHere()
    {
        var deed = kind switch { Kind.Gong => WorldDeeds.Deed.Gong, Kind.Storm => WorldDeeds.Deed.Storm, _ => WorldDeeds.Deed.Calm };
        WorldDeeds.Here(deed, 0f, new Vector2(At.x, At.z));
        if (Shared.Together) Shared.Send.SwitchSound((int)kind);
        else Sound();
    }

    public void Sound()
    {
        Heard++;
        Sounds.Once(kind switch { Kind.Gong => "Gong", Kind.Storm => "Offering", _ => "Calm stone" }, At, Level, 1f, 3f, kind == Kind.Gong ? 400f : 150f);
        Debug.Log(kind switch { Kind.Gong => "SWITCH the gong struck", Kind.Storm => "SWITCH an offering at the storm shrine", _ => "SWITCH the calm stone touched" });
    }
}
