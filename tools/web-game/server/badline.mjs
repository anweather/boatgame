// A bad line for trying things on: a TCP road to the room server that is late, stands still for a while and is cut, by whoever holds it or by itself. `laid(port, { late (ms), more (ms, by chance on top), stops: { every, long }, cuts: { every } })` gives { port, stop(ms), cut(), close() }.
import { connect, createServer } from 'node:net';

export function laid(to, { late = 0, more = 0, stops = null, cuts = null } = {}) {
  const roads = new Set();
  let still = 0;
  const carries = (from, into) => {
    const waits = [];
    let timer = null;
    const goes = () => {
      timer = null;
      while (waits.length && Math.max(waits[0].due, still) <= Date.now()) {
        const { data } = waits.shift();
        if (!into.destroyed) into.write(data);
      }
      if (waits.length) timer = setTimeout(goes, Math.max(1, Math.max(waits[0].due, still) - Date.now()));
    };
    from.on('data', (data) => {
      waits.push({ data, due: Date.now() + late + Math.random() * more });
      timer ??= setTimeout(goes, Math.max(0, waits[0].due - Date.now()));
    });
  };
  const site = createServer((near) => {
    const far = connect(to, '127.0.0.1'), road = [near, far];
    roads.add(road);
    for (const s of road) {
      s.setNoDelay(true);
      s.on('error', () => {});
      s.on('close', () => (roads.delete(road), setTimeout(() => road.forEach((o) => o.destroy()), 2 * (late + more) + 50)));
    }
    carries(near, far);
    carries(far, near);
  });
  const line = {
    stop: (ms) => (still = Date.now() + ms),
    cut: () => [...roads].forEach((r) => r.forEach((s) => s.destroy())),
    close: () => (timers.forEach(clearInterval), line.cut(), site.close()),
  };
  const timers = [stops && setInterval(() => line.stop(stops.long), stops.every), cuts && setInterval(line.cut, cuts.every)].filter(Boolean);
  return new Promise((done) => site.listen(0, '127.0.0.1', () => done(Object.assign(line, { port: site.address().port }))));
}
