// The lamps' light in a town's air (walk-page's light.js), summed on another of the machine's cores (airworker.js) while one sails, so that the picture does not stand still when the town comes. Asked with a town, it gives the same box draw.js would have made; without a worker the page makes it itself.
export function boxed(town, small) {
  const { facts: { canopies, lamps, water, aloft, flora, sets, sections } } = town, own = sections.lampseen;
  if (sets) return Promise.resolve(null);
  return new Promise((done) => {
    const worker = new Worker(new URL('airworker.js', import.meta.url), { type: 'module' }), ends = (box) => (worker.terminate(), done(box));
    worker.onmessage = ({ data }) => ends(data);
    worker.onerror = () => ends(null);
    worker.postMessage({ small, town: { facts: { canopies, lamps, water, aloft, flora: !!flora, sections: { lampseen: own } }, grids: town.grids.slice(0, 1).map(({ x, z, step, wide, deep }) => ({ x, z, step, wide, deep })), seen: own ? town.section('lampseen').slice() : null } });
  });
}
