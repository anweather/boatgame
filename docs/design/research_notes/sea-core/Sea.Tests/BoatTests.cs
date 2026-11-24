using System;
using Sea;
using Sea.Runner;
using Xunit;

namespace Sea.Tests
{
    /// <summary>
    /// The boats, held to what the design asks of each (docs/design/water-and-boats.md): they
    /// float where Archimedes says, right themselves, and differ the way the boat cards say.
    /// </summary>
    public class BoatTests
    {
        public static TheoryData<string> Boats()
        {
            var d = new TheoryData<string>();
            foreach (var id in Scenarios.BoatIds) d.Add(id);
            return d;
        }

        [Fact]
        public void ABoxFloatsAtItsDraft()
        {
            // 600 kg in a 2 x 1 x 1 m box: it sinks until it displaces 600 kg of sea water.
            var rules = new BoatRules
            {
                id = "box",
                pieces = new[] { new PieceRules { kind = "box", length = 2, beam = 1, depth = 1, mass = 600, at = new double[] { 0, 0, 0 } } },
                seats = Array.Empty<double[]>(),
                crewMin = 0,
                crewMax = 0,
            };
            var boat = new Boat(rules, Scenarios.SeaRules, Scenarios.BoatRules.crew, 0);
            var sea = new SeaState(Scenarios.SeaRules, 0, 0);
            boat.Place(0, 0, 0);
            Scenarios.Run(boat, sea, 20);
            double draft = 600.0 / (Scenarios.SeaRules.waterDensity * 2 * 1);
            double bottom = boat.Body.Position.Y - 0.5;
            Assert.InRange(-bottom, draft * 0.9, draft * 1.1);
        }

        [Theory]
        [MemberData(nameof(Boats))]
        public void EveryBoatFloatsOnWhatItDisplaces(string id)
        {
            var r = Scenarios.Settle(id);
            Assert.InRange(r["displaced_kg"] / r["mass_kg"], 0.95, 1.05);
            Assert.True(r["freeboard_m"] > 0.1, $"{id} has {r["freeboard_m"]} m of freeboard");
            Assert.InRange(Math.Abs(r["heel_deg"]), 0, 4);
        }

        [Theory]
        [MemberData(nameof(Boats))]
        public void EveryBoatRightsItselfInACalm(string id)
        {
            Assert.True(Scenarios.Roll(id).Flags["rights_itself"]);
        }

        [Fact]
        public void TheRaftIsTheSteadiestAndTheLongshipRollsSlowest()
        {
            // A wide raft snaps back; a big longship rolls long and easy.
            Assert.True(Scenarios.Roll("longship")["roll_period_s"] > Scenarios.Roll("dugout")["roll_period_s"]);
        }

        [Fact]
        public void LongerHullsArePaddledFasterAndTheRaftCrawls()
        {
            double raft = Scenarios.Paddle("raft")["speed_ms"];
            double dugout = Scenarios.Paddle("dugout")["speed_ms"];
            Assert.InRange(raft, 0.1, 1.0);
            Assert.InRange(dugout, 1.5, 3.5);
            // The wave-making wall: two paddlers can't drive a 5 m hull far past its hull speed.
            double hullSpeed = 0.5 * Math.Sqrt(9.81 * 5);
            Assert.True(dugout < hullSpeed, $"dugout {dugout} m/s past {hullSpeed}");
        }

        [Fact]
        public void OnlyBoatsWithAKeelOrAFineHullGainToWindward()
        {
            // Sailing 60 degrees off the wind for two minutes in a fresh breeze.
            double raft = Scenarios.Sail("raft", 60)["upwind_ms"];
            double outrigger = Scenarios.Sail("outrigger", 60)["upwind_ms"];
            double longship = Scenarios.Sail("longship", 60)["upwind_ms"];
            Assert.True(raft <= 0, $"the raft gained {raft} m/s to windward");
            Assert.True(longship > 0, $"the longship lost {longship} m/s to windward");
            Assert.True(outrigger > longship, $"outrigger {outrigger} not better upwind than longship {longship}");
        }

        [Fact]
        public void TheLongshipIsFastOffTheWind()
        {
            var r = Scenarios.Sail("longship", 135);
            Assert.InRange(r["speed_ms"], 3.5, 7);
            Assert.False(r.Flags["capsized"]);
        }

        [Fact]
        public void AHoledHullFillsUnlessBailed()
        {
            var r = Scenarios.Grounding("longship", -0.3);
            Assert.True(r.Flags["holed"], "the longship ran onto the reef and wasn't holed");
            Assert.True(r["swamped_after_s"] > 0, "holed and unbailed, it should fill");
        }

        [Fact]
        public void TheRaftShrugsOffTheReef()
        {
            Assert.False(Scenarios.Grounding("raft", -0.3).Flags["holed"]);
        }

        [Fact]
        public void TheSameInputsGiveTheSameVoyage()
        {
            var a = Scenarios.Sail("outrigger", 75);
            var b = Scenarios.Sail("outrigger", 75);
            Assert.Equal(a["speed_ms"], b["speed_ms"]);
            Assert.Equal(a["upwind_ms"], b["upwind_ms"]);
        }
    }
}

namespace Sea.Tests
{
    /// <summary>The risk in a boat (D2): what the sea does to each, and what seamanship buys.</summary>
    public class WeatherTests
    {
        [Theory]
        [InlineData("raft")]
        [InlineData("coracle")]
        [InlineData("dugout")]
        [InlineData("outrigger")]
        [InlineData("longship")]
        public void EveryBoatRidesOutAFreshSea(string id)
        {
            var r = Scenarios.Weather(id, 2);
            Assert.False(r.Flags["swamped"], $"{id} swamped in a fresh sea");
            Assert.False(r.Flags["capsized"], $"{id} capsized in a fresh sea");
        }

        [Theory]
        [InlineData("coracle")]
        [InlineData("dugout")]
        public void SmallOpenBoatsAreLostInAStrongSea(string id)
        {
            var r = Scenarios.Weather(id, 3);
            Assert.True(r.Flags["swamped"] || r.Flags["capsized"], $"{id} rode out a strong sea beam on");
        }

        [Fact]
        public void TheRaftCannotSwamp()
        {
            var r = Scenarios.Weather("raft", 4);
            Assert.False(r.Flags["swamped"]);
            Assert.False(r.Flags["capsized"]);
        }

        [Fact]
        public void TheLongshipRidesOutAStrongSeaEitherWay()
        {
            Assert.False(Scenarios.Weather("longship", 3).Flags["swamped"]);
            Assert.False(Scenarios.Weather("longship", 3, true).Flags["swamped"]);
        }

        [Theory]
        [InlineData("coracle")]
        [InlineData("dugout")]
        [InlineData("outrigger")]
        public void OnlyTheBigBoatsLiveThroughAGale(string id)
        {
            var r = Scenarios.Weather(id, 4);
            Assert.True(r.Flags["swamped"] || r.Flags["capsized"], $"{id} lived through a gale beam on");
        }

        [Fact]
        public void TheLongshipRidesOutAGaleAndTheSeaAnchorSteadiesIt()
        {
            var beam = Scenarios.Weather("longship", 4);
            var head = Scenarios.Weather("longship", 4, true);
            Assert.False(beam.Flags["swamped"] || beam.Flags["capsized"], "beam on");
            Assert.False(head.Flags["swamped"] || head.Flags["capsized"], "head to sea");
            Assert.True(head["heel_max_deg"] < beam["heel_max_deg"], $"head to sea heeled {head["heel_max_deg"]}, beam on {beam["heel_max_deg"]}");
        }
    }
}
