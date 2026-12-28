// One moment of the weather at the kite maker's rock, asked of the game's own C# (weather.js): for the maker of airs.json and for the worker that goes on from it, so that both say the same.
import { worldsOf } from './told.js';

export function rowsOf(rules, worlds) {
  const { TomorrowsKite$, PaceSettings$, WeatherCells_Systems$, Vector4$, Sky$, StormsAfar$ } = rules, told = worldsOf(rules, worlds), pace = PaceSettings$.Default, systems = WeatherCells_Systems$.fresh(), four = () => Array.from({ length: StormsAfar$.Most }, () => Vector4$.fresh());
  return {
    pace,
    row(seed, world) {
      const place = told.stands(seed), a = TomorrowsKite$.Now(seed, place, world, pace, systems), into = four(), life = four(), many = TomorrowsKite$.StormsSeen(seed, place, world, pace, systems, into, life), hour = pace.HourAt_Double_Single_Vector2(world, 0, place), sun = Sky$.SunDirection_Single_Single(hour, TomorrowsKite$.Latitude);
      return { toward: [a.toward.x, a.toward.y], speed: a.speed, gusts: a.gusts, storm: a.storm, rain: a.rain, hour, sun: [sun.x, sun.y, sun.z], storms: into.slice(0, many).map((s, k) => ({ at: [s.x - place.x, s.y - place.y], wide: s.z, whole: s.w, life: [life[k].x, life[k].y, life[k].z] })) };
    },
  };
}
