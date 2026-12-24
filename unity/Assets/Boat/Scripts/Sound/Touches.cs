using System.Collections.Generic;
using UnityEngine;

// One rule for two things that touch (223, -ears), with a small table of stuffs and no file a thing: both sound, each by its own stuff's real knocks, louder the harder the blow (the square of the speed and the lighter one's weight), deeper the heavier it is, duller the softer of the two and the slower they meet, shorter for what a hand holds; sliding is the stuffs' real rubbing, as loud and as bright as it is fast. Then the few things hands do, said in that rule: take hold, let go, a rope run and hauled, a knot, a lid, coins, a knife, a torch, a fire poked, an oar taken from its place.
public enum TouchStuff { Oak, Bamboo, Clay, Stone, Shell, Iron, Cloth, Thatch, Flesh, Rope, Basket, Coin, Sand }

public readonly struct TouchBlow
{
    public readonly TouchStuff stuff;
    public readonly float kilos;
    public readonly bool held;

    public TouchBlow(TouchStuff stuff, float kilos, bool held = false)
    {
        this.stuff = stuff;
        this.kilos = kilos;
        this.held = held;
    }
}

public static class Touches
{
    readonly struct Kind
    {
        public readonly TouchSet knock, rub;
        public readonly float cut, loud, kilos, held;

        public Kind(TouchSet knock, TouchSet rub, float cut, float loud, float kilos, float held)
        {
            this.knock = knock;
            this.rub = rub;
            this.cut = cut;
            this.loud = loud;
            this.kilos = kilos;
            this.held = held;
        }
    }

    static readonly Kind[] kinds =
    {
        new(TouchSet.Oak, TouchSet.WoodRub, 6000f, 1f, 3f, 0.13f),
        new(TouchSet.Bamboo, TouchSet.WoodRub, 7000f, 0.9f, 1f, 0.12f),
        new(TouchSet.Clay, TouchSet.StoneRub, 9000f, 0.8f, 1.5f, 0.12f),
        new(TouchSet.Stone, TouchSet.StoneRub, 10000f, 1f, 1f, 0.1f),
        new(TouchSet.Shell, TouchSet.StoneRub, 10000f, 0.55f, 0.1f, 0.08f),
        new(TouchSet.Iron, TouchSet.StoneRub, 10000f, 0.9f, 2f, 0.14f),
        new(TouchSet.Cloth, TouchSet.ClothRub, 1400f, 0.35f, 1f, 0.2f),
        new(TouchSet.Straw, TouchSet.Straw, 3500f, 0.4f, 2f, 0.2f),
        new(TouchSet.Flesh, TouchSet.ClothRub, 1600f, 0.45f, 1f, 0.12f),
        new(TouchSet.Cloth, TouchSet.RopeRub, 2600f, 0.45f, 1f, 0.15f),
        new(TouchSet.Basket, TouchSet.Basket, 9000f, 1.3f, 1f, 0.4f),
        new(TouchSet.Coin, TouchSet.Coin, 11000f, 0.5f, 0.01f, 0.1f),
        new(TouchSet.Sand, TouchSet.SandRub, 1800f, 0.5f, 5f, 0.3f),
    };

    public const float PlainBlow = 0.5f, UnderShare = 0.5f, Softest = 0.03f, Loudest = 1.6f;

    public static float Heavier(float a, float b) => a * b / Mathf.Max(a + b, 1e-4f);

    public static float Loud(float kilos, float speed) => Mathf.Clamp(Mathf.Pow(0.5f * kilos * speed * speed / PlainBlow, 0.38f), 0f, Loudest);

    public static float Pitch(TouchStuff stuff, float kilos) => Mathf.Clamp(Mathf.Pow(kinds[(int)stuff].kilos / Mathf.Max(kilos, 1e-3f), 0.16f), 0.62f, 1.5f);

    public static float Cut(TouchStuff a, TouchStuff b, float speed)
    {
        float softer = Mathf.Min(kinds[(int)a].cut, kinds[(int)b].cut);
        return Mathf.Clamp(softer * Mathf.Pow(Mathf.Max(speed, 0.05f), 0.3f), 350f, 10500f);
    }

    public static void Knock(List<TouchLaid> into, TouchBlow a, TouchBlow b, float speed, int count, float at = 0f, float loud = 1f)
    {
        float hit = Loud(Heavier(a.kilos, b.kilos), speed) * loud;
        if (hit < Softest) return;
        float cut = Cut(a.stuff, b.stuff, speed);
        One(into, a, hit * (a.kilos > 4f * b.kilos ? UnderShare : 1f), cut, count, at);
        if (b.stuff == a.stuff && Mathf.Abs(a.kilos - b.kilos) < 0.2f * a.kilos) return;
        One(into, b, hit * (b.kilos > 4f * a.kilos ? UnderShare : 1f), cut, count + 31, at + 0.002f);
    }

