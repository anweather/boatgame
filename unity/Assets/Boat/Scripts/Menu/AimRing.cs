using UnityEngine;

// The soft ring on a thing a hand can take hold of, and the few marks with it (Marks): what kind of thing it is, which hand's button takes it until that is learnt (HandsLearnt), how far a haul has come, the empty places a carried log goes to, and, for a moment low on the screen, what a hand holds and which way it moves. Nothing when there is nothing to take; the screen darkens as a diver's breath runs out.
public sealed class AimRing
{
    const float BreathShownFrom = 0.6f, HeldFor = 2f, HeldFades = 0.6f, HeldAgainAfter = 5f, Gone = 0.01f;

    readonly bool[] full = new bool[2];
    Texture2D ring, disc;
    float shown, fill, placesShown, heldAt = -10f, stillFor;
    Vector2 ringAt;
    Mark thingMark, handMark, heldMark;

    public void Learn(Sailor s)
    {
        full[0] = full[1] = false;
        if (s == null) return;
        var things = LooseThings.Instance;
        for (int h = 0; h < 2; h++) full[h] = s.Holding[h] != null || s.Carrying != 0 || things != null && things.InHand(h) != null;
        HandsLearnt.Mine.Step(full[0] && s.Down(0), full[1] && s.Down(1), s.transform.position);
    }

    public void Draw(Sailor s)
    {
        if (s.Breath < BreathShownFrom)
        {
            ScreenMarks.Fill(ScreenMarks.Whole, new Color(0f, 0f, 0f, Mathf.Pow(1f - s.Breath / BreathShownFrom, 1.6f) * 0.85f));
            GUI.color = Color.white;
        }
        if (Event.current.type != EventType.Repaint) return;
        if (ring == null)
        {
            ring = ScreenMarks.Ring();
            disc = ScreenMarks.Disc();
        }
        float dt = GameClock.Step;
        var cam = Camera.main;
        Follow(s, cam, dt);
        DrawHeld(s, dt);
        DrawEmptyPlaces(s, cam, dt);
        if (shown > Gone) DrawRing();
    }

    void Follow(Sailor s, Camera cam, float dt)
    {
        Vector3? thing = s.TieAt ?? s.CutAt ?? (s.LookingAt != null ? s.LookingAt.transform.position : s.CouldHelp != null ? s.CouldHelp.Eyes - Vector3.up * 0.15f : s.LooseAt);
        bool can = thing.HasValue || s.CouldBoard != null;
        var oar = can ? null : OarWanted(s);
        if (can)
        {
            thingMark = Marks.For(s);
            handMark = Marks.Button(HandsLearnt.Mine.Shown(Marks.Takes(s), full[0], full[1]), PauseMenu.ByPad);
        }
        var at = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        if (cam != null && !thing.HasValue && ThirdPersonView.Draws(cam)) thing = cam.transform.position + cam.transform.forward * 2f;
        if (thing.HasValue && cam != null)
        {
            var seen = ThirdPersonView.Seen(cam, thing.Value);
            if (seen.z > 0f) at = new Vector2(seen.x, Screen.height - seen.y);
        }
        if (oar != null && cam != null)
        {
            can = true;
            thingMark = Mark.Rowing;
            at = HelmShown.Kept(ThirdPersonView.Seen(cam, oar.transform.position), Screen.width, Screen.height);
        }
        float effort = s.HangingOn != null ? s.Climb : s.Pulling != null ? s.PullShare : 0f;
        ringAt = shown < 0.02f ? at : Vector2.Lerp(ringAt, at, 1f - Mathf.Exp(-dt * 30f));
        shown = Mathf.MoveTowards(shown, can ? 1f : 0f, dt * (can ? 9f : 5f));
        fill = effort > fill ? effort : Mathf.MoveTowards(fill, effort, dt * 3f);
    }

    static readonly bool helmShown = CommandLine.Has(HelmShown.Flag);

    static Handle OarWanted(Sailor s)
    {
        if (!helmShown || s.boat == null || !s.boat.Rig.MastBroken || !s.HandsEmpty || s.AtTheOars) return null;
        Handle best = null;
        float least = float.PositiveInfinity;
        foreach (var h in s.boat.Handles)
        {
            float far = h.grip == Grip.Oar ? (h.transform.position - s.transform.position).sqrMagnitude : float.PositiveInfinity;
            if (far >= least) continue;
            least = far;
            best = h;
        }
        return best;
    }

    void DrawRail(Sailor s)
    {
        if (!helmShown || heldMark != Mark.Tiller || s.boat == null || s.boat.Rudder == null) return;
        float size = Mathf.Round(Screen.height * 0.05f), half = size * HelmShown.Rail, y = Screen.height * 0.86f + size * HelmShown.Under, x = Screen.width * 0.5f;
        float over = HelmShown.Over(s.boat.Rudder.angle, Rudder.Most), knob = size * 0.3f, thin = Mathf.Max(2f, size * 0.04f);
        ScreenMarks.Fill(new Rect(x - half, y - thin * 0.5f, half * 2f, thin), new Color(1f, 0.94f, 0.78f, 0.55f));
        ScreenMarks.Fill(new Rect(x - thin * 0.5f, y - size * 0.14f, thin, size * 0.28f), new Color(1f, 0.94f, 0.78f, 0.55f));
        GUI.color = new Color(1f, 0.82f, 0.49f, 0.95f);
        ScreenMarks.Round(new Vector2(x + over * half, y), knob, disc);
        GUI.color = Color.white;
    }

