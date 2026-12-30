// Reads a WebGL2 shader's text with no graphics card and says what it calls or names and nobody has made: functions (and with how many things they are called), types, and words of its own (`unknown`, a line each, empty when all is there). It knows the language's own words, follows #define and #ifdef, and does not check what kind a sum comes to: a compiler does that.
const Types = 'void float int uint bool vec2 vec3 vec4 ivec2 ivec3 ivec4 uvec2 uvec3 uvec4 bvec2 bvec3 bvec4 mat2 mat3 mat4 mat2x2 mat2x3 mat2x4 mat3x2 mat3x3 mat3x4 mat4x2 mat4x3 mat4x4 sampler2D sampler3D samplerCube sampler2DShadow samplerCubeShadow sampler2DArray sampler2DArrayShadow isampler2D isampler3D usampler2D usampler3D'.split(' ');
const Own = 'if else for while do return break continue discard switch case default true false struct const in out inout uniform layout location flat smooth centroid highp mediump lowp precision invariant std140 gl_Position gl_PointSize gl_VertexID gl_InstanceID gl_FragCoord gl_FrontFacing gl_PointCoord gl_FragDepth'.split(' ');
const Calls = { 1: 'radians degrees sin cos tan asin acos sinh cosh tanh asinh acosh atanh exp log exp2 log2 sqrt inversesqrt abs sign floor trunc round roundEven ceil fract isnan isinf floatBitsToInt floatBitsToUint intBitsToFloat uintBitsToFloat packSnorm2x16 unpackSnorm2x16 packUnorm2x16 unpackUnorm2x16 packHalf2x16 unpackHalf2x16 length normalize transpose determinant inverse any all not dFdx dFdy fwidth', 2: 'atan pow mod modf min max step distance dot cross reflect matrixCompMult outerProduct lessThan lessThanEqual greaterThan greaterThanEqual equal notEqual texture textureProj textureSize', 3: 'clamp mix smoothstep faceforward refract texture textureLod textureOffset texelFetch textureProj textureProjLod', 4: 'textureGrad textureLodOffset texelFetchOffset textureProjGrad' };
const Known = { atan: [1, 2] };
for (const [many, names] of Object.entries(Calls)) for (const n of names.split(' ')) (Known[n] ??= []).push(+many);

