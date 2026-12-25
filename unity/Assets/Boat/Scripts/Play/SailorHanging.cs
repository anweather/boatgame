using UnityEngine;

public partial class Sailor
{
    bool Hang(ISea sea, Vector2 move, float dt)
    {
        var on = HangingOn;
        if (on == null)
        {
            Climb = 0f;
            return false;
        }
        var grip = on.transform.TransformPoint(HangAt);
        float water = sea.Here ? sea.HeightAt(grip) : grip.y;
        var now = OwnHang.Step(Numbers, own, grip, on.transform.position, on.design.awash, water, sea.Here ? sea.Weather.windStrength : 0f, held[0], held[1], move.y, dt);
        if (now != OwnHang.Now.Hangs)
        {
            HangingOn = null;
            if (now == OwnHang.Now.Aboard) Board(on, grip);
            return now == OwnHang.Now.Aboard;
        }
        CouldBoard = on;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }

    sealed class HangingNow : WayOfBeing
    {
        public override int Order => 20;
        public override bool Takes(Sailor s, in Frame f)
        {
            if (s.boat != null || s.HangingOn == null) return false;
            s.OffBoat();
            return s.Hang(s.theSea, f.move, GameClock.StepAtMost(0.05f));
        }
    }
}
