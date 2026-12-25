using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How often a crew meets a trade ship (#1558): a boat at its pace along home's calm lane, from the home island's middle to the nearest city and back, over many departures through the ships' round, counting each time a ship under way comes within Meets (2.5 km) of it, a ship counted again only once it has been out of it. The mark is the loop prototype's, one every 25 to 90 minutes of play.
public sealed class LaneMeetings
{
    public const float Meets = 2500f, Step = 20f;
    public const int Departures = 24;

    public int seed, meetings, inPort;
    public float km, awayKm;
    public double minutes;

    public double MinutesAMeeting => meetings == 0 ? double.PositiveInfinity : minutes / meetings;

    public string Line() => $"seed {seed}: home to the nearest city {km:0.0} km; a raft there and back meets a ship under way every {MinutesAMeeting:0} minutes of play ({meetings} in {minutes / 60.0:0} hours, {Departures} departures), all of them {awayKm:0.0} km or more from home; ships in port seen besides {inPort}";

    public static float Times(SeaLane lane) => lane.way.length / (lane.way.At(lane.way.length, out _) - lane.way.At(0f, out _)).magnitude;

    public static LaneMeetings OnTheCalmLane(int seed, float pace = BoatPace.Raft)
    {
        var (_, sites) = Passage.WorldOf(seed);
        var home = World.HomeCentre;
        var city = sites.CentreOf(sites.cityKeys.OrderBy(k => World.Distance(sites.CentreOf(k), home)).First());
        return Along(sites, home, city, pace);
    }

    public static LaneMeetings Along(WorldSites sites, Vector2 from, Vector2 to, float pace)
    {
        to = World.Near(to, from);
        float way = (to - from).magnitude;
        var r = new LaneMeetings { seed = sites.worldSeed, km = way / 1000f, awayKm = float.PositiveInfinity };
        double sail = 2.0 * way / pace, round = sites.lanes.Max(l => l.Round);
        var near = new List<TraderPlace>();
        for (int d = 0; d < Departures; d++)
        {
            double leaves = d * round / Departures;
            HashSet<(SeaLane, int, bool)> was = new(), now = new();
            for (double t = 0.0; t < sail; t += Step)
            {
                float sailed = (float)(t * pace);
                var at = Vector2.Lerp(from, to, sailed < way ? sailed / way : 2f - sailed / way);
                sites.TradersNear(at, Meets, leaves + t, near);
                now.Clear();
                foreach (var ship in near)
                {
                    var key = (ship.lane, ship.trader, ship.docked);
                    now.Add(key);
                    if (was.Contains(key)) continue;
                    if (ship.docked)
                    {
                        r.inPort++;
                        continue;
                    }
                    r.meetings++;
                    r.awayKm = Mathf.Min(r.awayKm, World.Distance(at, from) / 1000f);
                }
                (was, now) = (now, was);
            }
            r.minutes += sail / 60.0;
        }
        return r;
    }
}
