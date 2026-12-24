// At sea with a sail up: the raft's cloth and its rope work shaped each frame, the ship's three; and the weather as it was, which the sea's memory asks ten times at once each second and lightning near a mast once a boat.
using UnityEngine;

public static class AtSea
{
    public static void Time(Timed timed)
    {
        var points = new Vector3[SailShape.Points];
        var rope = new SailTrim.Shape();
        var hang = new SailShape.Hang();
        void Sail(int k, bool ship)
        {
            if (ship) SailShape.ShipHang(hang, ShipPlan.Masts[k % ShipPlan.Masts.Length], 1f, 0.1f);
            else hang.Even(3f, 4f, 0.6f, 0f, 0.1f);
            SailShape.Shape(points, ship, 0.7f, 0f, 0.5f, k * 0.016f, hang, false, ship ? 0.6f : 0.35f);
            SailTrim.Build(rope, points, SailShape.Across, SailShape.Up, hang.Widest, ship, ship, new Vector3(0.1f, 4f, 0f), 0.06f);
        }
        timed.Row("the raft's sail, its cloth and rope", 1, k => Sail(k, false));
        timed.Row("one of the ship's sails", 3, k => Sail(k, true));
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        timed.Row("the weather at one place and moment (ten at once, each second)", 1.0 / 6.0, k => Timed.Kept = Weather(k * 7.0, pace, systems));
    }

    static float Weather(double when, PaceSettings pace, WeatherCells.Systems systems)
    {
        WeatherCells.NowAt(1, when, pace, World.HomeCentre, systems);
        return WeatherCells.At(1, World.HomeCentre, Vector2.one, systems).storm;
    }
}
