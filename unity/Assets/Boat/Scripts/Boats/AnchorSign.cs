using UnityEngine;

// What an anchor's stone says of itself as it drags (#1697, D2), on every machine alike, read from nothing but where the stone lies: how hard it scrapes just now (the grumble up the line and the post's creak, the line's shiver), and whether it has gone far enough lately that she is coming adrift. A stone that lies still on the bed says nothing, nor does one let go, hauled up or laid somewhere else.
public sealed class AnchorSign
{
    public const float ScrapesFull = 0.4f, DiesIn = 1.5f, Forgets = 30f, AdriftPast = 1f, LaidElsewhere = 5f, Shivers = 0.05f, ShiversEvery = 0.11f, HeardWithin = 60f;

    public float Scrape { get; private set; }
    public float Gone { get; private set; }
    public bool Adrift => Gone > AdriftPast;

    Vector3 lay;
    bool lying;

    public void Step(Vector3 stone, bool onBed, float dt)
    {
        if (dt <= 0f) return;
        float went = 0f;
        if (onBed && lying)
        {
            var by = stone - lay;
            by.y = 0f;
            went = by.magnitude;
            if (went > LaidElsewhere * Mathf.Max(dt, 0.2f)) went = Gone = Scrape = 0f;
        }
        if (!onBed) Gone = 0f;
        lying = onBed;
        lay = stone;
        Scrape = Mathf.Max(Scrape * Mathf.Exp(-dt / DiesIn), Mathf.Clamp01(went / dt / ScrapesFull));
        if (Scrape < 0.01f) Scrape = 0f;
        Gone = Gone * Mathf.Exp(-dt / Forgets) + went;
    }

    public float Shiver(float along, float time) =>
        Scrape * Shivers * Mathf.Sin(along * Mathf.PI) * Mathf.Sin((time / ShiversEvery + along * 1.5f) * 2f * Mathf.PI);
}
