using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Services.Vivox;
using UnityEngine;

// Voices (D1, after crew-build's CrewVoice, its ADR 0009): in an online session every machine joins
// one Vivox group channel named from the session. Vivox does no placing: each other player's voice
// comes through a "participant tap", a 3D AudioSource kept at their sailor's head, so Unity gives the
// direction and the fall-off with distance (crew-build found Vivox's own positional channel gave no
// left and right). Their Vivox id is their Unity sign-in id, which NetSailor shares, so a voice finds
// its body. Open microphone; M mutes.
//
// A voice carries by distance alone (B64), against whatever the sea and the weather are doing: loud
// at arm's length, 3 dB fainter each time the distance doubles, gone past a few boat's lengths. In a
// storm a crew gets close to be heard. A speaker with the horn in hand (Grip.Horn: what a hand holds
// decides, D7) is heard several times as far.
//
// Online sessions only (it needs the same sign-in): a session on one network has no voice.
public class NetVoice : MonoBehaviour
{
    public const float Near = 1f, Far = 26f, Steep = 0.5f, HornNear = 12f, HornFar = 260f, LoudDb = 12f;
    public static readonly float Loud = Noise.Amplitude(LoudDb);

    public static NetVoice Instance { get; private set; }

    /// <summary>The channel this machine is in, or null.</summary>
    public string Channel { get; private set; }
    public bool Muted { get; private set; }
    /// <summary>What went wrong last, for the panel; null when fine.</summary>
    public string Problem { get; private set; }
    /// <summary>Other voices in the channel, and how many are playing from a body.</summary>
    public int Others { get; private set; }
    public int Placed { get; private set; }

    /// <summary>How loud the voices arriving through the taps are (root mean square), for a test.</summary>
    public float HeardLevel => taps.Values.Where(t => t != null).Select(t => t.Level).DefaultIfEmpty(0f).Max();

    /// <summary>For a test with no microphone to speak into: plays a recording (a 48 kHz wav) into this machine's voice.</summary>
    public void Inject(string wav)
    {
        if (Channel == null) return;
        VivoxService.Instance.StartAudioInjection(wav);
        Debug.Log("NET VOICE injecting " + wav);
    }

    readonly Dictionary<string, VoiceMeter> taps = new();
    bool initialized, busy;
    float nextMatch;

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>The state of it in a line, for the panel.</summary>
    public string Status
    {
        get
        {
            if (Problem != null) return Problem;
            if (Channel == null) return "none (voices need an online session)";
            string line = Muted ? "<b>muted</b> (M)" : "on (M mutes)";
            var talking = taps.Values.Where(m => m != null && m.Speaking).Select(m => m.Who).ToList();
            if (talking.Count > 0) line += " · talking: " + string.Join(", ", talking);
            return line + $" · {Placed} of {Others} voices placed";
        }
    }

