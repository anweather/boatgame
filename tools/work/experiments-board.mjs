// The experiments board (T162): docs/research/experiments/board.json, the research's ontology and its notes drawn as one HTML page for the artifact, opening on how mature each part of the game is.
import { readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { allTags, openStatuses, readNotes } from './ontology.mjs';

const [, , boardPath = 'docs/research/experiments/board.json', outPath = 'experiments-board.html'] = process.argv;
const research = path.dirname(path.dirname(boardPath));
const rows = JSON.parse(readFileSync(boardPath, 'utf8'));
const tryJson = (file, empty) => { try { return JSON.parse(readFileSync(file, 'utf8')); } catch { return empty; } };
const videos = tryJson(path.join(path.dirname(boardPath), 'videos.json'), []);
const onto = tryJson(path.join(research, 'ontology.json'), { levels: [], checks: [], areas: [] });
const notes = (() => {
  try { return readNotes(path.dirname(path.dirname(research))); } catch { return []; }
})();

const esc = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
const repo = 'https://github.com/anweather/boatgame';
const statuses = [
  ['running', 'Running'], ['queued', 'Waiting'], ['needs-unity', 'Needs Unity'], ['done', 'Answered'], ['answered', 'Answered'], ['taken', 'Taken into the game'], ['dropped', 'Dropped'],
];
const statusWord = (k) => (statuses.find((s) => s[0] === k) || [, k])[1];
const where = { outside: 'outside Unity', unity: 'in Unity', players: 'with players' };
const count = (k) => rows.filter((r) => r.status === k).length;
const isOpen = (r) => openStatuses.includes(r.status);
const answered = rows.filter((r) => !isOpen(r)).length;

const levels = onto.levels.length ? onto.levels : [0, 1, 2, 3, 4].map((level) => ({ level, word: String(level), meaning: '' }));
const word = (l) => (levels.find((x) => x.level === l) || { word: String(l) }).word;
const tags = allTags(onto).map((t) => {
  const ex = rows.filter((r) => (r.tags ?? []).includes(t.id));
  return { ...t, open: ex.filter(isOpen).length, done: ex.filter((r) => !isOpen(r)).length, experiments: ex.map((r) => r.issue), notes: notes.filter((n) => n.tags.includes(t.id)).map((n) => n.file) };
});
const areaName = Object.fromEntries(onto.areas.map((a) => [a.id, a.name]));
const mean = (list) => list.reduce((s, t) => s + t.level, 0) / (list.length || 1);
const areas = onto.areas.map((a) => {
  const own = tags.filter((t) => t.area === a.id).sort((x, y) => x.level - y.level || x.name.localeCompare(y.name));
  return { ...a, tags: own, mean: mean(own), counts: levels.map((l) => own.filter((t) => t.level === l.level).length) };
}).sort((x, y) => x.mean - y.mean || x.name.localeCompare(y.name));
const totals = levels.map((l) => tags.filter((t) => t.level === l.level).length);
const weakest = tags.filter((t) => t.open > 0).sort((x, y) => x.level - y.level || y.open - x.open || x.name.localeCompare(y.name)).slice(0, 5);

const seg = (counts, all) => counts.map((c, i) => (c ? `<span class="seg l${levels[i].level}" style="flex-grow:${c}" title="${c} ${esc(levels[i].word)}"></span>` : '')).join('') || `<span class="seg" style="flex-grow:${all || 1}"></span>`;
const cell = (t) => `<button class="tag l${t.level}${t.checked === 'unknown' ? ' unknown' : ''}" data-tag="${esc(t.id)}" title="${esc(t.why)}">
<span class="tn">${esc(t.name)}</span><span class="tl">${t.level} ${esc(word(t.level))}${t.checked === 'unknown' ? ' <span class="q" aria-label="not checked">?</span>' : ''}</span>${t.open || t.done ? `<span class="tx">${[t.open ? `${t.open} open` : '', t.done ? `${t.done} answered` : ''].filter(Boolean).join(' · ')}</span>` : ''}</button>`;
const areaRow = (a) => `<section class="area"><div class="sum"><h3>${esc(a.name)}</h3><p class="aw">${esc(a.what)}</p><div class="mini" role="img" aria-label="${a.counts.map((c, i) => `${c} ${levels[i].word}`).join(', ')}">${seg(a.counts, a.tags.length)}</div><p class="am">${a.tags.length} things, on average ${a.mean.toFixed(1)}${a.research ? '' : ' · no research yet'}</p></div><div class="cells">${a.tags.map(cell).join('')}</div></section>`;
const legend = `<div class="legend">${levels.map((l) => `<div class="lg"><span class="sw l${l.level}">${l.level}</span><span><b>${esc(l.word)}</b> ${esc(l.meaning)}</span></div>`).join('')}<div class="lg"><span class="sw unknown-sw">?</span><span><b>not checked</b> nobody has compared it with anything yet, so its level is a guess.</span></div></div>`;
const table = `<details class="tbl"><summary>All ${tags.length} things as a table</summary><div class="scroll"><table><thead><tr><th>Part of the game</th><th>Thing</th><th>Level</th><th>How we know</th><th>Open</th><th>Answered</th></tr></thead><tbody>${areas.flatMap((a) => a.tags.map((t) => `<tr><td>${esc(a.name)}</td><td>${esc(t.name)}</td><td>${t.level} ${esc(word(t.level))}</td><td>${esc(t.checked)}</td><td>${t.open}</td><td>${t.done}</td></tr>`)).join('')}</tbody></table></div></details>`;

const maturity = `<section id="v-maturity" class="view">
<div class="intro"><h2 class="vh">How mature each part of the game is</h2>
<p class="lead">${tags.length} things across ${areas.length} parts of the game: ${totals.map((c, i) => `<b>${c}</b> ${esc(levels[i].word)}`).join(', ')}.</p>
<div class="mini big" role="img" aria-label="${totals.map((c, i) => `${c} ${levels[i].word}`).join(', ')}">${seg(totals, tags.length)}</div>
<p class="lead2">Where research could raise the game most (the weakest things with experiments still open):</p>
<ol class="weak">${weakest.map((t) => `<li><button class="link" data-tag="${esc(t.id)}">${esc(t.name)}</button> <span class="dim">(${esc(areaName[t.area])}; ${t.level} ${esc(word(t.level))}; ${t.open} open)</span></li>`).join('')}</ol>
${legend}
<p class="dim">Weakest parts first; in each, the weakest things first. Tap a thing to see why, its videos and its experiments.</p></div>
<div class="areas">${areas.map(areaRow).join('')}</div>
${table}
</section>`;

const card = (r) => `<article class="card">
<header><a href="${repo}/issues/${r.issue}">#${r.issue}</a><span class="chip s-${esc(r.status)}">${esc(statusWord(r.status))}</span><span class="where">${esc(where[r.where] || r.where)}</span></header>
<p class="q">${esc(r.question)}</p>
${r.verdict ? `<p class="v"><b>${esc(r.verdict)}.</b> ${esc(r.result)}</p>` : ''}
${r.path ? `<p class="p"><a href="${repo}/blob/develop/${esc(r.path)}">The result</a></p>` : ''}
${(r.tags ?? []).length ? `<p class="tg">${r.tags.map((t) => `<button class="chiptag" data-tag="${esc(t)}">${esc((tags.find((x) => x.id === t) || { name: t }).name)}</button>`).join('')}</p>` : ''}
</article>`;
const themes = [...new Set(rows.map((r) => r.theme))];
const byLabel = [...new Set(statuses.map(([, label]) => label))].map((label) => [statuses.find((x) => x[1] === label)[0], label, statuses.filter((x) => x[1] === label).reduce((n, [k]) => n + count(k), 0)]);
const bars = byLabel.filter(([, , c]) => c).map(([k, label, c]) =>
  `<div class="bar"><span class="lab">${label}</span><span class="track"><span class="fill s-${k}" style="width:${(100 * c / rows.length).toFixed(1)}%"></span></span><b>${c}</b></div>`).join('');
const experiments = `<section id="v-experiments" class="view" hidden>
<div class="intro"><h2 class="vh">${rows.length} experiments from ${videos.length || 'the'} videos read; ${count('running')} running outside Unity</h2>
<p>Each one is a question raised by a good talk or video on how others draw and play what our game holds. It is answered in isolation, outside Unity first, before anything is built into the game. ${answered} answered so far.</p>
<div class="bars">${bars}</div></div>
${themes.map((t) => `<section><h2>${esc(t)}</h2><div class="grid">${rows.filter((r) => r.theme === t).map(card).join('')}</div></section>`).join('')}
</section>`;
const noteByUrl = Object.fromEntries(notes.map((n) => [n.url, n]));
const videoList = `<section id="v-videos" class="view" hidden>
<div class="intro"><h2 class="vh">The videos read</h2><p>${videos.length || notes.length} talks and videos, each read against our game.</p></div>
<ul class="vids">${(videos.length ? videos : notes.map((n) => ({ theme: n.file.split('-')[0], title: n.title, url: n.url, numbers: '' }))).map((v) => {
  const n = noteByUrl[v.url];
  return `<li><b>${esc(v.theme)}</b> <a href="${esc(v.url)}">${esc(v.title)}</a> <span>${esc(v.numbers)}</span>${n ? ` <span class="tg">${n.tags.map((t) => `<button class="chiptag" data-tag="${esc(t)}">${esc((tags.find((x) => x.id === t) || { name: t }).name)}</button>`).join('')}</span>` : ''}</li>`;
}).join('')}</ul></section>`;

const data = {
  levels, checks: onto.checks ?? [], areaName, repo,
  tags: Object.fromEntries(tags.map((t) => [t.id, { name: t.name, area: t.area, what: t.what, level: t.level, why: t.why, checked: t.checked, evidence: t.evidence, notes: t.notes, experiments: t.experiments }])),
  notes: Object.fromEntries(notes.map((n) => [n.file, { title: n.title, url: n.url }])),
  experiments: Object.fromEntries(rows.map((r) => [r.issue, { q: r.question, s: statusWord(r.status), open: isOpen(r), v: r.verdict, r: r.result, w: where[r.where] || r.where }])),
};
const stamp = new Date().toLocaleString('en-US', { timeZone: 'America/Phoenix', dateStyle: 'medium', timeStyle: 'short' });
const script = `
const D = JSON.parse(document.getElementById('data').textContent);
const e = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
const views = ['maturity', 'experiments', 'videos'];
function show(v) {
  if (!views.includes(v)) v = 'maturity';
  for (const k of views) {
    document.getElementById('v-' + k).hidden = k !== v;
    const b = document.getElementById('t-' + k);
    b.setAttribute('aria-selected', String(k === v));
  }
}
for (const k of views) document.getElementById('t-' + k).addEventListener('click', () => { history.replaceState(null, '', '#' + k); show(k); });
show(location.hash.slice(1));
const dlg = document.getElementById('detail');
const body = document.getElementById('detail-body');
function link(item) {
  if (/^#\\d+$/.test(item)) return '<a href="' + D.repo + '/issues/' + item.slice(1) + '">experiment ' + e(item) + '</a>';
  if (D.notes[item]) return null;
  if (/\\//.test(item)) return '<a href="' + D.repo + '/blob/develop/' + e(item) + '">' + e(item) + '</a>';
  return e(item);
}
function open(id) {
  const t = D.tags[id];
  if (!t) return;
  const lv = D.levels.find((l) => l.level === t.level) || { word: '', meaning: '' };
  const ck = D.checks.find((c) => c.checked === t.checked);
  const notes = t.notes.map((f) => { const n = D.notes[f]; return '<li>' + (n.url ? '<a href="' + e(n.url) + '">' + e(n.title) + '</a>' : e(n.title)) + ' <a class="dim" href="' + D.repo + '/blob/develop/docs/research/videos/notes/' + e(f) + '">our note</a></li>'; }).join('');
  const ex = t.experiments.map((i) => { const x = D.experiments[i]; return '<li><a href="' + D.repo + '/issues/' + i + '">#' + i + '</a> <span class="chip2' + (x.open ? ' o' : '') + '">' + e(x.s) + '</span> ' + e(x.q) + (x.v ? '<br><b>' + e(x.v) + '.</b> ' + e(x.r) : '') + '</li>'; }).join('');
  const other = t.evidence.filter((x) => !t.experiments.includes(Number(x.slice(1)))).map(link).filter(Boolean);
  body.innerHTML = '<p class="dim">' + e(D.areaName[t.area]) + '</p><h3>' + e(t.name) + '</h3>'
    + '<p><span class="sw l' + t.level + '">' + t.level + '</span> <b>' + e(lv.word) + ':</b> ' + e(lv.meaning) + '</p>'
    + '<p class="why">' + e(t.why) + '</p>'
    + '<p class="dim">What it is: ' + e(t.what) + '</p>'
    + '<p class="dim">How we know: ' + (t.checked === 'unknown' ? '<span class="q">?</span> ' : '') + e(ck ? ck.meaning : t.checked) + '</p>'
    + (notes ? '<h4>Videos read on it</h4><ul>' + notes + '</ul>' : '')
    + (ex ? '<h4>Experiments</h4><ul class="exl">' + ex + '</ul>' : '<p class="dim">No experiment yet.</p>')
    + (other.length ? '<h4>Other evidence</h4><p>' + other.join(', ') + '</p>' : '');
  if (dlg.showModal) dlg.showModal(); else dlg.setAttribute('open', '');
}
document.addEventListener('click', (ev) => { const b = ev.target.closest('[data-tag]'); if (b) open(b.dataset.tag); });
document.getElementById('close').addEventListener('click', () => dlg.close());
dlg.addEventListener('click', (ev) => { if (ev.target === dlg) dlg.close(); });
`;

writeFileSync(outPath, `<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Boat game experiments</title>
<meta name="claude:search" content="How mature each part of a co-op sailing game is, from the sea and sky to villages, sound and play, judged against rendering and game-design talks, with a board of the small experiments each talk raised: their status, where they run and their answers. A research tracker, maturity map or lab notebook.">
<style>
:root{color-scheme:light dark;--bg:light-dark(#fff,#0f1a22);--ink:light-dark(#121212,#e8eef2);--dim:light-dark(#4a5a64,#a9b8c2);--sea:light-dark(#0e4d6e,#5fb3d9);--panel:light-dark(#e6eff3,#172833);--line:light-dark(#c9d8df,#28404e);
--l1:light-dark(#84b9f3,#1757ac);--l2:light-dark(#519ced,#257de0);--l3:light-dark(#2370cd,#6aabf1);--l4:light-dark(#0f4a96,#b6d5f8);
--t1:light-dark(#121212,#fff);--t2:light-dark(#121212,#fff);--t3:light-dark(#fff,#121212);--t4:light-dark(#fff,#121212)}
:root[data-theme=light]{color-scheme:light}:root[data-theme=dark]{color-scheme:dark}
*{box-sizing:border-box;min-width:0}
body{margin:0;background:var(--bg);color:var(--ink);font:16px/1.5 system-ui,-apple-system,'Segoe UI',sans-serif;overflow-x:clip}
.top{background:#0e4d6e;color:#fff;padding:28px 16px 0}.top>div{max-width:1240px;margin:0 auto}
h1{font:600 clamp(26px,4.5vw,44px)/1.1 Georgia,'Times New Roman',serif;margin:0 0 16px}
.tabs{display:flex;gap:4px;flex-wrap:wrap}
.tabs button{font:inherit;font-weight:600;border:0;border-radius:10px 10px 0 0;padding:10px 18px;background:rgba(255,255,255,.16);color:#fff;cursor:pointer}
.tabs button[aria-selected=true]{background:var(--bg);color:var(--ink)}
main{max-width:1240px;margin:0 auto;padding:20px 16px 64px}
.vh{font:600 clamp(22px,3.4vw,32px)/1.15 Georgia,serif;margin:8px 0 10px}
.intro p{max-width:75ch}.lead{font-size:18px;margin:0 0 10px}.lead2{margin:18px 0 4px;font-weight:600}
.dim{color:var(--dim);font-size:14px}
.mini{display:flex;gap:2px;height:10px;border-radius:5px;overflow:hidden;background:var(--line);margin:8px 0 4px}.mini.big{height:18px;max-width:640px;border-radius:6px}
.seg{display:block;height:100%;flex-basis:0}
.seg.l0{background:var(--line)}.l1{background:var(--l1);color:var(--t1)}.l2{background:var(--l2);color:var(--t2)}.l3{background:var(--l3);color:var(--t3)}.l4{background:var(--l4);color:var(--t4)}
.weak{margin:4px 0 14px;padding-left:1.4em}.weak li{margin:2px 0}
.link{font:inherit;color:var(--sea);font-weight:600;background:none;border:0;padding:0;cursor:pointer;text-decoration:underline;text-underline-offset:2px}
.legend{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,260px),1fr));gap:6px 18px;margin:14px 0 10px;font-size:14px}
.lg{display:flex;gap:8px;align-items:flex-start}
.sw{flex:none;display:inline-grid;place-items:center;width:26px;height:22px;border-radius:5px;font-weight:700;font-size:13px}
.sw.l0{background:transparent;border:2px dashed var(--dim);color:var(--ink)}
.unknown-sw{border:2px dotted var(--ink);color:var(--ink);background:transparent}
.areas{display:grid;gap:10px;margin-top:18px}
.area{display:grid;grid-template-columns:minmax(0,250px) minmax(0,1fr);gap:14px;padding:14px 0;border-top:1px solid var(--line)}
.sum h3{margin:0;font-size:18px}.aw{margin:2px 0 0;font-size:13px;color:var(--dim)}.am{margin:0;font-size:13px;color:var(--dim)}
.cells{display:grid;grid-template-columns:repeat(auto-fill,minmax(138px,1fr));gap:6px;align-content:start}
.tag{font:inherit;text-align:left;border:0;border-radius:8px;padding:7px 9px 6px;cursor:pointer;display:flex;flex-direction:column;gap:1px;min-height:62px;outline-offset:2px}
.tag:hover,.tag:focus-visible{outline:2px solid var(--ink)}
.tag.l0{background:transparent;border:2px dashed var(--dim);color:var(--ink)}
.tag.unknown{box-shadow:inset 0 0 0 2px var(--bg)}
.tn{font-weight:600;font-size:14px;line-height:1.25}.tl{font-size:12px;opacity:.95}.tx{font-size:11px;opacity:.9;margin-top:auto}
.q{display:inline-grid;place-items:center;width:16px;height:16px;border-radius:50%;border:1.5px dotted currentColor;font-size:11px;font-weight:700;margin-left:4px}
.tbl{margin-top:24px}.tbl summary{cursor:pointer;font-weight:600}.scroll{overflow-x:auto}
table{border-collapse:collapse;font-size:14px;margin-top:8px;width:100%}th,td{text-align:left;padding:4px 10px 4px 0;border-bottom:1px solid var(--line)}
.bars{display:grid;gap:8px;margin:18px 0 8px;max-width:720px}
.bar{display:grid;grid-template-columns:9.5em minmax(0,1fr) 2.5em;align-items:center;gap:10px}
.track{height:14px;background:var(--panel);border-radius:7px;overflow:hidden;display:block}.fill{display:block;height:100%;border-radius:7px}
.s-running{background:#f5b700}.s-queued{background:#9fb6c3}.s-needs-unity{background:#7b6cf6}.s-done,.s-answered{background:#22a06b}.s-taken{background:#e3120b}.s-dropped{background:#6b7780}
h2{font:600 24px/1.1 Georgia,serif;text-transform:capitalize;margin:36px 0 14px;padding-top:12px;border-top:2px solid var(--ink)}.vh{text-transform:none;border:0;padding:0}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(min(100%,340px),1fr));gap:14px}
.card{background:var(--panel);border-radius:10px;padding:14px 16px}
.card header{display:flex;flex-wrap:wrap;gap:8px;align-items:center;font-size:14px}
a{color:var(--sea)}.card a{font-weight:600}
.chip{color:#fff;border-radius:99px;padding:1px 10px;font-size:13px}.chip.s-queued{color:#10202a}.chip.s-running{color:#1a1400}
.where{color:var(--dim);font-size:13px}
.card .q{all:unset;display:block;margin:8px 0 0}.v{margin:10px 0 0;padding-top:8px;border-top:1px solid var(--line)}.p{margin:6px 0 0;font-size:14px}
.tg{margin:8px 0 0;display:inline-flex;flex-wrap:wrap;gap:4px}
.chiptag{font:inherit;font-size:12px;border:1px solid var(--line);background:var(--bg);color:var(--ink);border-radius:99px;padding:0 8px;cursor:pointer}
.vids{padding-left:1.1em}.vids li{margin:6px 0}.vids>li>span{color:var(--dim);font-size:14px}
dialog{max-width:min(640px,94vw);width:100%;border:0;border-radius:12px;padding:0;background:var(--bg);color:var(--ink);box-shadow:0 10px 40px rgba(0,0,0,.35)}
dialog::backdrop{background:rgba(0,0,0,.45)}
.dbody{padding:18px 20px 20px;max-height:85vh;overflow:auto}.dbody h3{margin:0 0 8px;font:600 24px/1.15 Georgia,serif}.dbody h4{margin:16px 0 4px}
.dbody ul{padding-left:1.1em;margin:4px 0}.dbody li{margin:6px 0}.why{font-size:17px}
#close{float:right;font:inherit;font-size:22px;line-height:1;border:0;background:none;color:var(--ink);cursor:pointer;padding:4px 8px}
.chip2{font-size:12px;border-radius:99px;padding:0 8px;background:var(--panel)}.chip2.o{border:1px solid var(--dim)}
.small{font-size:13px;color:var(--dim);margin-top:40px}
@media (max-width:640px){.area{grid-template-columns:1fr;gap:8px}.cells{grid-template-columns:repeat(auto-fill,minmax(124px,1fr))}.tabs button{padding:9px 12px}}
</style></head><body>
<div class="top"><div><h1>The boat game: how far along it is, and what the research found</h1>
<nav class="tabs" role="tablist"><button id="t-maturity" role="tab">Maturity</button><button id="t-experiments" role="tab">Experiments</button><button id="t-videos" role="tab">Videos</button></nav></div></div>
<main>${maturity}${experiments}${videoList}<p class="small">Updated ${esc(stamp)} (Arizona time). Kept by the curator from the research branch's ontology.json, board.json and notes.</p></main>
<dialog id="detail" aria-label="A thing in the game"><div class="dbody"><button id="close" aria-label="Close">×</button><div id="detail-body"></div></div></dialog>
<script type="application/json" id="data">${JSON.stringify(data).replace(/</g, '\\u003c')}</script>
<script>${script}</script>
</body></html>`);
console.log(outPath);
