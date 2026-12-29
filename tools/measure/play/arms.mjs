#!/usr/bin/env node
// Each side's hand buttons move only that side's arm (B319, the user: "L1 and L2 should be with the left arm, and R1 and R2 should move the right arm"): Play mode in the open Editor, aboard the raft off the village with both hands empty, looking up at the sky so nothing is aimed at; a gamepad made by the Input System holds each of the left trigger, the left bumper, the right trigger and the right bumper alone, then each side's two together, and reads both wrists in the player's body's frame (its chest's: the curator, 2026-12-12, as the raft rocks more off the bigger home island and the body sways with it; the mean of every frame over six seconds, MeanSeconds: the idle's breathing and the deck's motion move a wrist 0.025 m between two reads, and on the grown home island's start, less sheltered from the swell (C174), the mean of twelve reads over a third of a second still moved 0.024 m) against where they were with nothing held. The other arm's wrist must move under 0.02 m, the pressed side's over 0.2 m.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/arms.mjs
    a line for each button held: how far each wrist moved; then "arms: each side its own" or "arms: NOT each side its own"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

export const OtherArmMost = 0.02, OwnArmLeast = 0.2, MeanSeconds = 6;

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("ArmsPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }
UnityEngine.Vector3 Wrist(int i) { var w = s.Robot != null ? s.Robot.HandAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position; return Body().InverseTransformPoint(w); }
UnityEngine.Transform Body() { var a = s.Robot != null ? s.Robot.GetComponentInChildren<UnityEngine.Animator>(true) : null; var c = a != null ? (a.GetBoneTransform(UnityEngine.HumanBodyBones.UpperChest) ?? a.GetBoneTransform(UnityEngine.HumanBodyBones.Chest)) : null; return c != null ? c : s.transform; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

const held = [
  ['the left trigger', 0, 'leftTrigger = 1f'],
  ['the left bumper', 0, null, 'LeftShoulder'],
  ['the right trigger', 1, 'rightTrigger = 1f'],
  ['the right bumper', 1, null, 'RightShoulder'],
  ['the left trigger and bumper', 0, 'leftTrigger = 1f', 'LeftShoulder'],
  ['the right trigger and bumper', 1, 'rightTrigger = 1f', 'RightShoulder'],
];

async function hold(fields, button) {
  const state = `new UnityEngine.InputSystem.LowLevel.GamepadState { ${fields ?? ''} }${button ? `.WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.${button})` : ''}`;
  await ev(`UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), ${state}); return 1;`);
  await editor.seconds(1.5);
}

const wrists = async () => {
  await ev(`System.AppDomain.CurrentDomain.SetData("arms.mean", null);
System.Collections.IEnumerator Run() { var sum = new double[6]; int n = 0; float end = UnityEngine.Time.time + ${MeanSeconds}f; while (UnityEngine.Time.time < end) { yield return null; var a = Wrist(0); var b = Wrist(1); sum[0] += a.x; sum[1] += a.y; sum[2] += a.z; sum[3] += b.x; sum[4] += b.y; sum[5] += b.z; n++; } for (int j = 0; j < 6; j++) sum[j] /= System.Math.Max(1, n); System.AppDomain.CurrentDomain.SetData("arms.mean", sum); }
UnityEngine.Object.FindFirstObjectByType<FrameMeter>().StartCoroutine(Run()); return 1;`);
  await editor.until('return System.AppDomain.CurrentDomain.GetData("arms.mean") != null;', { seconds: MeanSeconds * 20 + 60, every: 250, what: 'the wrists measured' });
  return (await ev('var m = (double[])System.AppDomain.CurrentDomain.GetData("arms.mean"); return string.Join(",", System.Array.ConvertAll(m, v => v.ToString("R", inv)));')).split(',').map(Number);
};
const apart = (a, b, i) => Math.hypot(a[i * 3] - b[i * 3], a[i * 3 + 1] - b[i * 3 + 1], a[i * 3 + 2] - b[i * 3 + 2]);

let ok = true;
try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 10f && Sailor.Mine != null && Sailor.Mine.boat != null && Islands.Instance != null && Islands.Instance.Ready' });
  await ev(`${editor.madeGone('ArmsPad')} var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("ArmsPad"); ${editor.padsAside('p')} s.TestFacing(s.Yaw, -70f); return 1;`);
  await editor.seconds(1.5);
  const aims = await ev('return (s.AimsAtSomething ? "aims at something" : "aims at nothing") + ", hands " + (s.Holding[0] == null && s.Holding[1] == null ? "empty" : "holding") + (s.Robot != null ? ", the robot body" : ", plain arms");');
  console.log(`aboard the raft, looking up: ${aims}`);
  if (/aims at something|holding/.test(aims)) {
    ok = false;
    const at = await ev('return "a rope to tie " + s.TieAt.HasValue + ", a thing held fast " + (s.LookingAt != null ? s.LookingAt.name : "none") + ", a hand to help " + (s.CouldHelp != null) + ", a loose thing " + s.LooseAt.HasValue + ", a boat to board " + (s.CouldBoard != null);');
    console.log(`NOT  the arms can only be tried with nothing to take: ${at}`);
  }
  for (const [name, side, fields, button] of held) {
    await hold(null, null);
    const rest = await wrists();
    await hold(fields, button);
    const now = await wrists();
    const own = apart(rest, now, side), other = apart(rest, now, 1 - side);
    const good = other < OtherArmMost && own > OwnArmLeast;
    ok &&= good;
    console.log(`${good ? 'ok  ' : 'NOT '} ${name} held: the ${side === 0 ? 'left' : 'right'} wrist moved ${own.toFixed(3)} m (over ${OwnArmLeast}), the ${side === 0 ? 'right' : 'left'} ${other.toFixed(3)} m (under ${OtherArmMost})`);
  }
  await hold(null, null);
} catch (e) {
  ok = false;
  editor.failed(e);
} finally {
  await editor.evaluate(`${editor.madeGone('ArmsPad')} ${editor.padsBack} return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'arms: each side its own' : 'arms: NOT each side its own');
process.exit(ok ? 0 : 1);
