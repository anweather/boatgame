// Guard (B234, wrapping tools/measure/land/hut.mjs): walked into a hut, its walls holding, rested inside and walked out; the number is how many of its checks were not met.
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'hut', task: 'B234', what: 'a hut walked into, rested in and walked out of', order: 63, tool: 'measure/land/hut.mjs', filmArgs: (folder) => ['--film', folder] });
