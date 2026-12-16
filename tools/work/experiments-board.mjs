// The experiments board (T162): docs/research/experiments/board.json drawn as one HTML page for the artifact.
import { readFileSync, writeFileSync } from 'node:fs';

const [, , boardPath = 'docs/research/experiments/board.json', outPath = 'experiments-board.html'] = process.argv;
const rows = JSON.parse(readFileSync(boardPath, 'utf8'));
const notes = (() => { try { return JSON.parse(readFileSync(boardPath.replace(/board\.json$/, 'videos.json'), 'utf8')); } catch { return []; } })();

const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
const statuses = [
  ['running', 'Running'], ['queued', 'Waiting'], ['needs-unity', 'Needs Unity'], ['done', 'Answered'], ['answered', 'Answered'], ['taken', 'Taken into the game'], ['dropped', 'Dropped'],
];
const where = { outside: 'outside Unity', unity: 'in Unity', players: 'with players' };
const count = k => rows.filter(r => r.status === k).length;
const answered = rows.filter(r => ['done', 'answered', 'taken', 'dropped', 'needs-unity'].includes(r.status)).length;
const themes = [...new Set(rows.map(r => r.theme))];
const repo = 'https://github.com/anweather/boatgame';

const bars = statuses.filter(([k]) => count(k)).map(([k, label]) =>
  `<div class="bar"><span class="lab">${label}</span><span class="track"><span class="fill s-${k}" style="width:${(100 * count(k) / rows.length).toFixed(1)}%"></span></span><b>${count(k)}</b></div>`).join('');

const card = r => `<article class="card">
<header><a href="${repo}/issues/${r.issue}">#${r.issue}</a><span class="chip s-${esc(r.status)}">${esc((statuses.find(s => s[0] === r.status) || [, r.status])[1])}</span><span class="where">${esc(where[r.where] || r.where)}</span></header>
<p class="q">${esc(r.question)}</p>
${r.verdict ? `<p class="v"><b>${esc(r.verdict)}.</b> ${esc(r.result)}</p>` : ''}
${r.path ? `<p class="p"><a href="${repo}/blob/develop/${esc(r.path)}">The result</a></p>` : ''}
</article>`;

const sections = themes.map(t => `<section><h2>${esc(t)}</h2><div class="grid">${rows.filter(r => r.theme === t).map(card).join('')}</div></section>`).join('');
const videos = notes.length ? `<section><h2>The videos read</h2><ul class="vids">${notes.map(n => `<li><b>${esc(n.theme)}</b> <a href="${esc(n.url)}">${esc(n.title)}</a> <span>${esc(n.numbers)}</span></li>`).join('')}</ul></section>` : '';
const stamp = new Date().toLocaleString('en-US', { timeZone: 'America/Phoenix', dateStyle: 'medium', timeStyle: 'short' });

writeFileSync(outPath, `<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Boat game experiments</title>
<meta name="claude:search" content="A board of small experiments for a co-op sailing game, each one a question raised by reading a rendering or game-design talk. It shows each experiment's status, where it runs and its answer, grouped by theme such as water, sky, land and play. A research tracker or lab notebook.">
<link rel="preconnect" href="https://fonts.googleapis.com"><link href="https://fonts.googleapis.com/css2?family=Source+Serif+4:opsz,wght@8..60,600&family=Inter:wght@400;600&display=swap" rel="stylesheet">
<style>
:root{color-scheme:light dark;--bg:light-dark(#fff,#0f1a22);--ink:light-dark(#121212,#e8eef2);--sea:light-dark(#0e4d6e,#5fb3d9);--panel:light-dark(#e6eff3,#172833);--line:light-dark(#c9d8df,#28404e);--acc:#e3120b}
:root[data-theme=light]{color-scheme:light}:root[data-theme=dark]{color-scheme:dark}
*{box-sizing:border-box;min-width:0}
body{margin:0;background:var(--bg);color:var(--ink);font:16px/1.55 Inter,system-ui,sans-serif;overflow-x:clip}
main{max-width:1240px;margin:0 auto;padding:24px 16px 64px}
.top{background:var(--sea);color:#fff;padding:40px 16px 32px}.top>div{max-width:1240px;margin:0 auto}
h1{font:600 clamp(32px,5vw,52px)/1.05 'Source Serif 4',Georgia,serif;margin:0 0 12px}
.top p{margin:0;max-width:70ch;opacity:.92}
.bars{display:grid;gap:8px;margin:24px 0 8px;max-width:720px}
.bar{display:grid;grid-template-columns:9.5em minmax(0,1fr) 2.5em;align-items:center;gap:10px}
.track{height:14px;background:rgba(255,255,255,.18);border-radius:7px;overflow:hidden;display:block}.fill{display:block;height:100%;border-radius:7px}
.s-running{background:#f5b700}.s-queued{background:#9fb6c3}.s-needs-unity{background:#7b6cf6}.s-done{background:#22a06b}.s-taken{background:#e3120b}.s-dropped{background:#6b7780}
h2{font:600 26px/1.1 'Source Serif 4',Georgia,serif;text-transform:capitalize;margin:40px 0 14px;padding-top:12px;border-top:2px solid var(--ink)}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(100%,340px),1fr));gap:14px}
.card{background:var(--panel);border-radius:10px;padding:14px 16px}
.card header{display:flex;flex-wrap:wrap;gap:8px;align-items:center;font-size:14px}
.card a{color:var(--sea);font-weight:600}
.chip{color:#fff;border-radius:99px;padding:1px 10px;font-size:13px}.chip.s-queued{color:#10202a}.chip.s-running{color:#1a1400}
.where{opacity:.75;font-size:13px}
.q{margin:8px 0 0}.v{margin:10px 0 0;padding-top:8px;border-top:1px solid var(--line)}.p{margin:6px 0 0;font-size:14px}
.vids{padding-left:1.1em}.vids span{opacity:.7;font-size:14px}
.small{font-size:13px;opacity:.75;margin-top:40px}
</style></head><body>
<div class="top"><div><h1>${rows.length} experiments from ${notes.length || 'the'} videos read; ${count('running')} running outside Unity</h1>
<p>Each one is a question raised by a good talk or video on how others draw and play what our game holds. It is answered in isolation, outside Unity first, before anything is built into the game. ${answered} answered so far.</p>
<div class="bars">${bars}</div></div></div>
<main>${sections}${videos}<p class="small">Updated ${esc(stamp)} (Arizona time). Kept by the curator from the research branch's board.json.</p></main>
</body></html>`);
console.log(outPath);
