using System.Collections.Generic;

// Why somebody at home wants to know about one island and not another (#1568): a question which only going there answers, and what they say when the chart is held up before them with its shore on it. Each is about a sign the island shows over the sea (ShoreSigns, a look), or about the kind of land it is, and says only what every island of that sign or that land shows to whoever goes round it. Some are for a kind of land this crew has stood on before (again), and are put only then; one put by what the land is like from afar, by one of four people, is there for each kind of land nobody has stood on (Told). For the island offers all that fit, the ones about something not asked of yet first, and of a land stood on before what is new to say of that. Two sentences at the most, nothing explained, and never a word of where the story goes.
public sealed class Wonder
{
    public readonly string id, question, answer, land;
    public readonly ShoreLook look;
    public readonly bool again;

    public Wonder(string id, ShoreLook look, string land, bool again, string question, string answer)
    {
        this.id = id;
        this.look = look;
        this.land = land;
        this.again = again;
        this.question = question;
        this.answer = answer;
    }

    public string About => land ?? look.ToString();
}

public static class WhyThere
{
    static readonly (string question, string answer)[] told =
    {
        ("My brother came home and said: {0}, and nobody believed him. Was he right?", "Then he was right, and we all owe him a supper."),
        ("My mother used to say of that one: {0}. She never went, so go and see it for her.", "Just as she said. I shall go up and tell her."),
        ("Two of us have a bet on that one. I say {0}, and my neighbour says I need my eyes seen to.", "Ha. That is his good knife, then."),
        ("When I was small somebody showed me that one, a long way off: {0}. Is it still so?", "Still so. I thought I had made it up."),
    };

    static Wonder Look(string id, ShoreLook look, string question, string answer) => new(id, look, null, false, question, answer);

    static Wonder Land(string biome, int n, string question, string answer) => new($"{biome} {n}", ShoreLook.Land, ShoreSigns.LandOf(biome).seen, false, question, answer);

    static Wonder Again(string biome, int n, string question, string answer) => new($"{biome} again {n}", ShoreLook.Land, ShoreSigns.LandOf(biome).seen, true, question, answer);

