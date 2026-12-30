// Why somebody at home wants to know about one island and not another (#1568): a question put by the sign it shows over the sea (ShoreSigns), which only going there answers, and what they say when the chart is held up before them with its shore on it. The sign is one a crew can see for itself on the way. Where it shows none, by what its land is like from afar, each kind of land by one of four people. Two or three short sentences, nothing explained.
public static class WhyThere
{
    static readonly (string question, string answer)[] told =
    {
        ("My brother came home and said: {0}. Nobody believed him. Was he right?", "Then he was right, and we all owe him a supper."),
        ("My mother used to say of that one: {0}. She never went. Go and see it for her.", "Just as she said. I shall go up and tell her."),
        ("Two of us have a bet on that one. I say: {0}. My neighbour says I need my eyes seen to.", "Ha. That is his good knife, then."),
        ("When I was small somebody showed me that one, a long way off: {0}. Is it still so?", "Still so. I thought I had made it up."),
    };

    static (string question, string answer) Told(ShoreSign land) => told[ShoreSigns.NumberOf(land) % told.Length];

    public static string Question(ShoreSign sign) => sign.look switch
    {
        ShoreLook.Smoke => "There is smoke over that one of a morning, and nobody here knows whose.",
        ShoreLook.Cloud => "One cloud sits on that island and never leaves it. What is holding it there?",
        ShoreLook.Dust => "The wind brings brown dust off that one, on to my washing. What is it made of?",
        ShoreLook.Birds => "The birds all go to that one, and none of them will say why. What have they got there?",
        ShoreLook.Plume => "That one smokes, black, day and night. Is it burning down?",
        ShoreLook.Steam => "White steam goes up from that one. Who boils so much water?",
        ShoreLook.Glow => "There is a light over that one, and nobody there to light it. What shines?",
        ShoreLook.Glints => "That one winks at me when the sun is on it. What has it got?",
        ShoreLook.Spouts => "The shore of that one breathes, white, over and over. Is it a beast?",
        _ => Told(sign).question.Replace("{0}", sign.seen),
    };

    public static string Answer(ShoreSign sign) => sign.look switch
    {
        ShoreLook.Smoke => "So somebody has the kettle on. Good. One sleeps better with neighbours.",
        ShoreLook.Cloud => "Only a hill. And here was I, being polite to it for years.",
        ShoreLook.Dust => "Then it is that whole island I have been sweeping up.",
        ShoreLook.Birds => "Young ones. Of course. I should have asked a mother.",
        ShoreLook.Plume => "Still burning, and still there. Then it can wait for us.",
        ShoreLook.Steam => "Out of the ground? Hot? My knees would like a word with it.",
        ShoreLook.Glow => "It shines by itself. I would not have it from anybody else.",
        ShoreLook.Glints => "Stones. And I have been waving back.",
        ShoreLook.Spouts => "The sea in a hole. Do not tell the children, they are so pleased with it.",
        _ => Told(sign).answer,
    };

    public static string QuestionOf(Ask ask) => ask.archetype == ChartAsk.Kind && ask.sign != null && ShoreSigns.Named(ask.sign) is { } sign ? Question(sign) : ask.words;

    public static string AnswerTo(Ask ask) => ask.archetype == ChartAsk.Kind && ask.sign != null && ShoreSigns.Named(ask.sign) is { } sign ? Answer(sign) : null;

    public static bool SameAs(ShoreSign a, ShoreSign b) => a.look == b.look && (a.look != ShoreLook.Land || a.seen == b.seen);
}
