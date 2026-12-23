using UnityEngine;

// A boat's strikes and slams as the machines sharing her count them (B520, out of NetBoat): the one that runs her counts each new strike and hard slam into her keepings (Ran, Into), a copy hears one when the count it is sent moves on (Heard), and a boat that changes machines begins from the count she had and the last strike that machine already knows (Begin), so an old knock is never counted again (#1577). Plain C#, built in the core.
public sealed class BoatKnocks
{
    public const float SlamSentOver = 0.8f, SlamSentEvery = 0.35f;

    float struckSent = -100f, slamSentAt = -100f;
    ushort strikes, slams, heardStrikes, heardSlams;
    float struckBy, slamBy;

    public void Begin(BoatKeepings kept, float struckAt, float now)
    {
        strikes = heardStrikes = kept.strikes;
        slams = heardSlams = kept.slams;
        struckBy = kept.struckBy;
        slamBy = kept.slam;
        struckSent = struckAt;
        slamSentAt = now;
    }

    public void Ran(float struckAt, float struckBy, float slam, float now)
    {
        if (struckAt > struckSent)
        {
            struckSent = struckAt;
            strikes++;
            this.struckBy = struckBy;
        }
        if (slam > SlamSentOver && now - slamSentAt > SlamSentEvery)
        {
            slamSentAt = now;
            slams++;
            slamBy = slam;
        }
    }

    public BoatKeepings Into(BoatKeepings kept)
    {
        kept.strikes = strikes;
        kept.slams = slams;
        kept.struckBy = struckBy;
        kept.slam = slamBy;
        return kept;
    }

    public (bool struck, bool slammed) Heard(BoatKeepings kept)
    {
        var news = (kept.strikes != heardStrikes, kept.slams != heardSlams);
        heardStrikes = kept.strikes;
        heardSlams = kept.slams;
        return news;
    }
}
