// Somebody who takes the raft down the river by the crew's own hands and nothing else: takes the mast down, poles where the bottom is near and paddles where it is not, lies down and presses the roof, fends off the wall she drifts at, lights the lamp again from the ember, and can be sent the wrong way or to a landing; for the tests, that it can be gone and how long it takes, and for the films.
using UnityEngine;

public sealed class RiverPilot
{
    public readonly RiverCrew crew;
    public string[] through;
    public float yaw, pitch, ahead = 6f, eases = 1f;
    public bool ends;
    public int leg;
    float waits, taps;

    public RiverPilot(RiverCrew crew, string[] through)
    {
        this.crew = crew;
        this.through = through;
        yaw = crew.raft.yaw;
    }

    void Turns(float toYaw, float toPitch, float dt, float quick)
    {
        float off = Mathf.Repeat(toYaw - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        yaw += Mathf.Clamp(off * 2.4f, -quick, quick) * dt;
        pitch += Mathf.Clamp((toPitch - pitch) * 2.4f, -quick, quick) * dt;
    }

    float YawTo(Vector3 p) => Mathf.Atan2(p.x - crew.Eye.x, p.z - crew.Eye.z);

    float PitchTo(Vector3 p)
    {
        var way = p - crew.Eye;
        return Mathf.Atan2(way.y, Mathf.Sqrt(way.x * way.x + way.z * way.z));
    }

    Vector3 Next(float on)
    {
        var run = crew.raft.run;
        int k = Mathf.Min(leg, through.Length - 1);
        int arm = run.ArmNamed(through[k]);
        run.On(arm, crew.raft.at.x, crew.raft.at.z, out var here);
        while (leg < through.Length - 1 && here.along > run.LongOf(arm) - 1.5f)
        {
            leg++;
            arm = run.ArmNamed(through[leg]);
            run.On(arm, crew.raft.at.x, crew.raft.at.z, out here);
        }
        ends = leg == through.Length - 1 && here.along > run.LongOf(arm) - 1.5f;
        float left = here.along + on;
        k = leg;
        while (k < through.Length - 1 && left > run.LongOf(arm))
        {
            left -= run.LongOf(arm);
            k++;
            arm = run.ArmNamed(through[k]);
        }
        var points = run.arms[arm].points;
        for (int i = 1; i < points.Length; i++)
        {
            var a = points[i - 1].at;
            var b = points[i].at;
            float m = Mathf.Sqrt((b.x - a.x) * (b.x - a.x) + (b.z - a.z) * (b.z - a.z));
            if (left <= m || i == points.Length - 1) return Vector3.Lerp(a, b, Mathf.Clamp01(left / m)) + Vector3.up * points[i].deep;
            left -= m;
        }
        return crew.raft.at;
    }

    BodyAsks Takes(BodyAsks asks, Vector3 lies, float dt)
    {
        var p = crew.raft.Out(lies.x, lies.y, lies.z);
        Turns(YawTo(p), PitchTo(p), dt, 2.6f);
        asks.yaw = yaw;
        asks.pitch = pitch;
        var way = p - crew.Eye;
        taps += dt;
        if (Vector3.Dot(way.normalized, crew.Looks) > 0.985f && way.magnitude < RiverCrew.Takes - 0.1f) asks.right = taps % 0.6f > 0.3f;
        else if (way.magnitude > 1.9f) asks.ahead = 0.8f;
        return asks;
    }

    public BodyAsks Asks(float dt)
    {
        var raft = crew.raft;
        var asks = new BodyAsks { yaw = yaw, pitch = pitch };
        if (raft.falls > 0f || crew.where != RiverWhere.Aboard) return asks;
        var next = Next(ahead);
        if (raft.mast > 0f && !raft.mastBroken)
        {
            var p = raft.Out(0f, 1.2f, RiverRaft.MastAt);
            Turns(YawTo(p), PitchTo(p), dt, 1.6f);
            asks.yaw = yaw;
            asks.pitch = pitch;
            var way = p - crew.Eye;
            if (way.magnitude > 1.5f) asks.ahead = 0.8f;
            else asks.left = asks.right = Vector3.Dot(way.normalized, crew.Looks) > 0.85f;
            return asks;
        }
        if (!crew.lamp.lit && !crew.lamp.lost && raft.whiteHere < 0.1f)
        {
            waits += dt;
            if (waits < 3f) return asks;
            if (crew.lamp.holder != crew) return Takes(asks, crew.lamp.hangs ? new Vector3(0.95f, 0.36f, 1.75f) : new Vector3(crew.lamp.lies.x, 0.17f, crew.lamp.lies.z), dt);
            var ember = raft.Out(RiverCrew.EmberStands.x, RiverCrew.EmberStands.y, RiverCrew.EmberStands.z);
            Turns(YawTo(ember), PitchTo(ember), dt, 2f);
            asks.yaw = yaw;
            asks.pitch = pitch;
            if ((ember - crew.Eye).magnitude > 1.8f) asks.ahead = 0.7f;
            else asks.left = asks.right = true;
            return asks;
        }
        waits = 0f;
        if (crew.lamp.holder == crew)
        {
            var hook = raft.Out(0.95f, 0.45f, 1.75f);
            Turns(YawTo(hook), PitchTo(hook), dt, 2f);
            asks.yaw = yaw;
            asks.pitch = pitch;
            taps += dt;
            asks.left = asks.right = Vector3.Dot((hook - crew.Eye).normalized, crew.Looks) > 0.98f && taps % 0.6f > 0.3f;
            return asks;
        }
        if (crew.high < 1.15f)
        {
            Turns(YawTo(next), crew.high < 0.8f ? 0.5f : 0.1f, dt, 1.2f);
            asks.yaw = yaw;
            asks.pitch = pitch;
            asks.ahead = 1f;
            asks.left = asks.right = true;
            return asks;
        }
        raft.run.At(raft.at.x, raft.at.y, raft.at.z, out var here);
        bool shallow = here.deep < 2.3f || crew.does == RiverDoes.Poles && here.deep < 2.6f;
        if (shallow && !crew.Has(RiverHeld.Pole)) return Takes(asks, new Vector3(-0.98f, 0.12f, Mathf.Clamp(crew.on.z, -1f, 1f)), dt);
        if (!shallow && !crew.Has(RiverHeld.Paddle) && !crew.Has(RiverHeld.Pole) || here.deep > 2.9f && !crew.Has(RiverHeld.Paddle)) return Takes(asks, new Vector3(0.98f, 0.12f, Mathf.Clamp(crew.on.z, -1.1f, 0f)), dt);
        var to = new Vector2(next.x - raft.at.x, next.z - raft.at.z).normalized;
        var past = raft.vel - raft.run.Current(raft.at.x, raft.at.y, raft.at.z);
        float across = raft.vel.x * to.y - raft.vel.y * to.x;
        var wants = new Vector2(to.x - to.y * across * 0.7f, to.y + to.x * across * 0.7f);
        Turns(Mathf.Atan2(wants.x, wants.y), -0.1f, dt, 1.3f);
        asks.yaw = yaw;
        asks.pitch = pitch;
        asks.left = asks.right = Mathf.Abs(across) > 0.35f || Vector2.Dot(past, to) < 0.75f * eases;
        return asks;
    }
}
