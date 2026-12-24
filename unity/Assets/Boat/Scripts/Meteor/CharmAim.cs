using UnityEngine;

// Where a held charm would strike (D7, out of SpellCharm): the look's meeting with the sea or the ground, the place its spell would take from there, whether it may be cast, and the ring that shows it, grey where it may not.
public sealed class CharmAim
{
    readonly LineRenderer line;
    readonly Vector3[] at = new Vector3[(int)CharmHeld.RingSteps];
    CharmKind kind;
    string name;
    Color shown;

    public float Width { get; private set; } = 0.25f;
    public bool Aiming { get; private set; }
    public Vector3 AimAt { get; private set; }
    public bool OnLand { get; private set; }
    public string Refused { get; private set; }

    public CharmAim(Transform on)
    {
        var drawn = new GameObject("Aim ring");
        drawn.transform.SetParent(on, false);
        line = drawn.AddComponent<LineRenderer>();
        line.loop = true;
        line.useWorldSpace = true;
        line.positionCount = (int)CharmHeld.RingSteps;
        line.widthMultiplier = 0.25f;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.enabled = false;
    }

    public void Of(CharmKind kind, string name, Material material)
    {
        this.kind = kind;
        this.name = name;
        shown = MeteorLooks.CharmColour(name);
        line.sharedMaterial = material;
        line.startColor = line.endColor = shown;
    }

    public bool Castable => CharmHeld.Castable(name, OnLand, Refused);

    public void Swell(float times) => line.widthMultiplier = Width * times;

    public void Stop()
    {
        Aiming = false;
        line.enabled = false;
    }

    public void Aim(Transform eyes)
    {
        var from = eyes.position;
        var look = eyes.forward;
        double groundAlong = MeteorGround.Along(from, look);
        Aiming = MeteorAim.Point((from.x, from.y, from.z), (look.x, look.y, look.z), MeteorGround.SeaHeight, MeteorGround.SeasAlong, groundAlong, out var p, out _);
        line.enabled = Aiming;
        if (!Aiming) return;
        var meteors = Meteors.Here;
        if (kind == CharmKind.Iceberg)
        {
            AimBerg(from, new Vector3((float)p.x, 0f, (float)p.z));
            return;
        }
        var cast = new MeteorCast(from.x, from.z, p.x, p.z, 0);
        var (x, z, _) = kind == CharmKind.Wave ? RogueWave.Focus(cast, meteors.Play.Rules) : kind == CharmKind.Lightning ? LightningStrike.Aim(cast, meteors.Play.Rules) : MeteorStrike.Landing(cast, meteors.Play.Rules);
        AimAt = new Vector3((float)x, (float)MeteorGround.YAt(x, z), (float)z);
        OnLand = kind == CharmKind.Wave && !RoguesInPlay.AllowedAt(x, z);
        line.startColor = line.endColor = OnLand ? CharmHeld.Refused : shown;
        Width = CharmHeld.RingWidth(from, AimAt, 0.25f);
        line.widthMultiplier = Width;
        CharmHeld.Ring(at, AimAt, CharmHeld.AimRadius(name, meteors.Play.Spell, meteors.Play.Rules));
        LayRing();
    }

    void AimBerg(Vector3 from, Vector3 aim)
    {
        var plan = Icebergs.Planned(from, aim);
        AimAt = new Vector3((float)plan.X, (float)MeteorGround.YAt(plan.X, plan.Z), (float)plan.Z);
        Refused = Icebergs.Refusal(plan);
        line.startColor = line.endColor = Refused != null ? CharmHeld.Refused : shown;
        Width = CharmHeld.RingWidth(from, AimAt, 0.3f);
        line.widthMultiplier = Width;
        int i = 0;
        foreach (var (x, z) in plan.Outline(plan.X, plan.Z, 0.0, (int)CharmHeld.RingSteps)) at[i++] = new Vector3((float)x, 0f, (float)z);
        LayRing();
    }

    void LayRing()
    {
        MeteorGround.YsAt(at, at.Length);
        for (int i = 0; i < at.Length; i++) at[i].y += 0.15f;
        line.SetPositions(at);
    }
}
