using System.Collections;
using System.IO;
using UnityEngine;

// The scripted player (ScriptedPlayer) in the town in the caps, with -hollow in the city in the cave, or in any kept town (-town <place>, the city above the clouds) (-cap-town-try <file>): once the town is laid it does what the file says, in the town's own metres; beside ScriptedPlayer's words: watch <x y z seconds>, glide <how fast the eyes turn, for a film>, sound <name> <seconds, what one hears as a wav>, rate <frames a second at most>, crouch, casts off <part of a name>, casts on, casters, bias <of the sun's shade>. tools/measure/city/cap-town-try.mjs writes such files and reads the answers.
public sealed class CapTownTried : ScriptedPlayer
{
    public const string Flag = "-cap-town-try";

    readonly ShadeTried shade = new();
    float glides;
    Vector3 way;

    protected override Vector3 Corner => HollowInWorld.On ? HollowLaying.Middle : TownInWorld.Asked != null ? TownInWorld.Instance.Corner : CapTownInWorld.Corner;

    protected override float Zero => TownInWorld.Asked != null ? Corner.y : 0f;

    protected override bool Ready => HollowInWorld.On ? HollowInWorld.Instance is { Laid: true, Arriving: false } && (!WaysInWorld.On || WaysInWorld.Instance is { Laid: true, Arriving: false }) : TownInWorld.Asked != null ? TownInWorld.Instance is { Laid: true, Arriving: false } : CapTownInWorld.Instance is { Laid: true, Arriving: false };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } file) || !(CapTownInWorld.On || HollowInWorld.On || TownInWorld.Asked != null)) return;
        new GameObject("The town in the caps tried").AddComponent<CapTownTried>().file = file;
    }

    protected override Vector3 Glided(Sailor s, Vector3 at)
    {
        var eye = s.view.transform.position;
        var wanted = (at - eye).normalized;
        way = glides <= 0f || way == Vector3.zero ? wanted : Vector3.Slerp(way, wanted, 1f - Mathf.Exp(-glides * GameClock.FrameTookSeconds)).normalized;
        return eye + way * 20f;
    }

    protected override IEnumerator Done(string line, string[] w)
    {
        var s = Sailor.Mine;
        switch (w[0])
        {
            case "glide":
                glides = N(w[1]);
                break;
            case "watch":
                var seen = Corner + new Vector3(N(w[1]), N(w[2]), N(w[3]));
                s.TestLook(() => Glided(s, seen));
                yield return GameClock.WaitReal(N(w[4]));
                break;
            case "rate":
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = (int)N(w[1]);
                break;
            case "sound":
                string heard = Path.Combine(Path.GetDirectoryName(file), w[1] + ".wav");
                File.WriteAllText(heard + ".begins", "");
                SoundMeter.Instance.Record(heard, N(w[2]));
                Say(line);
                break;
            case "crouch":
                s.TestMove(new Vector2(0f, 0.3f));
                s.TestRest();
                yield return GameClock.WaitReal(0.15f);
                s.TestMove(Vector2.zero);
                yield return GameClock.WaitReal(1f);
                Say(line);
                break;
            case "casts":
                Say(line + ": " + shade.Casts(w[1] == "on", line.Substring(w[0].Length + w[1].Length + 1).Trim()));
                break;
            case "casters":
                foreach (string one in ShadeTried.Greatest(24)) Say("caster " + one);
                break;
            case "bias":
                shade.Bias(N(w[1]), w.Length > 2 ? N(w[2]) : 1f);
                Say(line);
                break;
            default:
                yield return base.Done(line, w);
                break;
        }
    }
}
