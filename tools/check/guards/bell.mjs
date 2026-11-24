// Guard (B255, wrapping tools/measure/boats/bell.mjs): the dock's bell struck brings a raft to the berth, struck again while it lies there it sounds flat, the raft taken leaves the berth free for another; the number is how many of its checks were not met.
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'bell', task: 'B255', what: "the dock's bell brings a raft to an empty berth, and only then", order: 66, tool: 'measure/boats/bell.mjs', filmArgs: (folder) => ['--film', folder] });
