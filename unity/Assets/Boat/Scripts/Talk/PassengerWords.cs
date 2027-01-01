using System.Collections.Generic;

// What somebody who sails along on the crew's raft says (-somebody-comes, Passenger), and what those who wait for them say when they meet: each line by who says it and when, with a name of its own that is told and saved instead of the words, so that a line can be added without changing what an old save means. Keo of the near village says No before everything, and Yes once: at the sight of the shore. The old net-mender of home has told of a whale for forty years, and leaves out that there were two in the canoe. Two short sentences or so, about what is there; nothing of how the game is played. Home's weaver, who wants to see a shore the crew was told of (PassengerWants), names every colour and believes none that others name; their mother gets the tale of it. The boatwright, who asked the board for resin and would rather choose it, speaks of wood and of boats as of people with something the matter, and measures all else by hand. A line that needs something says only what the crew has done on this very voyage.
public enum PassengerSays { Asks, AsksOnce, Boards, Rock, Seals, Gulls, Mast, Isle, Sail, Whale, Shore, ShoreAgain, Rain, Night, Swell, Beside, Rudder, Alone, GivesBack, Other, OtherRowed, OtherSteered, OtherSwam, OtherSat, Fell, Hauled, Climbed, Over, Righted, WrongShore, Lands, LandsAgain, NotToday, Stays, StaysSteered, AsksHome, Own, Met, MetAgain, There, After, ThisWillDo, Waits, CallsAfter, WasLeft, InTheMorning, Agreed, Morning, MetGlad, MetNot, TooSteep, TooFar, GrownShut, NoWayToHer, TooSmall, CanoeComes, SheDrifts }

public sealed class PassengerLine
{
    public static readonly string[] Names = { "keo", "mender", "weaver", "wright" };

    public readonly int who;
    public readonly PassengerSays when;
    public readonly string name, words;

    public PassengerLine(int who, PassengerSays when, int number, string words)
    {
        this.who = who;
        this.when = when;
        this.words = words;
        name = $"{Names[who]}-{when}-{number}".ToLowerInvariant();
    }

    public PassengerLine(int who, PassengerSays when, string of, string words) : this(who, when, 0, words) => name = $"{Names[who]}-{when}-{of}".ToLowerInvariant();
}

public static class PassengerWords
{
    public const int Keo = 0, NetMender = 1, Weaver = 2, Wright = 3, Many = 4;

    public static string[] Names => PassengerLine.Names;

    static readonly Dictionary<string, PassengerLine> byName = new();
    static readonly Dictionary<(int, PassengerSays), List<PassengerLine>> byWhen = new();
    static readonly List<PassengerLine> none = new();

    public static IEnumerable<PassengerLine> All => byName.Values;

    public static PassengerLine Named(string name) => name != null && byName.TryGetValue(name, out var line) ? line : null;

    public static IReadOnlyList<PassengerLine> Of(int who, PassengerSays when) => byWhen.TryGetValue((who, when), out var lines) ? lines : none;

    static void Add(int who, PassengerSays when, params string[] words)
    {
        var lines = byWhen[(who, when)] = new List<PassengerLine>();
        for (int i = 0; i < words.Length; i++)
        {
            var line = new PassengerLine(who, when, i + 1, words[i]);
            lines.Add(line);
            byName.Add(line.name, line);
        }
    }

    static PassengerWords()
    {
        KeosAshore();
        KeosAtSea();
        TheMendersAshore();
        TheMendersAtSea();
        TheWeaversAshore();
        TheWeaversAtSea();
        PassengerWordsOfTheWright.Say(Add);
        foreach (var want in PassengerWants.All)
            foreach (var line in new[] { want.asks, want.there, want.after }) byName.Add(line.name, line);
    }