    public static void Configure(AudioSource source, bool horn)
    {
        float near = horn ? HornNear : Near, far = horn ? HornFar : Far;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.spread = 60f;
        source.priority = 0;
        source.rolloffMode = AudioRolloffMode.Custom;
        source.minDistance = near;
        source.maxDistance = far;
        source.volume = Settings.Voices;
        source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, horn ? HornCurve() : Voices.Curve(near, far, Steep));
    }

    static AnimationCurve HornCurve() => new(
        new Keyframe(0f, 1f), new Keyframe(HornNear / HornFar, 1f), new Keyframe(0.4f, 0.35f), new Keyframe(0.7f, 0.1f), new Keyframe(1f, 0f));

    public static float Gain(AudioSource source, float distance) =>
        distance >= source.maxDistance ? 0f : source.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(distance / source.maxDistance);

    /// <summary>Signs in to Vivox (the Unity sign-in is already done) and joins the session's channel.</summary>
    public async Task Join(string sessionId)
    {
        if (Channel != null || busy) return;
        busy = true;
        Problem = null;
        try
        {
            if (!initialized)
            {
                await VivoxService.Instance.InitializeAsync();
                initialized = true;
            }
            if (!VivoxService.Instance.IsLoggedIn) await VivoxService.Instance.LoginAsync(new LoginOptions { DisplayName = "Sailor" });
            VivoxService.Instance.ParticipantRemovedFromChannel -= Removed;
            VivoxService.Instance.ParticipantRemovedFromChannel += Removed;
            string channel = "boat-" + sessionId;
            await VivoxService.Instance.JoinGroupChannelAsync(channel, ChatCapability.AudioOnly);
            Channel = channel;
            if (Muted) VivoxService.Instance.MuteInputDevice();
            Debug.Log("NET VOICE on, channel " + channel);
        }
        catch (Exception e)
        {
            Problem = "no voice: " + (e.Message.Length > 100 ? e.Message.Substring(0, 100) + "..." : e.Message);
            Debug.LogWarning("NET VOICE didn't start: " + e);
        }
        finally
        {
            busy = false;
        }
    }

    public async Task Leave()
    {
        if (!initialized || busy) return;
        busy = true;
        try
        {
            foreach (var p in People()) p.DestroyVivoxParticipantTap();
            taps.Clear();
            Channel = null;
            Others = Placed = 0;
            if (VivoxService.Instance.IsLoggedIn)
            {
                await VivoxService.Instance.LeaveAllChannelsAsync();
                await VivoxService.Instance.LogoutAsync();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("NET VOICE leaving: " + e.Message);
        }
        finally
        {
            busy = false;
        }
    }

    IEnumerable<VivoxParticipant> People() =>
        Channel != null && VivoxService.Instance.ActiveChannels.TryGetValue(Channel, out var people) ? people : Enumerable.Empty<VivoxParticipant>();

    void Removed(VivoxParticipant p)
    {
        p.DestroyVivoxParticipantTap();
        taps.Remove(p.PlayerId);
    }

    void Update()
    {
        using var cost = Cost.Of("NetVoice.Update");
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.mKey.wasPressedThisFrame) ToggleMute();
        if (Channel == null || GameClock.RealFrameTime < nextMatch) return;
        nextMatch = GameClock.RealFrameTime + 0.5f;
        Match();
    }

    public void ToggleMute()
    {
        Muted = !Muted;
        if (!initialized || !VivoxService.Instance.IsLoggedIn) return;
        if (Muted) VivoxService.Instance.MuteInputDevice();
        else VivoxService.Instance.UnmuteInputDevice();
    }

    // Puts each other voice at its player's head, once that player's sailor is here; and gives it the
    // reach of a plain voice, or of the horn while its speaker has the horn in hand.
    void Match()
    {
        var bodies = new Dictionary<string, NetSailor>();
        foreach (var p in FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
            if (!p.IsOwner && p.IsSpawned && !string.IsNullOrEmpty(p.SignInId)) bodies[p.SignInId] = p;

        int others = 0, placed = 0;
        foreach (var person in People().ToList())
        {
            if (person.IsSelf) continue;
            others++;
            taps.TryGetValue(person.PlayerId, out var meter);
            if (!bodies.TryGetValue(person.PlayerId, out var body))
            {
                // No sailor (yet, or any more): the voice plays plainly in the channel's mix meanwhile.
                if (meter != null)
                {
                    person.DestroyVivoxParticipantTap();
                    taps.Remove(person.PlayerId);
                }
                continue;
            }
            if (meter == null)
            {
                var tap = person.CreateVivoxParticipantTap("Voice");
                if (tap == null) continue;
                Configure(tap.GetComponent<AudioSource>(), body.Horn);
                meter = tap.AddComponent<VoiceMeter>();
                meter.horn = body.Horn;
                taps[person.PlayerId] = meter;
            }
            if (meter.horn != body.Horn)
            {
                meter.horn = body.Horn;
                Configure(meter.GetComponent<AudioSource>(), body.Horn);
            }
            var anchor = body.VoiceAnchor;
            if (meter.transform.parent != anchor)
            {
                meter.transform.SetParent(anchor, false);
                meter.transform.localPosition = Vector3.zero;
            }
            var heard = meter.GetComponent<AudioSource>();
            if (heard != null && heard.volume != Settings.Voices) heard.volume = Settings.Voices;
            meter.Speaking = person.SpeechDetected;
            meter.Who = "player " + body.OwnerClientId;
            placed++;
        }
        Others = others;
        Placed = placed;
    }
}
