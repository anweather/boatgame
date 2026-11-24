// Guard (B103, wrapping tools/measure/land/gust.mjs): the first trip's gust seen coming; empty-handed it throws you off, holding the tiller you stay aboard; the number is how many of its checks were not met.
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'gust', task: 'B103', what: 'a gust seen coming and held on through', order: 64, tool: 'measure/land/gust.mjs' });
