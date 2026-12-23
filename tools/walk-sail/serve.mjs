// Serves the made page one sails on, on this machine alone. Usage: node tools/walk-sail/serve.mjs [port, 8160]
import { served } from './see.mjs';

console.log((await served(undefined, Number(process.argv[2] ?? 8160))).at);
