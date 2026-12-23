// Listens to P17's page by its levels: sits at two fires in headless Chromium in real time, the first evening's and one where three have come home, records what leaves the page's mixer, and prints how loud each sung line and each silence was. A silence is right when it is as loud as the fire alone and holds a pitch no better than the fire does (its own crackle reaches about 0.7, a voice 0.93 and more). `node making/listen.mjs`, about a minute and a half.
import { createRequire } from "node:module";

const { chromium } = createRequire(process.env.PLAYWRIGHT_FROM || "/")("playwright");
const address = new URL("../index.html", import.meta.url).href;
const browser = await chromium.launch({ args: ["--autoplay-policy=no-user-gesture-required"] });

async function sit(name, guests) {
  const page = await browser.newPage();
  await page.goto(`${address}#a`);
  await page.waitForFunction(() => document.readyState === "complete");
  return page.evaluate(async ({ name, guests }) => {
    Sounds.begin();
    play = newPlay("a", "");
    guests.forEach(g => takeAboard(play, g));
    const lines = fire(play), rate = Sounds.mixer.sampleRate, heard = [], marks = [];
    await Sounds.ready([...lines.map(l => l.clip), "breath", "fire"]);
    const tap = Sounds.mixer.createScriptProcessor(4096, 1, 1);
    let samples = 0;
    tap.onaudioprocess = e => { heard.push(e.inputBuffer.getChannelData(0).slice()); samples += 4096; };
    Sounds.out.connect(tap);
    tap.connect(Sounds.mixer.destination);
    new MutationObserver(() => marks.push([document.getElementById("stage").dataset.fire, samples / rate])).observe(document.getElementById("stage"), { attributes: true, attributeFilter: ["data-fire"] });
    Sounds.bed(["fire"], 1);
    words.innerHTML = '<div id="line"></div>';
    const once = Sounds.once, sung = [];
    Sounds.once = clip => { sung.push([clip, samples / rate]); return once(clip); };
    await Fire.song(lines, guestsWho(play, "home"), document.getElementById("line"));
    const all = new Float32Array(samples);
    heard.forEach((h, i) => all.set(h, i * 4096));
    const db = v => 10 * Math.log10(v + 1e-12);
    const power = (a, b) => { let s = 0; for (let i = a * rate | 0; i < b * rate; i++) s += all[i] ** 2; return s / ((b - a) * rate); };
    const pitched = (a, b) => {
      let most = 0;
      for (let t = a; t + 0.1 < b; t += 0.25) {
        const from = t * rate | 0, n = 2048;
        let none = 0;
        for (let i = 0; i < n; i++) none += all[from + i] ** 2;
        for (let lag = rate / 480 | 0; lag < rate / 100; lag++) {
          let s = 0, other = 0;
          for (let i = 0; i < n; i++) { s += all[from + i] * all[from + i + lag]; other += all[from + i + lag] ** 2; }
          if (lag > rate / 460) most = Math.max(most, (s / Math.sqrt(none * other + 1e-12)) * (none / n > 1e-7 ? 1 : 0));
        }
      }
      return most;
    };
    const report = [`${name}: the fire alone ${db(power(1.5, 4)).toFixed(1)} dB, holds a pitch ${pitched(1.5, 4).toFixed(2)}`];
    for (const [clip, at] of sung) {
      const line = lines.find(l => l.clip === clip);
      if (line) report.push(`  ${clip}: ${db(power(at + 1.1, at + Song[line.line].ends)).toFixed(1)} dB, holds a pitch ${pitched(at + 3, at + 6).toFixed(2)}`);
    }
    marks.forEach(([what, at], i) => {
      const until = marks[i + 1]?.[1];
      if (what === "silence" && until) report.push(`  a silence of ${(until - at).toFixed(1)} s: ${db(power(at + 0.3, until - 0.3)).toFixed(1)} dB, holds a pitch ${pitched(at + 0.4, at + 6).toFixed(2)}`);
    });
    return report.join("\n");
  }, { name, guests });
}

const reports = await Promise.all([sit("the first evening", []), sit("three come home", ["hens", "bell", "boat"])]);
console.log(reports.join("\n"));
await browser.close();