    public static readonly Wonder[] All =
    {
        Look("smoke 1", ShoreLook.Smoke, "There is smoke over that one of a morning, and nobody here knows whose.", "So somebody has the kettle on. One sleeps better with neighbours."),
        Look("smoke 2", ShoreLook.Smoke, "Somebody over there cooks before I do. What is in the pot?", "They did not say? Then it is good."),
        Look("cloud 1", ShoreLook.Cloud, "One cloud sits on that island and never leaves it. What is holding it there?", "Only a hill. And here was I, being polite to it for years."),
        Look("cloud 2", ShoreLook.Cloud, "That cloud has sat there since I was small. Is it tied?", "To nothing, it only likes the hill. I know the feeling."),
        Look("dust 1", ShoreLook.Dust, "The wind brings brown dust off that one, on to my washing. What is it made of?", "Then it is that whole island I have been sweeping up."),
        Look("dust 2", ShoreLook.Dust, "Every dry day I sweep that island off my step. Is there any of it left?", "All of it, still there? Then I can go on sweeping."),
        Look("birds 1", ShoreLook.Birds, "The birds all go to that one, and none of them will say why. What have they got there?", "Young ones, of course. I should have asked a mother."),
        Look("birds 2", ShoreLook.Birds, "So many birds, and all to one island. Who feeds them?", "They feed each other, and loudly. It sounds familiar."),
        Look("plume 1", ShoreLook.Plume, "That one smokes, black, day and night. Is it burning down?", "Still burning, and still there. Then it can wait for us."),
        Look("steam 1", ShoreLook.Steam, "White steam goes up from that one. Who boils so much water?", "Out of the ground, hot? My knees would like a word with it."),
        Look("glow 1", ShoreLook.Glow, "There is a light over that one, and nobody there to light it. What shines?", "It shines by itself. I would not have it from anybody else."),
        Look("glints 1", ShoreLook.Glints, "That one winks at me when the sun is on it. What has it got?", "Stones. And I have been waving back."),
        Look("spouts 1", ShoreLook.Spouts, "The shore of that one breathes, white, over and over. Is it a beast?", "The sea in a hole. Do not tell the children, they are so pleased with it."),
        Land("downs", 1, "Not one palm on that one, I am told. So what do they sit under?", "Oaks. Then things fall on them too, only smaller."),
        Land("downs", 2, "The grass there lies so flat. Who combs it?", "The wind, and nobody thanks it. I know how that is."),
        Land("downs", 3, "That one is green to the top, and nobody planted it. Who told it to?", "Grass, by itself. And we dig all day."),
        Again("downs", 1, "More green loaves. Is it the same hill, gone for a walk?", "Another one, then. Somebody out there likes baking."),
        Again("downs", 2, "Green hills again. What has this one got that the other has not?", "Another shore, and the same grass. Some would call that rest."),
        Again("palms", 1, "That one has palms too. Are they better than ours?", "No better, you say. I shall tell the tree, it was worried."),
        Again("palms", 2, "Is the sand there as white as ours? My sister swears it is whiter.", "The same white. I shall not tell her so, I shall only smile."),
        Again("palms", 3, "It looks like home from here. Did somebody copy us?", "Palms, sand, all of it. Well, they could have done worse."),
        Land("thorn", 1, "That one is the colour of a burnt pot. Who left it on the fire?", "Nobody, the ground is red. Then it is not my pot, and I can stop asking."),
        Land("thorn", 2, "Nothing grows there, they all say. So what did they sit on?", "Thorns. That is growing, and people should look first."),
        Again("thorn", 1, "Another red one. Is it as dry as the first?", "As dry as that. I will go and water something."),
        Land("pines", 1, "Black, and toothed like a comb. Whose hair is it for?", "The wind's. And you smell of trees, stand there a moment."),
        Land("pines", 2, "I hear the trees there keep their leaves all year. How do they do it?", "Needles. I knew there was a trick in it."),
        Again("pines", 1, "That is another black comb. Are the masts in it straight?", "Straight, and nobody has asked them yet. I shall dream of it."),
        Land("jungle", 1, "It is so green it is nearly black. Is there any ground under it?", "Ground, and ferns as tall as a house. I will stay with our taro."),
        Land("jungle", 2, "That one drips, I can see it from here. Does anything there ever dry?", "Nothing, not even the stones. Do not tell the nets."),
        Again("jungle", 1, "A second wet one. Did somebody forget to wring it out?", "Wet to the top, like the other. Then it is meant, and I will let it be."),
        Again("jungle", 2, "How many of those dark ones are there? I may be counting the same one.", "One more, then, and not the same. I shall need my other hand."),
        Land("mangrove", 1, "Those trees have their feet in the sea. What are they looking for?", "Mud, and they found it. We have nets like that."),
        Land("mangrove", 2, "Is that one land, or is it sea? Put a foot on it and tell me.", "Both, twice a day. I know people like that."),
        Again("mangrove", 1, "More trees in the water. Do they know about the others?", "The same mud, the same knees. A family, and not one of them swims."),
        Land("birdmount", 1, "Somebody painted that top white. With what?", "The birds did it? Then I will not ask how."),
        Land("birdmount", 2, "Nobody could sleep near that one, they say. Who makes the noise?", "Birds, all of them at once. So it is like us at supper."),
        Again("birdmount", 1, "Another white top. Are there really so many birds?", "As many again. And ours cannot share one fish."),
        Land("cone", 1, "That hill is so even. Who had the patience?", "It fell out of its own top, a little at a time. I cook like that."),
        Land("cone", 2, "Is the sand there black, or was it only dusk?", "Black, at noon. Then I owe my eyes an apology."),
        Again("cone", 1, "That is two hills that smoke. Do they talk to each other?", "Each minds its own smoke. That is how neighbours should be."),
        Land("ashgarden", 1, "Grey ground, and something red on it. Who planted that?", "Nobody, in ash, and it flowers. And we carry water to ours."),
        Land("fungus", 1, "The trees there have hats on. What are they hiding?", "No leaves, no hair, only hat. I know a man like that."),
        Land("salt", 1, "White, and too bright to look at long. Who washed it?", "Salt, to walk on. And we count ours out with two fingers."),
        Land("whalefall", 1, "They say there are ribs on that beach. Whose?", "A whale's, standing like a hut nobody finished. So that is where they go."),
        Land("glass", 1, "The shore there is black, and it shines. Is it wet?", "Dry, and smooth as an eye. I would not dance on it."),
        Land("rust", 1, "The water is red round that one. Is it hurt?", "Only rust, like my hook. That is what comes of sitting in the wet."),
        Land("dryreef", 1, "White cliffs, and flat on the top. What was it before?", "A reef, and it got up. I hope ours is comfortable."),
        Land("geode", 1, "A grey stone egg, and it has cracked. What was in it?", "Stones that shine, and nobody home. What a lot of trouble for an egg."),
        Land("moor", 1, "That one is long and brown and says nothing. Is it asleep?", "Heather, and a wind that never sits. It only has no small talk."),
    };

