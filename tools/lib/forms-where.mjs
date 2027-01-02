// Where on the PC's tour each of the game's own shaders is drawn (tools/lib/forms-tour.mjs), read from the code that makes its material; which are met too seldom to be waited for, so that their forms are put on the lists by name; and which are in no player's build. A new shader is given its line here (forms-tour.test.mjs). Beside them the words that turn while one plays, each kind over whatever the tour drew.
export const where = {
  'Boat/Ashore': 'home', 'Boat/Bird': 'home', 'Boat/Coals': 'home', 'Boat/Cut Leaf': 'home', 'Boat/Depth First': 'home', 'Boat/Fall Rock': 'home', 'Boat/Falling Water': 'home', 'Boat/Falls Mist': 'home', 'Boat/Far Island': 'home',
  'Boat/Fish': 'home', 'Boat/Flame': 'home', 'Boat/Footprint': 'home', 'Boat/Forest Tree': 'home', 'Boat/Grass': 'home', 'Boat/Kit': 'home', 'Boat/Land': 'home', 'Boat/Palm': 'home', 'Boat/Palm Stand': 'home', 'Boat/Reef': 'home', 'Boat/Crowd Person': 'home',
  'Boat/Sail': 'home', 'Boat/Sea': 'home', 'Boat/Sky': 'home', 'Boat/Smoke': 'home', 'Boat/Spray': 'home', 'Boat/Tree Picture': 'home', 'Boat/Underwater': 'home', 'Boat/Waterline': 'home', 'Boat/Wind Line': 'home', 'Boat/ChartSheet': 'home',
  'Boat/Hull Mask': 'views', 'Boat/Bolt': 'views', 'Boat/Far Rain': 'views', 'Boat/Fog Wall': 'views', 'Boat/IceBrash': 'views', 'Boat/IceDrift': 'views', 'Boat/IceMist': 'views', 'Boat/IceReflect': 'views', 'Boat/IceSurge': 'views', 'Boat/IceWall': 'views', 'Boat/IceSpray': 'views', 'Boat/Cliff Rock': 'views',
  'Boat/Falls Water': 'views', 'Boat/Far Lights': 'views', 'Boat/Far Specks': 'views', 'Boat/Far Cap': 'views', 'Boat/Shore Sign': 'views',
  'Boat/Broken Cliff': 'isles', 'Boat/Cliff Birds': 'isles', 'Boat/Blown Falls': 'isles', 'Boat/Beast': 'isles',
  'Boat/City Windows': 'cities', 'Boat/DoorwayDark': 'cities', 'Boat/Paving': 'cities', 'Boat/PersonFade': 'cities',
  'Boat/Gorge Falls': 'gorge', 'Boat/Gorge Things': 'gorge', 'Boat/Gorge Water': 'gorge',
  'Boat/River Things': 'valley', 'Boat/River Water': 'valley', 'Boat/Lake Water': 'valley',
  'Boat/Plank Things': 'plank-walk', 'Boat/Dam Bed': 'dam', 'Boat/Path Steps': 'home',
  'Boat/Sea Rock': 'rocks-at-sea', 'Boat/Sea Rock Foam': 'rocks-at-sea', 'Boat/Sea Gull': 'rocks-at-sea',
  'Boat/Castle Built': 'castle-isle', 'Boat/Castle Ground': 'castle-isle', 'Boat/Castle Lively': 'castle-isle', 'Boat/Castle Water': 'castle-isle',
  'Boat/Test ground': 'clouds', 'Boat/Peak Cap': 'clouds', 'Boat/LampInTheGrey': 'clouds', 'Boat/Wing White': 'clouds', 'Hidden/Boat/Clouds Before': 'clouds',
  'Boat/Black Water': 'cave', 'Boat/Cave Rock': 'cave', 'Boat/Dark Beam': 'cave', 'Boat/Still Water': 'cave',
  'Boat/Deep Bell Water': 'under-the-sea', 'Boat/Deep Folk': 'under-the-sea', 'Boat/Deep Growth': 'under-the-sea', 'Boat/Deep House': 'under-the-sea', 'Boat/Deep Rock': 'under-the-sea', 'Boat/Deep Veil': 'under-the-sea',
  'Hidden/Boat/Cloud Pass': 'home', 'Hidden/Boat/Sky Table': 'home', 'Hidden/Boat/Storm Grade': 'views', 'Hidden/Boat/Tone Curve': 'home', 'Hidden/Boat/Wake': 'home',
};

