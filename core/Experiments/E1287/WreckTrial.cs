// A broken mast gone over the side, as a trial (#1287): the spar, its yards and its sail afloat as one stiff rod on the sea, held by its broken foot to the lee rail beside the mast's step by one line. The water drags it (a round spar broadside, less along itself, and Cloth of its sail's area as a weak sea anchor), the line pulls it and the boat when taut, and it is pushed off the hull's side where it meets it, each meeting after Apart seconds clear counted a knock. Its weight is borne by the water. Plain sums on the boat's IBody, as SeaAnchor's are.
using System.Collections.Generic;
using UnityEngine;

public sealed class WreckTrial
{
    public const float Water = 1025f, Wood = 600f, Clothweight = 0.8f, SparDrag = 1.1f, Along = 0.1f, ClothDrag = 1.2f, SoakedDeep = 0.1f, Apart = 0.4f, Felt = 0.15f;
    const int Stations = 9;

    public readonly struct Rig
    {
        public readonly float length, thick, weight, cloth, line;
        public readonly Vector3 rail;

        public Rig(float length, float thick, float yards, float cloth, float line, Vector3 rail, float taper = 1f)
        {
            this.length = length;
            this.thick = thick;
            this.cloth = cloth;
            this.line = line;
            this.rail = rail;
            weight = Wood * Mathf.PI * 0.25f * thick * thick * length * taper + yards + cloth * Clothweight;
        }
    }

    public static Rig Of(BoatDesign d)
    {
        if (d.masts > 1)
        {
            var m = ShipPlan.MainMast;
            float yards = 0f;
            foreach (var (_, l) in m.yards) yards += Wood * Mathf.PI * 0.25f * Mathf.Pow(m.diameter * 0.45f, 2f) * l * 0.8f;
            return new Rig(m.truck - ShipPlan.MainDeck, m.diameter, yards, ShipPlan.SailArea(m), 5f, new Vector3(d.beam * 0.5f, 0f, d.mastForward), 0.75f);
        }
        float thick = 0.08f * Mathf.Max(1f, d.beam * 0.4f), tall = Mathf.Sqrt(d.sailArea) * (d.squareSail ? 1f : 1.25f), wide = d.sailArea / tall;
        return new Rig(Mathf.Max(0.4f, d.sailHeight - tall * 0.5f) + tall + 0.4f, thick, Wood * Mathf.PI * 0.25f * 0.05f * 0.05f * wide, d.sailArea, 1f, new Vector3(d.beam * 0.5f, 0f, d.mastForward));
    }

    public readonly struct Knock
    {
        public readonly float at, speed, energy;

        public Knock(float at, float speed, float energy)
        {
            this.at = at;
            this.speed = speed;
            this.energy = energy;
        }
    }

    public readonly Rig rig;
    public readonly float clothShare, moved;
    public readonly List<Knock> knocks = new List<Knock>();
    public Vector3 centre, velocity;
    public float bearing, spin, pull, mostPull, touching, side;
    readonly float turns;
    float clear = 10f, clock;

    public WreckTrial(Rig rig, float clothShare, IBody body, float lee)
    {
        this.rig = rig;
        this.clothShare = clothShare;
        side = lee;
        moved = rig.weight + Water * (Mathf.PI * 0.25f * rig.thick * rig.thick * rig.length * Wood / Water + clothShare * rig.cloth * SoakedDeep);
        turns = moved * rig.length * rig.length / 12f;
        var outward = Flat(body.TransformDirection(new Vector3(side, 0f, 0f))).normalized;
        bearing = Mathf.Atan2(outward.x, outward.z);
        centre = Rail(body) + outward * (rig.length * 0.5f + 0.3f);
        velocity = Flat(body.Velocity);
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    Vector3 Rail(IBody body) => body.TransformPoint(new Vector3(rig.rail.x * side, rig.rail.y, rig.rail.z));

    public Vector3 Lies => new Vector3(Mathf.Sin(bearing), 0f, Mathf.Cos(bearing));

    public Vector3 Foot => centre - Lies * (rig.length * 0.5f);

    Vector3 VelocityAt(Vector3 arm) => velocity + new Vector3(spin * arm.z, 0f, -spin * arm.x);

    public void Step(IBody body, float halfBeam, float halfLength, SeaWaves waves, float dt)
    {
        clock += dt;
        var lies = Lies;
        var across = new Vector3(lies.z, 0f, -lies.x);
        Vector3 force = Vector3.zero;
        float torque = 0f, sunk = Wood / Water;
        void Push(Vector3 f, Vector3 arm)
        {
            force += Flat(f);
            torque += arm.z * f.x - arm.x * f.z;
        }

        bool met = false;
        float closing = 0f;
        for (int i = 0; i < Stations; i++)
        {
            float share = (i + 0.5f) / Stations;
            var arm = lies * ((share - 0.5f) * rig.length);
            var at = centre + arm;
            var (height, flow) = waves.Sample(new Vector2(at.x, at.z));
            at.y = height;
            var past = Flat(flow) - VelocityAt(arm);
            float over = Vector3.Dot(past, across), along = Vector3.Dot(past, lies);
            float spar = 0.5f * Water * SparDrag * rig.thick * sunk * rig.length / Stations;
            var drag = across * (spar * Mathf.Abs(over) * over) + lies * (spar * Along * Mathf.Abs(along) * along);
            if (share > 0.2f) drag += past * (0.5f * Water * ClothDrag * clothShare * rig.cloth / (Stations * 0.8f) * past.magnitude);
            float most = moved / Stations * past.magnitude / dt * 0.5f;
            Push(Vector3.ClampMagnitude(drag, most), arm);

            var local = Inverse(body, at);
            float inX = halfBeam + rig.thick * 0.5f - Mathf.Abs(local.x), inZ = halfLength + rig.thick * 0.5f - Mathf.Abs(local.z);
            if (inX <= 0f || inZ <= 0f) continue;
            var outward = Flat(body.TransformDirection(inX < inZ ? new Vector3(Mathf.Sign(local.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(local.z)))).normalized;
            float into = Vector3.Dot(Flat(body.GetPointVelocity(at)) - VelocityAt(arm), outward);
            float shove = Mathf.Max(0f, moved * (40f * Mathf.Min(inX, inZ) + 3f * into));
            Push(outward * shove, arm);
            body.AddForceAtPosition(-outward * shove, at);
            met = true;
            closing = Mathf.Max(closing, into);
        }
        if (met)
        {
            if (clear > Apart && closing > Felt) knocks.Add(new Knock(clock, closing, 0.5f * moved * closing * closing));
            clear = 0f;
            touching += dt;
        }
        else clear += dt;

        var foot = Foot;
        foot.y = waves.Sample(new Vector2(foot.x, foot.z)).height;
        var rail = Rail(body);
        var to = foot - rail;
        float far = to.magnitude;
        pull = 0f;
        if (far > rig.line)
        {
            var way = to / far;
            float parting = Vector3.Dot(VelocityAt(foot - centre) - body.GetPointVelocity(rail), way);
            pull = Mathf.Max(0f, moved * (60f * (far - rig.line) + 5f * parting));
            Push(-way * pull, foot - centre);
            body.AddForceAtPosition(way * pull, rail);
        }
        mostPull = Mathf.Max(mostPull, pull);

        velocity += force * (dt / moved);
        spin += torque / turns * dt;
        centre += velocity * dt;
        bearing += spin * dt;
    }

    static Vector3 Inverse(IBody body, Vector3 at) => body.InverseTransformDirection(at - body.Position);
}
