// Serves the made walking page with the crossing in it, on this machine alone. Usage: node tools/walk-sail/serve.mjs [port, 8160] [--two (a stand-in room: two windows of one browser are two friends)] [--bad (that room's line is late and loses words)]
import { Bad, served } from './see.mjs';

const args = process.argv.slice(2), line = args.includes('--bad') ? Bad : args.includes('--two') ? { rate: 30 } : null;
console.log((await served(undefined, Number(args.find((a) => /^\d+$/.test(a)) ?? 8160), line)).at);
