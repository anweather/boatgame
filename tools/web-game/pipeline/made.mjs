// Makes the web game's site from source, for the commit that is checked out: the page's files, the rules turned from the game's C#, the crossing told by .NET. The four places alone come made, from the newest commit of pages/walk, which this fetches: The Cay's ground is measured by a tool no hosted machine has. Usage: node tools/web-game/pipeline/made.mjs (needs .NET 8; two minutes the first time)
import { runs, asks } from './lib.mjs';

runs('git', ['fetch', '--quiet', '--depth', '1', '--no-tags', 'origin', '+refs/heads/pages/walk:refs/remotes/origin/pages/walk']);
console.log(`the places are those of pages/walk ${asks('git', ['rev-parse', 'origin/pages/walk'])}`);
runs('node', ['tools/web-game/site/make.mjs', '--whole']);