    static void KeosAshore()
    {
        Add(Keo, PassengerSays.Asks, "No, wait! Are you going over there? My uncle is over there.", "No, I'm not asking. I'm only standing by her, in case there's a place.", "No, I can sit very small. Look. My uncle would be so surprised.");
        Add(Keo, PassengerSays.AsksOnce, "No, it's all right. You think, and I'll stand here.");
        Add(Keo, PassengerSays.WrongShore, "No, this isn't it. It's nice. I can wait, I'm crew.");
        Add(Keo, PassengerSays.Lands, "No, don't tie it, I can jump. I'm jumping!");
        Add(Keo, PassengerSays.TooSteep, "No, I can climb that! ...No. I can't climb that.");
        Add(Keo, PassengerSays.TooFar, "No, I can swim. Only not that far.");
        Add(Keo, PassengerSays.GrownShut, "No, I'm small. I'm not that small.");
        Add(Keo, PassengerSays.NoWayToHer, "No, I can't get to her from here! Come round!");
        Add(Keo, PassengerSays.SheDrifts, "No, look, she's going! She's going without anybody!");
        Add(Keo, PassengerSays.TooSmall, "No, she's full with you two in it. The fishers take me home in the morning, in ours.", "No, I looked. There's no third place. I go in the morning, with the fishers.");
        Add(Keo, PassengerSays.CanoeComes, "No, don't jump! They're coming to get me. In a boat! Me!");
        Add(Keo, PassengerSays.WasLeft, "No, I wasn't lost. The fishers found me, and I told them the way.");
        Add(Keo, PassengerSays.LandsAgain, "No, I'll say I was away for years.");
        Add(Keo, PassengerSays.NotToday, "No, that's all right. We were crew for a bit.", "No, that counted. We went out, and we came back.");
        Add(Keo, PassengerSays.Stays, "No, I'm not going yet. He's teaching me the song, and it hasn't got an end.", "No, not yet. I've got a whole verse, and it's about me.");
        Add(Keo, PassengerSays.StaysSteered, "Did you tell them I steered? No, tell them again.");
        Add(Keo, PassengerSays.AsksHome, "No, I don't miss it. I only want to see if it's all still there. Are you going?", "He sang all night. Are you going over there? Today?");
        Add(Keo, PassengerSays.Met, "You? Over all that? Come here, you have got longer! There is a verse in this.");
        Add(Keo, PassengerSays.MetAgain, "You smell of fish. Was he singing?");
        Add(Keo, PassengerSays.InTheMorning, "In the morning! I'll be here first. No, before that.", "No, not in the dark. In the morning. I'll be standing here.");
        Add(Keo, PassengerSays.Agreed, "Yes? No, I won't sleep. I'll bring nuts.");
        Add(Keo, PassengerSays.Morning, "No, I haven't been here long. Only since it was dark.", "I've got everything. No, don't look, it's mostly nuts.");
    }

