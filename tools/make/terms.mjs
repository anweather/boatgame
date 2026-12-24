// The build's terms.txt: the thirteen lines the players agree to (docs/play/terms.txt), put beside Boat.exe by build.mjs as licences.txt is; release.mjs refuses a build whose file is missing or is not today's lines, and looks again in the very folder the setup is packed from.
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';

export const fileName = 'terms.txt';
export const source = path.join('docs', 'play', fileName);

const read = (file) => readFileSync(file, 'utf8').replaceAll('\r\n', '\n');

export function putIn(folder, { repo = root, platform = process.platform } = {}) {
  const text = read(path.join(repo, source));
  writeFileSync(path.join(folder, fileName), platform === 'win32' ? text.replaceAll('\n', '\r\n') : text);
  return `${fileName}: the lines the players agree to, beside the game`;
}

export function faultsIn(folder, repo = root) {
  const file = path.join(folder, fileName);
  if (!existsSync(file)) return [`the build has no ${fileName}, the lines the players agree to: node tools/make/build.mjs`];
  return read(file) === read(path.join(repo, source)) ? [] : [`the build's ${fileName} is not ${source.replaceAll('\\', '/')} as it is now: node tools/make/build.mjs`];
}
