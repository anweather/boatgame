// What a thing is set down on, by what is under the feet there, and the sounds once asked for by a name (coins, a peg, a pole, a door) said in the one rule of things that touch (223, -ears, Touches).
public static class HandStuffs
{
    public static TouchStuff Under(FootOn on) => on switch
    {
        FootOn.Deck or FootOn.Floor or FootOn.Rung => TouchStuff.Oak,
        FootOn.Rock or FootOn.Shingle => TouchStuff.Stone,
        FootOn.Mat or FootOn.Thatch or FootOn.Grass or FootOn.Leaves => TouchStuff.Thatch,
        _ => TouchStuff.Sand,
    };

    public static bool Asked(string name, System.Collections.Generic.List<TouchLaid> into, int count)
    {
        var oak = new TouchBlow(TouchStuff.Oak, 25f);
        switch (name)
        {
            case "Trade: coins":
                Touches.Coins(into, 4 + count % 3, count);
                return true;
            case "Peg: knock":
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 0.5f, true), oak, 1.4f, count);
                return true;
            case "Pole: strike":
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 3f, true), oak, 1.8f, count);
                return true;
            case "Pole: fend":
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 3f, true), oak, 0.7f, count);
                Touches.Rub(into, TouchStuff.Oak, 0.5f, 0.6f, 0.35f, count, 0.05f);
                return true;
            case "Door: planks":
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 14f), oak, 0.8f, count);
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 14f), oak, 0.35f, count + 1, 0.09f);
                into.Add(new TouchLaid(TouchSet.Creak, TouchMixer.Take(TouchSet.Creak, count), 0.02f, 0.3f, 0.8f, 3000f));
                return true;
            case "Door: bar":
                Touches.Rub(into, TouchStuff.Oak, 0.8f, 0.7f, 0.3f, count);
                Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 4f), oak, 1.2f, count, 0.27f);
                return true;
            case "Door: rattle":
                for (int i = 0; i < 3; i++) Touches.Knock(into, new TouchBlow(TouchStuff.Oak, 5f), new TouchBlow(TouchStuff.Oak, 5f), 0.9f - 0.2f * i, count + i, i * (0.09f + 0.03f * TouchMixer.Share(count + i, 601)));
                return true;
            case "Door: mat":
                Touches.Rub(into, TouchStuff.Thatch, 0.8f, 1f, 0.45f, count);
                return true;
            default:
                return false;
        }
    }
}
