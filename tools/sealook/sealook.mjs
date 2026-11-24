// The storm sea's look without Unity: `bench` builds core/SeaLook and writes the game's wave bank for the look bench
// (tools/sealook/index.html); `refs <images...>` copies reference pictures beside it (kept out of git); anything else
// (stats, compare, export) is handed to the core's sealook tool as it is.
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readdirSync, readFileSync, statSync, writeFileSync, existsSync } from 'node:fs';
import { createServer } from 'node:http';
import { basename, dirname, extname, join, normalize, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const bench = join(root, 'tools', 'sealook');
const refs = join(bench, 'refs');
const dll = join(root, 'core', 'SeaLook', 'bin', 'Release', 'net8.0', 'sealook.dll');
const args = process.argv.slice(2);

function build() {
  execFileSync('dotnet', ['build', join(root, 'core', 'SeaLook'), '-c', 'Release', '--nologo', '-v', 'q'], { stdio: 'inherit' });
}

function core(rest) {
  return execFileSync('dotnet', [dll, ...rest], { encoding: 'utf8', maxBuffer: 1 << 26 });
}

function listRefs() {
  const pictures = existsSync(refs) ? readdirSync(refs).filter((f) => /\.(png|jpe?g|webp|gif)$/i.test(f)).sort() : [];
  writeFileSync(join(refs, 'list.js'), `window.SEA_REFS = ${JSON.stringify(pictures)};\n`);
  return pictures;
}

const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.png': 'image/png', '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.webp': 'image/webp', '.gif': 'image/gif' };

function serve(port) {
  createServer((req, res) => {
    const path = normalize(join(bench, decodeURIComponent(new URL(req.url, 'http://x').pathname.replace(/\/$/, '/index.html'))));
    if (!path.startsWith(bench) || !existsSync(path) || !statSync(path).isFile()) {
      res.writeHead(404).end();
      return;
    }
    res.writeHead(200, { 'content-type': kinds[extname(path).toLowerCase()] || 'application/octet-stream', 'cache-control': 'no-store' });
    res.end(readFileSync(path));
  }).listen(port, '127.0.0.1', () => console.log(`the look bench: http://127.0.0.1:${port}/ (ctrl+c to stop)`));
}

if (args.length === 0 || args[0] === '--help') {
  console.log('node tools/sealook/sealook.mjs bench [knobs] [--port 8137] | serve [--port 8137] | refs <images...> | stats [knobs] | compare [knobs]');
  process.exit(args.length === 0 ? 1 : 0);
}

const portAt = args.indexOf('--port');
const port = portAt >= 0 ? Number(args.splice(portAt, 2)[1]) : 8137;
if (args[0] === 'serve') {
  serve(port);
} else if (args[0] === 'refs') {
  mkdirSync(refs, { recursive: true });
  for (const file of args.slice(1)) copyFileSync(file, join(refs, basename(file)));
  console.log(`refs: ${listRefs().join(', ')}`);
} else {
  build();
  if (args[0] === 'bench') {
    process.stdout.write(core(['export', join(bench, 'data.js'), ...args.slice(1)]));
    mkdirSync(refs, { recursive: true });
    console.log(`${listRefs().length} reference pictures`);
    serve(port);
  } else {
    process.stdout.write(core(args));
  }
}
