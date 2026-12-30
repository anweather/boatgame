using UnityEngine;

// What lies along the ways over the sea (-sea-on-the-way; SeaLaidNear), drawn as what lies half way is, its rocks bare or with their seals: at most one is made a frame, its seals are drawn from SealsTo, no hand takes anything from it, and a crew that hurries slows before its stone as before land (SeaDangers).
public sealed partial class HalfWayShown
{
    void OnTheWay(SomebodyKnows knows, Vector3 eye, Vector2 here)
    {
        knows.OnTheWay.Look(here);
        bool madeOne = false;
        foreach (var m in knows.OnTheWay.Things)
        {
            float away = World.Distance(here, m.at);
            int key = LaidFrom + m.laid;
            bool known = shown.TryGetValue(key, out var s);
            if (away > (known ? SeaLaidNear.LetGoPast : SeaLaidNear.ShownFrom) || !known && madeOne) continue;
            if (!known)
            {
                shown[key] = s = Laid(m, knows);
                madeOne = true;
            }
            gone.Remove(key);
            Show(s, knows, eye, away);
            if (s.whole != null) SeaDangers.Put(s, new SeaDangers.Danger(SeaDangers.Kind.Rock, Flat(s.root.position), SeaOnTheWay.RockHalf * m.large + RockMargin, double.PositiveInfinity));
        }
    }

    const int LaidFrom = 100;
    const float RockMargin = 5f;

    Shown Laid(ThingMet m, SomebodyKnows knows)
    {
        var s = new Shown { of = m, own = LaidLook.OwnOf(m.laid), root = new GameObject("On the way: " + HalfWay.Things[m.thing]).transform };
        s.root.SetParent(transform, false);
        s.root.localScale = Vector3.one * m.large;
        var made = knows.OnTheWay.ShapesOf(m);
        if (made.whole != null) s.whole = KitDrawn.Draw(s.root, "The whole", made.whole, true);
        for (int k = 0; made.down != null && k < SealsAt.Count; k++)
        {
            s.down[k] = KitDrawn.Draw(s.root, "A seal lying", made.down[k], false);
            s.up[k] = KitDrawn.Draw(s.root, "A seal looking", made.up[k], false);
        }
        return s;
    }
}