    const string FromAfar = "afar: ";

    static readonly Dictionary<string, Wonder> byId = Read();

    static Dictionary<string, Wonder> Read()
    {
        var all = new Dictionary<string, Wonder>();
        foreach (var w in All) all.Add(w.id, w);
        return all;
    }

    static Wonder Told(ShoreSign land)
    {
        var (question, answer) = told[ShoreSigns.NumberOf(land) % told.Length];
        return new Wonder(FromAfar + land.seen, ShoreLook.Land, land.seen, false, question.Replace("{0}", land.seen), answer);
    }

    public static Wonder Of(string id)
    {
        if (id == null) return null;
        if (byId.TryGetValue(id, out var wonder)) return wonder;
        return id.StartsWith(FromAfar) && (ShoreSigns.Named(id.Substring(FromAfar.Length)) ?? ShoreSigns.LandOf(null)) is { look: ShoreLook.Land } land ? Told(land) : null;
    }

    public static string LandOf(IReadOnlyList<ShoreSign> signs)
    {
        if (signs != null)
            foreach (var sign in signs)
                if (sign.look == ShoreLook.Land) return sign.seen;
        return null;
    }

    public static List<Wonder> For(IReadOnlyList<ShoreSign> signs, bool stoodOn, IEnumerable<string> askedBefore)
    {
        var about = new HashSet<string>();
        var asked = new HashSet<string>(askedBefore);
        foreach (string id in asked)
            if (Of(id) is { } was) about.Add(was.About);
        string land = LandOf(signs);
        List<Wonder> again = new(), fresh = new(), more = new();
        void May(Wonder w)
        {
            if (asked.Contains(w.id)) return;
            if (w.again) again.Add(w);
            else (about.Contains(w.About) ? more : fresh).Add(w);
        }
        foreach (var w in All)
            if (w.land != null ? w.land == land && w.again == stoodOn : Shows(signs, w.look)) May(w);
        if (land != null && !stoodOn) May(Told(ShoreSigns.Named(land) ?? ShoreSigns.LandOf(null)));
        return again.Count > 0 ? again : fresh.Count > 0 ? fresh : more;
    }

    static bool Shows(IReadOnlyList<ShoreSign> signs, ShoreLook look)
    {
        foreach (var sign in signs)
            if (sign.look == look) return true;
        return false;
    }

    public static string QuestionOf(Ask ask) => ask.archetype == ChartAsk.Kind && Of(ask.wonder) is { } wonder ? wonder.question : ask.words;

    public static string AnswerTo(Ask ask) => ask.archetype == ChartAsk.Kind ? Of(ask.wonder)?.answer : null;
}
