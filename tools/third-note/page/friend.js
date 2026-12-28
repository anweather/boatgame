// Two of us in two windows of one computer, humming to each other under water (brief 351): each says twenty times a second where one is and what one hums. Stands in for the game's own players; nothing leaves the machine.
export class Friend {
  constructor(third) {
    this.third = third;
    this.id = Math.random().toString(36).slice(2, 8);
    this.line = new BroadcastChannel('the-third-note');
    this.next = 0;
    this.last = new Map();
    this.line.onmessage = ({ data }) => {
      this.last.set(data.id, performance.now());
      third.hears(data.id, data);
    };
    addEventListener('pagehide', () => this.line.postMessage({ id: this.id, gone: true }));
  }

  step(time, eye, yaw) {
    for (const [id, at] of this.last) if (performance.now() - at > 4000) {
      this.last.delete(id);
      this.third.hears(id, { gone: true });
    }
    if (time < this.next) return;
    this.next = time + 0.05;
    const o = this.third.own;
    this.line.postMessage({ id: this.id, at: [...eye], yaw, ratio: o.ratio, loud: o.loud });
  }
}
