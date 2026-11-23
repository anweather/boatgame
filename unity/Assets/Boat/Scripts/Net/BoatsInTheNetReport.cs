// What the two-player test report (NetSession, -net-report) says of the boats, registered here (R03): each boat's place, the water under it, heading, rudder, roll, blade and pennant after the clocks; and after the weather, each boat tied to a post, on what line and how far from it.
using System.Globalization;
using UnityEngine;

public static class BoatsInTheNetReport
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        NetTests.Reports(200, sb =>
        {
            var inv = CultureInfo.InvariantCulture;
            foreach (var b in Object.FindObjectsByType<Boat>(FindObjectsSortMode.None))
                sb.Append(string.Format(inv, " | {0} at ({1:0.00},{2:0.00},{3:0.00}) water={4:0.00} heading={5:0} rudder={6:0} roll={7:0.0} blade={8:0.0} pennant={9:0.0}/{10:0.0}", b.ownRaft ? b.name : b.design.name, b.transform.position.x, b.transform.position.y, b.transform.position.z,
                    Sea.Instance != null ? Sea.Instance.HeightAt(b.transform.position) : 0f, b.transform.eulerAngles.y, b.Rudder != null ? b.Rudder.angle : 0f,
                    Mathf.Atan2(b.transform.right.y, b.transform.up.y) * Mathf.Rad2Deg, b.RudderBladeAngle, Mathf.Atan2(b.PennantPoints.x, b.PennantPoints.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(-b.PennantPoints.y, -1f, 1f)) * Mathf.Rad2Deg));
        });
        NetTests.Reports(500, sb =>
        {
            var inv = CultureInfo.InvariantCulture;
            foreach (var b in Object.FindObjectsByType<Boat>(FindObjectsSortMode.None))
                if (b.TiedTo != null)
                    sb.Append(string.Format(inv, " | {0} tied to post {1} on {2:0.0} m, {3:0.0} m from it", b.design.name, b.TiedTo.Index, b.TieLength,
                        (b.TiedTo.Top - b.transform.TransformPoint(b.PainterCleat)).magnitude));
        });
    }
}
