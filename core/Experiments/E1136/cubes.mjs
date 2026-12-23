// #1136: the sky the game's reflection probe sees, without Unity: the six faces of its cube drawn by the sky bench (tools/sky-bench) from the home dock at an hour, by the path the probe takes (the skybox marching the clouds itself), before the tone curve, as raw linear floats with a JSON of the globals beside them. Usage: node core/Experiments/E1136/cubes.mjs <out folder> [hours 6.5,8,...] [looks fair,clear,nodisc] [side 128]; fair is the game's sky as it stands, clear the same with no cloud and no cirrus, nodisc clear with the sun's disc not drawn, flat clear with the sky not deepened upward (#1519). HDRIs: node core/Experiments/E1136/cubes.mjs hdris <folder> fetches the measured skies.
import { spawn } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, draw, run, tools } from '../../../tools/sky-bench/bench.mjs';
import { camera, cameraPush } from '../../../tools/sky-bench/lib.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../../..');
const build = join(root, 'tools/sky-bench/build');
export const skies = ['syferfontein_1d_clear_puresky', 'qwantani_sunrise_puresky', 'syferfontein_6d_clear_puresky', 'lonely_road_afternoon_puresky', 'syferfontein_18d_clear_puresky', 'qwantani_late_afternoon_puresky', 'qwantani_morning_puresky', 'drakensberg_solitary_mountain_puresky', 'qwantani_afternoon_puresky', 'qwantani_mid_morning_puresky', 'qwantani_noon_puresky', 'pizzo_pernice_puresky', 'kloofendal_43d_clear_puresky', 'autumn_field_puresky'];
const faces = [[90, 0], [270, 0], [0, 90], [0, -90], [0, 0], [180, 0]];

const [out, hours = '6.5,8,10,12,14,16,17,17.5,17.83,18.25', looks = 'fair,clear,nodisc', side = '128'] = process.argv.slice(2);

function hostRun(t, folder) {
  return new Promise((done, failed) => {
    const p = spawn(join(build, 'host'), [folder], { env: { ...t.env, LP_NUM_THREADS: '1' }, stdio: ['ignore', 'ignore', 'inherit'] });
    p.on('exit', (code) => (code === 0 ? done() : failed(new Error(`host ${folder}: ${code}`))));
  });
}

async function inTurn(jobs, wide) {
  const left = [...jobs];
  await Promise.all(Array.from({ length: wide }, async () => {
    while (left.length) await left.shift()();
  }));
}

if (out === 'hdris') {
  mkdirSync(hours, { recursive: true });
  await inTurn(skies.map((name) => async () => {
    const file = join(hours, `${name}.hdr`);
    if (existsSync(file)) return;
    const { execFile } = await import('node:child_process');
    await new Promise((done, failed) => execFile('curl', ['-sSf', '-m', '50', '-o', file, `https://dl.polyhaven.org/file/ph-assets/HDRIs/hdr/1k/${name}_1k.hdr`], (e) => (e ? failed(e) : done())));
  }), 4);
} else {
  const t = tools();
  const [x, z] = (() => {
    const first = draw(['--direct', '--size', '16x16', '--out', join(build, 'first.png')]);
    if (!first) throw new Error('the bench drew nothing');
    return run(t.dotnet, [join(build, 'skyinputs', 'skyinputs.dll'), 'sea', '0'], t.env).trim().split(' ');
  })();
  const reflects = Object.fromEntries(['sky', 'table'].map((n) => [n, JSON.parse(run(t.cross, [join(build, `${n}.frag.spv`), '--reflect'], t.env))]));
  const jobs = [];
  for (const hour of hours.split(',')) {
    const inputs = join(build, 'inputs', `e1136-${hour}`);
    jobs.push(async () => {
      if (!existsSync(join(inputs, 'inputs.json'))) run(t.dotnet, [join(build, 'skyinputs', 'skyinputs.dll'), inputs, '1', '2400', hour, x, z, '1.7'], t.env);
      const made = JSON.parse(readFileSync(join(inputs, 'inputs.json'), 'utf8'));
      for (const look of looks.split(',')) {
        const folder = join(build, `e1136-run-${hour}-${look}`), kept = resolve(out, `${look}-${hour}`);
        const seq = new Sequence(folder);
        seq.known = new Set(Object.keys(made.textures));
        for (const [name, tex] of Object.entries(made.textures)) seq.texture(name, { ...tex, path: join(inputs, tex.file) });
        const black = { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) };
        seq.texture('black', black);
        seq.texture('black3d', { ...black, dims: 3 });
        const globals = { ...made.globals, _CloudsFromPass: 0, _CloudStepScale: 0.35, ...(look === 'fair' ? {} : { _CloudDensity: [0], _CirrusCover: [0] }), ...(look === 'nodisc' ? { _SunDisc: [0] } : {}), ...(look === 'flat' ? { _SkyDeep: [0, 0, 1, 0] } : {}) };
        const [tw, th] = globals._SkyTableSize;
        seq.target('_SkyTable', tw, th);
        seq.pass('table', reflects.table, { vert: 'camera.vert.spv', globals, push: cameraPush(camera({ yaw: 0, pitch: 0, fov: 60, width: tw, height: th })), outputs: ['_SkyTable'], images: {} });
        seq.known.add('_SkyTable');
        faces.forEach(([yaw, pitch], f) => {
          seq.target(`face${f}`, Number(side), Number(side));
          seq.pass('sky', reflects.sky, { vert: 'camera.vert.spv', globals, push: cameraPush(camera({ yaw, pitch, fov: 90, width: 1, height: 1 })), outputs: [`face${f}`], images: {} });
          seq.lines.push(`save face${f} face${f}.f32`);
        });
        for (const n of ['sky.frag.spv', 'table.frag.spv', 'camera.vert.spv']) copyFileSync(join(build, n), join(folder, n));
        writeFileSync(join(folder, 'manifest.txt'), seq.lines.join('\n') + '\n');
        await hostRun(t, folder);
        mkdirSync(kept, { recursive: true });
        faces.forEach((_, f) => copyFileSync(join(folder, `face${f}.f32`), join(kept, `face${f}.f32`)));
        writeFileSync(join(kept, 'made.json'), JSON.stringify({ hour: Number(hour), look, side: Number(side), sun: made.globals._TrueSun, adapt: made.globals._Adapt[0], here: made.here }) + '\n');
        console.log(`${look} ${hour}: adapt ${made.globals._Adapt[0].toFixed(2)}, ${JSON.stringify(made.here)}`);
      }
    });
  }
  await inTurn(jobs, 4);
}
