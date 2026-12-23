// Plays P17's page through in headless Chromium as whole crews would, on a wide screen and a phone's, with the clock run fast: every screen is pictured and held to the page's rules (its words inside the screen, its buttons in reach, none of the words the host must not say, nothing asked of any other host, nothing kept), and the ship's book is printed. `node making/play.mjs <folder for the pictures> [crew] [wide|tall]`, with Playwright to be found.
import { createRequire } from "node:module";
import { mkdirSync } from "node:fs";
import { fileURLToPath } from "node:url";

const { chromium } = createRequire(process.env.PLAYWRIGHT_FROM || "/")("playwright");
const [out, onlyCrew, onlyScreen] = process.argv.slice(2);
const address = new URL("../index.html", import.meta.url).href;
const Screens = { wide: [1280, 720], tall: [390, 844] };
const NotSaid = /\b(goal|quest|find|you need|missing|lines? left|play a|play b|version)\b/i;
const go = (to, why = "") => ({ to, why }), home = why => go("home", why);
const Crews = {
  singers: { hash: "a", plays: [go("ships", "the masts looked good"), home("she wants to sing it"), go("giant", "what is the first bit?"), home("home, with him"), go("fire", "there is still a gap"), home("to hear the bell"), go("birds", "one more"), home(""), go("east", "sail to the morning")] },
  loners: { hash: "a", no: "No room for hens.", plays: [go("ships", "to look"), home("nothing there"), go("fire", "red lamps"), home("coins"), go("giant", "it breathes!"), home(""), go("birds", "birds"), home(""), ...Array(12).fill([go("farm", "a coin"), home("the coin")]).flat()] },
  readers: { hash: "b", plays: [go("yard", "to see the yard"), home(""), go("ships", "wrecks"), home("the stone said the end"), go("fire", "next stone"), home("sing it"), go("birds", "the last city but one"), home("home"), go("east", "morning is east")] },
  villagers: { hash: "b", raises: true, plays: [...Array(4).fill([go("farm", "work"), home("coins"), go("hermit", "work"), home("coins"), go("pine", "wood"), home("the smokehouse")]).flat(), "enough"] },
  wanderers: { hash: "a", asks: true, plays: [go("ships", "wrecks"), go("east", "what is over there?")] },
};

