// Makes the web game's site from source, for the commit that is checked out: the page's files, the rules turned from the game's C#, the crossing told by .NET, and the seven places too, each made anew from the code of this commit (tools/walk-page/towns.mjs), so that nothing mended in the game is old in the page. Usage: node tools/web-game/pipeline/made.mjs (needs .NET 8 and Python with Pillow; four minutes the first time)
import { runs } from './lib.mjs';

runs('node', ['tools/web-game/site/make.mjs', '--whole']);
