using UnityEngine;

// The forest island's cloud cap, the sky's part (B148): the weather over the island's peak as the sky has it (forced or held too) turned into its cap by ForestCap, for ForestBeacon to draw.
public partial class Sky
{
    [Tooltip("How far off the forest island's cloud cap is worked out at all (m).")]
    public float capSeenTo = 70000f;

    public ForestCap.Cap Cap { get; private set; }
    public ForestCap.Cap HomeCap { get; private set; }

    void ForestCapNear(Vector2 at)
    {
        HomeCapNear(at);
        var forest = IslandPlan.Forest(seed);
        var top = forest.tall != null ? forest.tall.top : forest.centre;
        top.x += Mathf.Round((at.x - top.x) / World.Around) * World.Around;
        if ((top - at).magnitude > capSeenTo)
        {
            Cap = default;
            return;
        }
        var wind = force != null ? windHere : WeatherCells.Wind(seed, top, systems);
        var cap = ForestCap.Of(forest, WeatherAt(top), wind);
        cap.over = top;
        Cap = cap;
    }

    void HomeCapNear(Vector2 at)
    {
        var home = IslandPlan.Home(seed);
        if (home.Grown == null)
        {
            HomeCap = default;
            return;
        }
        var top = home.Grown.HighestAt;
        top.x += Mathf.Round((at.x - top.x) / World.Around) * World.Around;
        if ((top - at).magnitude > capSeenTo)
        {
            HomeCap = default;
            return;
        }
        var wind = force != null ? windHere : WeatherCells.Wind(seed, top, systems);
        var cap = ForestCap.OfHome(home, WeatherAt(top), wind);
        cap.over = top;
        HomeCap = cap;
    }
}
