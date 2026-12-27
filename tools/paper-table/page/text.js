// A table as text and back, and the clock of a play: what every kit on the paper table copies and sends.
export const clock = (ms) => { const s = Math.max(0, Math.round(ms / 1000)); return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`; };
export const toText = (mark, game) => mark + btoa(Array.from(new TextEncoder().encode(JSON.stringify(game)), (byte) => String.fromCharCode(byte)).join(''));
export const fromText = (mark, text) => {
  try { return JSON.parse(new TextDecoder().decode(Uint8Array.from(atob(text.replace(/\s+/g, '').split(mark)[1]), (c) => c.charCodeAt(0)))); } catch { return null; }
};
