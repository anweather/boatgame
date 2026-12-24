using UnityEngine;

// Somebody who hums two notes and leaves the third free, and what they have of whoever is near (brief 351): how far one's hum still beats against the free place, how much they breathe it to meet one, how long it has stood still, whether it is in; and, for the one who sits before a shut door, how long one has only been there beside them, which is an answer too. Stepped by the caller's seconds.
public class ThirdNoteLeft
{
    public int family, free = 2, sought = 2;
    public bool any, filled, kept;
    public float gives, beat, still, beside, phase, shimmer, own;

    public float Note => ReefSpeaks.Chord(family, sought);

    public void Begins(int whose, int place, bool anyPlace)
    {
        family = whose;
        free = sought = place;
        any = anyPlace;
        filled = kept = false;
        gives = beat = still = beside = shimmer = own = 0f;
    }

    public float Answers(float ratio)
    {
        if (!filled) sought = ThirdNote.Sought(family, free, any, ratio);
        return ThirdNote.Drawn(ratio, Note);
    }

    public bool Step(float dt, float ratio, float loud, float metres, float pace)
    {
        bool heard = ThirdNote.Heard(loud, metres), wasFilled = filled;
        own = heard ? ratio : 0f;
        float to = heard && !filled ? ThirdNote.Gives(ratio, Note) : 0f;
        gives += (to - gives) * (1f - Mathf.Exp(-dt * (to > gives ? 7f : 3f)));
        beat = heard ? ThirdNote.Apart(ratio, Note) : 0f;
        still = heard && beat < ThirdNote.StillUnder ? still + dt : Mathf.Max(0f, still - 2f * dt);
        shimmer = heard ? ThirdNote.ShimmerSeen(beat, ThirdNote.Gives(ratio, Note)) : Mathf.Max(0f, shimmer - 2f * dt);
        phase = Mathf.Repeat(phase + dt * ThirdNote.Shimmer(beat), 1f);
        if (still >= ThirdNote.StillLong) filled = true;
        bool quiet = !heard && loud < 0.05f && metres < ThirdNote.BesideNear && pace < ThirdNote.BesideSlow;
        beside = quiet ? beside + dt : Mathf.Max(0f, beside - 1.5f * dt);
        if (beside >= ThirdNote.BesideLong) kept = true;
        return filled && !wasFilled;
    }
}
