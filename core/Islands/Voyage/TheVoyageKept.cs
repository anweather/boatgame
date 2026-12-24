// The whole voyage saved, loaded and joined (TheVoyage): everything the story keeps goes through the game's own save and its text and is read back in place of what was, and a friend who comes late reads the same words the others are sent; whatever differs is written down as wrong.
using System;
using System.Linq;

public sealed partial class TheVoyage
{
    static readonly ISaveFormat Json = new SaveJson();

    SaveGame Written()
    {
        var s = new SaveGame
        {
            version = SaveGame.Version, asks = AsksSaved.Write(asks), song = song == null ? "" : Story.Text(), shores = shores.Text(), shipStory = ship.Text,
            newHome = way == null || way.deeds.ashore.Count == 0 ? "" : way.deeds.Text, carried = way == null ? "" : way.told.Text(), ruin = storm != null && Since >= 0f ? storm.ruin.Text : "",
        };
        return s;
    }

    void Saves(string where)
    {
        book.Now.saves++;
        var was = Written();
        SaveGame read;
        try
        {
            read = Json.Read(Json.Write(was));
        }
        catch (Exception e)
        {
            book.Wrong(played, $"the save {where} would not read: {e.Message}");
            return;
        }
        Begin(read.asks);
        shores = new KnownShores();
        if (shores.Take(read.shores) is not (KnownShores.ReadAs.Read or KnownShores.ReadAs.Empty)) book.Wrong(played, $"the shores saved {where} would not read");
        ship = new ShipStory();
        ship.Take(read.shipStory);
        if (song != null)
        {
            if (!SongStory.TryRead(read.song, Story.keepers, out var story)) book.Wrong(played, $"the song saved {where} would not read");
            else song = Kept(story);
        }
        if (storm != null)
        {
            var again = RuiningStorm.Restored(PaceSettings.Default, RuiningStorm.Saved(pace, read.ruin));
            storm = StormOverHome.Of(seed, again, read.ruin.Length > 0 ? read.ruin : null, storm.guests);
            (village, villageDay) = (null, int.MinValue);
        }
        way?.SavedAndLoaded();
        asks.still = storm != null && !VillageIsHome;
        var now_ = Written();
        foreach (var (name, a, b) in new[] { ("asks", was.asks, now_.asks), ("song", was.song, now_.song), ("shores", was.shores, now_.shores), ("ship", was.shipStory, now_.shipStory), ("new home", was.newHome, now_.newHome), ("carried", was.carried, now_.carried), ("ruin", was.ruin, now_.ruin) })
            if (a != b) book.Wrong(played, $"the {name} saved {where} is not what is read back: {First(a, b)}");
    }

    static string First(string a, string b)
    {
        int k = 0;
        while (k < a.Length && k < b.Length && a[k] == b[k]) k++;
        return $"{a.Substring(Math.Max(0, k - 20), Math.Min(60, a.Length - Math.Max(0, k - 20)))} | {b.Substring(Math.Max(0, k - 20), Math.Min(60, b.Length - Math.Max(0, k - 20)))}".Replace('\n', '/');
    }

    void Joins()
    {
        book.Now.friends++;
        if (AsksSaved.Parse(AsksSaved.Write(asks, true), seed, asks.sea, out var theirs, null, city) != AsksSaved.Read.Read || AsksSaved.Write(theirs) != AsksSaved.Write(asks)) book.Wrong(played, "a friend who joins has other asks");
        var told = new KnownShores();
        told.Take(shores.Text());
        if (told.Text() != shores.Text()) book.Wrong(played, "a friend who joins knows other shores");
        if (song != null && (!SongTold.TryRead(song.told.Text(), Story.keepers, out var sung) || sung.Text() != song.told.Text())) book.Wrong(played, "a friend who joins hears another song");
        if (storm != null && Since >= 0f)
        {
            var other = StormOverHome.Of(seed, pace, storm.ruin.Text, storm.guests);
            foreach (var (a, b) in storm.ruin.buildings.Zip(other.ruin.buildings))
                if (a.At(Since) != b.At(Since)) book.Wrong(played, "a friend who joins sees another ruin");
        }
        if (way == null) return;
        var friend = way.Joined(way.world);
        for (int i = 0; i < Everybody; i++)
        {
            LiveNow a = way.Now(i), b = friend.Now(i);
            if (a.seen != b.seen || (a.at - b.at).magnitude > 0.05f) book.Wrong(played, $"a friend who joins sees {Name(i)} {(a.at - b.at).magnitude:0.0} m from where the others do");
        }
    }
}
