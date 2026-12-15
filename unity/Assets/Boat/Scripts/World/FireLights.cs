using UnityEngine;

// The fires' light on what has no light of Unity's of its own (X32): the ground, its grass and the smoke read up to Slots fires' places, reaches and colours from the shader's globals (FireLight.hlsl), each held by its fire under its own slot (as wide as the fire is, so a long front lights the ground round it evenly, not as a point) (the village's fire, its nearest torches, the valley isle's fire, the ship's) and flickering in the shader by the slot's own beat.
public static class FireLights
{
    public const int Slots = 8, VillageFire = 0, FirstTorch = 1, TorchSlots = 3, Valley = 4, Ship = 5;

    static readonly Vector4[] at = new Vector4[Slots], of = new Vector4[Slots];
    static readonly float[] soft = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
    static readonly int AtId = Shader.PropertyToID("_FireLightAt"), OfId = Shader.PropertyToID("_FireLightOf"), SoftId = Shader.PropertyToID("_FireLightSoft");
    static bool sent;

    public static Vector4 At(int slot) => at[slot];

    public static void Hold(int slot, Vector3 where, float reach, Color colour, float bright, float wide = 1f)
    {
        var a = new Vector4(where.x, where.y, where.z, bright > 0f ? reach : 0f);
        var o = new Vector4(colour.r * bright, colour.g * bright, colour.b * bright, slot);
        float s = wide * wide;
        if (sent && at[slot] == a && of[slot] == o && soft[slot] == s) return;
        at[slot] = a;
        of[slot] = o;
        soft[slot] = s;
        Send();
    }

    public static void Drop(int slot)
    {
        if (sent && at[slot].w == 0f) return;
        at[slot] = Vector4.zero;
        of[slot] = Vector4.zero;
        Send();
    }

    static void Send()
    {
        Shader.SetGlobalVectorArray(AtId, at);
        Shader.SetGlobalVectorArray(OfId, of);
        Shader.SetGlobalFloatArray(SoftId, soft);
        sent = true;
    }
}