    static void KeosAtSea()
    {
        Add(Keo, PassengerSays.Boards, "No, I know where to sit. I've thought about it.", "No, don't go yet. ...Now go.", "No, my place is still here. I looked.");
        Add(Keo, PassengerSays.Rock, "No, look, a rock! I saw it first, so it's mine.", "No, that's not a boat. It's a stone, and it's just standing there.", "There's another one. How tall is it, if you stand on the bottom?", "No, there! It goes under, and then it comes back.");
        Add(Keo, PassengerSays.Seals, "No, that rock's got somebody on it. They're fat.", "No, don't shout, they'll go in. ...Can I shout?");
        Add(Keo, PassengerSays.Gulls, "No, see the birds? They're all shouting at one bit of water.", "Birds! My uncle says, go where they go. I say it too, now.");
        Add(Keo, PassengerSays.Mast, "No, there's a mast, and no boat on it. Where's the boat?", "Somebody left their mast standing in the sea.");
        Add(Keo, PassengerSays.Isle, "No, that's land. That's a whole one, and nobody said.", "There's an island behind the sea. It's getting up.");
        Add(Keo, PassengerSays.Sail, "A sail! No, don't wave, let me.", "No, theirs is bigger. Ours is better, we're on it.");
        Add(Keo, PassengerSays.Whale, "That rock breathed. ...No, it did!", "No, be quiet. It's bigger than our house.");
        Add(Keo, PassengerSays.Shore, "Yes. That's it. That's his island, yes!", "Yes! I can see it, and he can't see me yet!");
        Add(Keo, PassengerSays.ShoreAgain, "That's ours. Who made it so small?", "No, that's our beach. You can see where I stand.");
        Add(Keo, PassengerSays.Rain, "No, I'm not cold. My teeth are doing it by themselves.", "No, I like it. ...Can you stand on that side? There.", "It goes in at the neck and comes out at the foot.");
        Add(Keo, PassengerSays.Night, "Is it the same sea when it's dark?", "No, I'm not asleep. I'm listening to the logs.", "If I sleep, somebody has to look. Is it you?", "The dark's got a noise in it. No, it's us.");
        Add(Keo, PassengerSays.Swell, "No, I'm not going to be sick. ...Where do I do it?", "No, don't talk about fish.", "My stomach went up that one and didn't come down.");
        Add(Keo, PassengerSays.Beside, "No, I wasn't scared. You can stay there, though.", "You're heavy. That's good. Stay heavy.");
        Add(Keo, PassengerSays.Rudder, "No, can I? Only my hand. You hold it too.", "What's pulling at it, down there? Let me feel.", "No, I've done it before. On land.");
        Add(Keo, PassengerSays.Alone, "I'm doing it. No, don't help. ...Are you still there?", "She goes where I say! She goes a bit after I say.");
        Add(Keo, PassengerSays.GivesBack, "No, you have it. My hands are tired of being careful.", "No, it's too big now. You.");
        Add(Keo, PassengerSays.Other, "The other one's good at this. No, I'm not telling them.", "If there's only one fish, the other one gets it. No, don't be sad.", "Which of you is first? The other one looks as if it's you.");
        Add(Keo, PassengerSays.OtherRowed, "The other one pulls hard, and you don't see it. I see it.", "If the other one rows any more, we'll be there before we've left.");
        Add(Keo, PassengerSays.OtherSteered, "The other one holds it with one finger, nearly. No, look when they do.", "The other one talks to the rudder. No, not out loud.");
        Add(Keo, PassengerSays.OtherSwam, "The other one was right in the sea. I counted. No, don't say I counted.");
        Add(Keo, PassengerSays.OtherSat, "The other one hasn't got up for so long. Are they part of the raft?", "No, the other one sits like supper's over. Is it?");
        Add(Keo, PassengerSays.Fell, "I'm in! I'm in it! ...No, I've got her. I've got her!");
        Add(Keo, PassengerSays.Hauled, "Again! ...No. Not again.", "I saw her from underneath. She's the same, only wetter.");
        Add(Keo, PassengerSays.Climbed, "No, I got up by myself. Did you see?");
        Add(Keo, PassengerSays.Over, "She's upside down! No, that's the bottom. That's the bottom!");
        Add(Keo, PassengerSays.Righted, "No, I still want to be crew.");
        Add(Keo, PassengerSays.Own, "My uncle has a boat. I'll have two, one for each foot.", "No, that knot's good. I looked at all of them. That one's good.", "Does it go on like this? All the way?", "No, I'm counting waves. ...I've lost it. One.");
    }

