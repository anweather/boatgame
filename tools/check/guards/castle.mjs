// Guard (B224, wrapping tools/measure/land/poured-castle.mjs): a heap poured by hand, a castle stamped on it, knocked down and walked over; the number is how many of its checks were not met.
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'castle', task: 'B224', what: 'a castle poured by hand, stamped, knocked down', order: 65, tool: 'measure/land/poured-castle.mjs', filmArgs: (folder) => ['--film', folder] });
