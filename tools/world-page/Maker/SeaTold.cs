// The sea and the sky at a moment of a world's clock, as the game works them out: the wind on a grid, the wind belts' edges and the streams down their middles, the channels, the storms with their tracks of the day, the light round the world, the traders under way, the whales, the drifting ice, and what stands still all the while (the whales' roads, the whirlpools, the ice wall).
using System.Collections.Generic;
using UnityEngine;

public static class SeaTold
{
    public const int WindsAround = 48, WindsNorth = 24, Lights = 96;
    const float BeltStep = 4000f, RoadStep = 0.25f;

    public static string Still(WorldHeld w)
    {
        var o = new Said().Open();
        var b = w.belts;
        o.Open("belts").Of("width", b.width).Of("tradeFrom", WindBelts.TradeFrom).Of("returnFrom", WindBelts.ReturnFrom).Row("edges");
        for (int k = -8; k <= 8; k++)
        {
            float middle = b.offset + k * b.width;
            if (middle < World.South - WindBelts.Wave || middle > World.North + WindBelts.Wave) continue;
            o.Row();
            for (float x = World.West; x <= World.East; x += BeltStep) o.At(new Vector2(x, middle + b.Edge(x)));
            o.End();
        }
        o.End().Row("streams");
        for (int k = -8; k <= 8; k++)
        {
            float middle = b.offset + (k + 0.5f) * b.width;
            if (middle < World.South || middle > World.North) continue;
            var on = new Vector2(World.HomeCentre.x, middle + b.Edge(World.HomeCentre.x));
            o.Open().Of("trade", b.Trade(on)).Of("east", w.currents.StreamWay(on).x > 0f).Row("way");
            for (float x = World.West; x <= World.East; x += BeltStep) o.At(new Vector2(x, middle + b.Edge(x)));
            o.End().Close();
        }
        o.End().Close();
        o.Of("streamHalf", SeaCurrents.StreamHalf).Of("streamSpeed", SeaCurrents.StreamSpeed, 2).Row("channels");
        foreach (var c in w.currents.channels) o.Row().Raw(Said.Number(c.a.x)).Raw(Said.Number(c.a.y)).Raw(Said.Number(c.b.x)).Raw(Said.Number(c.b.y)).Raw(Said.Number(c.way.x, 2)).Raw(Said.Number(c.way.y, 2)).Raw(Said.Number(c.speed, 2)).Raw(Said.Number(c.half)).End();
        o.End().Row("wall");
        for (float x = World.West; x <= World.East; x += 1000f) o.At(new Vector2(x, IceWall.FaceZ(w.seed, x)));
        o.End().Of("iceFrom", IceWall.Line - IceDrift.FirstFrom).Of("iceThick", IceWall.Line - IceDrift.ThickFrom).Of("coldFrom", IceWall.Line - IceWall.ColdFrom);
        var seas = Storms.SeasMiddle(w.seed, w.pace);
        o.Open("stormySeas").Of("x", seas.x).Of("z", seas.y).Of("round", Storms.SeasRadius(w.pace)).Close();
        o.Open("calm").Of("x", World.HomeCentre.x).Of("z", World.HomeCentre.y).Of("round", w.pace[Storms.HomeKm] * 1000f).Close();
        return o.Close().ToString();
    }

    public static string Creatures(WorldHeld w)
    {
        var o = new Said().Open().Row("roads");
        int rows = World.SquaresNorthSouth - 1;
        for (int road = 0; road < rows + World.SquaresAround; road++)
        {
            o.Row();
            float edges = road < rows ? World.SquaresAround : rows - 1;
            for (float e = 0f; e <= edges; e += RoadStep) o.At(w.whales.At(road, e));
            o.End();
        }
        o.End().Row("pools");
        var pools = new List<Whirlpool>();
        for (int j = -World.SquaresNorthSouth / 2; j < World.SquaresNorthSouth / 2; j++)
            for (int i = -World.SquaresAround / 2; i < World.SquaresAround / 2; i++)
            {
                pools.Clear();
                Whirlpools.For(w.seed, i, j, pools);
                foreach (var p in pools) o.At(World.Wrap(p.centre));
            }
        return o.End().Close().ToString();
    }

    public static string Winds(WorldHeld w, double world)
    {
        var o = new Said().Open().Of("around", WindsAround).Of("north", WindsNorth).Row("winds");
        var systems = new WeatherCells.Systems();
        for (int j = 0; j < WindsNorth; j++)
            for (int i = 0; i < WindsAround; i++)
            {
                var at = new Vector2(World.West + (i + 0.5f) * World.Around / WindsAround, World.South + (j + 0.5f) * World.NorthSouth / WindsNorth);
                var m = WeatherAhead.At(w.seed, at, world, w.foglessPace, 0f, Sky.DefaultLatitude, systems);
                o.Raw(Said.Number(m.wind.x, 1)).Raw(Said.Number(m.wind.y, 1)).Raw(Said.Number(m.storm, 2));
            }
        return o.End().Close().ToString();
    }

    public static string Day(WorldHeld w, double world)
    {
        var o = new Said().Open().Of("world", world).Of("hour", w.pace.HourAt(world, 0f, World.HomeCentre), 2);
        o.Row("light");
        for (int k = 0; k < Lights; k++)
        {
            float x = World.West + (k + 0.5f) * World.Around / Lights;
            o.Raw(Said.Number(Sky.SunDirection(w.pace.HourAt(world, 0f, new Vector2(x, 0f)), Sky.DefaultLatitude).y, 3));
        }
        o.End().Row("storms");
        var raised = new List<Storms.Raised>();
        double clock = Storms.Clock(w.pace.Weather(world), w.pace), day = w.pace.DaySeconds;
        Storms.Raising(w.seed, w.pace.Weather(world), w.pace, new Vector2(World.West + World.Half, World.South + World.NorthSouth * 0.5f), World.Half, day, day, raised);
        foreach (var s in raised)
        {
            float at = (float)(clock - s.overheadAt);
            if (at < -day * 0.5 || at > s.over + day * 0.5) continue;
            var now = Storms.Along(s, clock, out float fade);
            o.Open().Of("x", World.Wrap(now.x)).Of("z", now.y).Of("round", Storms.Radius(s.size)).Of("size", s.size, 2).Of("kind", Storms.Kind(s.size)).Of("on", at >= 0f && at <= s.over).Of("fade", fade, 2).Row("track");
            for (int k = 0; k <= 8; k++) o.At(Storms.Along(s, s.overheadAt + s.over * k / 8.0, out _));
            o.End().Close();
        }
        o.End().Row("traders");
        foreach (var lane in w.sites.lanes)
            for (int t = 0; lane.way != null && t < lane.traders; t++)
            {
                var place = lane.At(t, world);
                o.Open().Of("x", place.at.x).Of("z", place.at.y).Of("hx", place.heading.x, 2).Of("hz", place.heading.y, 2).Of("docked", place.docked).Of("from", w.sites.NameOf(place.from)).Of("to", w.sites.NameOf(place.to)).Close();
            }
        o.End().Row("whales");
        int roads = World.SquaresNorthSouth - 1 + World.SquaresAround;
        for (int road = 0; road < roads; road++)
            for (int place = 0; place < w.whales.PlacesOn(road); place++)
            {
                if (!w.whales.Filled(road, place)) continue;
                var at = World.Wrap(w.whales.PlaceAt(road, place, world));
                o.Row().Raw(Said.Number(at.x)).Raw(Said.Number(at.y)).Raw(w.whales.Group(road, place).Count.ToString()).End();
            }
        return o.End().Close().ToString();
    }
}