    static float Size => Mathf.Round(Screen.height * 0.036f);

    void DrawRing()
    {
        float size = Size * Mathf.Lerp(1.5f, 1f, shown);
        Ring(ringAt, size, 0.8f * shown);
        var mark = Marks.Texture(thingMark);
        if (mark != null) ScreenMarks.Round(ringAt, size, mark);
        if (handMark != Mark.None)
        {
            float below = mark != null ? size * 1.05f : 0f;
            GUI.DrawTexture(new Rect(ringAt.x - size * 0.5f, ringAt.y - size * 0.5f + below, size, size), Marks.Texture(handMark));
        }
        if (fill > Gone)
        {
            GUI.color = ScreenMarks.Warm(0.75f * shown);
            ScreenMarks.Round(ringAt, size * Mathf.Sqrt(fill) * 1.25f, disc);
        }
        GUI.color = Color.white;
    }

    void Ring(Vector2 at, float size, float alpha)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.3f * alpha);
        ScreenMarks.Round(at, size * 1.15f, ring);
        GUI.color = ScreenMarks.Warm(alpha);
        ScreenMarks.Round(at, size, ring);
    }

    void DrawEmptyPlaces(Sailor s, Camera cam, float dt)
    {
        var cast = Castaway.Instance;
        bool show = cast != null && cam != null && cast.ShowsEmptyPlaces(s);
        placesShown = Mathf.MoveTowards(placesShown, show ? 1f : 0f, dt * (show ? 4f : 6f));
        if (placesShown <= Gone || cast == null || cam == null) return;
        float size = Size * 0.7f;
        var carried = LooseThings.Instance != null ? LooseThings.Instance.HeldPart : null;
        for (int i = cast.LogsPlaced; i < Castaway.Logs; i++)
            for (int k = -2; k <= 2; k++)
            {
                var place = cast.LogPlace(i, k * 0.18f);
                if (s.LooseAt.HasValue && (s.LooseAt.Value - place).sqrMagnitude < 0.01f) continue;
                var seen = ThirdPersonView.Seen(cam, place);
                if (seen.z <= 0f || BehindCarried(cam.transform.position, place, carried)) continue;
                Ring(new Vector2(seen.x, Screen.height - seen.y), size, 0.65f * placesShown);
            }
        if (cast.LogsPlaced >= Castaway.Logs && !cast.MastPlaced && ThirdPersonView.Seen(cam, cast.Socket) is { z: > 0f } foot) Ring(new Vector2(foot.x, Screen.height - foot.y), size * 1.4f, 0.65f * placesShown);
        GUI.color = Color.white;
    }

    static bool BehindCarried(Vector3 eye, Vector3 place, Loose carried) =>
        carried != null && carried.Solid != null && carried.Solid.enabled && carried.Solid.Raycast(new Ray(eye, place - eye), out _, (place - eye).magnitude);

    void DrawHeld(Sailor s, float dt)
    {
        float alpha = HeldShown(s, dt);
        DrawRail(s);
        if (alpha <= Gone) return;
        float size = Mathf.Round(Screen.height * 0.05f);
        var at = new Vector2(Screen.width * 0.5f, Screen.height * 0.86f);
        GUI.color = ScreenMarks.Warm(0.75f * alpha);
        ScreenMarks.Round(at, size, ring);
        ScreenMarks.Round(at, size, Marks.Texture(heldMark));
        int keys = Marks.Keys(heldMark, s.boat != null ? s.boat.design : null);
        float a = size * 0.38f, off = size * 0.72f;
        var arrow = Marks.Arrow();
        void Point(float angle, Vector2 by)
        {
            var keep = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, at + by);
            ScreenMarks.Round(at + by, a, arrow);
            GUI.matrix = keep;
        }
        if (keys >= 2) { Point(-90f, new Vector2(-off, 0f)); Point(90f, new Vector2(off, 0f)); }
        if (keys == 1 || keys == 3) { Point(0f, new Vector2(0f, -off)); Point(180f, new Vector2(0f, off)); }
        GUI.color = Color.white;
    }

    float HeldShown(Sailor s, float dt)
    {
        var now = Marks.Held(s);
        if (now != heldMark)
        {
            heldMark = now;
            heldAt = now != Mark.None ? GameClock.Time : -10f;
            stillFor = 0f;
        }
        if (heldMark == Mark.None) return 0f;
        stillFor = s.Moving.magnitude < 0.1f ? stillFor + dt : 0f;
        if (stillFor >= HeldAgainAfter) { heldAt = GameClock.Time; stillFor = 0f; }
        float since = GameClock.Time - heldAt;
        return since < HeldFor ? 1f : 1f - Mathf.Clamp01((since - HeldFor) / HeldFades);
    }
}
