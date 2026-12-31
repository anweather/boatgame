// Which words nobody here says or is called: a name or a sentence is taken letter by letter, look-alike signs put back to the letters they stand for, letters set apart drawn together. No browser, no server.
const Signs = { 0: 'o', 1: 'i', 3: 'e', 4: 'a', 5: 's', 7: 't', 8: 'b', '@': 'a', $: 's', '!': 'i', '|': 'i', '\u0430': 'a', '\u0435': 'e', '\u043e': 'o', '\u0440': 'p', '\u0441': 'c', '\u0445': 'x', '\u0443': 'y', '\u0456': 'i' };
const FoulWithin = /f+u+c+k|f+u+k+(e+r|i+n)|m+o+t+h+e+r+f|s+h+i+t(?!a+k)|(?<!s)c+u+n+t|b+i+t+c+h|n+i+g+g+(e+r|a)|f+a+g+g*o+t|w+h+o+r+e|a+s+s+h+o+l+e|p+u+s+s+y|p+e+n+i+s|v+a+g+i+n+a|b+l+o+w+j+o+b|j+e+r+k+o+f+f|m+a+s+t+u+r+b|p+o+r+n|h+i+t+l+e+r|w+a+n+k+e+r|t+r+a+n+n+y|r+e+t+a+r+d|k+i+l+l+y+o+u+r+s+e+l+f|h+a+n+g+y+o+u+r+s+e+l+f|h+e+i+l+h/;
const FoulAlone = /^(f+u+k+|s+e+x+(y|u+a+l)?|d+i+c+k+s*|c+o+c+k+s*|c+u+m+|t+i+t+s+|b+o+o+b+s*|f+a+g+s*|n+i+g+s*|s+l+u+t+s*|n+a+z+i+s*|r+a+p+(e|e+d|i+s+t|i+n+g)|k+i+k+e+s*|s+p+i+c+s*|c+h+i+n+k+s*|g+o+o+k+s*|c+o+o+n+s*|p+e+d+o+s*|s+u+i+c+i+d+e|n+u+d+e+s*|a+n+a+l|a+s+s+|d+y+k+e+s*|j+i+h+a+d|h+o+l+o+c+a+u+s+t|k+y+s+)$/;
const loose = (text) => Array.from(String(text).normalize('NFKD').replace(/\p{M}/gu, '').toLowerCase(), (c) => Signs[c] ?? c).join('');

export function isFoul(text) {
  const words = loose(text).split(/[^a-z]+/).filter(Boolean), runs = [];
  let single = '';
  for (const w of [...words, '']) {
    if (w.length === 1) single += w;
    else if (single) runs.push(single), (single = '');
  }
  return [...words, ...runs].some((w) => FoulWithin.test(w) || FoulAlone.test(w)) || /(kill|hang)yourself/.test(words.join(''));
}