function lit(text) {
  const defined = new Set(['GL_ES', '__VERSION__']), macros = new Map(), out = [], deep = [];
  for (const line of text.replace(/\/\*[^]*?\*\//g, ' ').replace(/\/\/[^\n]*/g, '').replace(/\\\n/g, ' ').split('\n')) {
    const [, word, rest = ''] = line.match(/^\s*#\s*(\w+)\s*(.*?)\s*$/) ?? [], shown = deep.every((d) => d);
    if (word === 'ifdef' || word === 'ifndef') deep.push(defined.has(rest) === (word === 'ifdef'));
    else if (word === 'if') deep.push(!!Function(`return ${rest.replace(/defined\s*\(?\s*(\w+)\s*\)?/g, (_, n) => defined.has(n)).replace(/\b(?!true|false)[A-Za-z_]\w*/g, '0')}`)());
    else if (word === 'else') deep.push(!deep.pop());
    else if (word === 'endif') deep.pop();
    else if (!shown) continue;
    else if (word === 'define') {
      const [, name, taken, body] = rest.match(/^(\w+)(?:\(([^)]*)\))?\s*(.*)$/), given = taken?.split(',').map((g) => g.trim()).filter(Boolean);
      defined.add(name);
      macros.set(name, { given, body });
    } else if (word === 'undef') (defined.delete(rest), macros.delete(rest));
    else if (!word) out.push(line);
  }
  return { text: out.join('\n'), macros };
}

const wordsOf = (text) => text.match(/[A-Za-z_]\w*|0x[0-9a-f]+u?|\d*\.?\d+(?:e[+-]?\d+)?[fu]?|[^\s\w]/gi) ?? [];
const isName = (w) => /^[A-Za-z_]/.test(w ?? '');

function givenAt(words, open) {
  let deep = 0, many = words[open + 1] === ')' || (words[open + 1] === 'void' && words[open + 2] === ')') ? 0 : 1, k = open;
  do {
    if ('([{'.includes(words[k])) deep++;
    else if (')]}'.includes(words[k])) deep--;
    else if (words[k] === ',' && deep === 1) many++;
    k++;
  } while (deep && k < words.length);
  return { many, after: k };
}

function unasked(words, macros) {
  const left = new Set();
  words.forEach((w, i) => {
    const macro = macros.get(w);
    if (!macro?.given || words[i + 1] !== '(') return;
    const { after } = givenAt(words, i + 1), kept = new Set(wordsOf(macro.body));
    for (let k = i + 2, deep = 0, which = 0; k < after - 1; k++) {
      if ('([{'.includes(words[k])) deep++;
      else if (')]}'.includes(words[k])) deep--;
      else if (words[k] === ',' && !deep) which++;
      else if (macro.given[which] && !kept.has(macro.given[which])) left.add(k);
    }
  });
  return left;
}

export function unknown(source) {
  const { text, macros } = lit(source), alias = (w) => { const m = macros.get(w); return m && !m.given && isName(m.body) && /^\w+$/.test(m.body) && Known[m.body] ? m.body : w; }, words = wordsOf(text).map(alias), types = new Set(Types), made = new Map(), named = new Set(Own), wrong = new Set();
  words.forEach((w, i) => words[i - 1] === 'struct' && types.add(w));
  for (let i = 0; i < words.length; i++) {
    if (words[i - 1] === '.' || !types.has(words[i]) || !isName(words[i + 1])) continue;
    if (words[i + 2] === '(') {
      const { many, after } = givenAt(words, i + 2);
      if (words[after] === '{' || words[after] === ';') made.set(words[i + 1], [...(made.get(words[i + 1]) ?? []), many]);
    }
    named.add(words[i + 1]);
    for (let k = i + 2, deep = 0; k < words.length && deep >= 0 && !(deep === 0 && /[;{]/.test(words[k])); k++) {
      if ('(['.includes(words[k])) deep++;
      else if (')]'.includes(words[k])) deep--;
      else if (words[k] === ',' && deep === 0 && isName(words[k + 1]) && !types.has(words[k + 1])) named.add(words[k + 1]);
    }
  }
  const asked = (list, given = [], left = unasked(list, macros)) => list.forEach((w, i) => {
    if (left.has(i) || !isName(w) || list[i - 1] === '.' || types.has(w) || given.includes(w)) return;
    const macro = macros.get(w), called = list[i + 1] === '(';
    if (macro) {
      if (macro.given && called && givenAt(list, i + 1).many !== macro.given.length) wrong.add(`${w} is asked for with ${givenAt(list, i + 1).many} things and takes ${macro.given.length}`);
    } else if (called && !Own.includes(w)) {
      const takes = [...(made.get(w) ?? []), ...(Known[w] ?? [])], { many } = givenAt(list, i + 1);
      if (!takes.length) wrong.add(`nobody has made ${w}(), called with ${many}`);
      else if (!takes.includes(many)) wrong.add(`${w}() is called with ${many} and takes ${[...new Set(takes)].join(' or ')}`);
    } else if (!called && !named.has(w)) wrong.add(isName(list[i + 1]) ? `nobody has made the kind ${w}` : `nobody has made ${w}`);
  });
  asked(words);
  const used = new Set(words), spread = [...macros].filter(([n]) => used.has(n));
  for (let k = 0; k < spread.length; k++) {
    const body = wordsOf(spread[k][1].body);
    if (!(body.length === 1 && !spread[k][1].given && (Known[body[0]] || made.has(body[0])))) asked(body, spread[k][1].given);
    for (const w of body) if (macros.has(w) && !spread.some(([n]) => n === w)) spread.push([w, macros.get(w)]);
  }
  return [...wrong];
}
