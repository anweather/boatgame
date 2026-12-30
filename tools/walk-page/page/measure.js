// Finds how much a phone can draw, by the time its frames truly take and nothing else, as no phone's browser says what its card is doing: the dots drawn for each dot of the page's own measure, how much is drawn (the fine shapes, the people, the sea's fineness, the shadow), and sixty frames a second or thirty. It begins low and rises a step at a time; a step is six in a hundred of a side, too small to see. When frames come late it steps down at once, and settles four steps under what was too much, which leaves the card a quarter of its time to stay cool in; it tries higher again only after minutes. From sixty to thirty it goes once in a place, never back (a screen of ninety beats has ninety, forty-five and thirty, as it can show no even sixty).
const Step = 1.06, Loads = 4, Window = 15, Late = 1.25, Room = 4, First = 0.9, Later = 6, Longest = 600, Gone = 250, Beats = [120, 90, 60].map((n) => 1000 / n), Every = [[2, 4], [1, 2, 3], [1, 2]];
const mean = (list) => list.reduce((a, b) => a + b, 0) / list.length;

export class Measure {
  constructor(small, most = 2) {
    Object.assign(this, { small, most, refresh: 1000 / 60, ticks: [], tick: 0, held: null, slower: 0 });
    this.begins();
  }

  begins() {
    Object.assign(this, { slower: 0, side: this.small ? 1.06 : Math.min(this.most, 2), load: this.small ? 2 : Loads, ceiling: Infinity, heavy: Infinity, waits: 120, calm: 0, since: 0, found: !this.small, took_: [], own: [], drawn: 0, changes: 0, tries: 0 });
  }

  get every() {
    return Every[Beats.indexOf(this.refresh)] ?? Every[2];
  }

  get last() {
    return this.slower >= this.every.length - 1;
  }

  get rate() {
    return Math.round(1000 / this.frame);
  }

  get low() {
    return this.small ? (this.last ? 0.7 : 0.95) : 0.55 * this.top;
  }

  get top() {
    return Math.min(this.most, this.small ? (this.last ? 1.6 : 1.8 * Math.sqrt(Math.min(1, this.frame / 16))) : 2);
  }

  get dots() {
    return this.held?.side ?? this.side;
  }

  get much() {
    return (this.held?.load ?? this.load) / Loads;
  }

  get frame() {
    return this.refresh * this.every[Math.min(this.held?.slower ?? this.slower, this.every.length - 1)];
  }

  due(now) {
    const by = now - this.tick;
    this.tick = now;
    if (by > 3 && by < 60) {
      this.ticks.push(by);
      if (this.ticks.length >= 60) {
        const quick = [...this.ticks].sort((a, b) => a - b)[12];
        const beat = Beats.find((b) => Math.abs(quick / b - 1) < 0.06 && Math.abs(b / this.refresh - Math.round(b / this.refresh)) > 0.1);
        if (beat) this.refresh = beat;
        this.ticks = [];
      }
    }
    return now - this.drawn >= this.frame - Math.min(4, this.refresh / 2);
  }

  took(now, own, busy = 0) {
    const by = now - this.drawn;
    this.drawn = now;
    if (this.held || !(by > 0) || by > Gone) return void (this.took_ = this.own = []);
    this.took_ = [...this.took_, by];
    this.own = [...this.own, own];
    this.since += by / 1000;
    if (this.took_.length < Window) return;
    const late = this.took_.filter((t) => t > this.frame * Late).length / Window, over = Math.min(2, mean(this.took_) / this.frame), script = [...this.own].sort((a, b) => a - b)[Window >> 1], spent = mean(this.took_) * Window / 1000;
    this.took_ = [];
    this.own = [];
    if (late >= 0.3) return this.lowers(over, script);
    this.calm = late > 0.07 ? 0 : this.calm + spent;
    this.waits = Math.max(0, this.waits - spent);
    if (!busy) this.raises(script);
  }

  lowers(over, script) {
    const heavy = script > this.frame * 0.6, { low } = this, long = this.since > 90;
    this.calm = 0;
    if (heavy && this.load > 0) {
      this.heavy = Math.min(this.heavy, this.load);
      this.load--;
      return this.changed();
    }
    if (this.side > low * 1.001) {
      if (!this.troubled) this.failed = this.side;
      this.troubled = true;
      this.side = Math.max(low, this.side / Step ** (over > 1.4 ? 2 : 1));
      return this.changed();
    }
    if (this.load > 1) {
      this.load--;
      return this.changed();
    }
    if (!this.last && this.small) {
      Object.assign(this, { slower: this.slower + 1, ceiling: Infinity, heavy: Infinity, failed: null, troubled: false, found: false, load: 2 });
      return this.changed();
    }
    if (this.load > 0) this.load--;
    if (long) this.changed();
  }

  raises(script) {
    if (this.troubled && this.calm > 0) {
      this.troubled = false;
      this.found = true;
      this.ceiling = Math.max(this.low, Math.min(this.side, this.failed / Step ** Room));
      this.waits = Math.min(Longest, 120 * 2 ** this.tries++);
      if (this.side > this.ceiling) {
        this.side = this.ceiling;
        this.changed();
      }
      return;
    }
    if (this.waits <= 0 && this.found) {
      if (this.ceiling * Step ** 2 < (this.failed ?? Infinity)) this.ceiling = Math.min(this.top, this.ceiling * Step);
      this.heavy = Infinity;
      this.waits = Longest;
    }
    if (this.calm < (this.found ? Later : First)) return;
    const top = Math.min(this.top, this.ceiling);
    if (this.load < Math.min(Loads, this.heavy - 1) && script < this.frame * 0.3 && (this.side >= Math.min(top, 1.3) || this.load < 2)) this.load++;
    else if (this.side < top * 0.999) this.side = Math.min(top, this.side * Step);
    else return;
    this.changed();
  }

  changed() {
    this.changes++;
    this.calm = 0;
    this.since = 0;
  }

  holds(as) {
    this.held = as === true ? { side: this.most, load: Loads, slower: 0 } : as;
  }

  says() {
    return `${this.dots.toFixed(2)} dots, ${this.rate}, ${Math.round(this.much * 4)} of 4`;
  }
}