export const rare = {
  'Boat/Whale': 'a whale comes half way across, on some crossings',
  'Boat/WhaleSpout': 'a whale comes half way across, on some crossings',
  'Boat/CloudGhost': 'one\'s own shadow on the cloud: with a low sun behind and cloud below',
  'Boat/Ground Marks': 'the unicorn\'s tracks: one island, by night',
  'Boat/Run Off': 'brown streams and white falls: an island in the hour after rain',
  'Boat/WordsInAir': 'somebody has to be spoken to',
  'Boat/Pool Water': 'the islands of pools stand with -pool-isles alone, which no start file has',
};

export const never = {
  'Boat/Cap sky': 'no material, scene or code names it',
  'Boat/Test ground water': 'the test ground is pictured in the Editor alone',
  'Hidden/Boat/Wet Mirror': 'no material, scene or code names it',
};

export const turns = [
  { why: 'the sand runs in a fresh wind', words: ['SAND_RUNS'] },
  { why: 'rain on a town', words: ['KIT_WET'] },
  { why: 'something met at sea, a storm, a whale', words: ['SEA_MET'] },
  { why: 'a low sun through cloud', words: ['SKY_RAYS'] },
  { why: 'lightning', words: ['SKY_FLASH'] },
  { why: 'the giant bird over one', words: ['GREAT_SHADOW', '_LIGHT_COOKIES'], alone: true },
];

const alwaysOn = ['LOW_HAZE'];
const sorted = (words) => [...new Set(words)].sort((a, b) => (a < b ? -1 : a > b ? 1 : 0));

export function crossed(forms, declaredBy) {
  const known = new Set(forms.map((f) => f.key)), more = [];
  const make = (f, on, declared) => {
    const key = `${f.shader} | ${f.pass} | ${sorted(on).join(' ') || '-'}`;
    if (known.has(key)) return;
    known.add(key);
    const made = { shader: f.shader, pass: f.pass, on: sorted(on), key, ms: f.ms };
    more.push(made);
    each(made, declared, false);
  };
  const each = (f, declared, whole = true) => {
    for (const t of turns) {
      const words = t.words.filter((w) => declared.has(w));
      if (!words.length || t.alone && !whole) continue;
      const on = words.every((w) => f.on.includes(w));
      make(f, on ? f.on.filter((w) => !words.includes(w)) : [...f.on.filter((w) => !(w === 'KIT_CUT' && words.includes('KIT_WET'))), ...words], declared);
    }
  };
  for (const f of forms) { const declared = declaredBy(f.shader, f.pass); if (declared) each(f, declared); }
  return more;
}

export const passNamed = (pass) => pass.toUpperCase().replace(/^PASS (\d+)$/, (_, n) => `<UNNAMED PASS ${n - 1}>`);

const neverDrawn = ['META', 'GBUFFER', 'UNIVERSAL2D', 'DEPTHONLY'];

export function byName(shaders, variantsOf) {
  const made = new Map();
  for (const shader of shaders)
    for (const v of variantsOf(shader)) {
      const pass = passNamed(v.pass), on = sorted(v.on);
      if (!v.profile.startsWith('ps') || neverDrawn.includes(pass) || alwaysOn.some((w) => v.declared.includes(w) && !on.includes(w))) continue;
      made.set(`${shader} | ${pass} | ${on.join(' ')}`, { shader, pass, on, ms: 0 });
    }
  return [...made.values()];
}

export const lineOf = (f) => `${f.shader} | ${f.pass} | ${f.on.join(' ') || '-'} | kept | ${f.ms.toFixed(2)}`;
