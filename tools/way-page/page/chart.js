// The sheet laid out when a passage is over: home, the island, the streams between them, the way she really went and what was in sight along it.
export function chart(canvas, R, p, way, ended) {
  const wide = canvas.clientWidth, high = canvas.clientHeight, dpr = Math.min(devicePixelRatio || 1, 2), c = canvas.getContext('2d');
  canvas.width = wide * dpr; canvas.height = high * dpr; c.scale(dpr, dpr);
  let x0 = Infinity, x1 = -Infinity, y0 = Infinity, y1 = -Infinity;
  for (const q of [p.home, p.isle, ...way]) { x0 = Math.min(x0, q.x); x1 = Math.max(x1, q.x); y0 = Math.min(y0, q.y); y1 = Math.max(y1, q.y); }
  const k = Math.min((wide - 70) / Math.max(x1 - x0 + 1800, 1), (high - 70) / Math.max(y1 - y0 + 1800, 1)), mx = (x0 + x1) / 2, my = (y0 + y1) / 2, at = (x, y) => [wide / 2 + (x - mx) * k, high / 2 - (y - my) * k];
  c.fillStyle = '#d9c79f'; c.fillRect(0, 0, wide, high);
  for (let px = 0; px < wide; px += 9) for (let py = 0; py < high; py += 9) {
    const wx = mx + (px - wide / 2) / k, wy = my - (py - high / 2) / k, share = p.currents.StreamShare(R.at2(wx, wy));
    if (share > 0.08) { c.fillStyle = `rgba(56,104,122,${0.5 * share})`; const lean = p.currents.Stream ? 4.5 : 4.5; c.fillRect(px, py + ((px / 9) % 2) * 3, lean, 1.6); }
  }
  const round = (q, r, hue) => { const [x, y] = at(q.x, q.y); c.beginPath(); c.arc(x, y, Math.max(r * k, 4), 0, 7); c.fillStyle = hue; c.fill(); c.strokeStyle = '#4b3420'; c.lineWidth = 1.4; c.stroke(); };
  c.setLineDash([2, 6]); c.strokeStyle = '#4b342099'; c.lineWidth = 1.5; c.beginPath(); c.moveTo(...at(p.home.x, p.home.y)); c.lineTo(...at(p.isle.x, p.isle.y)); c.stroke(); c.setLineDash([]);
  round(p.home, R.WayPassage$.HomeRadius, '#8a9a5b'); round(p.isle, p.radius, '#a9b06a');
  c.strokeStyle = '#7a1f12'; c.lineWidth = 2.6; c.lineJoin = 'round'; c.beginPath(); way.forEach((q, i) => (i ? c.lineTo(...at(q.x, q.y)) : c.moveTo(...at(q.x, q.y)))); c.stroke();
  const last = way[way.length - 1], [lx, ly] = at(last.x, last.y);
  c.fillStyle = '#7a1f12'; c.beginPath(); c.arc(lx, ly, 5.5, 0, 7); c.fill();
  c.fillStyle = '#3b2817'; c.font = '16px Georgia, serif'; c.textAlign = 'center';
  const [hx, hy] = at(p.home.x, p.home.y), [ix, iy] = at(p.isle.x, p.isle.y);
  c.fillText('home', hx, hy + Math.max(R.WayPassage$.HomeRadius * k, 4) + 18); c.fillText('the island', ix, iy - Math.max(p.radius * k, 4) - 9);
  c.beginPath(); c.moveTo(26, 48); c.lineTo(26, 20); c.lineTo(21, 29); c.moveTo(26, 20); c.lineTo(31, 29); c.strokeStyle = '#3b2817'; c.lineWidth = 1.5; c.stroke(); c.fillText('N', 26, 64);
}