    static void TheMendersAshore()
    {
        Add(NetMender, PassengerSays.Asks, "You go across, I hear. I have a brother there. Is there room for an old man?", "I have not been over since the whale. Would she carry me?", "I was only looking at her. She looks as if she could take one more.");
        Add(NetMender, PassengerSays.AsksOnce, "Take your time. I have taken forty years.");
        Add(NetMender, PassengerSays.WrongShore, "This is somebody else's island. I shall sit here and be no trouble.");
        Add(NetMender, PassengerSays.Lands, "No, leave me, I can walk it. I have walked it every night.");
        Add(NetMender, PassengerSays.TooSteep, "I used to go up such things. I did not, but I used to say so.");
        Add(NetMender, PassengerSays.TooFar, "I always told that part as swimming. It was wading. A little nearer, please.");
        Add(NetMender, PassengerSays.GrownShut, "Shut, like my brother when he loses. I wait here.");
        Add(NetMender, PassengerSays.NoWayToHer, "I see her, and I see no way to her. Bring her round.");
        Add(NetMender, PassengerSays.SheDrifts, "There she goes, and nobody on her. Fetch her in, then we can talk of going.");
        Add(NetMender, PassengerSays.TooSmall, "Two in a canoe I have tried. Three I will not. The salters take me home in the morning.", "She holds two, and both of them are you. I go over with the salters, in the morning.");
        Add(NetMender, PassengerSays.CanoeComes, "They are sending a boat out for me. There will be no living with me after this.");
        Add(NetMender, PassengerSays.WasLeft, "The fishers had me home, that other time. They know the whole story now, poor people.");
        Add(NetMender, PassengerSays.LandsAgain, "So. Now they will want to hear it, and for once it is true.");
        Add(NetMender, PassengerSays.NotToday, "Another day, then. The sea keeps.", "We have been nowhere, and I shall tell it anyway.");
        Add(NetMender, PassengerSays.Stays, "He says log. I say whale. We have got as far as that.", "He ties it backward because I showed him. Do not tell anybody.");
        Add(NetMender, PassengerSays.AsksHome, "I have lost it twice and won it once, and one should stop there. Is there room, going back?", "There is always a hole, and nobody over there to mend it. Are you going?");
        Add(NetMender, PassengerSays.Met, "You are late. ...It was a log.");
        Add(NetMender, PassengerSays.MetAgain, "Well? ...A log. I said so.");
        Add(NetMender, PassengerSays.InTheMorning, "In the morning. At my age one is up anyhow.", "Not tonight, I would only sit there and tell it. In the morning.");
        Add(NetMender, PassengerSays.Agreed, "Good. Then I shall go and not sleep.");
        Add(NetMender, PassengerSays.Morning, "I have brought the good net. He will say it is a bad one.", "There you are. The sea was up before you.");
    }

    static void TheMendersAtSea()
    {
        Add(NetMender, PassengerSays.Boards, "Good logs. I have sat on worse, and we called it a ship.", "Where does an old man do least harm? There. Good.");
        Add(NetMender, PassengerSays.Rock, "There is a rock. We have met, and we were both better looking.", "Keep an eye on that one. It does not move, that is its whole trick.", "That stone was farther out, when I told it.");
        Add(NetMender, PassengerSays.Seals, "Look there, on the stone. That is how one ought to be old.", "Somebody lies there and has nothing to mend. I shall not wave.");
        Add(NetMender, PassengerSays.Gulls, "Birds, all at one table. I would have a line out by now.", "They scream like my neighbours, and for the same fish.");
        Add(NetMender, PassengerSays.Mast, "That was somebody's mast. He will be telling it too, somewhere.", "A mast, and nobody under it. I will not say what I think of the knot.");
        Add(NetMender, PassengerSays.Isle, "That one I do not know. They have put it there since.", "Land, over there. I was there. No, I was not. How odd.");
        Add(NetMender, PassengerSays.Sail, "A sail. One used to know whose.", "There goes somebody with somewhere to be.");
        Add(NetMender, PassengerSays.Whale, "Say nothing. ...Did you see her? Then we are two.", "There. There! Now you go home and tell them.");
        Add(NetMender, PassengerSays.Shore, "There it is. I thought it would have got smaller.", "That is his smoke, or his weather. I would know it anywhere.");
        Add(NetMender, PassengerSays.ShoreAgain, "Home. I have told the dock too long, I see that now.");
        Add(NetMender, PassengerSays.Rain, "This is rain. I have told of wetter.", "My knees said so this morning. They are older than I am.");
        Add(NetMender, PassengerSays.Night, "That star I know. We do not speak, but I know it.", "At this hour I would have got to the eye. You have it quiet, for once.", "The fire will be low by now, and somebody tells it wrong.");
        Add(NetMender, PassengerSays.Swell, "Do not look at me. Look at the edge of the sea, as I do.", "I was never sick in the story. We need not say so at home.");
        Add(NetMender, PassengerSays.Beside, "Sit there, yes. Not for me, for the raft.", "That is better. You hold me, and I hold the log.");
        Add(NetMender, PassengerSays.Other, "Your friend sits well. Somebody ought to say so, and it will not be me.", "Your friend listens. You can tell by how little they say of it.");
        Add(NetMender, PassengerSays.OtherRowed, "Your friend rows like somebody who was never in a hurry. That is the best kind.", "Your friend has done my share as well. Say nothing, or I shall have to thank them.");
        Add(NetMender, PassengerSays.OtherSteered, "Your friend has a quiet hand on that oar. I had one once.", "Your friend steers as if somebody were asleep below. I like that.");
        Add(NetMender, PassengerSays.OtherSwam, "Your friend was in the sea, and says nothing of it. I would have had three evenings out of that.");
        Add(NetMender, PassengerSays.OtherSat, "Your friend has sat so long, a bird would build on them.", "Your friend and I sit alike. One of us has an excuse.");
        Add(NetMender, PassengerSays.Fell, "I have it! I have the log! Do not laugh, I am holding on!");
        Add(NetMender, PassengerSays.Hauled, "This is how it was, only with a whale.", "Thank you. I weighed less in the story.");
        Add(NetMender, PassengerSays.Climbed, "Nobody saw that. A pity, it was very fine.");
        Add(NetMender, PassengerSays.Over, "It was like this! It was just like this!");
        Add(NetMender, PassengerSays.Righted, "There. Now she has done it, and need not do it again.");
        Add(NetMender, PassengerSays.Own, "It was about here, the eye. Or there. The water has been moved.", "We were two in that canoe. I say one, it is shorter.", "Forty years, and it is only this far.", "There was more sea in those days. Or we were slower.");
    }

