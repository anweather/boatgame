using UnityEngine;

// Where a thing in the hand is, from its carrier's eyes: as everybody else sees it carried (low at the side, a log across the chest), and as the carrier sees it, high and far enough forward that its near end, its roll and the hand on it stand in the picture when the eyes are level (453: "I can't see that I'm carrying a mat"). A log stays low in both, as the user likes it, and a pole held out already reaches into sight (Poles). A thing just taken comes from where it lay (Comes).
public static class CarriedInSight
{
    public const float ComesIn = 0.35f;

    public static readonly Vector3 Torch = new(0.28f, -0.62f, -0.05f), One = new(0.26f, -0.64f, -0.1f), Lamp = new(0.3f, -0.66f, 0.3f), LidLamp = new(0.28f, -0.34f, 0.42f);

    public readonly struct Place
    {
        public readonly Vector3 at, turn;

        public Place(float aside, float up, float ahead, float pitch, float inward) => (at, turn) = (new Vector3(aside, up, ahead), new Vector3(pitch, inward, 0f));

        public (Vector3 at, Quaternion turn) From(Vector3 eyes, float yaw, int hand)
        {
            float side = Side(hand);
            var upright = Quaternion.Euler(0f, yaw, 0f);
            return (eyes + upright * new Vector3(at.x * side, at.y, at.z), upright * Quaternion.Euler(turn.x, turn.y * side, 0f));
        }
    }

    public static float Side(int hand) => hand == 0 ? -1f : 1f;

    public static Place ForOthers(LooseKind kind) => kind switch
    {
        LooseKind.Torch => new Place(Torch.x, Torch.y, Torch.z, -35f, 8f),
        LooseKind.Mould or LooseKind.Bucket or LooseKind.Basket => new Place(One.x, One.y, One.z, 0f, 6f),
        LooseKind.Lamp => new Place(Lamp.x, Lamp.y, Lamp.z, 0f, 0f),
        LooseKind.LidLamp => new Place(LidLamp.x, LidLamp.y, LidLamp.z, 0f, 0f),
        LooseKind.MarkPole => new Place(0.34f, 0.45f, 0.4f, -90f, 0f),
        LooseKind.MarkStone => new Place(0.24f, -0.56f, 0.34f, 0f, 0f),
        _ => new Place(One.x, One.y, One.z, -20f, 6f),
    };

    public static Place ForOneself(LooseKind kind) => kind switch
    {
        LooseKind.Torch => new Place(0.34f, -0.36f, 0.52f, -62f, -6f),
        LooseKind.Mould or LooseKind.Bucket or LooseKind.Basket => new Place(0.24f, -0.3f, 0.56f, 0f, -8f),
        LooseKind.Lamp => new Place(0.32f, -0.4f, 0.56f, 0f, 0f),
        LooseKind.LidLamp => new Place(LidLamp.x, LidLamp.y, LidLamp.z, 0f, 0f),
        LooseKind.Hat => new Place(0.26f, -0.3f, 0.52f, -18f, -10f),
        LooseKind.ShoreStone => new Place(0.2f, -0.22f, 0.46f, -10f, -30f),
        > LooseKind.ShoreStone and <= LooseKind.IceTusk => new Place(0.2f, -0.2f, 0.44f, -24f, -36f),
        LooseKind.MarkPole => new Place(0.36f, 0.45f, 0.62f, -90f, 0f),
        LooseKind.MarkStone => new Place(0.26f, -0.58f, 0.62f, 0f, 0f),
        LooseKind.Coconut or LooseKind.Resin or LooseKind.Egg => new Place(0.2f, -0.22f, 0.5f, -10f, -10f),
        LooseKind.Fish => new Place(0.24f, -0.24f, 0.52f, -14f, -50f),
        LooseKind.RaftMat => new Place(0.27f, -0.32f, 0.52f, -14f, -38f),
        LooseKind.GuestsBundle => new Place(0.22f, -0.46f, 0.66f, 0f, -12f),
        LooseKind.Flax => new Place(0.29f, -0.34f, 0.5f, -14f, -30f),
        LooseKind.OldSail or LooseKind.WovenSail => new Place(0.32f, -0.42f, 0.5f, -12f, -22f),
        _ => new Place(0.3f, -0.38f, 0.5f, -12f, -28f),
    };

    public static readonly Vector3 MastAcross = new(0f, -0.36f, 0.62f);

    public static Vector3 ReachesFrom(LooseKind kind, Vector3 eyes, Quaternion body, int hand) => eyes + body * (kind == LooseKind.Torch ? new Vector3(Side(hand) * 0.42f, -0.3f, 0.54f) : new Vector3(Side(hand) * 0.34f, -0.16f, 0.62f));

    public static (Vector3 at, Quaternion turn) Comes(Vector3 lay, Quaternion lain, Vector3 at, Quaternion turn, float since)
    {
        float s = Mathf.SmoothStep(0f, 1f, since / ComesIn);
        return s >= 1f ? (at, turn) : (Vector3.Lerp(lay, at, s), Quaternion.Slerp(lain, turn, s));
    }
}