async function crew(browser, name, screen) {
  const [width, height] = Screens[screen], { hash, plays, no, raises, asks } = Crews[name], faults = new Set(), folder = `${out}/${name}-${screen}`;
  mkdirSync(folder, { recursive: true });
  const context = await browser.newContext({ viewport: { width, height }, permissions: ["clipboard-read", "clipboard-write"] }), page = await context.newPage();
  page.on("pageerror", e => faults.add(`error: ${e.message}`));
  page.on("console", m => m.type() === "error" && faults.add(`console: ${m.text()}`));
  page.on("request", r => /^(file|data|blob):/.test(r.url()) || faults.add(`asked of ${r.url()}`));
  page.on("dialog", d => d.accept());
  await page.clock.install();
  await page.goto(`${address}#${hash}`);
  await page.addStyleTag({ content: "*,*::before,*::after{animation-duration:.01s!important;animation-delay:0s!important;transition-duration:.01s!important;transition-delay:0s!important}" });
  let shots = 0;
  const pass = seconds => page.clock.fastForward(seconds * 1000);
  const see = async what => {
    await page.waitForTimeout(90);
    const found = await page.evaluate(() => {
      const wrong = [], seen = e => e.getClientRects().length && getComputedStyle(e).visibility !== "hidden", holder = document.querySelector("#book:not([hidden])");
      for (const e of document.querySelectorAll("#words:not([hidden]) :is(p,button,input,textarea,label,h1), #table:not([hidden]) :is(aside p,button,textarea,label,svg)")) {
        const r = e.getBoundingClientRect();
        if (seen(e) && !holder && r.width && (r.left < -1 || r.right > innerWidth + 1 || r.top < -1 || r.bottom > innerHeight + 1)) wrong.push(`off the screen: ${e.tagName} "${(e.textContent || e.id).trim().slice(0, 40)}" ${Math.round(r.top)} to ${Math.round(r.bottom)}`);
        if (seen(e) && e.scrollWidth > e.clientWidth + 2 && !["svg", "SPAN"].includes(e.tagName)) wrong.push(`too wide: ${e.tagName} "${e.textContent.slice(0, 40)}"`);
      }
      for (const i of document.images) if (i.complete && !i.naturalWidth) wrong.push(`no picture: ${i.src.split("/").pop()}`);
      if (localStorage.length || sessionStorage.length || document.cookie) wrong.push("something was kept");
      return { wrong, text: document.body.innerText };
    });
    found.wrong.forEach(w => faults.add(`${what}: ${w}`));
    if (NotSaid.test(found.text) && !holderWords(found.text)) faults.add(`${what}: said "${found.text.match(NotSaid)[0]}"`);
    await page.screenshot({ path: `${folder}/${String(++shots).padStart(3, "0")}-${what}.png` });
  };
  const holderWords = text => text.includes("The ship's book");
  const at = () => page.evaluate(() => (!document.getElementById("book").hidden ? "book" : !document.getElementById("table").hidden ? "chart" : document.getElementById("yes") ? "meeting" : document.getElementById("no-because") ? "refused" : document.getElementById("last") ? "last" : document.getElementById("line") ? "fire" : document.getElementById("on") ? "card" : "between"));

  await see("title");
  await page.fill("#names", `the ${name}`);
  await page.click("#on");
  let step = 0, asked = 0, fires = 0, last = "";
  for (let turn = 0; turn < 900; turn++) {
    const now = await at();
    if (now === "book") break;
    if (now === "between") {
      const text = await page.evaluate(() => document.getElementById("words").innerText.trim());
      if (text && text !== last) await see("slow");
      last = text;
      await pass(1);
    } else if (now === "fire") {
      const n = ++fires;
      for (let s = 0; s < 140 && (await page.evaluate(() => document.getElementById("on")?.classList.contains("quiet") ?? false) || s < 2); s++) {
        if (n < 3 ? s % 4 === 1 : n < 9 && s % 12 === 5) await see(`fire-${n}-${String(s).padStart(3, "0")}`);
        await pass(1);
        if (s > 5 && n > 3 && await page.isVisible("#on")) break;
      }
      await see(`fire-${n}-over`);
      await page.click("#on");
      await pass(0.2);
    } else if (now === "meeting") {
      await see("meeting");
      await page.click(no ? "#no" : "#yes");
      await pass(0.2);
    } else if (now === "refused") {
      await page.fill("#said", no);
      await see("refused");
      await page.click("#on");
      await pass(0.2);
    } else if (now === "last") {
      await page.fill("#reply", ["East again.", "Somebody who sings the rest.", "The woman with the hens, the boy, a man with plants."][await page.evaluate(() => play.answers.length)]);
      await see("last-question");
      await page.click("#on");
      await pass(0.2);
    } else if (now === "card") {
      await see("card");
      await page.click("#on");
      await pass(0.2);
    } else {
      if (asks && asked < 2) {
        asked++;
        await page.click("#ask");
        await see("asked");
      }
      const work = raises && await page.$("[data-work]:not([disabled])");
      if (work) {
        await see("can-raise");
        await work.click();
        await see("raised");
        continue;
      }
      const next = plays[step], left = await page.evaluate(() => play.left), sea = await page.evaluate(() => !play.place);
      if (!left) {
        await page.click("#rest");
        await pass(0.2);
        continue;
      }
      if (!next || next === "enough") {
        await page.click("#enough");
        await page.click("#enough");
        await pass(0.2);
        continue;
      }
      if (sea && !await page.evaluate(to => ways(play).includes(to), next.to)) throw new Error(`no way to ${next.to}`);
      await page.locator(`[data-place=${next.to}] .reach`).click({ force: true });
      await page.fill("#why", next.why);
      await see("chart");
      await page.click("#go");
      for (let s = 0; s < 90 && await at() === "chart" && await page.evaluate(() => document.getElementById("table").classList.contains("under-way")); s++) await pass(1);
      if (await page.evaluate(() => play.place || play.stopped)) step++;
      await pass(0.3);
    }
  }
  await see("book");
  await page.click("#copy");
  const copied = await page.evaluate(() => navigator.clipboard.readText());
  await page.evaluate(() => { document.getElementById("book").scrollTop = 1e6; });
  await see("book-end");
  if (await at() !== "book") faults.add("never came to the book");
  await context.close();
  console.log(`${name} ${screen}: ${shots} screens, ${faults.size ? [...faults].map(f => `\n  ${f}`).join("") : "no fault"}`);
  if (screen === "wide") console.log(copied.split("\n").map(l => `    ${l}`).join("\n"));
  return faults.size;
}

const browser = await chromium.launch();
const wanted = Object.keys(Crews).filter(c => !onlyCrew || onlyCrew.split(",").includes(c)).flatMap(c => Object.keys(Screens).filter(s => !onlyScreen || s === onlyScreen).map(s => [c, s]));
const faults = await Promise.all(wanted.map(([c, s]) => crew(browser, c, s).catch(e => { console.log(`${c} ${s}: stopped, ${e.message}`); return 1; })));
await browser.close();
process.exitCode = faults.some(Boolean) ? 1 : 0;
