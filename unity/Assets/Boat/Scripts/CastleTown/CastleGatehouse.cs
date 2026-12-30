using UnityEngine;

// A gate of the castle town (#1824): two round towers before a vaulted passage, a portcullis drawn up in its slot, a drawbridge on chains over the ditch, and the windlass that works it. The wall's walk crosses behind the towers. The bridge is laid down; it, its chains and the windlass's bars are told as what moves (CastleTurning), and how far it is drawn up is the page's or the game's to say (CastleBridges).
public sealed class CastleGatehouse
{
    public const float HalfBody = 5.4f, PassHalf = 2.2f, PassHigh = 5.4f, Depth = 7f, TowerR = 3.7f, Shoulder = 3.4f, ShoulderLong = 3f, ShoulderLower = 0.3f;
    public const float UpAt = 88f;

    static readonly Color32 Stone = new(158, 149, 131, 255), Dressed = new(188, 178, 157, 255), Roof = new(84, 84, 92, 255), Oak = new(104, 76, 50, 255), Black = new(38, 36, 34, 255);

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastlePlan.Gate gate;
    readonly float walk, thick, inside, outside, low, face;

    public CastleGatehouse(CastlePlan plan, CastleMason mason, CastlePlan.Gate gate)
    {
        this.plan = plan;
        this.gate = gate;
        m = mason;
        thick = gate.ofCastle ? plan.recipe.castle.thick : plan.recipe.town.thick;
        walk = gate.ofCastle ? CastleWalls.WalkHigh(plan, true, gate.side) : (CastleWalls.WalkHigh(plan, false, gate.side) + CastleWalls.WalkHigh(plan, false, gate.side + 1)) * 0.5f;
        inside = plan.ground.High(gate.at - gate.outward * (thick * 0.5f + 1.5f));
        outside = plan.ground.High(gate.at + gate.outward * (thick * 0.5f + 1.2f + gate.spans + 1.6f));
        low = plan.ground.High(gate.at + gate.outward * (thick * 0.5f + 1.2f + gate.spans * 0.5f)) - 0.8f;
        face = thick * 0.5f + 1.3f;
    }

    public void Lay()
    {
        m.Stand(gate.at, 0f, gate.outward);
        Body();
        Head();
        for (int s = -1; s <= 1; s += 2) Tower(s);
        Portcullis();
        Bridge();
        Windlass();
    }

    float Sill => inside + 0.05f;

    void Body()
    {
        float back = -thick * 0.5f - 0.6f, spring = Sill + PassHigh - PassHalf;
        const CastleMason.Side open = CastleMason.Side.Under;
        m.Use(CastleStuff.Rubble, Stone);
        for (int s = -1; s <= 1; s += 2) m.Box(s < 0 ? -HalfBody : PassHalf, s < 0 ? -PassHalf : HalfBody, low, spring, back, face, open | CastleMason.Side.Top);
        m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
        m.Box(-PassHalf, PassHalf, low, Sill, back - 0.5f, face, open);
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        for (int s = -1; s <= 1; s += 2) m.Box(s < 0 ? -Shoulder : PassHalf, s < 0 ? -PassHalf : Shoulder, low, Sill - ShoulderLower, face - 0.1f, face + ShoulderLong, open);
        for (int k = 0; k < 8; k++)
        {
            Vector2 a = On(k, 0f), b = On(k + 1, 0f);
            m.Use(CastleStuff.Rubble, Stone);
            m.Quad(new Vector3(a.x, a.y, face), new Vector3(b.x, b.y, face), new Vector3(b.x, walk, face), new Vector3(a.x, walk, face));
            m.Quad(new Vector3(b.x, b.y, back), new Vector3(a.x, a.y, back), new Vector3(a.x, walk, back), new Vector3(b.x, walk, back));
            m.indoors = true;
            m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
            m.Quad(new Vector3(a.x, a.y, back), new Vector3(b.x, b.y, back), new Vector3(b.x, b.y, face), new Vector3(a.x, a.y, face));
            m.indoors = false;
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
            Vector2 c = On(k, 0.55f), d = On(k + 1, 0.55f);
            foreach (float z in new[] { face + 0.05f, back - 0.05f }) m.Quad(new Vector3(a.x, a.y, z), new Vector3(b.x, b.y, z), new Vector3(d.x, d.y, z), new Vector3(c.x, c.y, z));
        }
        m.Use(CastleStuff.Rubble, Stone);
        for (int s = -1; s <= 1; s += 2)
        {
            float x0 = s < 0 ? -HalfBody : PassHalf, x1 = s < 0 ? -PassHalf : HalfBody;
            m.Box(x0, x1, spring, walk, back, face, open | CastleMason.Side.Top);
        }
        m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
        m.Box(-HalfBody, HalfBody, walk - 0.1f, walk, back, face, CastleMason.Side.Under);

        Vector2 On(int k, float grow) => new(-(PassHalf + grow) * Mathf.Cos(Mathf.PI * k / 8f), spring + (PassHalf + grow) * Mathf.Sin(Mathf.PI * k / 8f));
    }

