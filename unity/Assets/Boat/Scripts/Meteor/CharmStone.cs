using UnityEngine;

// A held charm's stone drawn as its rest says (CharmRest): dark and small while spent, a flash, a chime and a rumble the moment it is good again.
public sealed class CharmStone
{
    static readonly int TintId = Shader.PropertyToID("_Tint");

    readonly CharmRest rest;
    readonly Transform stone;
    readonly MeshRenderer look;
    readonly Vector3 size;
    MaterialPropertyBlock lit;
    float shown = 1f;

    public CharmStone(CharmRest rest, Transform stone)
    {
        this.rest = rest;
        this.stone = stone;
        size = stone.localScale;
        look = stone.GetComponent<MeshRenderer>();
    }

    public void Draw(float now, bool sized)
    {
        if (rest.GoodAgain(now))
        {
            Sounds.Once(CharmGlow.Chime, stone.position, 0.5f, 1.25f, 2f, 20f);
            CharmHands.Rumble(CharmCasting.Stage.Half);
        }
        if (sized) stone.localScale = size * rest.Size(now);
        float light = rest.Lit(now);
        if (light == shown) return;
        shown = light;
        lit ??= new MaterialPropertyBlock();
        lit.SetColor(TintId, look.sharedMaterial.GetColor(TintId) * light);
        look.SetPropertyBlock(light == 1f ? null : lit);
    }
}
