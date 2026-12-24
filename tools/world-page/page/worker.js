// One worker holding the game's own C# (WebAssembly): the page hands it the engine's files once, then questions (Maker/Asked.cs) one at a time, and it hands back what is told. An island comes with its picture and its heights, moved and not copied.
import { dotnet } from './engine/dotnet.js';

let game;

async function wake({ files, assembly }) {
  const { getAssemblyExports } = await dotnet
    .withResourceLoader((type, name, uri) => {
      const bytes = files[name];
      if (!bytes) return uri;
      return Promise.resolve(new Response(bytes, { headers: { 'content-type': name.endsWith('.wasm') ? 'application/wasm' : 'application/json' } }));
    })
    .create();
  game = (await getAssemblyExports(assembly)).Program;
}

const asks = {
  wake,
  file: ({ name, bytes }) => game.File(name, bytes),
  begin: ({ seed }) => JSON.parse(game.Begin(seed)),
  island: ({ key, day, most }) => {
    const told = JSON.parse(game.Island(key, day, most));
    return { told, rgba: game.Picture(), heights: game.Heights() };
  },
  ground: ({ key, reach, n, heights }) => game.Ground(key, reach, n, heights),
  rockfall: ({ key }) => JSON.parse(game.Rockfall(key)),
  still: () => JSON.parse(game.Still()),
  creatures: () => JSON.parse(game.Creatures()),
  winds: ({ at }) => JSON.parse(game.Winds(at)),
  day: ({ at }) => JSON.parse(game.Day(at)),
  wants: ({ points }) => Array.from(game.Wants(points)),
  passage: ({ points, boat, at }) => JSON.parse(game.Passage(points, boat, at)),
};

let line = Promise.resolve();
onmessage = ({ data: { id, ask, with: given } }) => {
  line = line.then(async () => {
    try {
      const told = await asks[ask](given ?? {});
      postMessage({ id, told }, told?.rgba ? [told.rgba.buffer, told.heights.buffer] : []);
    } catch (e) {
      postMessage({ id, wrong: String(e?.message ?? e).split('\n')[0] });
    }
  });
};
