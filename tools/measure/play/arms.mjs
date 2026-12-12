#!/usr/bin/env node
// Each side's hand buttons move only that side's arm (B319, the user: "L1 and L2 should be with the left arm, and R1 and R2 should move the right arm"): Play mode in the open Editor, aboard the raft off the village with both hands empty, looking up at the sky so nothing is aimed at; a gamepad made by the Input System holds each of the left trigger, the left bumper, the right trigger and the right bumper alone, then each side's two together, and reads both wrists in the raft's frame (the mean of twelve reads, the idle's breathing and the deck's motion moving a wrist 0.025 m between two) against where they were with nothing held. The other arm's wrist must move under 0.02 m, the pressed side's over 0.2 m.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/play/arms.mjs
    a line for each button held: how far each wrist moved; then "arms: each side its own" or "arms: NOT each side its own"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }

export const OtherArmMost = 0.02, OwnArmLeast = 0.2;

const pre = `var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("ArmsPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }
UnityEngine.Vector3 Wrist(int i) { var w = s.Robot != null ? s.Robot.HandAt(i) : s.GetComponentInChildren<Arms>(true).Hand(i).position; return s.boat != null ? s.boat.transform.InverseTransformPoint(w) : w; }`;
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

const wristsOnce = async () => (await ev('var a = Wrist(0); var b = Wrist(1); return string.Format(inv, "{0},{1},{2},{3},{4},{5}", a.x, a.y, a.z, b.x, b.y, b.z);')).split(',').map(Number);
const wrists = async () => {
  const sum = [0, 0, 0, 0, 0, 0];
  const n = 12;
  for (let k = 0; k < n; k++) {
    const w = await wristsOnce();
    for (let j = 0; j < 6; j++) sum[j] += w[j] / n;
    await editor.frames(3);
  }
  return sum;
};
const apart = (a, b, i) => Math.hypot(a[i * 3] - b[i * 3], a[i * 3 + 1] - b[i * 3 + 1], a[i * 3 + 2] - b[i * 3 + 2]);

let ok = true;
try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sailor.Mine != null && Sailor.Mine.boat != null && Islands.Instance != null && Islands.Instance.Ready' });
  await ev(`var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("ArmsPad"); ${editor.padsAside('p')} typeof(Sailor).GetField("pitch", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(s, -70f); return 1;`);
  await editor.seconds(1.5);
  const aims = await ev('return (s.AimsAtSomething ? "aims at something" : "aims at nothing") + ", hands " + (s.Holding[0] == null && s.Holding[1] == null ? "empty" : "holding") + (s.Robot != null ? ", the robot body" : ", plain arms");');
  console.log(`aboard the raft, looking up: ${aims}`);
  if (/aims at something|holding/.test(aims)) ok = false;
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
  await ev(`var p = Pad(); if (p != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(p); ${editor.padsBack} return 1;`);
} catch (e) {
  ok = false;
  console.log(`failed: ${e.message}`);
} finally {
  await editor.evaluate(editor.padsBack + ' return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
}
console.log(ok ? 'arms: each side its own' : 'arms: NOT each side its own');
process.exit(ok ? 0 : 1);
