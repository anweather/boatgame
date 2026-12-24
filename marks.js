// Where friends are when they cannot be seen: a small mark in a friend's own colour, at the screen's edge when they are out of view, over the wall or the distance that hides them when they are not; gone within three metres, and while they stand in plain sight nearby.
import { Who } from './friends.js';

const Close = 3, Plain = 28, Margin = 26;

export class Marks {
  constructor(under) {
    this.under = under;
    this.all = new Map();
  }

  clear() {
    for (const m of this.all.values()) m.remove();
    this.all.clear();
  }

  step(friends, { eye, seen, solid, now }) {
    for (const [f, m] of this.all)
      if (!friends.includes(f)) {
        m.remove();
        this.all.delete(f);
      }
    friends.forEach((f, i) => {
      const at = f.figure.head ?? f.figure.at, far = Math.hypot(at[0] - eye[0], at[1] - eye[1], at[2] - eye[2]);
      let m = this.all.get(f);
      if (!m) {
        this.all.set(f, (m = document.createElement('i')));
        m.style.setProperty('--mark', Who[f.who].mark);
        this.under.append(m);
      }
      if (f.askedAt === undefined || now - f.askedAt > 180 + i * 7) {
        f.askedAt = now;
        f.hidden = far > Close && far < 60 && solid.between(eye, at);
      }
      const x = seen[0] * at[0] + seen[4] * at[1] + seen[8] * at[2] + seen[12], y = seen[1] * at[0] + seen[5] * at[1] + seen[9] * at[2] + seen[13], w = seen[3] * at[0] + seen[7] * at[1] + seen[11] * at[2] + seen[15];
      const wide = innerWidth, high = innerHeight, ahead = w > 0.1, u = x / Math.max(Math.abs(w), 0.1), v = y / Math.max(Math.abs(w), 0.1), within = ahead && Math.abs(u) < 0.96 && Math.abs(v) < 0.94;
      m.style.opacity = far < Close || (within && !f.hidden && far < Plain) ? 0 : within ? 0.85 : 1;
      let px = (u * wide) / 2, py = (-v * high) / 2 - (within ? 26 : 0);
      if (!within) {
        if (!ahead) py = Math.max(Math.abs(py), high * 0.12);
        const k = Math.min((wide / 2 - Margin) / Math.max(Math.abs(px), 1), (high / 2 - Margin) / Math.max(Math.abs(py), 1));
        px *= k;
        py *= k;
      }
      m.style.setProperty('--way', `${Math.atan2(py, px)}rad`);
      m.style.setProperty('--points', within ? 'none' : 'block');
      m.style.transform = `translate(${wide / 2 + px}px, ${high / 2 + py}px) scale(${Math.max(0.6, 1.1 - far / 160)})`;
    });
  }
}
