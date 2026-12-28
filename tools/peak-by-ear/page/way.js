// The way up as a score, four and a half minutes: how high one hangs in the basket at each moment, from the harbour in the rain to the lift's head. What is heard at each height is not here: the peak's own list says it (heard/peak.json).
export const Marks = [[0, -2198], [22, -2196], [34, -2150], [80, -1720], [118, -1280], [140, -1100], [178, -770], [192, -655], [212, -455], [232, -250], [252, -70], [264, 10], [270, 26.6], [284, 26.6]];
export const Lasts = Marks.at(-1)[0], Hour = 16.6;

export function heightAt(t) {
  if (t <= 0) return Marks[0][1];
  for (let i = 1; i < Marks.length; i++) {
    const [a, from] = Marks[i - 1], [b, to] = Marks[i];
    if (t <= b) return from + ((to - from) * (t - a)) / (b - a);
  }
  return Marks.at(-1)[1];
}

export const said = (y) => (y < -2150 ? 'The harbour' : y < -1200 ? 'The dripping wood' : y < -655 ? 'The grey' : y < -430 ? 'Above the cloud' : y < 20 ? 'Under the town' : 'The lift\u2019s head');
