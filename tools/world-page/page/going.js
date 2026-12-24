// How one goes to a place of the chart in the game itself: the switches the game is started with and the row of its Debug page. going.test.mjs holds each to the game's own code.
export const Rows = { home: 'Go to the village', forest: 'Go to the forest island', valley: 'Go to the valley isle', door: 'Sail to the Evening Door', fly: 'Fly' };
export const Flags = { sailIn: '-sail-in', madeIslands: '-made-islands', door: '-evening-door-rock', doorStart: '-door-start', near: '-near-isle', town: '-town', townStart: '-town-start', allNew: '-all-new' };
const Handed = { 1: 'home', 2: 'cay', 3: 'forest', 4: 'valley', 5: 'near', 6: 'door' };

const winds = ['north', 'north-east', 'east', 'south-east', 'south', 'south-west', 'west', 'north-west'];
export const wind = (bearing) => winds[Math.round((((bearing % 360) + 360) % 360) / 45) % 8];

export function bearing(from, to, around) {
  const x = ((((to.x - from.x + around / 2) % around) + around) % around) - around / 2, z = to.z - from.z;
  return { km: Math.hypot(x, z) / 1000, bearing: ((Math.atan2(x, z) * 180) / Math.PI + 360) % 360 };
}

const flown = (from, name, to, around) => {
  const way = bearing(from, to, around);
  return `then "${Rows.fly}" and go ${wind(way.bearing)} (${Math.round(way.bearing)}°) for ${way.km.toFixed(1)} km from ${name}`;
};

export function going(world, island) {
  const { seed, around, dock, islands } = world, cities = islands.filter((i) => i.city);
  const home = { x: dock[0], z: dock[1] };
  const nearest = [...cities].sort((a, b) => bearing(a, island, around).km - bearing(b, island, around).km)[0];
  const sails = (city) => `${Flags.allNew} ${Flags.sailIn} ${city.city}:${seed}`;
  const otherSeed = nearest && seed !== 1 ? `Only a city's own start takes another seed than 1: ` : '';
  if (island.city) return { start: sails(island), row: `Sail in to the ${island.city} city of seed ${seed}` };
  const kind = island.handed && Handed[island.key];
  if (seed !== 1 && nearest) return { start: sails(nearest), row: flown(nearest, nearest.name, island, around), note: `${otherSeed}the game begins off ${nearest.name}.` };
  if (kind === 'cay') return { start: Flags.allNew, row: 'a new game begins there' };
  if (kind === 'door') return { start: `${Flags.allNew} ${Flags.doorStart}`, row: Rows.door };
  if (kind && Rows[kind]) return { start: Flags.allNew, row: Rows[kind] };
  const flying = bearing(home, island, around);
  if (nearest && bearing(nearest, island, around).km < flying.km) return { start: sails(nearest), row: flown(nearest, nearest.name, island, around) };
  return { start: Flags.allNew, row: `"${Rows.home}", ${flown(home, "the village's dock", island, around)}` };
}

export const goingToTown = (town) => ({ start: `${Flags.allNew} ${Flags.town} ${town.key} ${Flags.townStart}`, row: `Go to the ${town.key.replace(/-/g, ' ')}` });