    static void One(List<TouchLaid> into, TouchBlow x, float hit, float cut, int count, float at)
    {
        var kind = kinds[(int)x.stuff];
        float pitch = Pitch(x.stuff, x.kilos) * (1f + 0.05f * TouchMixer.Jig(count, 11 + (int)x.stuff));
        into.Add(new TouchLaid(kind.knock, TouchMixer.Take(kind.knock, count), at, hit * kind.loud * (1f + 0.15f * TouchMixer.Jig(count, 41)), pitch, cut, FootPart.Whole, x.held ? kind.held : 0f));
    }

    public static void Rub(List<TouchLaid> into, TouchStuff stuff, float speed, float press, float seconds, int count, float at = 0f)
    {
        var kind = kinds[(int)stuff];
        float loud = kind.loud * Mathf.Clamp(press, 0f, 2f) * Mathf.Clamp01(Mathf.Sqrt(speed)), pitch = Mathf.Clamp(0.8f + 0.25f * speed, 0.7f, 1.35f);
        if (loud < Softest) return;
        float till = at + seconds;
        for (int k = 0; at < till && k < 12; k++)
        {
            var l = new TouchLaid(kind.rub, TouchMixer.Take(kind.rub, count + k), at, loud * (1f + 0.2f * TouchMixer.Jig(count + k, 43)), pitch * (1f + 0.06f * TouchMixer.Jig(count + k, 47)), kind.cut * (0.6f + 0.6f * Mathf.Clamp01(speed)), FootPart.Whole, till - at);
            into.Add(l);
            at += Mathf.Max(0.05f, 0.7f * TouchMixer.Lasts(l));
        }
    }

    public const float HandKilos = 0.4f, HandSpeed = 0.7f;

    static readonly TouchBlow hand = new(TouchStuff.Flesh, HandKilos, true);

    static bool Gives(TouchStuff stuff) => stuff is TouchStuff.Basket or TouchStuff.Thatch or TouchStuff.Cloth or TouchStuff.Rope;

    public static void TakeHold(List<TouchLaid> into, TouchStuff stuff, float kilos, float speed, int count)
    {
        speed = Mathf.Clamp(speed, 0.3f, 2f);
        bool gives = Gives(stuff);
        Knock(into, hand, gives ? hand : new TouchBlow(stuff, Mathf.Min(kilos, 6f), true), speed, count, 0f, gives ? 0.4f : 1f);
        Rub(into, stuff, (gives ? 0.9f : 0.4f) * speed, gives ? 0.8f : 0.3f, gives ? 0.4f : 0.12f, count, 0.03f);
        if (kilos > 0.3f) Rub(into, TouchStuff.Cloth, 0.3f, 0.35f, 0.25f, count, 0.08f);
    }

    public static void LetGo(List<TouchLaid> into, TouchStuff stuff, int count) => Rub(into, stuff == TouchStuff.Rope ? TouchStuff.Rope : TouchStuff.Flesh, 0.35f, 0.4f, 0.14f, count);

    public static void SetDown(List<TouchLaid> into, TouchStuff stuff, float kilos, TouchStuff on, float speed, int count)
    {
        var thing = new TouchBlow(stuff, kilos);
        var under = new TouchBlow(on, 40f);
        if (Gives(stuff))
        {
            Knock(into, thing, under, 0.6f * speed, count, 0f, 0.4f);
            Rub(into, stuff, Mathf.Clamp(speed, 0.6f, 1.5f), 1f, 0.45f, count, 0.01f);
            return;
        }
        Knock(into, thing, under, speed, count);
        float rocks = 0.05f + 0.05f * TouchMixer.Share(count, 53);
        Knock(into, thing, under, 0.45f * speed, count + 1, rocks);
        Knock(into, thing, under, 0.22f * speed, count + 2, rocks * 1.7f);
    }

    public static void RopeRuns(List<TouchLaid> into, float speed, float seconds, int count) => Rub(into, TouchStuff.Rope, speed, 0.9f, seconds, count);

    public const float HaulEach = 0.85f;

