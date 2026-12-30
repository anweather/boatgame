using System.Collections.Generic;

// What home's weaver wants on a shore the crew was told of (-somebody-comes; PassengerVoyage): to fetch something to weave, sew or dye with (Fetch), to see whether what is said of it is so (See), or to stand where their father once came ashore (Stand). Each by the kind of land, with what is asked at home, what is said there and what is told at home afterwards, and whether they were glad of it; a land with no row of its own has those of any land. Beside them what those want who asked the board for flax or for resin and come to choose it (Asker): the weaver, and the boatwright. What they say of a land is true of every island of that kind. Of the rows that fit, the one longest unsaid, a land's own before any land's.
public enum WantKind { Fetch, See, Stand }

public sealed class PassengerWant
{
    public readonly string name, land, good;
    public readonly WantKind kind;
    public readonly bool glad;
    public readonly PassengerLine asks, there, after;

    public PassengerWant(string land, int number, WantKind kind, bool glad, string asks, string there, string after)
    {
        (this.land, this.kind, this.glad) = (land, kind, glad);
        good = land is PassengerWants.Flax or PassengerWants.Resin ? land : null;
        int who = PassengerWants.Asker(good);
        name = $"{land ?? PassengerWants.AnyLand}-{number}";
        this.asks = new PassengerLine(who, PassengerSays.Asks, name, asks);
        this.there = new PassengerLine(who, PassengerSays.There, name, there);
        this.after = new PassengerLine(who, PassengerSays.After, name, after);
    }
}

public static class PassengerWants
{
    public const string AnyLand = "any", Flax = "flax", Resin = "resin";

    public static int Asker(string good) => good == Resin ? PassengerWords.Wright : PassengerWords.Weaver;

    static readonly Dictionary<string, PassengerWant> byName = new();
    static readonly Dictionary<string, List<PassengerWant>> byLand = new();
    static readonly List<PassengerWant> none = new();

    public static IEnumerable<PassengerWant> All => byName.Values;

    public static PassengerWant Named(string name) => name != null && byName.TryGetValue(name, out var want) ? want : null;

    public static IReadOnlyList<PassengerWant> Of(string land) => land != null && byLand.TryGetValue(land, out var wants) ? wants : none;

    static void Glad(string land, WantKind kind, string asks, string there, string after) => Add(land, kind, true, asks, there, after);

    static void Not(string land, WantKind kind, string asks, string there, string after) => Add(land, kind, false, asks, there, after);

    static void Add(string land, WantKind kind, bool glad, string asks, string there, string after)
    {
        string key = land ?? AnyLand;
        if (!byLand.TryGetValue(key, out var wants)) byLand[key] = wants = new List<PassengerWant>();
        var want = new PassengerWant(land, wants.Count + 1, kind, glad, asks, there, after);
        wants.Add(want);
        byName.Add(want.name, want);
    }

    static PassengerWants()
    {
        Near();
        Far();
        Any();
        OfTheBoard();
    }

