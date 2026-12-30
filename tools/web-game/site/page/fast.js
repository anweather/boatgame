// The speed test as the site and the page that stands alone both play it: whether this browser can draw at all, and the four places of the walk's speed.js one after the other with the screen kept awake, then its one line to copy.
const $ = (id) => document.getElementById(id);
export const fast = location.hash === '#speed', Lacks = 'This phone or browser cannot draw the game: it needs WebGL2. A newer one can.';

export function lacks() {
  const gl = document.createElement('canvas').getContext('webgl2'), fine = !!gl && typeof DecompressionStream === 'function' && typeof WebAssembly === 'object';
  gl?.getExtension('WEBGL_lose_context')?.loseContext();
  return !fine;
}

export async function measures(api, back = null) {
  const lock = await navigator.wakeLock?.request('screen').catch(() => null), { runs } = await import('./speed.js');
  if (!(await api.enter('the-cay', null, true))) throw new Error($('trouble-said').textContent || 'The place did not come.');
  $('first').classList.add('gone');
  setTimeout(() => ($('first').hidden = true), 800);
  const { box, line } = await runs();
  lock?.release().catch(() => {});
  if (back) {
    const b = Object.assign(document.createElement('button'), { textContent: 'Back to the game', onclick: back });
    b.style.cssText = 'font:inherit;padding:10px 16px;margin-left:10px;border:0;border-radius:8px;background:#2b241b22;color:#2b241b';
    box.append(b);
  }
  return line;
}
