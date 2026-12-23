// A person's 53 bones by Unity's Humanoid names, each after its parent, which bone each hangs on, and the six groups a move may own: the hips, the legs, the trunk, the head and each arm to its fingertips.
public enum LimbGroup { Hips, Legs, Trunk, Head, LeftArm, RightArm }

public static class PersonBones
{
    public static readonly string[] Names =
    {
        "Root", "Hips", "LeftUpperLeg", "LeftLowerLeg", "LeftFoot", "LeftToes", "RightUpperLeg", "RightLowerLeg", "RightFoot", "RightToes",
        "Spine", "Chest", "UpperChest", "LeftShoulder", "RightShoulder", "LeftUpperArm", "LeftLowerArm", "LeftHand", "RightUpperArm", "RightLowerArm", "RightHand", "Neck", "Head",
        "LeftIndexProximal", "RightIndexProximal", "LeftIndexIntermediate", "RightIndexIntermediate", "LeftIndexDistal", "RightIndexDistal",
        "LeftMiddleProximal", "RightMiddleProximal", "LeftMiddleIntermediate", "RightMiddleIntermediate", "LeftMiddleDistal", "RightMiddleDistal",
        "LeftLittleProximal", "RightLittleProximal", "LeftLittleIntermediate", "RightLittleIntermediate", "LeftLittleDistal", "RightLittleDistal",
        "LeftRingProximal", "RightRingProximal", "LeftRingIntermediate", "RightRingIntermediate", "LeftRingDistal", "RightRingDistal",
        "LeftThumbProximal", "RightThumbProximal", "LeftThumbIntermediate", "RightThumbIntermediate", "LeftThumbDistal", "RightThumbDistal",
    };

    public const int Root = 0, Hips = 1, Spine = 10, Chest = 11, UpperChest = 12, Neck = 21, Head = 22, FirstFinger = 23, Count = 53;

    static readonly int[] shoulders = { 13, 14 }, upperArms = { 15, 18 }, lowerArms = { 16, 19 }, hands = { 17, 20 }, thighs = { 2, 6 }, shins = { 3, 7 }, feet = { 4, 8 }, toes = { 5, 9 }, middles = { 29, 30 };

    public static readonly int[] Parents = Hung();
    public static readonly LimbGroup[] Groups = Grouped();

    public static int Shoulder(int side) => shoulders[side];
    public static int UpperArm(int side) => upperArms[side];
    public static int LowerArm(int side) => lowerArms[side];
    public static int Hand(int side) => hands[side];
    public static int Thigh(int side) => thighs[side];
    public static int Shin(int side) => shins[side];
    public static int Foot(int side) => feet[side];
    public static int Toes(int side) => toes[side];
    public static int MiddleFinger(int side) => middles[side];

    public static bool IsFinger(int bone) => bone >= FirstFinger;

    public static int SideOf(int finger) => (finger - FirstFinger) % 2;

    public static int Of(string name) => System.Array.IndexOf(Names, name);

    static int[] Hung()
    {
        var up = new int[Count];
        up[Root] = -1;
        up[Hips] = Root;
        up[Spine] = Hips;
        up[Chest] = Spine;
        up[UpperChest] = Chest;
        up[Neck] = UpperChest;
        up[Head] = Neck;
        for (int s = 0; s < 2; s++)
        {
            up[Thigh(s)] = Hips;
            up[Shin(s)] = Thigh(s);
            up[Foot(s)] = Shin(s);
            up[Toes(s)] = Foot(s);
            up[Shoulder(s)] = UpperChest;
            up[UpperArm(s)] = Shoulder(s);
            up[LowerArm(s)] = UpperArm(s);
            up[Hand(s)] = LowerArm(s);
        }
        for (int b = FirstFinger; b < Count; b++) up[b] = (b - FirstFinger) / 2 % 3 == 0 ? Hand(SideOf(b)) : b - 2;
        return up;
    }

    static LimbGroup[] Grouped()
    {
        var g = new LimbGroup[Count];
        for (int b = 0; b < Count; b++)
        {
            if (b <= Hips) g[b] = LimbGroup.Hips;
            else if (b < Spine) g[b] = LimbGroup.Legs;
            else if (b <= UpperChest) g[b] = LimbGroup.Trunk;
            else if (b == Neck || b == Head) g[b] = LimbGroup.Head;
            else g[b] = Names[b].StartsWith("Left") ? LimbGroup.LeftArm : LimbGroup.RightArm;
        }
        return g;
    }
}
