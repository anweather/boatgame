export function boxed(town, small) {
  const { facts: { canopies, lamps, water, aloft, flora, sets, sections } } = town, own = sections.lampseen;
  if (sets) return Promise.resolve(null);
  return new Promise((done) => {
    const worker = new Worker(new URL('airworker.17b81f582e.js', import.meta.url), { type: 'module' }), ends = (box) => (worker.terminate(), done(box));
    worker.onmessage = ({ data }) => ends(data);
    worker.onerror = () => ends(null);
    worker.postMessage({ small, town: { facts: { canopies, lamps, water, aloft, flora: !!flora, sections: { lampseen: own } }, grids: town.grids.slice(0, 1).map(({ x, z, step, wide, deep }) => ({ x, z, step, wide, deep })), seen: own ? town.section('lampseen').slice() : null } });
  });
}
