// For whoever watches somebody play (#watched): when each thing was first done and where they stood still for more than twenty seconds, on the player's own screen at the end and nowhere else; nothing is sent.
const Still = 20, Moves = 0.6;
export const Firsts = { up: 'Got up', near: 'Came to a log', closed: 'Closed a hand on it', carried: 'Carried it', early: 'Tried the mast too early', log: 'First log in', logs: 'Both logs in', mast: 'Mast stood', aboard: 'On the raft', oar: 'Took the oar', off: 'Left the beach', patch: 'The small gust came', band: 'The dark water came', broke: 'The mast broke', sea: 'Fell in the sea', rowed: 'Rowed', dock: 'Ashore at the dock', met: 'Raised a hand back' };

export class Watched {
  constructor() {
    Object.assign(this, { firsts: {}, stood: [], at: null, since: 0, t: 0, open: null });
  }

  did(what) {
    if (this.firsts[what] !== undefined) return false;
    this.firsts[what] = this.t;
    this.stirs();
    return true;
  }

  stirs() {
    if (this.open) this.open.long = this.t - this.open.from;
    this.open = null;
    this.since = this.t;
  }

  step(dt, at, where) {
    this.t += dt;
    if (!this.at || Math.hypot(at[0] - this.at[0], at[1] - this.at[1]) > Moves) {
      this.at = at;
      this.stirs();
    }
    if (this.t - this.since < Still) return;
    if (!this.open) this.stood.push((this.open = { from: this.since, where, long: 0 }));
    this.open.long = this.t - this.open.from;
  }

  said() {
    return { firsts: { ...this.firsts }, stood: this.stood.map((s) => ({ ...s })), gone: this.t };
  }

  strip() {
    const clock = (s) => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`, long = Math.max(60, this.t), all = Object.entries(this.firsts).sort((a, b) => a[1] - b[1]), e = document.getElementById('strip') ?? document.body.appendChild(Object.assign(document.createElement('section'), { id: 'strip' }));
    e.innerHTML = `<h2>What was done, and when</h2><div class="line">${this.stood.map((s) => `<i class="still" style="left:${(s.from / long) * 100}%;width:${Math.max(0.6, (s.long / long) * 100)}%"></i>`).join('')}${all.map(([, t]) => `<b style="left:${(t / long) * 100}%"></b>`).join('')}</div><ol>${all.map(([k, t]) => `<li><time>${clock(t)}</time>${Firsts[k]}</li>`).join('')}</ol>${this.stood.length ? `<h3>Stood still</h3><ol>${this.stood.map((s) => `<li><time>${clock(s.from)}</time>${Math.round(s.long)} s, ${s.where}</li>`).join('')}</ol>` : '<p>Never stood still for twenty seconds.</p>'}<p class="own">This is on this screen only. Nothing was sent.</p>`;
    e.classList.add('on');
  }
}
