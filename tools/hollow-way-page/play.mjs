// The way in played by somebody who sees one picture at a time and has the keys, nothing else: `node tools/hollow-way-page/play.mjs open <folder> <port>` keeps the page open; `play.mjs <port> "<what they do>"` does it and says where the next picture lies, and only the clock. What they do is a row of: w s a d <seconds> (walk), left right up down <degrees> (look), jump, hold <seconds> (both hands closed while looking on and pressing w), drop, take, wait <seconds>. Their walk is kept in <folder>/walk.json, which they are not shown.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { join } from 'node:path';

const [first, second, third] = process.argv.slice(2);

async function serve(folder, port) {
  mkdirSync(folder, { recursive: true });
  const { opened } = await import('./look.mjs'), { page, said } = await opened({ size: [800, 450], town: true }), walk = [];
  let shot = 0;
  await page.evaluate(() => {
    const h = window.hollow;
    Object.assign(h.state, { walking: true, auto: true });
    h.sized();
    h.frame(1);
  });
  const picture = async (words) => {
    const file = join(folder, `${String(shot++).padStart(3, '0')}.png`);
    await page.locator('#view').screenshot({ path: file, timeout: 60000 });
    const now = await page.evaluate(() => {
      const h = window.hollow, hint = document.getElementById('hint');
      return { clock: h.state.clock, at: h.arr(h.body.at), place: h.rock.PlaceAt(h.body.at.x, h.body.at.y + 0.8, h.body.at.z), torch: h.state.torch, washed: h.body.washed, inTown: !!h.town?.inside, hint: hint.classList.contains('on') ? hint.textContent : '' };
    });
    walk.push({ did: words, ...now });
    writeFileSync(join(folder, 'walk.json'), JSON.stringify(walk));
    return `picture: ${file}\nclock: ${Math.floor(now.clock / 60)} min ${Math.floor(now.clock % 60)} s${now.hint ? `\nwritten on the screen: ${now.hint}` : ''}${now.inTown ? '\nYou have come out. The game ends here.' : ''}${said.length ? `\nerror: ${said.splice(0).join(' ')}` : ''}`;
  };
  console.log(await picture('begins'));
  createServer(async (ask, answer) => {
    let words = '';
    for await (const part of ask) words += part;
    try {
      await page.evaluate((text) => {
        const h = window.hollow, { state } = h, all = text.toLowerCase().match(/[a-z]+|\d+(\.\d+)?/g) ?? [], keys = { w: 'KeyW', s: 'KeyS', a: 'KeyA', d: 'KeyD' };
        const goes = (seconds) => {
          for (let t = 0, k = 0; t < Math.min(seconds, 20); t += 1 / 30, k++) {
            h.step(1 / 30);
            h.goesOut();
            if (k % 10 === 0) h.hands();
          }
        };
        for (let i = 0; i < all.length; i++) {
          const word = all[i], much = Number(all[i + 1]);
          if (keys[word]) {
            state.keys.add(keys[word]);
            goes(much || 1);
            state.keys.clear();
          } else if (word === 'left' || word === 'right') state.yaw += ((word === 'left' ? -1 : 1) * (much || 30) * Math.PI) / 180;
          else if (word === 'up' || word === 'down') state.pitch = Math.max(-1.45, Math.min(1.45, state.pitch + ((word === 'up' ? 1 : -1) * (much || 20) * Math.PI) / 180));
          else if (word === 'jump') {
            state.keys.add('Space');
            state.keys.add('KeyW');
            goes(0.4);
            state.keys.clear();
          } else if (word === 'hold') {
            state.left = state.right = true;
            state.keys.add('KeyW');
            goes(much || 2);
            state.keys.clear();
            state.left = state.right = false;
          } else if (word === 'take' || word === 'drop') {
            state.pressed[word === 'take' ? 'right' : 'left'] = true;
            h.hands();
          } else if (word === 'wait') goes(much || 1);
        }
        for (let i = 0; i < 4; i++) h.frame(0.3);
      }, words);
      answer.end(await picture(words));
    } catch (e) {
      answer.end(`error: ${e.message}`);
    }
  }).listen(Number(port));
}

if (first === 'open') await serve(second, third);
else console.log(await (await fetch(`http://127.0.0.1:${first}`, { method: 'POST', body: second })).text());
