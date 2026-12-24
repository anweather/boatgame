// The played voyage saved and loaded (PlayedVoyage), and joined late by a friend: at every border of a chapter and once or more inside each, all it has come to goes through a real save (SaveGame, SaveJson) and is played on from what was read, and a friend's machine is made from what the host tells alone. All three must see the same chapter (SeenAs), told from the texts and the clock and nothing else.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    static readonly SaveJson Json = new();

    public bool saves;
    public int saved;
    public readonly HashSet<string> savedIn = new();
    public RaftBuilding raft = new();

    readonly struct Kept
    {
        public readonly CrewAsks asks;
        public readonly ShipStory ship;
        public readonly SongStory song;
        public readonly PeopleCarried carried;
        public readonly RisingDeeds deeds;
        public readonly PaceSettings pace;
        public readonly int logs;
        public readonly bool mast;

        public Kept(CrewAsks asks, ShipStory ship, SongStory song, PeopleCarried carried, RisingDeeds deeds, PaceSettings pace, int logs, bool mast) =>
            (this.asks, this.ship, this.song, this.carried, this.deeds, this.pace, this.logs, this.mast) = (asks, ship, song, carried, deeds, pace, logs, mast);
    }

    string SeenAs(Kept k)
    {
        var said = new List<string> { $"raft {k.logs}{(k.mast ? " mast" : "")}" };
        if (k.asks != null)
        {
            var slip = k.asks.yard != null ? new SlipDays(k.asks.yard.paidAt, world) : default;
            said.Add($"day {k.asks.day}, {k.asks.jobs} jobs, stands {k.asks.yard?.Stands(k.asks.journal)}, purses {string.Join(" ", k.asks.hoards.purses.Values.Select(p => p.coins))}, raft's things {k.asks.raft.Mask()}, {k.asks.yard?.paidAt.Count} paid, {slip.standing} standing");
        }
        said.Add($"{k.ship.Name} launched {k.ship.Launched} wedge {k.ship.Wedge} {k.ship.Age} gifts {string.Join(" ", k.ship.Gifts)}");
        if (k.song != null) said.Add($"song {k.song.Heard.Text()}, waits {k.song.Waits}, home {string.Join(" ", k.song.HomeOn.Keys)}, door {k.song.SeenTheDoor}, storm {k.song.StormGivenAt > 0.0}");
        said.Add($"the great storm {RuiningStorm.StageAt(k.pace, world)}, hour {k.pace.HourAt(world, 0f, stands):0.000}");
        if (k.carried != null) said.Add("people " + string.Join(" ", k.carried.people.GroupBy(p => p.where).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}")) + $", {k.carried.singers} singers");
        if (k.deeds != null && k.deeds.ashore.Count > 0) said.Add($"new home {VillageRising.At(world, k.deeds, null, Laid.Plan.places).FireLit} {k.deeds.Text}");
        return string.Join("; ", said);
    }

    Kept Mine => new(Asks, ship, song?.Story, crossing?.told, crossing?.deeds, weather, raft.LogsPlaced, raft.MastPlaced);

    SaveGame Written() => new()
    {
        world = world, pace = weather.Record, weather = weather.Kept(), castaway = new SaveGame.Beginning { begun = true, logs = raft.LogsPlaced, mast = raft.MastPlaced, done = Asks != null },
        asks = Asks != null ? AsksSaved.Write(Asks) : "", shipStory = ship.Text, song = song?.Story.Text() ?? "", carried = crossing?.told.Text() ?? "", newHome = crossing?.deeds.Text ?? "",
    };

    Kept Read(string asks, string shipText, SongStory story, string carried, string deeds, PaceRecord pace, List<PaceRecord.Named> named, int logs, bool mast)
    {
        CrewAsks theirs = null;
        if (asks.Length > 0 && book.Read(asks, seed, near, out theirs) != AsksSaved.Read.Read) Fault("the asks will not read back");
        if (theirs != null) (theirs.givesTheRaft, theirs.eachToAnotherShore) = (true, !asBefore);
        PeopleCarried people = null;
        RisingDeeds risen = null;
        if (carried.Length > 0 && !PeopleCarried.TryRead(carried, out people)) Fault("the people will not read back");
        if (crossing != null && !RisingDeeds.TryRead(deeds, out risen)) Fault("the new home will not read back");
        return new Kept(theirs, ShipStory.Parse(shipText), story, people, risen, PaceSettings.Of(pace, named), logs, mast);
    }

    void Same(string what, string mine, string theirs)
    {
        if (mine == theirs) return;
        int at = 0;
        while (at < mine.Length && at < theirs.Length && mine[at] == theirs[at]) at++;
        int from = Math.Max(0, at - 40);
        Fault($"{Now.name}: {what} sees another chapter: \"{mine.Substring(from, Math.Min(90, mine.Length - from))}\" is \"{theirs.Substring(from, Math.Min(90, theirs.Length - from))}\"");
    }

    void SavesHere()
    {
        if (!saves) return;
        saved++;
        savedIn.Add(Now.name);
        string mine = SeenAs(Mine);

        var save = SaveGame.Parse(Json.Write(Written()), Json, out string problem);
        if (save == null)
        {
            Fault("the save will not read: " + problem);
            return;
        }
        SongStory story = null;
        if (song != null && !SongStory.TryRead(save.song, Keepers, out story)) Fault("the song will not read back");
        var loaded = Read(save.asks, save.shipStory, story, save.carried, save.newHome, save.pace, save.weather, save.castaway.logs, save.castaway.mast);
        Same("a load", mine, SeenAs(loaded));

        var said = new StringBuilder();
        if (Asks != null) AsksSaved.Into(Asks, said, true);
        SongTold told = null;
        if (song != null && !SongTold.TryRead(song.told.Text(), Keepers, out told)) Fault("a friend cannot read the song");
        Same("a friend who joins", mine, SeenAs(Read(said.ToString(), ship.Text, told?.story, crossing?.told.Text() ?? "", crossing?.deeds.Text ?? "", weather.Record, weather.Kept(), raft.LogsPlaced, raft.MastPlaced)));

        if (loaded.asks != null) book.Asks = loaded.asks;
        ship = loaded.ship;
        weather = loaded.pace;
        raft.Set(loaded.logs, loaded.mast);
        if (song != null)
        {
            song = new SongKeeping(new SongTold(loaded.song), Between);
            heard.Clear();
        }
        crossing?.SavedAndLoaded();
    }
}
