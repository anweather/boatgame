// Friends who sit down so that time runs by, as the page shows it (#1667): the game's own rules (rules.js: SittingAsks, SitTogether, SitAsked) are handed this page's sitting and what the friends' pages say of theirs; one page, the one whose name comes first, decides the pace and the others go by what it says; time never goes back, and whoever comes late is brought to where the furthest is. It keeps how far the place's time has run ahead of the clock, and lays the one line at the foot of the picture. It decides nothing itself.
import { PassingTime$, SitAsked$, SitTogether$, SitWords$, SittingAsks$ } from './rules.js';

const Lines = { SitToo: 1, StillUp: 2, GotUp: 3 }, Far = 0.35;

export class Sits {
  constructor(at, touch, clock = () => 0) {
    Object.assign(this, { at, touch, clock, own: SittingAsks$.fresh(), asked: SitAsked$.fresh(), crew: SitTogether$.make(), ids: new Map(), ahead: 0, pace: 1, laid: '' });
  }

  idOf(peer) {
    if (!this.ids.has(peer)) this.ids.set(peer, this.ids.size + 1);
    return this.ids.get(peer);
  }

  says() {
    return [SitWords$.Code(0, this.own.Asks, this.asked.Told, this.own.Roused), Math.round(this.pace * 100) / 100, Math.round(this.ahead * 100) / 100];
  }

  answers(pressed) {
    if (!this.asked.Answered(pressed)) return false;
    this.own.Answers();
    return true;
  }

  waits(walks, dt) {
    return this.asked.WalkWaits(walks, dt);
  }

  step(dt, { seated, lies, yaw, pitch, busy, me, friends, mark }) {
    this.own.Step(seated, lies, (yaw * 180) / Math.PI, (pitch * 180) / Math.PI, dt);
    const all = [...friends].map(([peer, f]) => ({ peer, id: this.idOf(peer), who: f.who, sits: f.said?.sits ?? [0, 1, 0] })), mates = all.map(({ id, sits }) => ({ id, asks: SitWords$.Asks(sits[0]), told: SitWords$.Told(sits[0]) }));
    this.asked.Step(this.own.Asks, busy, mates, dt);
    const first = all.reduce((a, b) => (b.peer < a.peer ? b : a), { peer: me, sits: null }), asking = mates.filter((m) => m.asks).length + (this.own.Asks ? 1 : 0);
    let more = 0;
    if (!first.sits) {
      this.crew.Seats(all.length + 1, asking, 0, dt);
      more = this.crew.StepAshore(all.length + 1, asking, 0, 0, 0, dt, PassingTime$.FastestByDefault, 0, mark ?? 1e9) - dt;
      this.pace = this.crew.passing.Pace;
    } else {
      this.pace = this.own.Asks ? first.sits[1] : 1;
      more = Math.max(0, (this.pace - 1) * dt + (first.sits[2] - this.ahead) * Math.min(1, dt * 2));
    }
    const furthest = Math.max(0, ...all.map(({ sits }) => sits[2])) - this.ahead;
    if (furthest > Far * Math.max(2, this.pace)) more += furthest;
    this.ahead += more;
    this.lays(all);
    return more;
  }

  lays(all) {
    const now = this.asked.Now, whose = (m) => `<b style="color:${m.mark}">${SitWords$.Nobody}</b>`, marks = all.map((m) => ({ ...m, mark: this.markOf(m.who) })), about = marks.find((m) => m.id === this.asked.About);
    let says = '';
    if (now === Lines.SitToo && about) says = `${whose(about)}${SitWords$.SitsDown} <kbd>${this.touch ? 'Tap here' : 'C'}</kbd>`;
    else if (now === Lines.GotUp && about) says = `${whose(about)}${SitWords$.Roused(about.sits[0]) ? SitWords$.LookedUp : SitWords$.GotUp}`;
    else if (now === Lines.StillUp) says = SitWords$.StillUp + marks.filter((m) => !SitWords$.Asks(m.sits[0])).map((m) => whose(m) + (SitWords$.Told(m.sits[0]) ? SitWords$.WasAsked : '')).join(', ');
    if (says && says !== this.laid) this.at.innerHTML = this.laid = says;
    this.at.style.opacity = this.asked.Much.toFixed(2);
    this.at.style.pointerEvents = now === Lines.SitToo ? 'auto' : 'none';
  }
}
