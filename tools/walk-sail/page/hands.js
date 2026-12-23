// The hands and feet of somebody at the raft, as sums: where one stands on her, what a thumb or the keys push, and how one gets on and off. In the game's own way (SailorHands): the left hand has the steering oar and it stays where it is left, the right has the sheet, out to ease and in to haul; no button is added. No drawing here.
export const Half = [1.02, 1.82], Seat = [0.6, -1.42], SeatHigh = 1.02, StandHigh = 1.6, Reach = 1.9;
const Mast = [0, 1.4, 0.24], Thumb = 52;

export const near = (local) => Math.hypot(local[0] - Seat[0], local[2] - Seat[1]) < Reach;

export function stepped([x, z], [dx, dz]) {
  let nx = x + dx, nz = z + dz;
  const mx = nx - Mast[0], mz = nz - Mast[1], far = Math.hypot(mx, mz);
  if (far < Mast[2]) [nx, nz] = [Mast[0] + (mx / (far || 1)) * Mast[2], Mast[1] + (mz / (far || 1)) * Mast[2]];
  const over = [Math.abs(nx) - Half[0], Math.abs(nz) - Half[1]];
  return { at: [Math.max(-Half[0], Math.min(Half[0], nx)), Math.max(-Half[1], Math.min(Half[1], nz))], leaves: over[0] > 0.004 || over[1] > 0.004 ? [over[0] > 0 ? Math.sign(nx) : 0, over[1] > 0 ? Math.sign(nz) : 0] : null };
}

export function boards(local, [dx, dz], up) {
  const [x, , z] = local, nx = Math.max(-Half[0], Math.min(Half[0], x)), nz = Math.max(-Half[1], Math.min(Half[1], z)), gap = Math.hypot(x - nx, z - nz), l = Math.hypot(dx, dz);
  if (l < 1e-5 || gap > 0.85 || up < -1.5 || up > 1.75) return null;
  return gap < 0.05 || (dx * (nx * 0.9 - x) + dz * (nz * 0.9 - z)) / l > 0 ? [nx * 0.92, nz * 0.94] : null;
}

export class Thumbs {
  constructor() {
    this.oar = this.sheet = null;
  }

  pushed(keys) {
    const has = (...k) => (k.some((c) => keys.has(c)) ? 1 : 0), of = (t, along) => {
      if (!t) return 0;
      const far = along === 'x' ? t.x - t.x0 : t.y0 - t.y, much = (Math.abs(far) - 9) / Thumb;
      return much <= 0 ? 0 : Math.sign(far) * Math.min(1, much);
    };
    return { steer: Math.max(-1, Math.min(1, has('KeyD') - has('KeyA') + of(this.oar, 'x'))), haul: Math.max(-1, Math.min(1, has('KeyW') - has('KeyS') + of(this.sheet, 'y'))) };
  }
}