    void Head()
    {
        float top = walk + 3.6f, z0 = thick * 0.5f - CastleWalls.WalkIn, z1 = face + 0.55f;
        m.Use(CastleStuff.Rubble, Stone);
        m.Box(-HalfBody, HalfBody, walk, top, z0, z1, CastleMason.Side.None);
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
        for (float x = -2.1f; x < 2.3f; x += 0.84f) m.Eight(i => new Vector3(x + ((i & 1) == 0 ? -0.16f : 0.16f), (i & 2) == 0 ? walk - 1.1f : walk, (i & 4) == 0 ? face - 0.1f : (i & 2) == 0 ? face + 0.05f : z1), CastleMason.Side.Back);
        m.Moulding(new Vector2(HalfBody, z1), new Vector2(-HalfBody, z1), top - 0.4f, 0.4f, 0.2f);
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        for (float x = -1.9f; x < 2f; x += 1.9f) m.Cube(x, top, (z0 + z1) * 0.5f, 1.05f, 0.95f, z1 - z0);
        Shield(walk + 1.9f, z1 + 0.06f, 0.95f);
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Box(s * 2.5f - 0.12f, s * 2.5f + 0.12f, walk - 0.7f, walk + 1.4f, z1 + 0.01f, z1 + 0.04f);
    }

    void Shield(float y, float z, float half)
    {
        m.solid = false;
        m.Use(CastleStuff.Cloth, gate.ofCastle ? new Color32(40, 62, 116, 255) : new Color32(146, 40, 36, 255), CastleSeen.Wide);
        m.Quad(new Vector3(half, y + half, z), new Vector3(-half, y + half, z), new Vector3(-half, y - half * 0.3f, z), new Vector3(half, y - half * 0.3f, z));
        m.Three(new Vector3(half, y - half * 0.3f, z), new Vector3(-half, y - half * 0.3f, z), new Vector3(0f, y - half * 1.4f, z));
        m.Use(CastleStuff.Gilt, new Color32(222, 180, 84, 255), CastleSeen.Close);
        m.Drum(0f, z + 0.03f, 0.34f, 0.05f, y - 0.35f, y + 0.55f, 4, 45f, false);
        m.solid = true;
    }

