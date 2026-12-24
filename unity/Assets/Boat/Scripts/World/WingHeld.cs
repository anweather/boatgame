using System;
using UnityEngine;

// The wing of sailcloth between the parts of the game that know of it (brief 412): the flight one is on (the player's body goes with it, the ear hears it), whether one has a wing on one's back, and the crew's wings (WingKeeping) for the save and for friends, as RuinKept has the village's. Whoever is saved in the air is saved where they leapt (Kept).
public static class WingHeld
{
    public enum Deed { Take, PutBack, Leap, ComeDown, LayDown }

    sealed class Now
    {
        public WingFlight mine;
        public bool carries;
        public string loaded;
        public Func<string> text;
        public Action<string> told;
        public Action<int, Deed, int, Vector3, float> asked;
        public Func<int, Vector3, Vector3> stands;
    }

    static readonly Now now = new();

    public static WingFlight Mine { get => now.mine; set => now.mine = value; }
    public static bool Carries { get => now.carries; set => now.carries = value; }
    public static string Loaded { get => now.loaded; set => now.loaded = value; }
    public static Func<string> Text { get => now.text; set => now.text = value; }
    public static Action<string> Told { get => now.told; set => now.told = value; }
    public static Action<int, Deed, int, Vector3, float> Asked { get => now.asked; set => now.asked = value; }
    public static Func<int, Vector3, Vector3> Stands { get => now.stands; set => now.stands = value; }

    public static bool Aloft => Mine != null && Mine.Flies;
    public static string Saved => Loaded ?? Text?.Invoke() ?? "";
    public static Vector3 Kept(int who, Vector3 at) => Stands != null ? Stands(who, at) : at;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        (Mine, Carries, Loaded) = (null, false, null);
        (Text, Told, Asked, Stands) = (null, null, null, null);
    }
}