    static void TheWeaversAshore()
    {
        Add(Weaver, PassengerSays.AsksOnce, "You need not say it now. I am good at waiting, I weave.");
        Add(Weaver, PassengerSays.WasLeft, "The fishers fetched me home, that other time. I am not angry. I have brought more to eat, only.");
        Add(Weaver, PassengerSays.WrongShore, "It is not the one I meant. I stay with her, go on, look round.");
        Add(Weaver, PassengerSays.Lands, "Wait. Let me look at it first, with nobody on it.", "Give me a moment here. It will not take long.");
        Add(Weaver, PassengerSays.TooSteep, "That is a wall. A lovely one, and I look at it from here.", "Straight up. You go, and bring me the colour.");
        Add(Weaver, PassengerSays.TooFar, "It is too far to swim in all this cloth. Nearer, if she will.");
        Add(Weaver, PassengerSays.GrownShut, "It is woven shut. I know that kind, one does not get in by pulling.");
        Add(Weaver, PassengerSays.NoWayToHer, "She lies where I cannot get to her. Bring her round?");
        Add(Weaver, PassengerSays.SheDrifts, "She has come loose, look. Bring her back, and I will come down again.");
        Add(Weaver, PassengerSays.CanoeComes, "Look, they are coming out for us. What a small line she draws.");
        Add(Weaver, PassengerSays.ThisWillDo, "Not the one I asked for. But since we are here, I want something of this one too.");
        Add(Weaver, PassengerSays.Waits, "I am done. I sit here with her, take your time.", "That was mine. Now you, I am not in a hurry.");
        Add(Weaver, PassengerSays.CallsAfter, "Wait! There is one of us still standing here!");
        Add(Weaver, PassengerSays.LandsAgain, "There is my mother. She will want it from the end.", "Home. It has one more colour than this morning.");
        Add(Weaver, PassengerSays.NotToday, "Then another time. I have seen a new blue, that is something.");
        Add(Weaver, PassengerSays.InTheMorning, "In the morning, when one can tell the colours. I shall be here.", "Not now, it is all one grey. In the morning.");
        Add(Weaver, PassengerSays.Agreed, "Then I shall pack. It is one bag, and I shall pack it three times.");
        Add(Weaver, PassengerSays.Morning, "Good morning. The sea is four blues, I have had time to count.", "I was early. I have mended your mooring line while I stood here.");
        Add(Weaver, PassengerSays.MetGlad, "You smell of somewhere. Sit down, and tell it from the end.", "Your sleeves are wet. Then it was good.");
        Add(Weaver, PassengerSays.MetNot, "Nothing? Then you know where it is not. Sit down.", "I see it on you. Eat first.");
    }

