using System.Collections.Generic;

// The one in each kind of city who has a line of the old song and might come home with a crew (docs/design/studies/song-kept-by-people.md, behind -song-in-pieces): a name, a trade, how old, whose body and which cloth they wear (one of the forty people by name), what they bring, and what they say in their own city's voice: by day before anybody has listened, when they ask, their name, on their bundle, on the way, and when they first sit down at the village's fire; then their lines as one of the village, in the villagers' own form (SpokenLine). Each knows the name of the next city where it is sung. In the city nearest home nobody asks to come: whoever is at the slip sings there, and says so. Nobody says what the thing is for, nor what the song is.
public enum SingersThing { Hens, Seedlings, Bell, Moulds, Bees, Salt, Reed, Net, FirePot }

public sealed class CitySinger
{
    public string kind, name, trade, body, upper, lower, dye;
    public AgeBand age;
    public bool woman;
    public SingersThing brings;
    public string thing, market, asks, called, waits, fire, stays, next;
    public string[] aboard, home;

    public CityVoice Voice => CityVoice.Of(kind);
}

public static class Singers
{
    public static readonly CitySinger[] All =
    {
        new()
        {
            kind = "hulks", name = "Hanoth", trade = "keeps a deck garden", body = "Net mender", upper = "6d7f86", lower = "d8cbae", dye = "b06a2e", age = AgeBand.Old, woman = true,
            brings = SingersThing.Hens, thing = "six laying hens in a basket",
            market = "Eggs, and they're this morning's, and there's the hens if you doubt it.",
            asks = "I have the end of that, and never anybody to sing it at. Is there room, and for six hens?",
            called = "Hanoth, and that one's Captain, and she lays when she likes.",
            waits = "They took next door for planks, and I'd talked to that wall thirty years.",
            aboard = new[] { "She's one hull, and she rides well, and what do you do for a street?", "The brown one's been sick, and she's still the best of us." },
            fire = "It keeps still, all this, and nobody's tied it.",
            stays = "That's the line that came with the plank, and I never got the others.",
            next = "{place} has a bit of that, and they'll want something for it, and pay it.",
            home = new[] { "hello: A wave for a wave, and mind the basket.", "dawn work: Three eggs, and one's a stone, and I'm not saying which.", "noon day: They've found the taro, and I've not seen a thing.", "evening: Captain's on the roof, and she can come down when she's sorry.", "wind: Listen to that, and not a rope creaking.", "rain: Hens under the floor, and me over it, and that's us all in.", "night: It's quiet, and I keep waking up to hear it.", "any: The girl's named one after me, and it's the fat one.", "any: He mends nets and I mend hens, and we're both owed." },
        },
        new()
        {
            kind = "cone", name = "Pikal", trade = "a bell founder", body = "ten Girl", upper = "8c3a26", lower = "3a3a3e", dye = "d9a13a", age = AgeBand.Child, woman = true,
            brings = SingersThing.Bell, thing = "a bell as heavy as she is",
            market = "You will hear it before you see it. It is heavier than I am.",
            asks = "My mother had that line. I will work.",
            called = "Pikal. I will be thirteen.",
            waits = "My aunt will have the foundry. She will not have this.",
            aboard = new[] { "The smoke will be gone by dark. I will not look.", "I will not be sick. I have said so." },
            fire = "It is a small fire. It will do.",
            stays = "I will sing it till the plank is done. It is a long plank.",
            next = "You will hear more of it at {place}.",
            home = new[] { "hello: You will have good wind. I looked.", "dawn work: It will want polishing. Everything will.", "evening: They will say bed. I will say soon.", "fog: I will ring it till they are all in.", "storm: It will get louder. Then it will stop.", "rain: I said noon. It is noon.", "night: Nothing hums here. I will get used to it.", "any: {Pogok} will be a founder. She has burned one thumb.", "any: I will build an oven. It will be small, at first." },
        },
        new()
        {
            kind = "giant", name = "Olan", trade = "a weed grower", body = "Trader", upper = "4f7a68", lower = "a89a78", dye = "c9d2b0", age = AgeBand.Grown,
            brings = SingersThing.Seedlings, thing = "a tray of seedlings",
            market = "Would you hold this one? Isn't it warm, for a leaf?",
            asks = "Does nobody here want to go anywhere? Is there room for a tray?",
            called = "Isn't it Olan? Wasn't it, this morning?",
            waits = "Did you ever plant a thing, and have the ground turn over?",
            aboard = new[] { "Whose breath is that? Only the wind's?", "Would you move, a little? Isn't that their light?" },
            fire = "Does it never move? Not even at night?",
            stays = "Is there more of it? Would you know?",
            next = "Haven't they some of it in {place}? Didn't a sailor tell us?",
            home = new[] { "hello: Have you seen the small one? Would you like to?", "dawn work: Was that leaf there yesterday? Were you?", "noon day: Is it wrong, to be this fond of a bean?", "evening: Do they sleep, do you think? Should I sing lower?", "rain: Isn't that just what I'd have asked for?", "wind: Would you stand there? No, there, where you're wide?", "night: Is anybody else up? Only the taro?", "any: Does {Nel} mind me in her mud? Has she said?", "any: Who dug this? Did you, and never said?" },
        },
        new()
        {
            kind = "cliff", name = "Keth", trade = "a boat builder", body = "Ice cutter", upper = "39414a", lower = "8a7a5c", dye = "c8c2b2", age = AgeBand.Grown,
            brings = SingersThing.Moulds, thing = "a boat builder's moulds and line",
            market = "Nine boats. All somebody's.",
            asks = "Moulds, line, me. Room?",
            called = "Keth. What?",
            waits = "Gulls. Can't hear a plank here.",
            aboard = new[] { "She works. Here, and here.", "Good adze, that. Whose?" },
            fire = "Quiet. Don't hate it.",
            stays = "One line. Suits me.",
            next = "{place}. They sing.",
            home = new[] { "hello: Hold this.", "dawn work: Keel's laid. Don't sit.", "noon day: Eye says straight. Line says no.", "evening: Rib's up. Look.", "rain: Good for the planks.", "wind: Tie it. Tie him.", "night: Can hear the glue.", "any: {Sukir}'s slow. Sukir's right.", "any: Boy wants to help. Boy helps." },
        },
        new()
        {
            kind = "stilt", name = "Liluk", trade = "a hive climber", body = "Grower", upper = "c99a3c", lower = "5b4a38", dye = "7d8f4e", age = AgeBand.Grown, woman = true,
            brings = SingersThing.Bees, thing = "a hive of bees, asleep",
            market = "Slow hands, slow bees. Quick hands, quick feet.",
            asks = "Room for me, room for them? They're asleep, they're nearly asleep.",
            called = "Liluk. My mother was big Liluk.",
            waits = "One sister got the ladder, one sister got the house. I got them.",
            aboard = new[] { "Don't knock, don't hum. I'll hum.", "Water under, water over. Where do you put your feet?" },
            fire = "One lamp each, here. At home the water had one too.",
            stays = "Same line up the ladder, same line down.",
            next = "We sing it here, they sing it in {place}.",
            home = new[] { "hello: Walk slow, talk slow.", "dawn work: They've found the red tree. They've told everybody.", "noon day: Up for honey, down with honey. Mostly down.", "evening: They come in, I count in. We're both tired.", "rain: Nobody's flying, nobody's happy.", "wind: Hold the hive, hold your hat.", "night: Ear on the wood. There, and there.", "any: {Vikir} was stung once. He's been stung about twelve times since.", "any: A floor that stays, a wife that stays. {Kas} has it easy." },
        },
        new()
        {
            kind = "grid", name = "Nonek", trade = "a pan-raker", body = "Herder", upper = "e6e2d6", lower = "c7b8a0", dye = "b4574a", age = AgeBand.Grown,
            brings = SingersThing.Salt, thing = "a cask of salt",
            market = "One cask, forty weights. I filled it for somebody six years ago.",
            asks = "One man, one cask. I paced your deck, and there is room.",
            called = "Nonek. Once is enough.",
            waits = "Two hundred pans, and I have raked each one. I would like a two hundred and first.",
            aboard = new[] { "Eleven waves, then a big one. Eleven again.", "Four hours, and I have not raked. That's one." },
            fire = "{people} of you. {andme}.",
            stays = "One line. Nine thousand times.",
            next = "{place} has one line of it. One.",
            home = new[] { "hello: Two feet, one hand up. Good.", "dawn work: Three fingers to a fish. Not four.", "noon day: Nine huts, nine doors. One sticks.", "evening: Nine cups. Somebody had two.", "rain: One night of it. I've stopped counting drops at a thousand.", "wind: Six mats down. Five are ours.", "night: One star more than at home. It's behind the tree.", "any: The boy counts to twenty now. He leaves out twelve.", "any: Forty weights. Thirty-nine and a cup." },
        },
        new()
        {
            kind = "chalk", name = "Maren", trade = "a weaver", body = "Pilot", upper = "7f8b6a", lower = "d9d2c0", dye = "5a6b80", age = AgeBand.Grown, woman = true,
            brings = SingersThing.Reed, thing = "a loom's reed, wrapped in wool",
            market = "It's a fair reed. My mother's, and it never pleased her either.",
            asks = "I could stand to see another hill. I'd not be much trouble.",
            called = "Maren. It does.",
            waits = "I'm sat down now. It'd be a pity to get up.",
            aboard = new[] { "Well. It's a deal of water.", "I'll say this for it. It's level." },
            fire = "That's not a bad fire.",
            stays = "It's the one line I've got. It sees me through a plank.",
            next = "They've a line of that at {place}. I'd not call it singing.",
            home = new[] { "hello: Now then. Wipe that hand.", "dawn work: That's cloth. I've seen worse.", "noon day: {Nek} has quick hands. I've told her it's a start.", "evening: I'll do one more row. I said that a while back.", "rain: It'll bring the grass on. If you'd grass.", "wind: That'll dry wool. It'll dry anything.", "night: No sheep. It takes me longer to drop off.", "any: They tell me that's a hill. I've been polite.", "any: {Riramu} showed me a knot. I've not slept." },
        },
        new()
        {
            kind = "caps", name = "Ferel", trade = "a pool-netter", body = "Singer", upper = "7a5a78", lower = "4b5a52", dye = "c7a7b8", age = AgeBand.Grown,
            brings = SingersThing.Net, thing = "a net with very small eyes",
            market = "It's a net, more or less. The fish have their own view.",
            asks = "I'd thought of going somewhere, if somebody was. You're somebody, in a way.",
            called = "Ferel, mostly. It depends who's cross.",
            waits = "There was a pool I learned on, and there's a cap over it now. Nobody's mentioned it.",
            aboard = new[] { "It's a great deal of sky, isn't it, with nothing holding it.", "Something went by under us just then. I nodded." },
            fire = "You just light it, then. Out in the open.",
            stays = "There's more of it somewhere. There generally is.",
            next = "Somebody hummed it at me once. They'd come from {place}, or said so.",
            home = new[] { "hello: Oh, you're back, or I'm early.", "dawn work: There was a fish in it. I hadn't expected it of either of us.", "noon day: It's bright, for a place one lives in.", "evening: The light goes all at once here. Somebody might say something first.", "rain: That's nearer what I'm used to.", "wind: It hasn't got a door, the wind here. One notices.", "night: I went to see what glowed. It was the sea, being polite.", "any: {Famer}'s looked at my net. He's been quiet for two days.", "any: The children say there's one of me in the pool. I've waved." },
        },
        new()
        {
            kind = "bone", name = "Suna", trade = "a lamp-bearer", body = "Healer", upper = "e0d6c0", lower = "39434f", dye = "8f2f28", age = AgeBand.Grown, woman = true,
            brings = SingersThing.FirePot, thing = "a pot with a fire in it",
            market = "A flame, so. It was lit before me.",
            asks = "Room, so. For one, and a small fire.",
            called = "Suna, so. It means the third lamp.",
            waits = "Forty lamps in the hall, counted. This one was always over.",
            aboard = new[] { "Quiet in. They can hear us, below.", "The wind goes round it. I taught it to." },
            fire = "Your fire, so. Mine is the elder.",
            stays = "One line, so. The rest went by in the night.",
            next = "{place} sings it too. I have heard it, on a still night.",
            home = new[] { "hello: You waved, so.", "dawn work: It did not go out. So.", "noon day: By day it looks like nothing. It does not mind.", "evening: Take a light from it. It is no smaller.", "rain: Rain, so. Under the lid.", "wind: I sit on this side of it. That is all there is to it.", "night: One of us sleeps. The other is in a pot.", "any: {Zer} keeps a lamp too. We say little, and it is a good talk.", "any: No ribs in these houses. So the wind says a different thing." },
        },
    };