    public static void Hauled(List<TouchLaid> into, float pull, int count)
    {
        Knock(into, hand, new TouchBlow(TouchStuff.Rope, 1f, true), 0.6f + 0.3f * pull, count, 0f, 0.6f);
        Rub(into, TouchStuff.Rope, 0.6f + 0.6f * pull, 1.9f, 0.5f, count, 0.09f + 0.03f * TouchMixer.Jig(count, 59));
        Rub(into, TouchStuff.Cloth, 0.4f, 0.5f, 0.35f, count, 0.05f);
        Knock(into, hand, new TouchBlow(TouchStuff.Rope, 1f, true), 0.6f, count + 1, 0.6f + 0.05f * TouchMixer.Jig(count, 61), 0.5f);
    }

    public static void Knotted(List<TouchLaid> into, int count)
    {
        Rub(into, TouchStuff.Rope, 0.4f, 0.6f, 0.3f, count);
        Rub(into, TouchStuff.Rope, 0.8f, 0.9f, 0.22f, count + 3, 0.42f);
        Rub(into, TouchStuff.Rope, 1.1f, 1.2f, 0.16f, count + 5, 0.72f);
        Knock(into, new TouchBlow(TouchStuff.Rope, 1.5f, true), hand, 1.2f, count, 0.86f);
    }

    public static void Lidded(List<TouchLaid> into, TouchStuff stuff, int count)
    {
        var lid = new TouchBlow(stuff, 0.6f, true);
        Knock(into, lid, new TouchBlow(stuff, 3f), 0.7f, count);
        Rub(into, stuff, 0.4f, 0.35f, 0.18f, count, 0.06f);
        Knock(into, lid, new TouchBlow(stuff, 3f), 0.45f, count + 1, 0.27f + 0.05f * TouchMixer.Jig(count, 67));
    }

    public static void Coins(List<TouchLaid> into, int coins, int count)
    {
        int heard = Mathf.Clamp(coins, 1, 7);
        Knock(into, hand, new TouchBlow(TouchStuff.Cloth, 0.3f, true), 0.6f, count, 0f, 0.7f);
        float at = 0.015f;
        for (int i = 0; i < heard; i++)
        {
            int k = count + i;
            into.Add(new TouchLaid(TouchSet.Coin, TouchMixer.Take(TouchSet.Coin, k), at, 0.85f * (0.5f + 0.5f * TouchMixer.Share(k, 71)) * Mathf.Pow(0.86f, i), 0.92f + 0.14f * TouchMixer.Share(k, 73)));
            at += 0.05f + 0.14f * TouchMixer.Share(k, 79);
        }
    }

    public static void Carved(List<TouchLaid> into, int count)
    {
        into.Add(new TouchLaid(TouchSet.Knife, TouchMixer.Take(TouchSet.Knife, count), 0f, 0.55f * (1f + 0.25f * TouchMixer.Jig(count, 83)), 1f + 0.08f * TouchMixer.Jig(count, 89), 8000f));
        if (count % 3 == 1) Knock(into, new TouchBlow(TouchStuff.Oak, 0.05f), new TouchBlow(TouchStuff.Oak, 0.05f), 0.8f, count, 0.4f, 0.5f);
    }

    public static void TorchLit(List<TouchLaid> into, int count)
    {
        into.Add(new TouchLaid(TouchSet.Kindle, TouchMixer.Take(TouchSet.Kindle, count), 0f, 1f, 0.9f));
        Crackles(into, 3, 0.7f, 1.1f, count);
    }

    public static void Poked(List<TouchLaid> into, int count)
    {
        Knock(into, new TouchBlow(TouchStuff.Oak, 0.5f, true), new TouchBlow(TouchStuff.Oak, 3f), 0.4f, count, 0f, 0.35f);
        Crackles(into, 18, 0.05f, 1.4f, count);
    }

    static void Crackles(List<TouchLaid> into, int many, float from, float within, int count)
    {
        for (int i = 0; i < many; i++)
        {
            int k = count * 13 + i;
            float when = TouchMixer.Share(k, 97);
            into.Add(new TouchLaid(TouchSet.Ember, TouchMixer.Take(TouchSet.Ember, k), from + within * when * when, 0.9f * (0.2f + 0.8f * TouchMixer.Share(k, 101) * TouchMixer.Share(k, 105)), 0.85f + 0.35f * TouchMixer.Share(k, 103)));
        }
    }

    public static void OarTaken(List<TouchLaid> into, int count)
    {
        var oar = new TouchBlow(TouchStuff.Oak, 3.5f, true);
        Knock(into, hand, oar, 0.8f, count);
        Rub(into, TouchStuff.Oak, 0.5f, 0.6f, 0.35f, count, 0.1f);
        Knock(into, new TouchBlow(TouchStuff.Oak, 3.5f), new TouchBlow(TouchStuff.Oak, 30f), 0.7f, count + 1, 0.42f);
    }
}
