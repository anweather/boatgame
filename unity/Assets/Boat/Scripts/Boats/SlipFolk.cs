using System.Collections.Generic;
using UnityEngine;

// Who is at work round the crew's ship on her slip and at what (-ship-on-the-slip, #1655), by how far she is built and the hour: each a trade, a place in her frame, the way they face and what their hands do. By day only; at the end of the day they go home and the wright alone stays by the bench a while. While her props are knocked out two go down her sides, a pair at a time, and stand clear when she moves. Plain places, for the game's people or the bench's to stand in; nobody stands in her timber, off a board or in another's place.
public enum SlipDeed { Stand, Work, Carry, Reach, Sit, Give, Wave }

public readonly struct SlipHand
{
    public readonly string trade;
    public readonly Vector3 at;
    public readonly float facing;
    public readonly SlipDeed deed;

    public SlipHand(string trade, Vector3 at, float facing, SlipDeed deed)
    {
        this.trade = trade;
        this.at = at;
        this.facing = facing;
        this.deed = deed;
    }
}

public static class SlipFolk
{
    public const float From = 6.5f, To = 18.5f, WrightTo = 20.5f;
    public const string Wright = "shipwright", Sawyer = "sawyer", Caulker = "caulker", Steamer = "steam box's keeper", Loftsman = "loftsman", Rigger = "rigger", Painter = "painter", Hand = "hand";
    const float G = SlipYard.G;

    public static readonly Vector3 WrightAt = new(SlipYard.Bench.x, G, SlipYard.Bench.z - 0.72f);

    static float Out(float z, float t = 0.4f) => SlipYard.SideOf(z) + SlipYard.StagingWide * t;

    public static List<SlipHand> Of(ShipDress d, float hour)
    {
        var all = new List<SlipHand>();
        if (hour >= From && hour < WrightTo) all.Add(new SlipHand(Wright, WrightAt, 0f, SlipDeed.Stand));
        if (hour < From || hour >= To) return all;
        void At(string trade, float x, float y, float z, float facing, SlipDeed deed) => all.Add(new SlipHand(trade, new Vector3(x, y, z), facing, deed));
        void Staged(string trade, float side, float y, float z, SlipDeed deed) => At(trade, side * Out(z, 0.3f), y, z, side < 0f ? 90f : -90f, deed);
        bool lower = d.stage >= ShipStage.Ribs || d.done > 2;
        At(Steamer, SlipYard.Steam.x - 1.2f, G, SlipYard.Steam.z + 2.4f, 90f, SlipDeed.Work);
        if (d.unlaid)
        {
            At(Loftsman, SlipYard.Loft.x - 1f, G + 0.15f, SlipYard.Loft.z + 0.9f, 160f, SlipDeed.Work);
            return all;
        }
        switch (d.stage)
        {
            case ShipStage.Keel:
                At(Loftsman, SlipYard.Loft.x - 1f, G + 0.15f, SlipYard.Loft.z + 0.9f, 160f, SlipDeed.Work);
                At(Sawyer, 1.3f, G, 5.4f, -90f, SlipDeed.Work);
                At(Sawyer, -1.5f, G, -5.6f, 90f, SlipDeed.Work);
                At(Hand, 3.6f, G, -1.5f, 0f, SlipDeed.Carry);
                break;
            case ShipStage.Ribs:
                At(Loftsman, SlipYard.Loft.x + 1.6f, G + 0.15f, SlipYard.Loft.z - 0.4f, -150f, SlipDeed.Work);
                Staged(Hand, -1f, SlipYard.Lower, 4.9f, SlipDeed.Work);
                Staged(Hand, -1f, SlipYard.Lower, -4.6f, SlipDeed.Work);
                Staged(Hand, 1f, SlipYard.Upper, 1.6f, SlipDeed.Reach);
                At(Sawyer, 0.1f, SlipShip.WalkHigh, 5.4f, 200f, SlipDeed.Work);
                break;
            case ShipStage.Planks:
                Staged(Caulker, -1f, SlipYard.Lower, -2.6f, SlipDeed.Work);
                Staged(Caulker, -1f, SlipYard.Lower, 6.6f, SlipDeed.Work);
                Staged(Caulker, 1f, SlipYard.Upper, 3.4f, SlipDeed.Work);
                At(Hand, SlipYard.Kettle.x - 0.75f, G, SlipYard.Kettle.z + 0.3f, 110f, SlipDeed.Work);
                break;
            case ShipStage.DeckAndMasts:
                At(Rigger, SlipYard.LegsOut - 0.75f, G, SlipYard.CraneAt(d) - 0.15f, 90f, SlipDeed.Work);
                At(Hand, -1.2f, ShipPlan.MainDeck, 1.9f, 60f, SlipDeed.Stand);
                At(Hand, 1.2f, ShipPlan.MainDeck, -2f, 150f, SlipDeed.Work);
                if (d.done >= 4) Staged(Painter, -1f, SlipYard.Upper, -3.4f, SlipDeed.Work);
                if (d.done >= 4) Staged(Painter, 1f, SlipYard.Lower, 5.5f, SlipDeed.Work);
                break;
            default:
                At(Painter, -1.1f, ShipPlan.MainDeck, 4f, 0f, SlipDeed.Stand);
                At(Hand, -4.9f, G, 11.6f, 160f, SlipDeed.Stand);
                At(Hand, 4.9f, G, 11.2f, 200f, SlipDeed.Stand);
                break;
        }
        if (!lower) return all;
        if (d.stage is ShipStage.Ribs or ShipStage.Planks) At(Hand, 4.75f, G, -9.4f, 0f, SlipDeed.Carry);
        return all;
    }

    public static List<SlipHand> Launching(float t)
    {
        var all = new List<SlipHand> { new(Wright, new Vector3(-0.9f, SlipYard.G, 14.9f), 175f, t < SlipLaunch.Loosed - 1.2f ? SlipDeed.Stand : t < SlipLaunch.Loosed + 0.4f ? SlipDeed.Work : SlipDeed.Wave) };
        for (int side = 0; side < 2; side++)
        {
            float u = Mathf.Clamp((t - SlipLaunch.FirstProp + 0.4f) / SlipLaunch.PropEvery, 0f, SlipLaunch.Props / 2 - 1f);
            int now = Mathf.Min(SlipLaunch.Props / 2 - 1, (int)u);
            float z = Mathf.Lerp(-9.9f, 9.9f, Mathf.Min(1f, (now + Mathf.Clamp01((u - now) * 3f - 2f)) / (SlipLaunch.Props / 2 - 1f)));
            float after = Mathf.Clamp01((t - SlipLaunch.KnockedAt(SlipLaunch.Props - 1) - 1f) / 2.2f), s = side == 0 ? -1f : 1f;
            var foot = SlipYard.PropLine(2 * now + side).foot;
            var at = Vector3.Lerp(new Vector3(foot.x + s * 0.15f, SlipYard.G, z - 0.95f), new Vector3(s * 3.4f, SlipYard.G, 14.2f), after);
            bool gone = after >= 1f;
            all.Add(new SlipHand(Hand, at, gone ? 180f : after > 0f ? 0f : 0f, gone ? t > SlipLaunch.Loosed + 6f ? SlipDeed.Wave : SlipDeed.Stand : after > 0f ? SlipDeed.Stand : SlipDeed.Work));
        }
        return all;
    }
}
