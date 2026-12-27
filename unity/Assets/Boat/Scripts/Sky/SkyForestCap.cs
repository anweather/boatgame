using UnityEngine;

// The forest island's cloud cap, the sky's part (B148): the weather over the island's peak as the sky has it (forced or held too) turned into its cap by ForestCap, for ForestBeacon to draw.
public partial class Sky
{
    [Tooltip("How far off the forest island's cloud cap is worked out at all (m).")]
    public float capSeenTo = 70000f;

    public ForestCap.Cap Cap { get; private set; }
    public ForestCap.Cap HomeCap { get; private set; }

    static Vector2 Nearest(Vector2 top, Vector2 at) => new(top.x + Mathf.Round((at.x - top.x) / World.Around) * World.Around, top.y);

    Vector2 ForestTop(Vector2 at)
    {
        var forest = IslandsSeen.Forest(seed);
        return Nearest(forest.Tall ? forest.TallTop : forest.centre, at);
    }

    Vector2[] CapsNear(Vector2 at)
    {
        const float before = 5000f;
        var home = IslandsSeen.Home(seed);
        Vector2 forest = ForestTop(at), own = home.Grown ? Nearest(home.GrownHighestAt, at) : at;
        return new[] { (forest - at).magnitude < capSeenTo + before ? forest : at, (own - at).magnitude < capSeenTo + before ? own : at };
    }

    void ForestCapNear(Vector2 at)
    {
        HomeCapNear(at);
        var forest = IslandsSeen.Forest(seed);
        var top = ForestTop(at);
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
        var home = IslandsSeen.Home(seed);
        if (!home.Grown)
        {
            HomeCap = default;
            return;
        }
        var top = Nearest(home.GrownHighestAt, at);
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