    static void TheWeaversAtSea()
    {
        Add(Weaver, PassengerSays.Boards, "Who tied this one? It holds, but it is not happy.", "I sit where I can see the water. It changes, and nobody writes it down.");
        Add(Weaver, PassengerSays.Rock, "There is a rock, and they will tell you it is grey. Look at it. Grey!", "That stone has a green hem. The sea sewed it on.", "Something dark stands there. It is not black, it is very deep brown.", "Another stone. It sits there as if somebody were about to weave it.");
        Add(Weaver, PassengerSays.Seals, "That stone is wearing something. ...It looked at me.", "Seals. I would give a good deal for that coat, and so would they.", "The old one on top has my mother's way of not looking.");
        Add(Weaver, PassengerSays.Gulls, "All those birds, and one thread between them. See how they turn?", "White birds. From below they are blue. Look.", "They are at it again, over there. Nobody ever tells them it is enough.");
        Add(Weaver, PassengerSays.Mast, "Somebody's mast. The rope on it has gone the best colour, and nobody has it.", "A mast by itself. I should not like to know the rest.");
        Add(Weaver, PassengerSays.Isle, "Land, there. From here it is blue, and when one gets there it is not.", "An island. It has an edge like torn cloth.");
        Add(Weaver, PassengerSays.Sail, "A sail. Badly dyed, and it goes well all the same.", "Look at that seam. One can see it from here.");
        Add(Weaver, PassengerSays.Whale, "The sea has a seam there. ...It is opening.", "That back. It has no colour at all, it borrows.");
        Add(Weaver, PassengerSays.Shore, "There it is. Nobody told me it would have that colour.", "That is it. Say nothing, I want to see it get bigger.");
        Add(Weaver, PassengerSays.ShoreAgain, "I can see our smoke. It is violet. I never knew.");
        Add(Weaver, PassengerSays.Rain, "Now everything has the one colour. It is restful.", "Let it rain. My cloth has been through worse, and I made it.");
        Add(Weaver, PassengerSays.Night, "At night there is only one thread left, and that is the wake.", "I know it is dark. I am looking at which dark.", "My mother is telling them where I am, and getting it wrong.", "One star fell in. Did you hear it? I did not either.");
        Add(Weaver, PassengerSays.Swell, "I am green, am I not? Which one?", "Talk about something dry.");
        Add(Weaver, PassengerSays.Beside, "Sit close. Two threads hold where one goes.", "Yes, there. It is only until the sea has finished.");
        Add(Weaver, PassengerSays.Other, "Your friend looks where they are going. You look at your friend. It works.", "Do not turn round. Your friend is humming, and does not know it.");
        Add(Weaver, PassengerSays.OtherRowed, "Your friend pulls as I weave. Not hard, only again.", "Look at your friend's back. That is a person who has decided.");
        Add(Weaver, PassengerSays.OtherSteered, "Your friend steers a straight line. Look behind us, it is nearly cloth.", "Your friend asks the sail before turning. I noticed.");
        Add(Weaver, PassengerSays.OtherSwam, "Your friend has been in the sea. The shirt is a better colour for it.");
        Add(Weaver, PassengerSays.OtherSat, "Your friend has sat so still that I began to count the threads.", "Your friend rests well. That is a craft too.");
        Add(Weaver, PassengerSays.Fell, "It is warm! It is green down here, all the way down!");
        Add(Weaver, PassengerSays.Hauled, "Thank you. You have good hands. Let me look at them later.", "Did you see that green? From above one has no idea.");
        Add(Weaver, PassengerSays.Climbed, "I got a leg over. It was not beautiful.");
        Add(Weaver, PassengerSays.Over, "I have a rope! Everybody take a rope!");
        Add(Weaver, PassengerSays.Righted, "So that is her other side. She should have it dyed.");
        Add(Weaver, PassengerSays.Own, "Everybody says the sea is blue. I have stopped going to supper with them.", "My father could not sit still. My mother can. I got one leg of each.", "I have been at that loom since I was nine. It has never once gone anywhere.", "If I had a boat I would only look over the side of it.", "I dreamt once that the loom was a boat. It sank, and the cloth came out lovely.", "Somebody ought to weave this. Not me. It would never keep still.", "What is that colour, there, where the wave bends? I have eleven words, and it is none of them.");
    }
}
