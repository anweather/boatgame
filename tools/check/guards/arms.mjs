// Guard (B319, wrapping tools/measure/play/arms.mjs): each side's hand buttons move only that side's arm, empty-handed aboard the raft (the left trigger and bumper the left arm, the right ones the right arm, each alone and each side's two together); the number is the checks not met (the other wrist moved 0.02 m or more, or the pressed side's under 0.2 m).
import { wrapped } from '../../lib/guard.mjs';

export default wrapped({ name: 'arms', task: 'B319', what: 'each side\'s hand buttons move only that side\'s arm', order: 62, tool: 'measure/play/arms.mjs' });
