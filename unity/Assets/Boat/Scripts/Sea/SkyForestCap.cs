using UnityEngine;

// The forest island's cloud cap, the sky's part (B148): the weather over the island's peak as the sky has it (forced or held too) turned into its cap by ForestCap, for ForestBeacon to draw; and the haze the far air is measured against.
public partial class Sky
{
    [Tooltip("How far off the forest island's cloud cap is worked out at all (m).")]
    public float capSeenTo = 70000f;

    public ForestCap.Cap Cap { get; private set; }

    public float ClearHaze => fogDensity > 0f ? fogDensity : RenderSettings.fogDensity;

    public float HazeFelt => Mathf.Max(hazeFelt >= 0f ? hazeFelt : ClearHaze, FogDensity);

    void ForestCapNear(Vector2 at)
    {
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
}
