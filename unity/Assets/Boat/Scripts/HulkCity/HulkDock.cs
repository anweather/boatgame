using UnityEngine;

// The breaking yard of a city of hulks (#1794): the floating dock today's city has (HulkCityHomes.BreakingYard), where a wreck is broken and a ship is ordered, moored off the landing's end with its head to the quay and its water end to the lee, so that a ship is warped straight out.
public readonly struct HulkDock
{
    public const float Off = 4.4f;
    public readonly Vector2 at, front;

    public HulkDock(Vector2 at, Vector2 front) => (this.at, this.front) = (at, front.normalized);

    public Vector2 Across => new(front.y, -front.x);
    public Vector2 Head => at + front * (CityThemes.YardDeep * 0.5f);
    public Vector2 Mouth => at - front * (CityThemes.YardDeep * 0.5f);

    public float OffPlot(Vector2 p)
    {
        var d = p - at;
        float x = Mathf.Abs(Vector2.Dot(d, Across)) - CityThemes.YardWide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, front)) - CityThemes.YardDeep * 0.5f;
        return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z));
    }
}