    public static CitySinger Of(string kind)
    {
        foreach (var s in All)
            if (s.kind == kind) return s;
        return null;
    }

    public static string FireWords(CitySinger s, int alreadyHere) => TalkWords.Fill(s.fire, new Dictionary<string, string> { ["people"] = TalkWords.Capitalised(TalkWords.Number(alreadyHere)), ["andme"] = TalkWords.Capitalised(TalkWords.Number(alreadyHere + 1)) });

    public static string NextWords(CitySinger s, string place) => TalkWords.Capitalised(TalkWords.Fill(s.next, new Dictionary<string, string> { ["place"] = place }));

    public static string HomeWords(CitySinger s, SpokenWhen now, long moment, System.Func<string, string> nameOf, int not = -1)
    {
        var fit = new List<int>();
        for (int k = 0; k < s.home.Length; k++)
        {
            var line = SpokenLine.Read(s.home[k], k);
            if (!line.hello && k != not && line.Fits(now)) fit.Add(k);
        }
        var first = fit.FindAll(k => SpokenLine.Read(s.home[k], k).NamesWeather);
        if (first.Count > 0) fit = first;
        return fit.Count == 0 ? HelloWords(s) : Named(SpokenLine.Read(s.home[fit[(int)(Seeded.Unit((int)(moment % 1000003), s.name.Length, 1628) * fit.Count) % fit.Count]], 0).words, nameOf);
    }

    static string Named(string words, System.Func<string, string> nameOf) => System.Text.RegularExpressions.Regex.Replace(words, "{(\\w+)}", m => nameOf(m.Groups[1].Value));

    public static string HelloWords(CitySinger s) => SpokenLine.Read(System.Array.Find(s.home, l => l.StartsWith("hello")), 0).words;
}
