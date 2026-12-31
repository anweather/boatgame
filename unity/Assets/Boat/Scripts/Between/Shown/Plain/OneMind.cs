// Whether the rule of hands and the world are of one mind about a loose thing (-between-two), asked on the machine that keeps both before any hand is heard: the world may have taken it out of a hand by itself (washed ashore, laid, used), put it into one (bought, pulled, gathered), or be left with it held or in the air when the rule knows of neither.
public static class OneMind
{
    public static bool TakenBack(SharedThing x, LooseState world) => x.Held && world != LooseState.Held || x.flies && world != LooseState.Thrown;

    public static bool Given(SharedThing x, LooseState world) => !x.Held && world == LooseState.Held;

    public static bool LeftInTheAir(SharedThing x, LooseState world) => !x.Held && !x.flies && (world is LooseState.Held or LooseState.Thrown);
}
