// The one place that says which moments of the page have their words on a cloth and not as letters in the air (D50, the user, 2026-12-23): the song at the Evening Door. Not twice within ten minutes, never two at once. The song's words, and which of them is sung at a second, are here too.
export const Moments = { song: { people: 'home', from: 'evening-door' } }, Apart = 600;
export const Song = ['Sail to the morning until you see', 'the sun come up inside a stone.', 'Lower no sail: the door is high.', 'Go in with the evening, and be home.'];
const Beats = [[1, 1, 1, 2, 2, 1, 1], [1, 1, 1, 1, 2, 1, 1], [2, 1, 1, 1, 1, 1, 1], [1, 1, 1, 1, 2, 1, 3, 1]];

export class Rare {
  constructor() {
    Object.assign(this, { now: null, last: -Infinity });
  }

  begins(name, second) {
    if (!Moments[name] || this.now || second - this.last < Apart) return false;
    Object.assign(this, { now: name, last: second });
    return true;
  }

  ends() {
    this.now = null;
  }
}

export function sungWords(notes) {
  const out = [];
  for (let line = 0; line < 8; line++) {
    const own = notes.filter((n) => n[2] === line), words = Song[line % 4].split(' ');
    let k = 0;
    words.forEach((text, i) => {
      out.push({ text, line: line % 4, i, round: line >> 2, at: own[k][0] });
      k += Beats[line % 4][i];
      out.at(-1).to = own[k - 1][0] + own[k - 1][1];
    });
  }
  return out;
}

export const wordsAt = (sung, t) => sung.reduce((n, w, k) => (w.at <= t ? k : n), -1);
