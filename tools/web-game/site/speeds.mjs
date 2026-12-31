// The speed test played to its end, as the site's own #speed (reached by the line on the first screen) and as the folder that stands alone, which is served here under a folder's name by a server that knows nothing but its files: the line each shows, and that nothing was asked for but its own files. About a minute and a half. Usage: node tools/web-game/site/speeds.mjs <folder for the pictures>
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { dirname, extname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { browsed, moreOf, until } from './browsers.mjs';

const here = dirname(fileURLToPath(import.meta.url)), alone = join(here, 'out-speed'), [folder] = process.argv.slice(2), Kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg', '.webp': 'image/webp' };
mkdirSync(folder, { recursive: true });
const plain = createServer((q, r) => {
  const f = q.url === '/some/where/' ? 'index.html' : q.url.replace('/some/where/', '');
  existsSync(join(alone, f)) && f[0] !== '/' ? r.writeHead(200, { 'content-type': Kinds[extname(f)] }).end(readFileSync(join(alone, f))) : r.writeHead(404).end();
});
await new Promise((r) => plain.listen(0, '127.0.0.1', r));

const b = await browsed({ line: { rate: 30 } }), own = `http://127.0.0.1:${plain.address().port}/some/where/`, wrong = [];
async function plays(name, before) {
  const page = await b.opens('about:blank', { name, phone: true }), asked = [];
  page.on('request', (r) => asked.push(r.url()));
  page.on('requestfailed', (r) => wrong.push(`${name}: ${r.url()} did not come`));
  await before(page);
  const home = name === 'alone' ? own : b.at;
  if (!(await until(page, () => document.getElementById('speed-at'), null, 40000))) wrong.push(`${name}: it did not begin`);
  await page.waitForTimeout(6000);
  await page.screenshot({ path: join(folder, `${name}-goes.png`) });
  if (!(await until(page, () => document.getElementById('speed'), null, 120000))) wrong.push(`${name}: no line`);
  const line = await page.evaluate(() => document.querySelector('#speed p')?.textContent);
  await page.screenshot({ path: join(folder, `${name}-line.png`) });
  await page.click('#speed button');
  await page.waitForTimeout(300);
  const copied = await page.evaluate(() => navigator.clipboard.readText().catch(() => null));
  if (copied !== line) wrong.push(`${name}: copied "${copied}"`);
  const outside = asked.filter((u) => !u.startsWith(home) && !/^(data|blob|about):/.test(u));
  if (outside.length) wrong.push(`${name}: asked for ${outside.slice(0, 3)}`);
  console.log(`${name}: ${line}`);
  return page;
}

await Promise.all([
  plays('site', async (p) => {
    await p.goto(b.at);
    await p.screenshot({ path: join(folder, 'site-first.png') });
    await moreOf(p);
    await p.click('#first-fast');
  }).then(async (p) => {
    await p.click('#speed button:last-child');
    if (!(await until(p, () => document.getElementById('go')?.textContent === 'Play' && !location.hash, null, 15000))) wrong.push('site: no way back');
  }),
  plays('alone', async (p) => {
    await p.goto(own);
    await until(p, () => !document.getElementById('go').hidden);
    await p.screenshot({ path: join(folder, 'alone-first.png') });
    if ((await p.locator('button:visible').allTextContents()).join() !== 'Start') wrong.push('alone: more than one button');
    await p.click('#go');
  }),
]);
wrong.push(...b.said);
console.log(wrong.length ? wrong.join('\n') : 'both played to the end');
await b.close();
plain.close();
process.exit(wrong.length ? 1 : 0);
