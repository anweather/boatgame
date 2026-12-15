using UnityEngine;

// The poles a hand holds to fend off and to strike (D24, B294): a boat hook and an oar, loose things carried in one hand held out along the look from the hip, lying on the village dock's walk by its head until taken; how far a pole's tip is drawn back from what it presses (Loose.Back) is set by the boats' PolesHeld.
public static class Poles
{
    public const int FirstId = 1010, Places = 2;
    public const float Thick = 0.045f, GripFromButt = 0.35f, Hip = 0.22f, Below = 0.55f, MostUp = 35f, MostDown = 70f, MostBack = 0.4f;

    static readonly Vector3[] placeAt = new Vector3[Places];
    static readonly Quaternion[] placeTurn = new Quaternion[Places];

    public static bool Placed { get; private set; }

    public static LooseKind KindAt(int i) => i == 0 ? LooseKind.Hook : LooseKind.Oar;

    public static HeldPole Of(LooseKind kind) => kind == LooseKind.Oar ? HeldPole.Oar : HeldPole.BoatHook;

    public static void SetPlace(int i, Vector3 at, Quaternion turn)
    {
        placeAt[i] = at;
        placeTurn[i] = turn;
        Placed = true;
    }

    public static void Forget() => Placed = false;

    public static Vector3 PlaceAt(int i) => placeAt[i];

    public static Quaternion PlaceTurn(int i) => placeTurn[i];

    public static Vector3 Along(Quaternion look)
    {
        var e = look.eulerAngles;
        float pitch = Mathf.DeltaAngle(0f, e.x);
        return Quaternion.Euler(Mathf.Clamp(pitch, -MostUp, MostDown), e.y, 0f) * Vector3.forward;
    }

    public static Vector3 Grip(Vector3 eyes, Quaternion look, float side) => eyes + Quaternion.Euler(0f, look.eulerAngles.y, 0f) * new Vector3(side * Hip, -Below, 0.1f);

    public static Vector3 Middle(Vector3 grip, Vector3 along, float length, float back) => grip + along * (length * 0.5f - GripFromButt - back);

    public static Vector3 Tip(Vector3 grip, Vector3 along, float length, float back) => grip + along * (length - GripFromButt - back);
}