    void Tower(int s)
    {
        const int sides = 14;
        float x = s * (PassHalf + TowerR + 0.35f), z = face + 0.7f, top = walk + (gate.ofCastle ? 7.6f : 5.6f);
        m.Use(CastleStuff.Rubble, Stone);
        m.wear = p => (byte)Mathf.Clamp(Mathf.RoundToInt(CastleMason.Plain + 120f * Mathf.Clamp01(1f - (top - p.y) / CastleWalls.Damp) - 120f * Mathf.Clamp01(1f - (p.y - low - 0.8f) / CastleWalls.Moss)), 1, 255);
        m.Drum(x, z, TowerR + 1f, TowerR, low - 0.5f, low + 5f, sides, 0f, false);
        m.Drum(x, z, TowerR, TowerR, low + 5f, top - 0.8f - CastleWalls.Damp, sides, 0f, false);
        m.Drum(x, z, TowerR, TowerR, top - 0.8f - CastleWalls.Damp, top - 0.8f, sides, 0f, false);
        m.wear = null;
        CastleWalls.Banner(m, x, walk + 1.6f, z + TowerR + 0.3f, 0.75f, 5.6f, gate.ofCastle ? new Color32(40, 62, 116, 255) : new Color32(146, 40, 36, 255), new Color32(222, 190, 110, 255));
        m.Use(CastleStuff.Ashlar, Dressed);
        m.Drum(x, z, TowerR, TowerR + 0.5f, top - 0.8f, top, sides, 0f, true);
        m.Ring(x, z, TowerR - 0.5f, TowerR + 0.5f, top, top + 0.9f, sides, 0f, 0f, 360f, CastleMason.Side.Under);
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        for (int k = 0; k < sides; k++) m.Slice(x, z, TowerR - 0.5f, TowerR + 0.5f, k * 360f / sides + 5f, (k + 1f) * 360f / sides - 5f, top + 0.9f, top + 1.8f, CastleMason.Side.Under);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(x, z, TowerR + 0.1f, 0.1f, top + 0.9f, top + 10f, sides, 0f, false);
        m.Use(CastleStuff.Iron, new Color32(24, 22, 20, 255), CastleSeen.Close);
        for (int storey = 0; storey < 3; storey++)
            foreach (float turn in new[] { 40f, 90f, 140f })
            {
                Vector2 a = CastleMason.Round(TowerR + 0.02f, turn - 2f), b = CastleMason.Round(TowerR + 0.02f, turn + 2f);
                float y = Sill + 2.2f + storey * 3.6f;
                if (y < top - 2f) m.Quad(new Vector3(x + a.x, y, z + a.y), new Vector3(x + b.x, y, z + b.y), new Vector3(x + b.x, y + 1.3f, z + b.y), new Vector3(x + a.x, y + 1.3f, z + a.y));
            }
    }

    void Portcullis()
    {
        float y = Sill + 3.5f;
        const float z = 0.6f;
        m.solid = false;
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        for (float x = -1.9f; x < 2f; x += 0.42f)
        {
            float top = Sill + PassHigh - PassHalf + Mathf.Sqrt(Mathf.Max(0f, PassHalf * PassHalf - x * x));
            if (top > y) m.Box(x - 0.05f, x + 0.05f, y, top, z - 0.05f, z + 0.05f, CastleMason.Side.Top);
            m.Drum(x, z, 0.02f, 0.07f, y - 0.22f, y, 4, 45f, false);
        }
        foreach (float bar in new[] { y + 0.15f, y + 0.7f, y + 1.25f })
        {
            float half = Mathf.Sqrt(Mathf.Max(0f, PassHalf * PassHalf - Mathf.Pow(Mathf.Max(0f, bar - (Sill + PassHigh - PassHalf)), 2f))) - 0.03f;
            m.Box(-half, half, bar - 0.05f, bar + 0.05f, z - 0.07f, z + 0.07f);
        }
        m.solid = true;
    }

