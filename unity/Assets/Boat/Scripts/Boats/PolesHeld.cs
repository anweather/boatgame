using System.Collections.Generic;
using UnityEngine;

// A boat hook or an oar in my hand fends off and strikes (D24, B294): each physics step the pole's tip reaches along the look; what it meets within reach is pushed by HeldPole.Fend (at most 300 N, and back on the boat I stand on), the pole drawn back so its tip rests on it; a tip swung fast into a body strikes it by HeldPole.Strike, with the blow's sound; a resting boat it meets is woken first.
public class PolesHeld : MonoBehaviour
{
    public const float SwingFrom = 3f, FastestTip = 15f, StrikeEvery = 0.4f, HeardFrom = 5f, FendHeard = 0.15f;

    static PolesHeld here;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        here = null;
        Fends = Strikes = 0;
        MostPush = LastBlow = 0f;
        _ = Here;
    }

    public static PolesHeld Here
    {
        get
        {
            if (here == null) here = new GameObject("Poles held").AddComponent<PolesHeld>();
            return here;
        }
    }

    public static int Fends { get; private set; }
    public static int Strikes { get; private set; }
    public static float MostPush { get; private set; }
    public static float LastBlow { get; private set; }
    public static Vector3 LastPush { get; private set; }

    readonly Dictionary<int, Vector3> lastTip = new();
    readonly Dictionary<int, Rigidbody> pressing = new();
    readonly Dictionary<int, double> struckAt = new();
    readonly RaycastHit[] hits = new RaycastHit[16];

    void FixedUpdate()
    {
        using var cost = Cost.Of("PolesHeld.FixedUpdate");
        var things = LooseThings.Instance;
        if (things == null) return;
        var crew = LandCrew.Mine;
        var me = crew as Component;
        var holder = crew != null && crew.Deck != null ? crew.Deck.GetComponentInParent<Boat>() : null;
        foreach (var x in things.All)
        {
            if (x == null || !x.IsPole) continue;
            if (x.State != LooseState.Held || x.Who != LooseThings.Me || me == null)
            {
                x.Back = 0f;
                lastTip.Remove(x.Id);
                pressing.Remove(x.Id);
                continue;
            }
            Work(x, me.transform, holder);
        }
    }

    void Work(Loose x, Transform me, Boat holder)
    {
        var pole = x.Pole;
        var along = x.transform.forward;
        var grip = x.transform.position - along * (pole.length * 0.5f - Poles.GripFromButt - x.BackDrawn);
        float reach = pole.length - Poles.GripFromButt;
        var tip = grip + along * reach;
        float dt = GameClock.PhysicsStep;
        var hit = Nearest(grip, along, reach, x.transform, me, holder);
        float pressedIn = hit.HasValue ? reach - hit.Value.distance : 0f;
        x.Back = Mathf.Clamp(pressedIn, 0f, pole.length * Poles.MostBack);
        var holderBody = holder != null ? new UnityBody(holder.Body, holder.transform) : null;
        if (hit.HasValue && Body(hit.Value) is { } rb)
        {
            if (Woken(rb))
            {
                var force = pole.Fend(holderBody, grip, new UnityBody(rb, rb.transform), along, pressedIn);
                if (force.sqrMagnitude > 0f)
                {
                    MostPush = Mathf.Max(MostPush, force.magnitude);
                    LastPush = force;
                    if (!pressing.ContainsKey(x.Id))
                    {
                        Fends++;
                        Blow(PoleSound.Fend, tip, force.magnitude);
                        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FEND {0} against {1}: {2:0} N", pole.name, rb.name, force.magnitude));
                    }
                    pressing[x.Id] = rb;
                }
            }
        }
        else pressing.Remove(x.Id);
        if (lastTip.TryGetValue(x.Id, out var was)) Swing(x, pole, was, tip, dt, me, holder, hit, reach);
        lastTip[x.Id] = tip;
    }

    void Swing(Loose x, HeldPole pole, Vector3 from, Vector3 to, float dt, Transform me, Boat holder, RaycastHit? alongPole, float reach)
    {
        var moved = to - from;
        var carriedBy = holder != null ? holder.Body.GetPointVelocity(to) : Vector3.zero;
        var tipVelocity = carriedBy + Vector3.ClampMagnitude(moved / dt - carriedBy, FastestTip);
        if ((tipVelocity - carriedBy).magnitude < SwingFrom) return;
        if (struckAt.TryGetValue(x.Id, out double at) && GameClock.Now - at < StrikeEvery) return;
        if (StrikesAPlayer(x.Id, pole, from, to, tipVelocity - carriedBy, moved)) return;
        var hit = Nearest(from, moved.normalized, moved.magnitude, x.transform, me, holder);
        if (!hit.HasValue && alongPole.HasValue)
        {
            hit = alongPole;
            float share = Mathf.Clamp01(alongPole.Value.distance / reach);
            tipVelocity = carriedBy + (tipVelocity - carriedBy) * share;
            moved *= share;
            if ((tipVelocity - carriedBy).magnitude < SwingFrom) return;
        }
        if (!hit.HasValue || Body(hit.Value) is not { } rb || !Woken(rb)) return;
        float blow = pole.Strike(new UnityBody(rb, rb.transform), hit.Value.point, tipVelocity, moved, dt);
        if (blow <= 0f) return;
        struckAt[x.Id] = GameClock.Now;
        Strikes++;
        LastBlow = blow;
        Blow(PoleSound.Strike, hit.Value.point, blow);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "STRIKE {0} against {1}: {2:0} J at {3:0.0} m/s{4}", pole.name, rb.name, blow, tipVelocity.magnitude, blow >= HeldPole.KnocksFrom ? ", enough to knock a body down" : ""));
    }

    static void Blow(PoleSound kind, Vector3 at, float strength)
    {
        if (Shared.Together) Shared.Send.PoleBlow((int)kind, at, strength);
        else Heard(kind, at, strength);
    }

    public static void Heard(PoleSound kind, Vector3 at, float strength)
    {
        if (kind == PoleSound.Fend) Sounds.Once("Pole: fend", at, Mathf.Clamp01(strength / HeldPole.MostPush) + FendHeard);
        else Sounds.Once("Pole: strike", at, Mathf.Clamp01(strength / HeldPole.KnocksFrom), 1f, 2f, 60f + strength);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "POLE {0} heard at ({1:0.0}, {2:0.0}, {3:0.0}): {4:0}", kind == PoleSound.Fend ? "fend" : "strike", at.x, at.y, at.z, strength));
    }

    public bool TestSwing(HeldPole pole, Vector3 from, Vector3 to, Vector3 swing) => StrikesAPlayer(-1, pole, from, to, swing, to - from);

    bool StrikesAPlayer(int id, HeldPole pole, Vector3 from, Vector3 to, Vector3 swing, Vector3 moved)
    {
        foreach (var p in Crews.Shared)
        {
            if (!Crews.Alive(p) || p.IsOwner || !p.IsSpawned) continue;
            if (!PlayerBlows.Meets(from, to, p.Feet, p.Eyes, out var hitAt)) continue;
            float blow = PlayerBlows.Blow(pole, swing, moved);
            var stagger = PlayerBlows.Stagger(pole, swing, moved);
            struckAt[id] = GameClock.Now;
            Strikes++;
            LastBlow = blow;
            Blow(PoleSound.Strike, hitAt, blow);
            p.Struck(stagger, blow);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "STRIKE {0} against player {1}: {2:0} J at {3:0.0} m/s, a push of {4:0.00} m/s; players hurt players {5}", pole.name, p.Who, blow, swing.magnitude, stagger.magnitude, HostRules.PlayersHurtPlayers ? "on" : "off"));
            return true;
        }
        return false;
    }

    RaycastHit? Nearest(Vector3 from, Vector3 way, float reach, Transform own, Transform me, Boat holder)
    {
        int n = Physics.SphereCastNonAlloc(from, Poles.Thick * 0.5f, way, hits, reach, ~0, QueryTriggerInteraction.Ignore);
        RaycastHit? best = null;
        for (int i = 0; i < n; i++)
        {
            var h = hits[i];
            if (h.distance <= 0f || h.collider == null) continue;
            var t = h.collider.transform;
            if (t.IsChildOf(own) || t.IsChildOf(me) || (holder != null && t.IsChildOf(holder.transform))) continue;
            if (best == null || h.distance < best.Value.distance) best = h;
        }
        return best;
    }

    static Rigidbody Body(RaycastHit hit)
    {
        var rb = hit.collider.attachedRigidbody;
        if (rb == null) return null;
        var boat = rb.GetComponentInParent<Boat>();
        return boat != null && boat.remote ? null : rb;
    }

    static bool Woken(Rigidbody rb)
    {
        if (!rb.isKinematic) return true;
        var boat = rb.GetComponentInParent<Boat>();
        if (boat == null || !boat.Afloat.Resting || boat.Stowed) return false;
        boat.Afloat.Stir();
        return !rb.isKinematic;
    }
}

public enum PoleSound { Strike, Fend }