    static void Near()
    {
        Glad("mangrove", WantKind.See, "They say there are trees over there, standing in the sea. I would like to see that.", "They do stand in it. Up to the knee, all of them, as if they had forgotten why they came.", "It is true about the trees. I touched one. It was wet, and quite calm.");
        Glad("mangrove", WantKind.Fetch, "There is a bark over there that dyes red, my mother says. Have you room for one more?", "Here. Break it, do you see? That red. And nobody had to bleed for it.", "Smell that. It stinks. But wait until you see the red.");
        Glad("downs", WantKind.Stand, "My father came ashore under green hills, before he came here. Is it those you are going to?", "He said one could lie down anywhere. One can. ...I think it was here.", "It was the place. Or one just like it, and I am content.");
        Glad("downs", WantKind.Fetch, "There is long grass on that one, I hear. I could weave with that. May I come?", "Long, and it bends. Three mats, if I carry what I can.", "That is grass. Wait with your face until it is a mat.");
        Glad("downs", WantKind.See, "Somebody told me those hills are all one green. There is no such thing. Let me come and count.", "Four. Five, where the cloud is. One green, they said!", "Five greens. I shall need more thread.");
        Not("palms", WantKind.Stand, "My father first came ashore under palms, and it was not here. Will you let me look?", "Palms. It could be any beach. I should have asked him what was behind it.", "It was not there. Or it was, and it did not know me either.");
        Not("palms", WantKind.Fetch, "I look for a palm leaf with no thorns on its edge. Ours have them. May I come and look?", "Thorns. The same leaf, the same thorns. All that water for nothing.", "The same as ours. I bled on it a little, so it would feel at home.");
        Glad("palms", WantKind.See, "It looks like here, they say, and it is not here. I would like to see that once.", "The same sand, the same palms, and nobody I know. It is like a dream of us.", "Like here. I nearly said good morning to a tree.");
        Glad("jungle", WantKind.Fetch, "There is a fern over there as tall as a house. I want one rib of it, no more.", "Look how it splits. Straight, all the way down. I could cry.", "One rib, of one fern. Everybody be quiet, I want to begin.");
        Not("jungle", WantKind.See, "Cloth never dries on that one, they say. I have brought a piece, to see.", "Still wet. I have wrung it three times. I do not like this place.", "It is true, nothing dries there. The cloth is still offended.");
        Not("jungle", WantKind.Stand, "My father once slept under leaves so big he heard no rain. It must be that one. Is there room?", "It has all grown over. He could be a tree by now, for all it tells me.", "It has grown over. Good. Then somebody had some use of it.");
        Glad("thorn", WantKind.Fetch, "There are thorns on the red one as long as a finger. Those are needles, if one asks nicely.", "Ouch. ...Yes. That is a needle.", "Eleven needles. One of them is in my thumb.");
        Glad("thorn", WantKind.See, "Red ground, they say. Red like what? Nobody here can ever tell me. May I come and see?", "Like the inside of a pot. There. Now somebody knows.", "Like the inside of a pot. That is all I wanted, I can sleep now.");
        Glad("pines", WantKind.Fetch, "One can sew a boat with the roots of those black trees. I want to pull at one. Is there room?", "It gives, and it holds. Smell my hands.", "Root. Pull at it. No, harder. You see?");
        Not("pines", WantKind.Stand, "My father was cold once, and he said it was beautiful. It must have been over there.", "It smells of something he never told me. I would have liked to ask.", "It was cold, and it was beautiful. He could have said more about the smell.");
    }

