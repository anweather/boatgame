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
// its body. Open microphone; M mutes, the key that says M (on a French keyboard it is not where the English one is).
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

    public string Channel { get; private set; }
    public bool Muted { get; private set; }
    public bool Hears => Channel != null || joining;
    bool joining;
    public string Problem { get; private set; }
    public int Others { get; private set; }
    public int Placed { get; private set; }

    public float HeardLevel => taps.Values.Where(t => t != null).Select(t => t.Level).DefaultIfEmpty(0f).Max();

    public void Inject(string wav)
    {
        if (Channel == null) return;
        VivoxService.Instance.StartAudioInjection(wav);
        Debug.Log("NET VOICE injecting " + wav);
    }

    const float SpeaksFrom = 0.35f, ShoutsAt = 0.85f, TapFrom = 0.03f, TapShouts = 0.2f;

    float LoudOf(int who)
    {
        if (Channel == null) return 0f;
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || c is not NetSailor s || s.Who != who) continue;
            if (!s.IsOwner) return !string.IsNullOrEmpty(s.SignInId) && taps.TryGetValue(s.SignInId, out var tap) && tap != null ? Mathf.InverseLerp(TapFrom, TapShouts, tap.Quick) : 0f;
            foreach (var p in People())
                if (p.IsSelf) return Muted ? 0f : Mathf.InverseLerp(SpeaksFrom, ShoutsAt, (float)p.AudioEnergy);
        }
        return 0f;
    }

    readonly Dictionary<string, VoiceMeter> taps = new();
    bool initialized, busy;
    float nextMatch;

    void Awake()
    {
        Instance = this;
        Shared.SeaLion.loud = LoudOf;
        AudioSettings.OnAudioConfigurationChanged += SpeakersChanged;
    }

    void SpeakersChanged(bool byThePlayer)
    {
        foreach (var p in People()) p.DestroyVivoxParticipantTap();
        taps.Clear();
        nextMatch = GameClock.RealFrameTime + 1f;
    }

    void OnDestroy()
    {
        AudioSettings.OnAudioConfigurationChanged -= SpeakersChanged;
        if (Instance == this)
        {
            Instance = null;
            Shared.SeaLion.loud = null;
        }
    }

    public string Status
    {
        get
        {
            if (Problem != null) return Problem;
            if (Channel == null) return NetWords.VoicesOffline;
            return NetWords.Voices(Muted, taps.Values.Where(m => m != null && m.Speaking).Select(m => m.Who).ToList());
        }
    }

    public static void Configure(AudioSource source, bool horn, float reach = Far, float full = Near)
    {
        float near = horn ? HornNear : full, far = horn ? HornFar : reach;
        source.spatialBlend = 1f;
        source.dopplerLevel = 0f;
        source.spread = 60f;
        source.priority = 0;
        source.rolloffMode = AudioRolloffMode.Custom;
        source.minDistance = near;
        source.maxDistance = far;
        source.volume = Settings.Voices * NewSounds.Unlifted;
        source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, horn ? HornCurve() : Voices.Curve(near, far, Steep));
    }

    static AnimationCurve HornCurve() => new(
        new Keyframe(0f, 1f), new Keyframe(HornNear / HornFar, 1f), new Keyframe(0.4f, 0.35f), new Keyframe(0.7f, 0.1f), new Keyframe(1f, 0f));

    public static float Gain(AudioSource source, float distance) =>
        distance >= source.maxDistance ? 0f : source.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(distance / source.maxDistance);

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
            if (Muted) VivoxService.Instance.MuteInputDevice();
            joining = true;
            await VivoxService.Instance.JoinGroupChannelAsync(channel, ChatCapability.AudioOnly);
            Channel = channel;
            if (Muted) VivoxService.Instance.MuteInputDevice();
            Debug.Log("NET VOICE on, channel " + channel);
        }
        catch (Exception e)
        {
            Problem = NetWords.VoicesFailed;
            Debug.LogWarning("NET VOICE didn't start: " + e);
        }
        finally
        {
            busy = joining = false;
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
        if (kb != null && !MenuRows.Open && KeySayingM(kb).wasPressedThisFrame) ToggleMute();
        if (Channel == null || GameClock.RealFrameTime < nextMatch) return;
        nextMatch = GameClock.RealFrameTime + 0.5f;
        Match();
    }

    UnityEngine.InputSystem.Controls.KeyControl saysM;
    string saysMOn;

    UnityEngine.InputSystem.Controls.KeyControl KeySayingM(UnityEngine.InputSystem.Keyboard kb)
    {
        if (saysM == null || saysM.device != kb || saysMOn != kb.keyboardLayout)
        {
            saysMOn = kb.keyboardLayout;
            saysM = kb.FindKeyOnCurrentKeyboardLayout("M") ?? kb.mKey;
        }
        return saysM;
    }

    public void ToggleMute()
    {
        Muted = !Muted;
        if (!initialized || !VivoxService.Instance.IsLoggedIn) return;
        if (Muted) VivoxService.Instance.MuteInputDevice();
        else VivoxService.Instance.UnmuteInputDevice();
    }

    static float Reach(NetSailor ear, NetSailor speaker, out float full)
    {
        full = Near;
        var boat = ear != null ? ear.Aboard : null;
        if (boat == null) return Far;
        bool rooms = ShipWalk.Walks(boat.design);
        float reach = DeckVoice.Between(DeckVoice.On, boat, ear.Place, speaker.Aboard, speaker.Place, rooms);
        full = DeckVoice.NearOf(reach, ear.Place, speaker.Place, rooms);
        return reach;
    }

    void Match()
    {
        var bodies = new Dictionary<string, NetSailor>();
        NetSailor ear = null;
        foreach (var p in FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
            if (p.IsOwner) ear = p;
            else if (p.IsSpawned && !string.IsNullOrEmpty(p.SignInId)) bodies[p.SignInId] = p;

        int others = 0, placed = 0;
        foreach (var person in People().ToList())
        {
            if (person.IsSelf) continue;
            others++;
            taps.TryGetValue(person.PlayerId, out var meter);
            if (!bodies.TryGetValue(person.PlayerId, out var body))
            {
                if (meter != null)
                {
                    person.DestroyVivoxParticipantTap();
                    taps.Remove(person.PlayerId);
                }
                continue;
            }
            float reach = Reach(ear, body, out float full);
            if (meter == null)
            {
                var tap = person.CreateVivoxParticipantTap("Voice");
                if (tap == null) continue;
                Configure(tap.GetComponent<AudioSource>(), body.Horn, reach, full);
                meter = tap.AddComponent<VoiceMeter>();
                meter.horn = body.Horn;
                meter.reach = reach;
                meter.full = full;
                taps[person.PlayerId] = meter;
            }
            if (meter.horn != body.Horn || meter.reach != reach || meter.full != full)
            {
                meter.horn = body.Horn;
                meter.reach = reach;
                meter.full = full;
                Configure(meter.GetComponent<AudioSource>(), body.Horn, reach, full);
            }
            var anchor = body.VoiceAnchor;
            if (meter.transform.parent != anchor)
            {
                meter.transform.SetParent(anchor, false);
                meter.transform.localPosition = Vector3.zero;
            }
            var heard = meter.GetComponent<AudioSource>();
            float loud = Settings.Voices * NewSounds.Unlifted;
            if (heard != null && heard.volume != loud) heard.volume = loud;
            meter.Speaking = person.SpeechDetected;
            meter.Who = NetWords.Talker(body.OwnerClientId, Unity.Netcode.NetworkManager.ServerClientId);
            placed++;
        }
        Others = others;
        Placed = placed;
    }
}
