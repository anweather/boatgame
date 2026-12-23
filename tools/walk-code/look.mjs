// Opens the served quay in a browser, says what went wrong, and pictures it. Usage: node tools/walk-code/look.mjs <out.png> [the page's asks, as by=net&walks] [seconds]
import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright');
const [to, asks = '', seconds = '8'] = process.argv.slice(2);
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
const page = await browser.newPage({ viewport: { width: 1000, height: 600 } }), said = [];
page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
page.on('pageerror', (e) => said.push(e.message));
await page.goto(`http://127.0.0.1:8150/?${asks}`);
await page.waitForFunction(() => window.quay?.life?.all.some((v) => v.last), null, { timeout: 50000 }).catch((e) => said.push(e.message));
await page.waitForTimeout(Number(seconds) * 1000);
console.log(JSON.stringify(await page.evaluate(() => ({ said: document.getElementById('said').textContent, at: quay.at, way: quay.state.way.length, cost: quay.state.cost, words: quay.said?.words, near: Math.min(...quay.life.all.filter((v) => v.last).map((v) => Math.hypot(v.last[0] - quay.at[0], v.last[2] - quay.at[2]))) }))), said);
await page.screenshot({ path: to });
await browser.close();
