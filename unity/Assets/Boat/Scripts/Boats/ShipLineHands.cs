using UnityEngine;

// The ship's crew seen at her lines (B363, the user: "the crew (NPCs, or players who take a place) are seen at the lines"): a hand for each mast stands by it, and when her sail is raised, lowered or trimmed (from her wheel's order, B359, or anyone's) walks to its halyard or its sheet, hauls hand over hand while the line moves and for Lingers after, and walks back. Read only from the sail's own set and sheet, which every machine is sent, so every player sees the same hand at the same line; a player holding that mast's halyard or sheet takes the hand's place, and it is not drawn. On the ship made as a home (atRacks) each stands off the pin rack that is round every mast there, and none goes in through a castle's wall to a sheet. Plain arithmetic in the ship's own frame; ShipLook draws it.
public sealed class ShipLineHands
{
    public const float WalkSpeed = 1.4f, Lingers = 1.2f, Moves = 0.002f, MovesSheet = 0.2f, Reached = 0.05f, HaulPeriod = 1.1f, BySpot = 0.55f, OffTheRack = 1f, RestsAside = 0.75f, SheetAside = 0.9f, SheetAft = 1.2f;

    public enum Doing
    {
        Resting,
        Walking,
        Hauling,
        Trimming,
    }

    public sealed class Hand
    {
        public Vector3 rest, halyard, sheet, at, halyardLine, sheetLine;
        public Vector3 facing = Vector3.forward;
        public Doing doing;
        public float lastSet = float.NaN, lastSheet = float.NaN, haulLeft, trimLeft, haulTime;
        public bool held;
        public bool Shown => !held;
    }

    public readonly Hand[] hands;

    public ShipLineHands(int masts)
    {
        hands = new Hand[masts];
        for (int m = 0; m < masts; m++) hands[m] = new Hand();
    }

    public void Place(int mast, Vector3 halyardLine, Vector3 sheetLine, float deck, bool atRacks = false)
    {
        var h = hands[mast];
        h.halyardLine = halyardLine;
        h.sheetLine = sheetLine;
        h.halyard = Beside(halyardLine, deck, new Vector3(0f, 0f, -1f));
        h.sheet = Beside(sheetLine, deck, new Vector3(-Mathf.Sign(sheetLine.x == 0f ? 1f : sheetLine.x), 0f, 0f));
        h.rest = new Vector3(halyardLine.x + 1.1f, deck, halyardLine.z - 1.2f);
        if (atRacks)
        {
            h.halyard = new Vector3(halyardLine.x, deck, halyardLine.z - OffTheRack);
            h.rest = h.halyard + Vector3.right * RestsAside;
            h.sheet = new Vector3(Mathf.Sign(sheetLine.x) * SheetAside, deck, Mathf.Max(sheetLine.z, halyardLine.z - SheetAft));
        }
        if (float.IsNaN(h.lastSet)) h.at = h.rest;
    }

    static Vector3 Beside(Vector3 line, float deck, Vector3 off) => new Vector3(line.x, deck, line.z) + off * BySpot;

    public void Step(int mast, float set, float sheet, bool held, float dt)
    {
        var h = hands[mast];
        h.held = held;
        if (!float.IsNaN(h.lastSet))
        {
            if (Mathf.Abs(set - h.lastSet) > Moves * Mathf.Max(dt, 1e-3f) * 60f) h.haulLeft = Lingers;
            else if (Mathf.Abs(sheet - h.lastSheet) > MovesSheet * Mathf.Max(dt, 1e-3f) * 60f) h.trimLeft = Lingers;
        }
        h.lastSet = set;
        h.lastSheet = sheet;
        h.haulLeft = Mathf.Max(0f, h.haulLeft - dt);
        h.trimLeft = Mathf.Max(0f, h.trimLeft - dt);
        if (held)
        {
            h.at = h.rest;
            h.doing = Doing.Resting;
            return;
        }
        bool hauling = h.haulLeft > 0f, trimming = !hauling && h.trimLeft > 0f;
        var to = hauling ? h.halyard : trimming ? h.sheet : h.rest;
        var way = to - h.at;
        way.y = 0f;
        float far = way.magnitude;
        if (far > Reached)
        {
            h.at = far <= WalkSpeed * dt ? to : h.at + way / far * (WalkSpeed * dt);
            h.facing = way / far;
            h.doing = Doing.Walking;
            return;
        }
        h.at = to;
        if (hauling || trimming)
        {
            var line = (hauling ? h.halyardLine : h.sheetLine) - h.at;
            line.y = 0f;
            if (line.sqrMagnitude > 1e-4f) h.facing = line.normalized;
            h.doing = hauling ? Doing.Hauling : Doing.Trimming;
            h.haulTime += dt;
        }
        else
        {
            h.facing = Vector3.forward;
            h.doing = Doing.Resting;
        }
    }

    public static float ArmsUp(Hand h) => h.doing is Doing.Hauling or Doing.Trimming ? 0.5f + 0.5f * Mathf.Sin(h.haulTime / HaulPeriod * 2f * Mathf.PI) : 0f;
}
