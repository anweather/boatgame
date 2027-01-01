// Where she is going, for whoever steers: a line of small dots laid on the water from her bow, bent the way she will turn with the oar as it is held now. It is there while a hand is on the oar and shortly after, and nothing of it is drawn otherwise; it shows and decides nothing.
export const Dots = 7, Every = 1.5, Answers = 0.5, Most = 0.19;
const Lingers = 1.6, Least = 1.4, Bow = 2.2;

export function course(speed, turning, oar, dots = Dots) {
  const pace = Math.max(Least, speed), aims = Math.max(-Most, Math.min(Most, (oar / 30) * Most)), all = [];
  let x = 0, z = Bow, way = 0, rate = turning;
  for (let i = 0; i < dots; i++) {
    for (let k = 0; k < 5; k++) {
      const dt = Every / 5;
      rate += (aims - rate) * Math.min(1, Answers * dt);
      way += rate * dt;
      x += Math.sin(way) * pace * dt;
      z += Math.cos(way) * pace * dt;
    }
    all.push([x, z]);
  }
  return all;
}

export class Ahead {
  constructor(voyage) {
    Object.assign(this, { voyage, at: -9, e: Object.assign(document.createElement('div'), { id: 'ahead', innerHTML: '<i></i>'.repeat(Dots) }) });
    this.dots = [...this.e.children];
    document.body.append(this.e);
  }

  step(steers) {
    const { voyage: v } = this, { row, pose } = v;
    if (steers) this.at = v.clock;
    const on = !!v.works && v.mine.oar && !!row && v.clock - this.at < Lingers;
    if (on !== this.on) this.e.classList.toggle('on', (this.on = on));
    if (!on) return;
    course(Math.hypot(row[7], row[9]), row[28], row[16]).forEach(([x, z], i) => {
      const [a, , b] = pose.out([x, 0, z]), p = v.shownAt([a, v.here.town.facts.water + 0.1, b]), seen = p && p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth && p[1] < innerHeight;
      this.dots[i].style.transform = seen ? `translate(${p[0].toFixed(1)}px, ${p[1].toFixed(1)}px) scale(${(1.15 - i * 0.1).toFixed(2)})` : 'translate(-99px, 0)';
    });
  }

  ends() {
    this.e.remove();
  }
}
