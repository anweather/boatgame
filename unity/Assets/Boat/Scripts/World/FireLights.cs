using UnityEngine;

// The fires' light on what has no light of Unity's of its own (X32): the ground, its grass and the smoke read up to Slots fires' places, reaches and colours from the shader's globals (FireLight.hlsl), each held by its fire under its own slot (as wide as the fire is, so a long front lights the ground round it evenly, not as a point) (the village's fire, its nearest torches, the valley isle's fire, the ship's, the camp's lamp in a hand) and flickering a little in the shader by the slot's own beat; a big fire's slot names the Unity light casting its shadows (ShadowFrom, X42), so the ground's pool is shadowed by what stands in it; and how much fire's light falls at the eye (AtEye, felt out to three times the light's reach on the ground, as a fire is seen glaring from well past its pool), which the sky's adjusting to the dark gives way to (X42: the night darker round a fire), a fire held with a smaller glare taking less of it than its light gives. The slots no fire near needs are lent to the lamps by the eye (Lamps, GroundLampsLit), which the sky does not give way to.
public static class FireLights
{
    public const float EyeReach = 3f;
    public const int Slots = 8, VillageFire = 0, FirstTorch = 1, TorchSlots = 3, Valley = 4, Ship = 5, Lamp = 7;

    static readonly Vector4[] at = new Vector4[Slots], of = new Vector4[Slots], shadowAt = new Vector4[Slots];
    static readonly float[] soft = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
    static readonly int AtId = Shader.PropertyToID("_FireLightAt"), OfId = Shader.PropertyToID("_FireLightOf"), SoftId = Shader.PropertyToID("_FireLightSoft"), ShadowAtId = Shader.PropertyToID("_FireLightShadowAt");
    static readonly float[] glares = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f };
    static readonly float[] dazzles = new float[1];
    static readonly Vector4[] lampAt = new Vector4[Slots], lampOf = new Vector4[Slots];
    static readonly Vector4[] sendAt = new Vector4[Slots], sendOf = new Vector4[Slots], sendShadow = new Vector4[Slots];
    static readonly float[] sendSoft = new float[Slots];
    static bool sent;

    public static Vector4 At(int slot) => at[slot];

    public static void Hold(int slot, Vector3 where, float reach, Color colour, float bright, float wide = 1f, float glare = 1f)
    {
        glares[slot] = glare;
        var a = new Vector4(where.x, where.y, where.z, bright > 0f ? reach : 0f);
        var o = new Vector4(colour.r * bright, colour.g * bright, colour.b * bright, slot);
        float s = wide * wide;
        if (sent && at[slot] == a && of[slot] == o && soft[slot] == s) return;
        at[slot] = a;
        of[slot] = o;
        soft[slot] = s;
        Send();
    }

    public static void ShadowFrom(int slot, Light light)
    {
        var s = light != null && light.enabled && light.shadows != LightShadows.None ? (Vector4)light.transform.position + new Vector4(0f, 0f, 0f, 1f) : Vector4.zero;
        if (sent && shadowAt[slot] == s) return;
        shadowAt[slot] = s;
        Send();
    }

    public static void Drop(int slot)
    {
        if (sent && at[slot].w == 0f && shadowAt[slot].w == 0f) return;
        at[slot] = Vector4.zero;
        of[slot] = Vector4.zero;
        shadowAt[slot] = Vector4.zero;
        Send();
    }

    public static int Free(Vector3 eye)
    {
        int free = 0;
        foreach (var fire in at) if (GroundLamps.Free(fire, eye)) free++;
        return free;
    }

    public static void Lamps(Vector4[] places, Vector4[] colours, int lit, Vector3 eye)
    {
        bool changed = false;
        int next = 0;
        for (int slot = 0; slot < Slots; slot++)
        {
            bool lent = next < lit && GroundLamps.Free(at[slot], eye);
            var a = lent ? places[next] : Vector4.zero;
            var o = lent ? colours[next++] : Vector4.zero;
            o.w = slot;
            if (lampAt[slot] == a && lampOf[slot] == o) continue;
            changed |= a != lampAt[slot] || a.w > 0f;
            lampAt[slot] = a;
            lampOf[slot] = o;
        }
        if (changed) Send();
    }

    public static void Dazzle(float atEye) => dazzles[0] = atEye;

    public static float AtEye(Vector3 eye)
    {
        float sum = dazzles[0];
        for (int i = 0; i < Slots; i++) sum += glares[i] * Falling(at[i], of[i], soft[i], eye);
        return sum;
    }

    public static float Falling(Vector4 place, Vector4 colour, float wide, Vector3 eye)
    {
        float reach = place.w * EyeReach;
        if (reach <= 0f) return 0f;
        float d2 = (new Vector3(place.x, place.y, place.z) - eye).sqrMagnitude;
        if (d2 >= reach * reach) return 0f;
        float edge = 1f - d2 / (reach * reach);
        float bright = 0.2126f * colour.x + 0.7152f * colour.y + 0.0722f * colour.z;
        return bright * edge * edge * edge / (d2 + Mathf.Max(wide, 1f));
    }

    static void Send()
    {
        for (int i = 0; i < Slots; i++)
        {
            bool lent = lampAt[i].w > 0f;
            sendAt[i] = lent ? lampAt[i] : at[i];
            sendOf[i] = lent ? lampOf[i] : of[i];
            sendSoft[i] = lent ? 1f : soft[i];
            sendShadow[i] = lent ? Vector4.zero : shadowAt[i];
        }
        Shader.SetGlobalVectorArray(AtId, sendAt);
        Shader.SetGlobalVectorArray(OfId, sendOf);
        Shader.SetGlobalFloatArray(SoftId, sendSoft);
        Shader.SetGlobalVectorArray(ShadowAtId, sendShadow);
        sent = true;
    }
}
