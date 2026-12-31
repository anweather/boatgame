// What home's boatwright says who sails along to choose the resin they asked the board for (-somebody-comes; PassengerWords): of wood, seams and boats as of people with something the matter, dry and kind, and of everything else by the hand's breadth. Two short sentences or so; nothing of how the game is played.
public static class PassengerWordsOfTheWright
{
    public delegate void Adds(int who, PassengerSays when, params string[] words);

    const int Wright = PassengerWords.Wright;

    public static void Say(Adds add)
    {
        Ashore(add);
        AtSea(add);
        OfTheTwo(add);
    }

    static void Ashore(Adds add)
    {
        add(Wright, PassengerSays.AsksOnce, "No hurry. I look at your lashings while you think.");
        add(Wright, PassengerSays.WasLeft, "I was fetched, that other time. I had looked at every tree by then.");
        add(Wright, PassengerSays.WrongShore, "Nothing here bleeds. I stay with her and look at her seams.");
        add(Wright, PassengerSays.Lands, "Leave her on the sand, it is good for her back. I shall not be long.");
        add(Wright, PassengerSays.TooSteep, "That is not a shore, that is a side. I wait for one with a door in it.");
        add(Wright, PassengerSays.TooFar, "I float badly, I am mostly bone. A little nearer.");
        add(Wright, PassengerSays.GrownShut, "They stand like planks, and I have brought no saw. I wait.");
        add(Wright, PassengerSays.NoWayToHer, "I cannot get to her from here. Bring her about?");
        add(Wright, PassengerSays.SheDrifts, "Nobody made her fast. Catch her first, I will be up at the slip.");
        add(Wright, PassengerSays.CanoeComes, "They bring the canoe out. I made her, she will know me.");
        add(Wright, PassengerSays.Waits, "I have mine. Take your time, I am talking to her.");
        add(Wright, PassengerSays.CallsAfter, "She is leaving! One of us is still ashore, and it is me!");
        add(Wright, PassengerSays.LandsAgain, "Home. She came in like somebody who has eaten well.");
        add(Wright, PassengerSays.NotToday, "Then not today. The seams have waited longer.");
        add(Wright, PassengerSays.InTheMorning, "In the morning. One should not choose anything by lamplight.", "Not now, wood lies at night. In the morning.");
        add(Wright, PassengerSays.Agreed, "Good. I bring my own knife.");
        add(Wright, PassengerSays.Morning, "She is dry underneath, I looked. We can go.", "I have been here since it was grey. She creaked, and I answered.");
        add(Wright, PassengerSays.MetGlad, "You stink of tree. So it went well.", "Do not touch the door with those hands.");
        add(Wright, PassengerSays.MetNot, "Empty hands? Sit. The boats can have a day off.");
    }

    static void AtSea(Adds add)
    {
        add(Wright, PassengerSays.Boards, "Who lashed this? No, it is good. I only want to know who.", "I sit on this log. It is the oldest, and it will not be offended.");
        add(Wright, PassengerSays.Rock, "I have mended three who met that kind. It is always the same side.", "A rock. Two hands of water over the foot of it, and it looks so friendly.", "There is one. It has never once moved over for anybody.");
        add(Wright, PassengerSays.Seals, "Look at the lines of that. Nobody shaped it, and it has no seam.", "There, on the stone. I would like to know who does their caulking.");
        add(Wright, PassengerSays.Gulls, "Birds, all in a heap. They are built well and behave badly.", "See them turn? I could never get that out of wood.");
        add(Wright, PassengerSays.Mast, "That was good pine. Somebody forgot to be afraid of the wind.", "A mast with no boat to it. I would have scarfed it lower.");
        add(Wright, PassengerSays.Isle, "Land. There are trees on it, I can tell by how it sits.", "Over there, an island. It rides deep at one end.");
        add(Wright, PassengerSays.Sail, "A sail. She carries her head a little low, that one.", "Somebody's boat. She has been mended, and by somebody in a hurry.");
        add(Wright, PassengerSays.Whale, "I take my hat off. That is how one is built for it.", "Do you see the back of her? Not one plank in it.");
        add(Wright, PassengerSays.Shore, "There. I can smell it from here, or I want to.", "That is where they stand. Tall, and all of them leaking.");
        add(Wright, PassengerSays.ShoreAgain, "Our beach. There are two boats on it who missed me.");
        add(Wright, PassengerSays.Rain, "Rain is good for her. It is only bad for us.", "Let it come down. Wood likes to be wet, or else dry, and hates it in between.");
        add(Wright, PassengerSays.Night, "Listen. That is the third log, it talks in its sleep.", "At night one hears where she is loose. Nowhere, much.", "By this hour I have usually hit my thumb.");
        add(Wright, PassengerSays.Swell, "I make them. I never said I could sit in them.", "It is a hand's breadth up and two down. Do not tell me when.");
        add(Wright, PassengerSays.Beside, "Yes, sit there. A joint wants two sides.", "Good. Lean on me, I am seasoned.");
        add(Wright, PassengerSays.Fell, "Overboard! No, I have her, I have the log, I know this log!");
        add(Wright, PassengerSays.Hauled, "Thank you. Now I have seen her from below, and there is weed on her.", "You lift with your back. It worked, but do not make a habit of it.");
        add(Wright, PassengerSays.Climbed, "She let me up. One is good to them, and they remember.");
        add(Wright, PassengerSays.Over, "She has turned over! Hold on to her, she does not mean it!");
        add(Wright, PassengerSays.Righted, "There. Nothing broken. I would have heard it.");
        add(Wright, PassengerSays.Own, "I have built eleven boats, and I can swim to none of them.", "A boat is a basket that somebody has talked into it.", "My first one sank at the beach. In front of everybody, and slowly.", "One hears a rotten plank before one sees it. The same with people.", "This log was a tree on the windward side. It leans a little, still.", "They ask me how long a boat lasts. As long as somebody looks at her.");
    }

    static void OfTheTwo(Adds add)
    {
        add(Wright, PassengerSays.Other, "Your friend sits in the middle without being told. That is worth a good deal in a boat.", "Your friend looks at the knots when nobody is looking. I saw it.");
        add(Wright, PassengerSays.OtherRowed, "Your friend rows with the whole back. That oar will outlive us.", "Did you see your friend pull? She liked that, I felt it in the logs.");
        add(Wright, PassengerSays.OtherSteered, "Your friend does not fight the rudder. Most people fight it.", "Your friend lets her go her own way a little, and then not. That is how it is done.");
        add(Wright, PassengerSays.OtherSwam, "Your friend has been under her. I hope the greeting was friendly.");
        add(Wright, PassengerSays.OtherSat, "Your friend sits as if pegged. I could learn from that joint.", "Your friend has not moved. I looked for the nail.");
    }
}