    void Bridge()
    {
        float far = thick * 0.5f + 1.2f + gate.spans + 0.7f, pier = face + (far - face) * 0.58f, y1 = Mathf.Lerp(Sill, outside, 0.58f);
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        m.Eight(i => new Vector3((i & 1) == 0 ? -2.5f : 2.5f, (i & 2) == 0 ? low : (i & 4) == 0 ? y1 : outside + 0.06f, (i & 4) == 0 ? pier : far + 1f), CastleMason.Side.Under);
        m.Use(CastleStuff.Setts, Dressed, CastleSeen.Wide);
        m.Eight(i => new Vector3((i & 1) == 0 ? -2.5f : 2.5f, ((i & 4) == 0 ? y1 : outside + 0.06f) + ((i & 2) == 0 ? 0f : 0.03f), (i & 4) == 0 ? pier : far + 1f), CastleMason.Side.Under);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
            m.Eight(i => new Vector3(s * 2.5f + ((i & 1) == 0 ? -0.2f : 0.2f), ((i & 4) == 0 ? y1 : outside) + ((i & 2) == 0 ? -0.3f : 0.95f), (i & 4) == 0 ? pier + 0.3f : far + 1f), CastleMason.Side.Under);
        }
        (gate.leafFrom, gate.leafTo) = (face, pier + 0.15f);
        Leaf(new Vector3(0f, Sill, face), new Vector3(0f, y1 + 0.02f, pier + 0.15f));
    }

    void Leaf(Vector3 hinge, Vector3 lip)
    {
        Vector3 along = (lip - hinge).normalized, up = new(0f, along.z, -along.y);
        float length = (lip - hinge).magnitude;
        Vector3 P(float x, float t, float h) => hinge + new Vector3(x, 0f, 0f) + along * t + up * h;
        int first = m.faces.Count;
        m.Use(CastleStuff.Planks, Oak, CastleSeen.Wide);
        m.Eight(i => P((i & 1) == 0 ? -2.15f : 2.15f, (i & 4) == 0 ? 0f : length, (i & 2) == 0 ? -0.22f : 0f));
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        foreach (float t in new[] { 0.5f, length * 0.5f, length - 0.35f }) m.Eight(i => P((i & 1) == 0 ? -2.17f : 2.17f, t + ((i & 4) == 0 ? -0.09f : 0.09f), (i & 2) == 0 ? -0.24f : 0.012f));
        float swing = UpAt - Mathf.Atan2(lip.y - hinge.y, lip.z - hinge.z) * Mathf.Rad2Deg;
        Moves(CastlePart.Leaf, hinge, first, swing, m.At(lip));
        m.solid = false;
        for (int s = -1; s <= 1; s += 2)
        {
            first = m.faces.Count;
            Vector3 a = P(s * 2.1f, length - 0.35f, 0.02f), b = new(s * 2.5f, walk + 0.2f, face + 0.5f);
            int links = Mathf.Max(2, Mathf.RoundToInt((b - a).magnitude / 0.34f));
            for (int k = 0; k < links; k++)
            {
                m.seen = CastleSeen.Near;
                m.Beam(Vector3.Lerp(a, b, k / (float)links), Vector3.Lerp(a, b, (k + 0.86f) / links), k % 2 == 0 ? 0.12f : 0.045f, k % 2 == 0 ? 0.045f : 0.12f);
            }
            m.seen = CastleSeen.Away;
            m.Beam(a, b, 0.09f, 0.09f, CastleMason.Side.Ends);
            Moves(CastlePart.Chain, b, first, swing, m.At(a));
        }
        m.solid = true;
    }

    int Number => plan.gates.IndexOf(gate);

    void Moves(CastlePart part, Vector3 at, int first, float swing, Vector3 other)
    {
        Vector3 axis = m.At(new Vector3(1f, 0f, 0f)) - m.At(Vector3.zero);
        plan.turning.Add(new CastleTurning { part = part, gate = Number, at = m.At(at), axis = axis, swing = swing, other = other, first = first, last = m.faces.Count });
    }

    void Windlass()
    {
        float x = PassHalf + 1.5f, z = -thick * 0.5f - 1.9f, y = plan.ground.High(m.OnGround(x, z));
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Beam(new Vector3(x + s * 0.75f, y - 0.2f, z - 0.35f), new Vector3(x + s * 0.75f, y + 1.15f, z), 0.14f, 0.14f);
            m.Beam(new Vector3(x + s * 0.75f, y - 0.2f, z + 0.35f), new Vector3(x + s * 0.75f, y + 1.15f, z), 0.14f, 0.14f);
        }
        int first = m.faces.Count;
        m.Use(CastleStuff.Planks, new Color32(124, 94, 62, 255), CastleSeen.Close);
        m.Beam(new Vector3(x - 0.95f, y + 1f, z), new Vector3(x + 0.95f, y + 1f, z), 0.3f, 0.3f);
        for (int k = 0; k < 2; k++) m.Beam(new Vector3(x + 1.02f, y + 1f - (k == 0 ? 0.6f : 0f), z - (k == 0 ? 0f : 0.6f)), new Vector3(x + 1.02f, y + 1f + (k == 0 ? 0.6f : 0f), z + (k == 0 ? 0f : 0.6f)), 0.07f, 0.07f);
        Moves(CastlePart.Crank, new Vector3(x, y + 1f, z), first, 0f, m.At(new Vector3(x + 1.02f, y + 1f, z)));
        gate.windlass = m.At(new Vector3(x + 1.02f, y + 1f, z));
        m.solid = false;
        m.Use(CastleStuff.Iron, Black, CastleSeen.Near);
        m.Beam(new Vector3(x, y + 1.1f, z), new Vector3(x - 0.2f, walk - 0.4f, -thick * 0.5f - 0.62f), 0.06f, 0.06f);
        m.solid = true;
    }
}
