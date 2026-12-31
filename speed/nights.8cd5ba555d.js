export const Nights = {
  'cap-landing': { lamp: [0.64, 1, 0.55], cast: [0.92, 0.98, 0.62], pane: [0.9, 0.93, 0.5], under: 6 },
  'cone-landing': { lamp: [1, 0.36, 0.14], pane: [1, 0.5, 0.2] },
  };
const Flames = /lantern|pearllit|flame|oiledlamp|oilpane/, linear = (c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4), warm = ([r, g, b]) => r > 0.8 && r >= g && g > b;

export function nighted(town, key) {
  const n = Nights[key], f = town.facts;
  if (!n || f.nighted) return;
  f.nighted = true;
  const low = (at) => !n.under || at[1] - Math.max(f.water, town.heightAt(at[0], at[2])) < n.under;
  for (const l of f.lamps) if (warm(l.colour) && low(l.at)) l.colour = n.cast ?? n.lamp;
  f.nightly = f.looks.map((l, i) => {
    if (!l[4] || !Flames.test(f.lookNames[i])) return l.slice(0, 3);
    const own = n.lamp.map(linear), was = Math.max(l[0], l[1], l[2]), to = Math.max(...own);
    return own.map((c) => (c / to) * was);
  });
}

const Usual = { lampTint: [1.7, 1.02, 0.39], paneTint: [1.05, 0.525, 0.18] };
export const turns = (lit) => Math.min(1, Math.max(0, (lit - 0.7) / 0.5));

export function tints(key, lit) {
  const n = Nights[key], u = turns(lit), mixed = (a, b) => a.map((v, i) => v + (b[i] - v) * u);
  return n ? { lampTint: mixed(Usual.lampTint, n.lamp.map((c) => linear(c) * 1.7)), paneTint: mixed(Usual.paneTint, n.pane.map((c) => linear(c) * 1.05)) } : Usual;
}
