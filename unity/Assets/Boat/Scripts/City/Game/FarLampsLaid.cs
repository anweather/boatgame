using System.Collections.Generic;
using UnityEngine;

// The lamps of far homes laid as points for one draw (D36, -trails-to-views; HomesFarLamps): each lamp four corners at its own place, warm by its own hour and faded in where the near drawing of its island's homes lets go, so that a crew coming in sees one lamp the whole way; none by day. Nothing here asks what hides a lamp: the far island and the sea in front of it do, as they are drawn.
public static class FarLampsLaid
{
    public const float Farthest = 14000f, ComeOn = 0.3f, LeastHalfDot = 1.7f, Bright = 4.5f;

    public struct Isle
    {
        public Vector2 centre;
        public float half;
        public Vector3[] lamps;
    }

    public static readonly Vector2[] Corners = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };

    public static float Lit(float hour) => Mathf.Clamp01(Mathf.Max((hour - VillageLights.DaylightTo) / ComeOn, (VillageLights.DaylightFrom - hour) / ComeOn));

    public static float Shown(float away, float half, float nearFrom, float nearFades) => away > Farthest + half ? 0f : 1f - Mathf.Clamp01((nearFrom - away) / nearFades);

    public static int Lay(IReadOnlyList<Isle> isles, Vector2 eye, float nearFrom, float nearFades, System.Func<Vector2, float> hourAt, Color warm, List<Vector3> at, List<Color> colours)
    {
        at.Clear();
        colours.Clear();
        int laid = 0;
        foreach (var isle in isles)
        {
            float shown = Shown((isle.centre - eye).magnitude, isle.half, nearFrom, nearFades);
            if (shown > 0f) shown *= Lit(hourAt(isle.centre));
            if (shown <= 0f) continue;
            foreach (var lamp in isle.lamps)
            {
                for (int k = 0; k < 4; k++)
                {
                    at.Add(new Vector3(isle.centre.x + lamp.x, lamp.y, isle.centre.y + lamp.z));
                    colours.Add(new Color(warm.r * shown, warm.g * shown, warm.b * shown, 1f));
                }
                laid++;
            }
        }
        return laid;
    }
}
