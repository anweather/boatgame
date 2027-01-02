// What lies in a player's own entry of a kept world of the people's matters: which were opened, when, by which way and whether typed or tapped; which closed ones were shown; who was answered with silence or left in the middle of a sentence. It is the one door to the page's own check of it (../minds/matters.js), so that a world is read by the same rule on both sides.
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('matters.js', d))));
export const { mattersIn } = await import(new URL('matters.js', home).href);
