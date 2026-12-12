// Guard (T49, wrapping net.mjs's switches mode): two copies of the build; the joiner lashes the autopilot peg (B253), strikes the gong, makes an offering at the storm shrine and touches the calm stone (B254), then lets the peg go; the host must see each (the peg lashed and holding, the day moved on, the storm called and sent on) and the joiner hear each and keep the host's hour. The number is how many of those checks were not met; the run must also agree (net.mjs's exit).
import path from 'node:path';
import { wrapped } from '../../lib/guard.mjs';

export function notSeen(out) {
  const lines = out.split(/\r?\n/).filter((l) => /^switches: /.test(l));
  const not = lines.filter((l) => /^switches: NOT/.test(l));
  return { value: lines.length ? not.length : NaN, max: 0, pass: lines.length > 0, lines: lines.map((l) => l.slice(0, 300)) };
}

export default wrapped({
  name: 'switches', task: 'T49', what: 'the peg and the switches worked by a joiner, seen by the host', unit: 'checks not met', order: 72, editorTool: false, build: true,
  tool: 'make/net.mjs', args: (ctx) => [path.join(ctx.folder, 'net'), '120', 'local', 'switches'], measure: notSeen, timeoutSeconds: 400,
});
