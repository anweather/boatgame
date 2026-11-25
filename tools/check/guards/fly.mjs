// Guard (B317, wrapping tools/measure/play/fly.mjs): flying for exploring: both sticks clicked together turn it on where you stand (0 m moved, also from the forest island's beach) and off again, the village to the forest island over open sea at up to 360 m/s, "Stop flying" drops you on the island and into the sea; the number is the checks not met.
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'fly', task: 'B317', what: 'flying turned on where you stand by both sticks, fast over open sea, dropped onto land and into the sea', order: 63, tool: 'measure/play/fly.mjs' });
