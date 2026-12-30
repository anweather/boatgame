// Guard (#1771, unity/docs/first-met.md): each machine's recording of the shaders' forms was made with the words the game has on all the time (tools/lib/always-on.mjs reads them from the code); one made before such a word came makes ready forms nobody draws, and the game stops for each it does draw. The low haze did that. It needs no build, no Editor and no game: some seconds. A machine with no recording has none to be old.
import { root } from '../../lib/machine.mjs';
import { recordingsJudged, staleSaid } from '../../lib/always-on.mjs';

const instead = (m) => (m.instead?.length ? `; not counted: the list its build has instead, ShadersMet, was gathered without ${m.instead.map((w) => `${w.keyword} (${w.forms} forms of shaders that can have it)`).join(', ')}` : '');

export function judged(machines) {
  const old = machines.flatMap((m) => m.stale), words = machines[0].words;
  const lines = [
    `on all the time: ${words.map((w) => w.keyword).join(', ') || 'no word'}`,
    ...machines.flatMap((m) => (m.stale.length ? staleSaid(m.machine, m.stale) : [`${m.machine}: ${m.chapters.length ? `recorded with them in ${m.chapters.join(', ')}` : `nothing is recorded, so nothing is old${instead(m)}`}`])),
  ];
  return { value: old.length, max: 0, pass: old.length === 0, lines };
}

export default {
  name: 'forms-fresh', task: '#1771', what: 'the recording of the shaders was made with the words the game has on all the time', unit: 'words it was made without', order: 96,
  async run() { return judged(recordingsJudged(root)); },
};
