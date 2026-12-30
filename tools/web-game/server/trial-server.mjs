// The room server as trial.mjs starts it: the very server, but one address may bring the whole crowd, for a crowd on one machine is all one address.
import { Limits } from './limits.mjs';

Object.assign(Limits.perAddress, { connections: 1000, comes: { most: 5000, each: 500 }, makes: { most: 1000, each: 100 } });
await import('./server.mjs');
