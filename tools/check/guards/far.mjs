// Guard (B242): how far you see. On a clear day and on a grey day (the weather held over the view by hand, Sky.force), from 3 m over the sea off the village at ten in the morning, the distance at which the air leaves half of a far shape (the island half lost: AirInPlay.Written.Seen, the model every shader draws by); the number is the smaller of the two against 0.0.10's own (the user: "way too much fog"; B242 asks about twice as far; 0.0.10 measured by this guard on 2026-11-22: 20.0 km and 7.0 km); a failure leaves a picture of each day from the dock.
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { evaluator, fresh, wait } from '../../lib/guard.mjs';

export const before = { clear: 20000, grey: 7000 };
export const days = {
  clear: 'new WeatherCells.Local { humidity = 0.3f }',
  grey: 'new WeatherCells.Local { humidity = 0.8f, overcast = 0.8f, mid = 0.6f }',
};
const ev = evaluator();

async function halfSeen(day) {
  await ev(`SkyInScene.Handed.InScene.force = ${days[day]}; return 1;`);
  await editor.frames(90);
  return Number(await ev('var a = AirInPlay.Written; float lo = 0f, hi = 200000f; for (int i = 0; i < 60; i++) { float m = (lo + hi) * 0.5f; if (a.Seen(m) > 0.5f) lo = m; else hi = m; } return lo.ToString("0", inv);'));
}

export default {
  name: 'far',
  task: 'B242',
  what: 'how far you see on a clear and a grey day, against 0.0.10',
  unit: "times 0.0.10's",
  editor: true,
  order: 40,
  async run() {
    await fresh();
    await ev(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var c = UnityEngine.Camera.main; c.transform.position = Village.Instance.DockHead + way * 400f + up * 3f; c.transform.rotation = UnityEngine.Quaternion.LookRotation(-way, up); return 1;`);
    const clear = await halfSeen('clear');
    const grey = await halfSeen('grey');
    await ev('SkyInScene.Handed.InScene.force = null; return 1;');
    const ratio = Math.min(clear / before.clear, grey / before.grey);
    return {
      value: ratio,
      min: 1.8,
      lines: [
        `a clear day: half of a far shape left at ${(clear / 1000).toFixed(1)} km (0.0.10: ${(before.clear / 1000).toFixed(1)} km)`,
        `a grey day: half left at ${(grey / 1000).toFixed(1)} km (0.0.10: ${(before.grey / 1000).toFixed(1)} km)`,
      ],
    };
  },
  async film(ctx) {
    await ev('var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var c = UnityEngine.Camera.main; c.transform.position = Village.Instance.DockHead + up * 2.5f; c.transform.rotation = UnityEngine.Quaternion.LookRotation(way, up); return 1;');
    for (const day of ['clear', 'grey']) {
      await ev(`SkyInScene.Handed.InScene.force = ${days[day]}; return 1;`);
      await editor.frames(90);
      await editor.capture(path.join(ctx.folder, `far-${day}-from-the-dock.png`));
    }
    await ev('SkyInScene.Handed.InScene.force = null; return 1;');
    return ctx.folder;
  },
};
