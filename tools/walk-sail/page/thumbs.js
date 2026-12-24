// What two thumbs or the keys push while one has hold: the left the steering oar, side to side, which stays where it is left; the right the sheet, out to ease and in to haul. In the game's own way (SailorHands); no button is added.
const Rests = 9, Whole = 52;

export class Thumbs {
  constructor() {
    this.oar = this.sheet = null;
  }

  pushed(keys) {
    const has = (...k) => (k.some((c) => keys.has(c)) ? 1 : 0), of = (t, along) => {
      if (!t) return 0;
      const far = along === 'x' ? t.x - t.x0 : t.y0 - t.y, much = (Math.abs(far) - Rests) / Whole;
      return much <= 0 ? 0 : Math.sign(far) * Math.min(1, much);
    };
    return { steer: Math.max(-1, Math.min(1, has('KeyD', 'ArrowRight') - has('KeyA', 'ArrowLeft') + of(this.oar, 'x'))), haul: Math.max(-1, Math.min(1, has('KeyW', 'ArrowUp') - has('KeyS', 'ArrowDown') + of(this.sheet, 'y'))) };
  }
}
