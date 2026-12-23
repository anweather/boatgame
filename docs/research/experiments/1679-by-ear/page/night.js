// One night of the listening game as plain sums: its thirty goes from the seed in the page's address, and what the end says of them.
(function (root) {
  const Goes = 10, Ways = ['now', 'made', 'measured'], Aparts = [3, 6, 9], FooledPast = 90;
  const WayNames = { now: 'as the game is now', made: 'with ears made from numbers', measured: 'with measured ears' };

  function units(seed) {
    let a = (seed * 2654435761) >>> 0;
    return () => {
      a = (a + 0x6d2b79f5) >>> 0;
      let t = Math.imul(a ^ (a >>> 15), a | 1);
      t = (t + Math.imul(t ^ (t >>> 7), t | 61)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
  }

  function shuffled(list, unit) {
    const x = list.slice();
    for (let i = x.length - 1; i > 0; i--) {
      const j = Math.floor(unit() * (i + 1));
      [x[i], x[j]] = [x[j], x[i]];
    }
    return x;
  }

  function plan(night) {
    const unit = units(night);
    const start = () => Math.round((unit() < 0.5 ? -1 : 1) * (30 + 150 * unit()));
    const spread = (kinds) => {
      const order = shuffled(kinds, unit);
      return shuffled(Array.from({ length: Goes }, (_, i) => order[i % 3]), unit);
    };
    const wind = spread(Aparts).map((apart) => ({ kind: 'wind', apart, from: start() }));
    const order = shuffled(Ways, unit), first = unit() < 0.5 ? 0 : 1;
    const sides = [];
    order.forEach((way, w) => {
      for (let i = 0; i < (w === 0 ? 4 : 3); i++) sides.push({ way, astern: (i + w + first) % 2 === 1 });
    });
    const reef = shuffled(sides, unit).map(({ way, astern }) => {
      const off = (unit() < 0.5 ? -1 : 1) * 50 * unit();
      return { kind: 'reef', way, astern, from: Math.round(astern ? 180 - off : off) };
    });
    const bell = spread(Ways).map((way) => ({ kind: 'bell', way, from: start() }));
    return { night, louder: night % 2 ? 'away' : 'toward', bellKind: Math.floor(night / 2) % 2 ? 'bright' : 'plain', order: shuffled(Ways, unit), rounds: [wind, reef, bell] };
  }

  const turned = (deg) => ((((deg + 180) % 360) + 360) % 360) - 180;
  const middle = (x) => {
    const s = x.slice().sort((a, b) => a - b), h = s.length >> 1;
    return s.length % 2 ? s[h] : (s[h - 1] + s[h]) / 2;
  };
  const nineInTen = (x) => x.slice().sort((a, b) => a - b)[Math.ceil(x.length * 0.9) - 1];
  const words = ['none', 'once', 'twice', 'three times', 'four times', 'five times', 'six times', 'seven times', 'eight times', 'nine times', 'ten times'];
  const times = (n) => words[n] ?? `${n} times`;

  function sums(answers) {
    const of = (kind, key, is) => answers.filter((a) => a.kind === kind && (key === undefined || a[key] === is));
    const wind = of('wind').map((a) => a.off);
    const by = (kind, key, kinds, wrong) => kinds.map((is) => {
      const x = of(kind, key, is);
      return { is, goes: x.length, wrong: x.filter(wrong).length, off: x.length ? middle(x.map((a) => a.off ?? 0)) : 0, most: x.length ? Math.max(...x.map((a) => a.off ?? 0)) : 0, seconds: x.length ? middle(x.map((a) => a.seconds)) : 0 };
    });
    return {
      windNine: nineInTen(wind), windMiddle: middle(wind), windFooled: wind.filter((v) => v > FooledPast).length, windGoes: wind.length,
      aparts: by('wind', 'apart', Aparts, (a) => a.off > 20),
      reef: by('reef', 'way', Ways, (a) => !a.right),
      bell: by('bell', 'way', Ways, (a) => a.off > FooledPast),
    };
  }

  function said(answers, plan) {
    const s = sums(answers), lines = [];
    const all = s.windGoes === Goes ? 'nine times in ten' : `${Math.ceil(s.windGoes * 0.9)} times in ${s.windGoes}`;
    if (s.windNine <= 60) lines.push(`You found the wind within ${Math.round(s.windNine)} degrees, ${all}.`);
    else lines.push(`Half the time you found the wind within ${Math.round(s.windMiddle)} degrees.${s.windFooled ? ` You had it behind you ${times(s.windFooled)} in ${s.windGoes}.` : ''}`);
    const enough = s.aparts.find((a, i) => s.aparts.slice(i).every((b) => b.wrong === 0));
    lines.push(enough ? `${enough.is} decibels between your ears ${enough.is === 3 ? 'was' : 'were'} enough to steer by.` : 'Even nine decibels between your ears did not always get you within 20 degrees.');
    const fooled = (list) => list.filter((w) => w.goes).map((w) => `${w.wrong} in ${w.goes} ${WayNames[w.is]}`).join(', ');
    lines.push(`Ahead or behind, the reef fooled you ${fooled(s.reef)}.`);
    lines.push(`You turned your back on the bell ${fooled(s.bell)}.`);
    if (plan && plan.outside) lines.push(plan.outside === 'none' ? 'None of the bells sounded out on the water.' : `The bell that sounded out on the water was the one ${WayNames[plan.outside]}.`);
    return lines;
  }

  function told(answers, plan, hands) {
    const list = (kind, key, kinds, one) => kinds.map((is) => `${is}:${answers.filter((a) => a.kind === kind && a[key] === is).map(one).join(',')}`).join(' ');
    const turn = (a) => `${Math.round(a.off)}/${a.seconds.toFixed(1)}s`;
    return [`by-ear 1 night ${plan.night} ${hands}`, `wind louder ${plan.louder} dB ${list('wind', 'apart', Aparts, turn)}`,
      `reef ${list('reef', 'way', Ways, (a) => `${a.astern ? 'astern' : 'ahead'}-${a.right ? 'right' : 'wrong'}/${a.seconds.toFixed(1)}s`)}`,
      `bell ${plan.bellKind} ${list('bell', 'way', Ways, turn)}`, `outside ${plan.outside ?? 'unasked'}`].join(' | ');
  }

  root.Night = { Goes, Ways, Aparts, WayNames, plan, turned, sums, said, told };
})(typeof window === 'undefined' ? globalThis : window);
