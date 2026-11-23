using UnityEngine;

public partial class Sailor
{
    public bool Flying { get; private set; }

    public void Fly(bool on)
    {
        if (on == Flying) return;
        Flying = on;
        if (on && boat != null) Leave(Vector3.up, 0.3f);
        HangingOn = null;
        Diving = false;
        Climb = 0f;
        Under = 0f;
        Swimming = false;
        StandUp();
        InAir = true;
        rise = 0f;
        fly = Vector3.zero;
        Debug.Log(on ? "FLY on, from " + at.ToString("F1") : "FLY off, dropping from " + at.ToString("F1"));
    }

    void FlyAbout(Vector2 move, bool up, bool down)
    {
        float dt = GameClock.StepAtMost(0.05f);
        if (boat != null) Leave(Vector3.up, 0.3f);
        at = Flight.Step(at, yaw, pitch, move, up, down, Running, dt);
        moving = Mathf.Lerp(moving, Mathf.Clamp01(move.magnitude), 1f - Mathf.Exp(-dt / 0.25f));
        LookingAt = null;
        CouldHelp = Pulling = null;
        CouldBoard = null;
        Swimming = false;
        InAir = true;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }

    sealed class FlyingNow : WayOfBeing
    {
        public override int Order => 0;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (!s.Flying) return false;
            s.FlyAbout(f.move, f.up, f.down);
            return true;
        }
    }
}
