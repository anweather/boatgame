// The castle page's hours: morning, noon, evening and lantern light, and what lies between them. An hour gives the sun, the sky's colours, what the sky and the ground send back, the haze, how far the lanterns are lit and how bright the picture is laid.
const hours = [
  { hour: 6.4, up: 9, round: 112, sunColour: [2.3, 1.45, 0.85], skyTop: [0.22, 0.34, 0.56], skyLow: [0.72, 0.62, 0.58], glow: [0.55, 0.30, 0.13], fromSky: [0.36, 0.42, 0.56], fromGround: [0.13, 0.11, 0.09], haze: 0.00034, night: 0.12, exposed: 0.86 },
  { hour: 8.2, up: 26, round: 128, sunColour: [2.65, 2.15, 1.6], skyTop: [0.15, 0.32, 0.62], skyLow: [0.62, 0.70, 0.76], glow: [0.32, 0.22, 0.12], fromSky: [0.43, 0.49, 0.57], fromGround: [0.17, 0.15, 0.11], haze: 0.00020, night: 0, exposed: 0.90 },
  { hour: 12, up: 57, round: 186, sunColour: [2.75, 2.5, 2.1], skyTop: [0.12, 0.30, 0.64], skyLow: [0.55, 0.68, 0.80], glow: [0.18, 0.15, 0.10], fromSky: [0.45, 0.52, 0.61], fromGround: [0.20, 0.18, 0.13], haze: 0.00015, night: 0, exposed: 0.80 },
  { hour: 16.6, up: 20, round: 252, sunColour: [2.7, 1.95, 1.2], skyTop: [0.16, 0.30, 0.56], skyLow: [0.70, 0.64, 0.60], glow: [0.50, 0.28, 0.12], fromSky: [0.38, 0.44, 0.58], fromGround: [0.17, 0.14, 0.10], haze: 0.00020, night: 0, exposed: 0.82 },
  { hour: 17.9, up: 5, round: 268, sunColour: [1.5, 0.62, 0.26], skyTop: [0.13, 0.17, 0.36], skyLow: [0.62, 0.36, 0.30], glow: [0.85, 0.32, 0.10], fromSky: [0.22, 0.225, 0.31], fromGround: [0.09, 0.07, 0.07], haze: 0.00046, night: 0.8, exposed: 1.08 },
  { hour: 18.4, up: 2, round: 270, sunColour: [0.34, 0.17, 0.10], skyTop: [0.055, 0.075, 0.175], skyLow: [0.34, 0.22, 0.22], glow: [0.42, 0.17, 0.07], fromSky: [0.135, 0.145, 0.205], fromGround: [0.045, 0.04, 0.042], haze: 0.00030, night: 1, exposed: 1.25 },
  { hour: 19.2, up: 14, round: 120, sunColour: [0.16, 0.20, 0.30], skyTop: [0.020, 0.032, 0.080], skyLow: [0.11, 0.10, 0.17], glow: [0.05, 0.03, 0.05], fromSky: [0.075, 0.09, 0.14], fromGround: [0.022, 0.022, 0.03], haze: 0.00040, night: 1, exposed: 1.7 },
];

export function lightAt(hour) {
  const h = Math.max(hours[0].hour, Math.min(hours.at(-1).hour, hour));
  let k = 0;
  while (k < hours.length - 2 && hours[k + 1].hour < h) k++;
  const a = hours[k], b = hours[k + 1], t = (h - a.hour) / (b.hour - a.hour), mix = (x, y) => (Array.isArray(x) ? x.map((v, i) => v + (y[i] - v) * t) : x + (y - x) * t), out = {};
  for (const key of Object.keys(a)) out[key] = mix(a[key], b[key]);
  const last = k === hours.length - 2, place = last ? (t < 0.5 ? a : b) : out, up = (place.up * Math.PI) / 180, round = (place.round * Math.PI) / 180;
  if (last) out.sunColour = (t < 0.5 ? a : b).sunColour.map((v) => v * Math.abs(1 - 2 * t));
  out.sun = [Math.sin(round) * Math.cos(up), Math.sin(up), Math.cos(round) * Math.cos(up)];
  return out;
}