    static void Far()
    {
        Glad("moor", WantKind.Fetch, "There is a brown bush on that one that makes a broom. We have swept with palm for too long.", "It is purple close by. Nobody said purple. Nobody ever says it.", "They said brown. It is purple. I have brought some, so that nobody argues.");
        Glad("cone", WantKind.See, "Black sand, I hear. Black at noon too? Take me, I do not believe it from here.", "Black. And there is blue in it, if one lies down.", "Black, with blue in it. I have some in my sleeve, look.");
        Glad("birdmount", WantKind.Fetch, "I want feathers from the white one. They only drop them, one has to be there.", "One dropped it on my head. I take that as a yes.", "Feathers. And something else in my hair, do not look.");
        Glad("bamboo", WantKind.Fetch, "I want one cane from that pale one. I could split it as thin as a hair.", "It creaks, all of it, all the time. Like a house with nobody in it. ...I have my cane.", "One cane. Sit, this will take until supper.");
        Glad("ashgarden", WantKind.See, "There are red flowers on grey ground, they say. I have never got that grey right.", "So that is how. The grey is warm. All these years I made it cold.", "The grey is warm. I shall have to undo half of what I made.");
        Not("fungus", WantKind.Fetch, "The trees with hats have a skin under them, soft as cloth, I hear. May I come and feel it?", "It comes apart in the fingers. Pretty, and no use at all.", "It fell to pieces. I knew somebody like that.");
        Glad("salt", WantKind.See, "White, and nothing on it at all? I would like to see that much of nothing.", "It crackles. Listen. The whole ground is saying one word.", "Nothing, as far as one can see. I feel very tidy.");
        Glad("whalefall", WantKind.Fetch, "I need a new comb for the loom. There are bones over there, they say, just lying about.", "They are so much bigger than one thinks. I took a small one, from the edge.", "This will be a comb. I asked first. It did not say no.");
        Not("glass", WantKind.Fetch, "There is a black stone on that one that cuts thread by itself. Will you let me look?", "It cuts thread. It cut my sleeve as well, and I had not asked it to.", "It cuts everything. I left it there, where it knows people.");
        Glad("rust", WantKind.Fetch, "The water round that one dyes brown and stays, my mother says. I have cloth for it. Is there room?", "Look at it take. It drinks the colour. I need not do a thing.", "That is the brown. My mother has been right about it for thirty years.");
        Not("dryreef", WantKind.See, "There are sea shells up in those cliffs, they say. Who carried them up?", "They are in the stone. One cannot get them out, and one cannot stop trying.", "They are in there, and they stay in there. I have no nails left.");
        Glad("geode", WantKind.See, "A stone with a room in it, that shines. I should like to stand in the door of it, once.", "It is violet. And at the back it is a violet I have no name for.", "Violet. I shall never get that. I am so glad I saw it.");
        Glad("organ", WantKind.See, "Somebody told me of a cliff that is woven. Stones, side by side, like threads. May I see it?", "Six sides, every one. And I have trouble with four.", "Woven, yes. And no knot in it anywhere.");
        Not("ice", WantKind.See, "It is white all over, they say. I have never got white to stay white. How is it done?", "It is blue. They stand there and tell me white, and it is blue.", "It is blue, and it hurts. I have brought none.");
    }

    static void Any()
    {
        Not(null, WantKind.Stand, "My father landed on many shores before this one. I try them, one by one. Is there room?", "Not this one, I think. I would have felt something. I feel only my feet.", "It was not that one. That leaves the others.");
        Glad(null, WantKind.Fetch, "There may be a reed over there that we have not got. One never knows until one has looked.", "This one I do not know. It bends, and it says nothing. I like it.", "A new one. It has no name yet, so be careful what you call it.");
        Glad(null, WantKind.See, "You are going to look at it. I would like to look at it as well. Is that a reason?", "There. Now I have seen it. One should do that more.", "I have been somewhere. It is quite true, one comes back.");
    }

    static void OfTheBoard()
    {
        Glad(Flax, WantKind.Fetch, "The flax on the board is for me. I would rather choose it myself. Is there room?", "This, and this. Not that one, it has been sulking.", "I chose it standing in it. It is long, and it is mine, and it is wet.");
        Glad(Flax, WantKind.Fetch, "You go for my flax. The last lot was very kindly picked, and I could use none of it. Take me?", "By the foot, and slowly. There. It never noticed.", "Every stalk of it is one I would have picked. I did pick them.");
        Glad(Flax, WantKind.Fetch, "I asked for flax, and then I lay awake. I want to see it stand. May I come?", "It is blue on top. All these years it came to me with its head cut off.", "It has a blue flower. I have been weaving it for thirty years, and nobody said.");
        Glad(Resin, WantKind.Fetch, "That resin is for my seams. I know what they like, and you do not yet. Room for one?", "Smell. This one is honest. That one is mostly bark.", "Good resin. It stuck to me all the way home, that is how one knows.");
        Glad(Resin, WantKind.Fetch, "I asked the board for resin. I would sooner ask the tree. Are you going today?", "She bleeds where she was hurt, and she mends it herself. I only take what is over.", "I asked first. The tree said nothing, so I took the small ones.");
        Glad(Resin, WantKind.Fetch, "There is a boat with a cough up on my beach. I want to choose her medicine. Take me along?", "Hard outside, soft in the middle. That will do her good.", "Warm it slowly. No, slower. She has waited, she can wait right.");
    }
}
