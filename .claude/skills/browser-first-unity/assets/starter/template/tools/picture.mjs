// Takes a picture of the page as it is after some seconds of play, with any Chrome, Chromium or Edge on this machine. The seconds are run through at once, so it is quick and the same each time. Usage: node tools/picture.mjs <out.png> ["at=0,4&turn=90&after=3&walk=0,1&above"] [1280x800]
//   at=x,z where one stands; turn=, look= degrees to the right, up; above[=metres] from above; after= seconds played first; walk=right,ahead held all the while (1 is full speed); jump held; when=moth.fear>0.5 plays on (two minutes at most) until that is so (< > =); only=<thing>; panels shows the cards
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { stops } from './lib.mjs';
import { shared } from './share.mjs';

const [to, how = '', size = '1280x800'] = process.argv.slice(2);
if (!to || to.startsWith('-')) stops('node tools/picture.mjs <out.png> ["at=0,4&turn=90&after=3&above"] [1280x800]');
const places = [process.env.CHROME, '/opt/pw-browsers/chromium', '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome', '/Applications/Microsoft Edge.app/Contents/MacOS/Microsoft Edge', ...['ProgramFiles', 'ProgramFiles(x86)', 'LocalAppData'].flatMap((p) => [`${process.env[p]}\\Google\\Chrome\\Application\\chrome.exe`, `${process.env[p]}\\Microsoft\\Edge\\Application\\msedge.exe`])];
const chrome = places.find((p) => p && existsSync(p)) ?? ['google-chrome', 'chromium', 'chromium-browser', 'microsoft-edge'].find((p) => !spawnSync(p, ['--version']).error) ?? stops('no Chrome, Chromium or Edge found: name one in the variable CHROME');
const folder = mkdtempSync(join(tmpdir(), 'picture-')), page = join(folder, 'index.html');
shared(page);
const said = spawnSync(chrome, ['--headless=new', '--no-sandbox', '--hide-scrollbars', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--enable-logging=stderr', `--user-data-dir=${join(folder, 'as')}`, `--window-size=${size.replace('x', ',')}`, '--virtual-time-budget=1500', `--screenshot=${resolve(to)}`, `${pathToFileURL(page)}?still${how.includes('panels') ? '' : '&bare'}&${how}`], { encoding: 'utf8', timeout: 60000 });
rmSync(folder, { recursive: true, force: true, maxRetries: 5 });
const wrong = said.stderr.split('\n').filter((l) => /CONSOLE.*(?:Error|Uncaught)/.test(l));
if (wrong.length) console.log(wrong.join('\n'));
if (!existsSync(to)) stops(`no picture came:\n${said.stderr.slice(-1500)}`);
console.log(to);
