const $wavesCode = 'AGFzbQEAAAABGQRgAXwBfGAAAX9gBH9/fX8Bf2ADf399AX8CFwIEc3VyZQNjb3MAAARzdXJlA3NpbgAAAwYFAQEBAgMEBQFwAQEBBQMBAAEGCAF/AUHw2AILBzUGBm1lbW9yeQIABXdhdmVzAAIGcGxhY2VzAAMDb3V0AAQGc2FtcGxlAAUIYnJlYWtpbmcABgq1KwUIAEGAiICAAAsIAEGA2ICAAAsIAEGwuIGAAAvuGgoDfwF7An8BewF/BnsCfxZ7An8GeyOAgICAAEHAAWsiBCSAgICAAAJAIAFBAUgNACADRSAAQQFIIgVyIQYgAv0TIQdBACEIA0AgCEECdCIJQaCYgYAAav0ABAAhCgJAAkAgBQ0AQQAhCyAJQYDYgIAAav0ABAAiDCENIAlBkPiAgABq/QAEACIOIQ8DQP0MAAAAAAAAAAAAAAAAAAAAACIQIRFBACESA0AgEkECdCITQYCIgIAAav0JAgAgDSATQYCQgIAAav0JAgD95gEgDyATQYCYgIAAav0JAgD95gH95AH95gEgE0GA0ICAAGr9CQIA/eUBIhT9XyIV/QyDyMltMF/UP4PIyW0wX9Q/Ihb98gH9DAAAAAAAAOC/AAAAAAAA4L8iF/3wAf0MAAAAAAAAOEMAAAAAAAA4QyIY/fABIhn9TUE//csBIBUgGf0MAAAAAAAAOMMAAAAAAAA4wyIa/fAB/QwAAAAAAADgPwAAAAAAAOA/Ihv98AEiGf0MAABAVPshCcAAAEBU+yEJwCIc/fIB/fABIBn9DDFjYhphtOC9MWNiGmG04L0iHf3yAf3wASIZIBkgGSAZ/fIBIhUgFSAVIBUgFSAV/QysrMXSSy7lPaysxdJLLuU9Ih798gH9DIIzkO5D4Fq+gjOQ7kPgWr4iH/3wAf3yAf0Mj1Xnfs8dxz6PVed+zx3HPiIg/fAB/fIB/Qwaw4DUnwEqvxrDgNSfASq/IiH98AH98gH9DPPSnhAREYE/89KeEBERgT8iIv3wAf3yAf0MhztUVVVVxb+HO1RVVVXFvyIj/fAB/fIB/fIB/fAB/VEiJP3sAf0MAAAAAAAAUD0AAAAAAABQPSIl/fIB/QxPmw4KtOOSO0+bDgq045I7Iib98AEiJyAk/fABIRUgFf1eISggFCAV/Q0ICQoLDA0ODwABAgMAAQID/V8iFSAW/fIBIBf98AEgGP3wASIZ/U1BP/3LASAVIBkgGv3wASAb/fABIhkgHP3yAf3wASAZIB398gH98AEiGSAZIBkgGf3yASIVIBUgFSAVIBUgFSAe/fIBIB/98AH98gEgIP3wAf3yASAh/fAB/fIBICL98AH98gEgI/3wAf3yAf3yAf3wAf1RIhX97AEgJf3yASAm/fABIhkgFf3wASEpICn9XiEpICQgJ/3xASEkICT9XiEkIBUgGf3xASEVIBX9XiEVAkAgJCAV/Q0AAQIDBAUGBxAREhMUFRYXIhUgKCAp/Q0AAQIDBAUGBxAREhMUFRYX/UIiGf1TRQ0AQQAhKgNAIAQgGf0LBLABAkAgBEGwAWogKkEDcUECdHIoAgBBAXFFDQAgBCAU/QsEkAEgBCAV/QsEoAEgBEGgAWogKkECdEEMcSIrciAEQZABaiArcioCALsQgICAgAC2OAIAIAT9AASgASEVCyAqQQFqIipBBEcNAAsLIBEgFSATQYCogIAAav0JAgD95gH95AEhESAQIBUgE0GAoICAAGr9CQIA/eYB/eQBIRAgEkEBaiISIABHDQALIA4gCiAR/eYB/eUBIQ8gDCAKIBD95gH95QEhDSALQQFqIgtBBEcNAAsgBQ0AQQAhEv0MAAAAAAAAAAAAAAAAAAAAACIoIRQgKCEpICghJwNAIBJBAnQiE0GAiICAAGr9CQIAIA0gE0GAkICAAGr9CQIA/eYBIA8gE0GAmICAAGr9CQIA/eYB/eQB/eYBIBNBgNCAgABq/QkCAP3lASIs/V8iJCAW/fIBIi0gGP3wASIVQT/9ywEgJCAVIBr98AEiFSAc/fIB/fABIBUgHf3yAf3wASIZIBkgGSAZ/fIBIhUgFSAVIBUgFSAVIB798gEgH/3wAf3yASAg/fAB/fIBICH98AH98gEgIv3wAf3yASAj/fAB/fIB/fIB/fAB/VEiEP3sASAl/fIBICb98AEiLiAQ/fABIRUgFf1eIS8gLCAV/Q0ICQoLDA0ODwABAgMAAQID/V8iESAW/fIBIjAgGP3wASIVQT/9ywEgESAVIBr98AEiFSAc/fIB/fABIBUgHf3yAf3wASIZIBkgGSAZ/fIBIhUgFSAVIBUgFSAVIB798gEgH/3wAf3yASAg/fAB/fIBICH98AH98gEgIv3wAf3yASAj/fAB/fIB/fIB/fAB/VEiFf3sASAl/fIBICb98AEiGSAV/fABITEgMf1eITEgECAu/fEBIRAgEP1eIRAgFSAZ/fEBIRUgFf1eIRUCQCAQIBX9DQABAgMEBQYHEBESExQVFhciGSAvIDH9DQABAgMEBQYHEBESExQVFhf9QiIV/VNFDQBBACELA0AgBCAV/QsEgAECQCAEQYABaiALQQNxQQJ0cigCAEEBcUUNACAEICz9CwRgIAQgGf0LBHAgBEHwAGogC0ECdEEMcSIqciAEQeAAaiAqcioCALsQgYCAgAC2OAIAIAT9AARwIRkLIAtBAWoiC0EERw0ACwsgLSAX/fABIBj98AEiFf1NQT/9ywEgJCAVIBr98AEgG/3wASIVIBz98gH98AEgFSAd/fIB/fABIiQgJCAkICT98gEiFSAVIBUgFSAVIBUgHv3yASAf/fAB/fIBICD98AH98gEgIf3wAf3yASAi/fAB/fIBICP98AH98gH98gH98AH9USIQ/ewBICX98gEgJv3wASItIBD98AEhFSAV/V4hLiAwIBf98AEgGP3wASIV/U1BP/3LASARIBUgGv3wASAb/fABIhUgHP3yAf3wASAVIB398gH98AEiJCAkICQgJP3yASIVIBUgFSAVIBUgFSAe/fIBIB/98AH98gEgIP3wAf3yASAh/fAB/fIBICL98AH98gEgI/3wAf3yAf3yAf3wAf1RIhX97AEgJf3yASAm/fABIiQgFf3wASERIBH9XiERIBAgLf3xASEQIBD9XiEQIBUgJP3xASEVIBX9XiEVAkAgECAV/Q0AAQIDBAUGBxAREhMUFRYXIhUgLiAR/Q0AAQIDBAUGBxAREhMUFRYX/UIiJP1TRQ0AQQAhCwNAIAQgJP0LBFACQCAEQdAAaiALQQNxQQJ0cigCAEEBcUUNACAEICz9CwQwIAQgFf0LBEAgBEHAAGogC0ECdEEMcSIqciAEQTBqICpyKgIAuxCAgICAALY4AgAgBP0ABEAhFQsgC0EBaiILQQRHDQALCyAUIBUgE0GAyICAAGr9CQIA/eYB/eUBIRQgKCAZIBNBgMCAgABq/QkCAP3mAf3kASEoICkgGSATQYC4gIAAav0JAgD95gH95AEhKSAnIBkgE0GAsICAAGr9CQIA/eYB/eQBIScgEkEBaiISIABHDQAL/QwAAAAAAAAAAAAAAAAAAAAAIRECQCAGRQ0AIBEgKCADGyEVIBEgKSADGyEQDAILQQAhEiARIRADQCASQQJ0IhNBgIiAgABqIgv9CQIAIhsgDCATQYCQgIAAav0JAgD95gEgDiATQYCYgIAAav0JAgD95gH95AH95gEgE0GA0ICAAGr9CQIA/eUBIhf9XyIVIBb98gEgGP3wASIZQT/9ywEgFSAZIBr98AEiGSAc/fIB/fABIBkgHf3yAf3wASIZIBkgGSAZ/fIBIhUgFSAVIBUgFSAVIB798gEgH/3wAf3yASAg/fAB/fIBICH98AH98gEgIv3wAf3yASAj/fAB/fIB/fIB/fAB/VEiJP3sASAl/fIBICb98AEiKCAk/fABIRUgFf1eISkgFyAV/Q0ICQoLDA0ODwABAgMAAQID/V8iFSAW/fIBIBj98AEiGUE//csBIBUgGSAa/fABIhkgHP3yAf3wASAZIB398gH98AEiGSAZIBkgGf3yASIVIBUgFSAVIBUgFSAe/fIBIB/98AH98gEgIP3wAf3yASAh/fAB/fIBICL98AH98gEgI/3wAf3yAf3yAf3wAf1RIhX97AEgJf3yASAm/fABIhkgFf3wASENIA39XiENICQgKP3xASEkICT9XiEkIBUgGf3xASEVIBX9XiEVAkAgJCAV/Q0AAQIDBAUGBxAREhMUFRYXIhUgKSAN/Q0AAQIDBAUGBxAREhMUFRYX/UIiGf1TRQ0AQQAhKgNAIAQgGf0LBCACQCAEQSBqICpBA3FBAnRyKAIAQQFxRQ0AIAQgF/0LBAAgBCAV/QsEECAEQRBqICpBAnRBDHEiK3IgBCArcioCALsQgYCAgAC2OAIAIAT9AAQQIRULICpBAWoiKkEERw0ACyAL/QkCACEbCyARIBNBgMCAgABq/QkCACAVIBsgCiATQYCwgIAAav0JAgD95gH9DAAAAD8AAAA/AAAAPwAAAD/95gH95gH95AEiFf3mAf3kASERIBAgE0GAuICAAGr9CQIAIBX95gH95AEhECASQQFqIhIgAEcNAAsgESEVDAEL/QwAAAAAAAAAAAAAAAAAAAAAIhQhJyAUIRAgFCEVCyAJQcDYgYAAaiAKIBD95gH9CwQAIAlBsLiBgABqIAcgCiAn/eYB/eQB/QsEACAJQdD4gYAAaiAKIBT95gH9CwQAIAlB4JiCgABqIAogFf3mAf0LBAAgCEEEaiIIIAFIDQALCyAEQcABaiSAgICAACABC6cQDQF/AXsDfwJ7AX8EewF/AnsCfwF7AX8VewF/I4CAgIAAQeAAayIDJICAgIAAAkAgAUEBSA0AIAL9EyEEQQAhBSAAQQFIIQYDQCAFQQJ0IQf9DAAAgD8AAIA/AACAPwAAgD8hCAJAAkAgBkUNAP0MAAAAAAAAAAAAAAAAAAAAACEJDAELQQAhCiAHQZD4gIAAav0ABAAiCyEMIAdBgNiAgABq/QAEACINIQ4DQEEAIQ/9DAAAAAAAAAAAAAAAAAAAAAAiECERA0AgD0ECdCISQYCIgIAAav0JAgAgDiASQYCQgIAAaiIT/QkCACIU/eYBIAwgEkGAmICAAGoiFf0JAgAiFv3mAf3kAf3mASASQYDQgIAAav0JAgD95QEiCf1fIhf9DIPIyW0wX9Q/g8jJbTBf1D8iGP3yAf0MAAAAAAAA4L8AAAAAAADgvyIZ/fAB/QwAAAAAAAA4QwAAAAAAADhDIhr98AEiG/1NQT/9ywEgFyAb/QwAAAAAAAA4wwAAAAAAADjDIhz98AH9DAAAAAAAAOA/AAAAAAAA4D8iHf3wASIb/QwAAEBU+yEJwAAAQFT7IQnAIh798gH98AEgG/0MMWNiGmG04L0xY2IaYbTgvSIf/fIB/fABIhsgGyAbIBv98gEiFyAXIBcgFyAXIBf9DKysxdJLLuU9rKzF0ksu5T0iIP3yAf0MgjOQ7kPgWr6CM5DuQ+BaviIh/fAB/fIB/QyPVed+zx3HPo9V537PHcc+IiL98AH98gH9DBrDgNSfASq/GsOA1J8BKr8iI/3wAf3yAf0M89KeEBERgT/z0p4QERGBPyIk/fAB/fIB/QyHO1RVVVXFv4c7VFVVVcW/IiX98AH98gH98gH98AH9USIm/ewB/QwAAAAAAABQPQAAAAAAAFA9Iif98gH9DE+bDgq045I7T5sOCrTjkjsiKP3wASIpICb98AEhFyAX/V4hKiAJIBf9DQgJCgsMDQ4PAAECAwABAgP9XyIXIBj98gEgGf3wASAa/fABIhv9TUE//csBIBcgGyAc/fABIB398AEiGyAe/fIB/fABIBsgH/3yAf3wASIbIBsgGyAb/fIBIhcgFyAXIBcgFyAXICD98gEgIf3wAf3yASAi/fAB/fIBICP98AH98gEgJP3wAf3yASAl/fAB/fIB/fIB/fAB/VEiF/3sASAn/fIBICj98AEiGyAX/fABIRkgGf1eIRkgJiAp/fEBISYgJv1eISYgFyAb/fEBIRcgF/1eIRcgEkGAoICAAGr9CQIAIRsCQCAmIBf9DQABAgMEBQYHEBESExQVFhciFyAqIBn9DQABAgMEBQYHEBESExQVFhf9QiIm/VNFDQBBACESA0AgAyAm/QsEUAJAIANB0ABqIBJBA3FBAnRyKAIAQQFxRQ0AIAMgCf0LBDAgAyAX/QsEQCADQcAAaiASQQJ0QQxxIityIANBMGogK3IqAgC7EICAgIAAtjgCACAD/QAEQCEXCyASQQFqIhJBBEcNAAsgFf0JAgAhFiAT/QkCACEUCyAQIBsgF/3mASIXIBb95gH95AEhECARIBcgFP3mAf3kASERIA9BAWoiDyAARw0ACyALIBD95QEhDCANIBH95QEhDiAKQQFqIgpBA0cNAAv9DAAAAAAAAAAAAAAAAAAAAAAhCSAGDQBBACEP/QwAAIA/AACAPwAAgD8AAIA/IhQhFgNAIA9BAnQiEkGAiICAAGoqAgAiAv0TIA4gEkGAkICAAGoiE/0JAgAiEP3mASAMIBJBgJiAgABqIhX9CQIAIhv95gH95AH95gEgEkGA0ICAAGr9CQIA/eUBIhn9XyIXIBj98gEgGv3wASImQT/9ywEgFyAmIBz98AEiJiAe/fIB/fABICYgH/3yAf3wASImICYgJiAm/fIBIhcgFyAXIBcgFyAXICD98gEgIf3wAf3yASAi/fAB/fIBICP98AH98gEgJP3wAf3yASAl/fAB/fIB/fIB/fAB/VEiEf3sASAn/fIBICj98AEiHSAR/fABIRcgF/1eISkgGSAX/Q0ICQoLDA0ODwABAgMAAQID/V8iFyAY/fIBIBr98AEiJkE//csBIBcgJiAc/fABIiYgHv3yAf3wASAmIB/98gH98AEiJiAmICYgJv3yASIXIBcgFyAXIBcgFyAg/fIBICH98AH98gEgIv3wAf3yASAj/fAB/fIBICT98AH98gEgJf3wAf3yAf3yAf3wAf1RIhf97AEgJ/3yASAo/fABIiYgF/3wASEqICr9XiEqIBEgHf3xASERIBH9XiERIBcgJv3xASEXIBf9XiEXIBJBgKCAgABqKgIAIAKU/RMhJgJAIBEgF/0NAAECAwQFBgcQERITFBUWFyIXICkgKv0NAAECAwQFBgcQERITFBUWF/1CIhH9U0UNAEEAIRIDQCADIBH9CwQgAkAgA0EgaiASQQNxQQJ0cigCAEEBcUUNACADIBn9CwQAIAMgF/0LBBAgA0EQaiASQQJ0QQxxIgpyIAMgCnIqAgC7EIGAgIAAtjgCACAD/QAEECEXCyASQQFqIhJBBEcNAAsgFf0JAgAhGyAT/QkCACEQCyAUIBsgJiAX/eYBIhcgG/3mAf3mAf3lASEUIAkgFyAQ/eYBIhcgG/3mAf3lASEJIBYgECAX/eYB/eUBIRYgD0EBaiIPIABHDQALIBYgFP3mASEICyAHQbC4gYAAaiAEIAggCSAJ/eYB/eUB/eUBIAT95wH9CwQAIAVBBGoiBSABSA0ACwsgA0HgAGokgICAgAAgAQs=';
const $f = Math.fround;
const $throw = (what) => { throw new Error(what); };
const $i = (v) => ((v = Math.trunc(v)) >= -2147483648 && v <= 2147483647 ? v | 0 : -2147483648);
const $rem = (a, b) => (b === 0 ? $throw('DivideByZeroException') : (a % b) | 0);
const $round = (v) => { const r = Math.round(v); return Math.abs(v % 1) === 0.5 && r % 2 !== 0 ? r - 1 : r; };
const $at = (a, i) => (i >= 0 && i < a.length ? a[i] : $throw('ArgumentOutOfRangeException'));
const $put = (a, i, v) => (i >= 0 && i < a.length ? (a[i] = v) : $throw('ArgumentOutOfRangeException'));
const $made = (n, one) => { const a = new Array(n); for (let i = 0; i < n; i++) a[i] = one(); return a; };
const $copy = (o) => (Array.isArray(o) ? o.slice() : o?.$copy ? o.$copy() : o);
const $code = (s, i) => (i >= 0 && i < s.length ? s.charCodeAt(i) : $throw('IndexOutOfRangeException'));
const $removeAt = (a, i) => { if (!(i >= 0 && i < a.length)) $throw('ArgumentOutOfRangeException'); a.splice(i, 1); };
const $sin = (v) => $f(Math.sin(v));
const $cos = (v) => $f(Math.cos(v));
const $sinCos = (v) => [$f(Math.sin(v)), $f(Math.cos(v))];
const $said = (v) => {
  if (v !== v || Math.abs(v) === Infinity) return v !== v ? 'NaN' : v > 0 ? 'Infinity' : '-Infinity';
  if (v === 0) return Object.is(v, -0) ? '-0' : '0';
  for (let n = 0; n < 9; n++) {
    const [digits, power] = v.toExponential(n).split('e'), at = Number(power);
    if ($f(Number(`${digits}e${power}`)) === v) return at >= -4 && at < 9 ? Number(`${digits}e${power}`).toFixed(Math.max(0, n - at)) : `${digits}E${at < 0 ? '-' : '+'}${String(Math.abs(at)).padStart(2, '0')}`;
  }
};
const $span = (a, from = 0, length = a.length - from) => (from < 0 || length < 0 || from + length > a.length ? $throw('ArgumentOutOfRangeException') : { a, from, length });
const $seen = (s, i) => (i >= 0 && i < s.length ? s.a[s.from + i] : $throw('IndexOutOfRangeException'));
const $wavesMade = await (async () => {
  try {
    const { instance } = await WebAssembly.instantiate(Uint8Array.from(atob($wavesCode), (c) => c.charCodeAt(0)), { sure: { sin: Math.sin, cos: Math.cos } }), e = instance.exports, m = e.memory.buffer;
    return { sample: e.sample, breaking: e.breaking, waves: new Float32Array(m, e.waves(), 2560), places: new Float32Array(m, e.places(), 3084).fill(1, 2056), out: new Float32Array(m, e.out(), 4112) };
  } catch {
    return null;
  }
})();
const $sampleSideBySide = (() => {
  const Most = 256, k = new Float64Array(Most), dirX = new Float64Array(Most), dirZ = new Float64Array(Most), sideX = new Float64Array(Most), sideZ = new Float64Array(Most), up = new Float64Array(Most), flowX = new Float64Array(Most), flowZ = new Float64Array(Most), down = new Float64Array(Most), ph = new Float64Array(Most), f = Math.fround;
  const Turns = 6.36619772367581382433e-01, A = 1.57079632673412561417, B = 6.07710050630396597660e-11, C = 2.02226624871116645580e-21, Doubt = 2.8421709430404007e-14, Rounder = 6755399441055744;
  const S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03, S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06, S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
  const C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03, C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07, C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;
  const sine = (x) => {
    if (!(Math.abs(x) <= 100000) || x === 0) return f(Math.sin(x));
    const n = x * Turns + Rounder - Rounder, q = n | 0, r = x - n * A - n * B - n * C, z = r * r, h = 0.5 * z, w = 1 - h;
    const v = q & 1 ? w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6))))))) : r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6)))));
    const s = q & 2 ? -v : v, doubt = Math.abs(s) * Doubt, sure = f(s - doubt);
    return sure === f(s + doubt) ? sure : f(Math.sin(x));
  };
  const quick = $wavesMade;
  return (sea, places, n, height, velocity, level, sampled, bare) => {
    const { count, flat, atX } = sea;
    if (n === 0 || n > 1024 || sea.bend !== null || sea.storms !== null || count > Most) return;
    const seam = sea.SeamShare(atX + places[0].x);
    for (let p = 0; p < n; p++) {
      const { x, z } = places[p], here = sea.SeamShare(atX + x);
      if ((here > 0 && here < 1) || here !== seam || !(Math.abs(x) + Math.abs(z) < 20000)) return;
    }
    const phase = seam <= 0 ? sea.phaseHere : sea.phaseAcross;
    if (quick) {
      const { waves: w, places: at, out, sample } = quick;
      for (let i = 0; i < count; i++) {
        const o = flat[i];
        if (bare) sea.Flatten(o, i, sea.floatA[i]);
        w[i] = o.k, w[256 + i] = o.dirX, w[512 + i] = o.dirZ, w[768 + i] = o.sideX, w[1024 + i] = o.sideZ, w[1280 + i] = o.up, w[1536 + i] = o.flowX, w[1792 + i] = o.flowZ, w[2048 + i] = o.flowDown, w[2304 + i] = phase[i];
      }
      for (let p = 0; p < n; p++) (at[p] = places[p].x), (at[1028 + p] = places[p].z);
      for (let p = n; p & 3; p++) (at[p] = at[n - 1]), (at[1028 + p] = at[1027 + n]);
      sample(count, n, level, sea.drifts ? 1 : 0);
      for (let p = 0; p < n; p++) {
        const v = velocity[p];
        height[p] = out[p];
        (v.x = out[1028 + p]), (v.y = out[2056 + p]), (v.z = out[3084 + p]);
      }
      sampled.v = true;
      return;
    }
    for (let i = 0; i < count; i++) {
      const w = flat[i];
      k[i] = w.k, dirX[i] = w.dirX, dirZ[i] = w.dirZ, sideX[i] = w.sideX, sideZ[i] = w.sideZ, up[i] = w.up, flowX[i] = w.flowX, flowZ[i] = w.flowZ, down[i] = w.flowDown, ph[i] = phase[i];
    }
    for (let p = 0; p < n; p++) {
      const px = f(places[p].x), pz = f(places[p].z);
      let x0 = px, z0 = pz;
      for (let step = 0; step < 4; step++) {
        let sx = f(0), sz = f(0);
        for (let i = 0; i < count; i++) {
          const x = f(f(k[i] * f(f(dirX[i] * x0) + f(dirZ[i] * z0))) - ph[i]);
          let c = 0;
          if (Math.abs(x) <= 100000) {
            const m = x * Turns + Rounder - Rounder, q = m | 0, r = x - m * A - m * B - m * C, z = r * r, h = 0.5 * z, w = 1 - h;
            const v = q & 1 ? r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6))))) : w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6)))))));
            const s = (q + 1) & 2 ? -v : v, doubt = Math.abs(s) * Doubt;
            c = f(s - doubt);
            if (c !== f(s + doubt)) c = f(Math.cos(x));
          } else c = f(Math.cos(x));
          sx = f(sx + f(sideX[i] * c));
          sz = f(sz + f(sideZ[i] * c));
        }
        x0 = f(px - sx);
        z0 = f(pz - sz);
      }
      let high = f(0), vx = f(0), vy = f(0), vz = f(0);
      for (let i = 0; i < count; i++) {
        const x = f(f(k[i] * f(f(dirX[i] * x0) + f(dirZ[i] * z0))) - ph[i]);
        let s = 0, c = 1;
        if (Math.abs(x) <= 100000 && x !== 0) {
          const m = x * Turns + Rounder - Rounder, q = m | 0, r = x - m * A - m * B - m * C, z = r * r, h = 0.5 * z, w = 1 - h;
          const a = r + z * r * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6))))), b = w + (1 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6))))))), odd = q & 1;
          const sv = odd ? b : a, cv = odd ? a : b, st = q & 2 ? -sv : sv, ct = (q + 1) & 2 ? -cv : cv, sd = Math.abs(st) * Doubt, cd = Math.abs(ct) * Doubt;
          s = f(st - sd);
          if (s !== f(st + sd)) s = f(Math.sin(x));
          c = f(ct - cd);
          if (c !== f(ct + cd)) c = f(Math.cos(x));
        } else (s = f(Math.sin(x))), (c = f(Math.cos(x)));
        high = f(high + f(up[i] * s));
        vx = f(vx + f(flowX[i] * s));
        vz = f(vz + f(flowZ[i] * s));
        vy = f(vy - f(down[i] * c));
      }
      if (sea.drifts) {
        vx = vz = f(0);
        for (let i = 0; i < count; i++) {
          const s = f(sine(f(f(k[i] * f(f(dirX[i] * px) + f(dirZ[i] * pz))) - ph[i])) + f(f(0.5 * up[i]) * k[i]));
          vx = f(vx + f(flowX[i] * s));
          vz = f(vz + f(flowZ[i] * s));
        }
      }
      height[p] = f(level + high);
      const v = velocity[p];
      (v.x = vx), (v.y = vy), (v.z = vz);
    }
    sampled.v = true;
  };
})();
const $sampleOne = (sea, xz, iterations, rough, Vector) => {
  if (!$wavesMade || iterations !== 4 || sea.drifts) return;
  const v = new Vector(), high = [0], done = { v: false }, shares = $wavesMade.places.subarray(2056, 2060).fill(rough);
  $sampleSideBySide(sea, [{ x: xz.x, z: xz.y }], 1, high, [v], 0, done, true);
  shares.fill(1);
  return done.v ? [high[0], v] : undefined;
};
const $breakingMany = (sea, at, n, into, foldAt) => {
  if (!$wavesMade || !sea.Breaks || n > 1024) return;
  const { waves: w, places, out, breaking } = $wavesMade, { drawn, drawnWaves, phaseHere } = sea.waves, fold = foldAt(sea.strength);
  if (!(fold > 0)) return;
  for (let i = 0; i < drawn; i++) {
    const o = drawnWaves[i];
    w[i] = o.k, w[256 + i] = o.dir.x, w[512 + i] = o.dir.y, w[768 + i] = $f(o.q * o.a), w[2304 + i] = phaseHere[i];
  }
  for (let p = 0; p < n; p++) if (!(Math.abs(places[p] = at[p].x) + Math.abs(places[1028 + p] = at[p].z) < 20000)) return;
  for (let p = n; p & 3; p++) (places[p] = places[n - 1]), (places[1028 + p] = places[1027 + n]);
  breaking(drawn, n, fold);
  for (let p = 0; p < n; p++) into[p] = out[p] < 0 ? 0 : out[p] > 1 ? 1 : out[p];
  return null;
};
const $r = new Float64Array(4);
const $find = (a, is, none) => { for (const v of a) if (is(v)) return v; return none(); };
const $within = (a, from, n) => (from < 0 || n < 0 || from + n > a.length ? $throw('ArgumentException') : null);
const $lay = (a, i, v) => (a[i] !== null && a[i]?.$set ? a[i].$set(v) : (a[i] = v));
const $clear = (a, none, from = 0, n = a.length) => { $within(a, from, n); for (let i = from; i < from + n; i++) $lay(a, i, none()); };
const $copies = (a, i, b, j, n, shares) => { $within(a, i, n), $within(b, j, n); const v = a.slice(i, i + n); if (shares) for (let k = 0; k < n; k++) v[k] = $copy(v[k]); for (let k = 0; k < n; k++) $lay(b, j + k, v[k]); };
const $less = (a, b) => (a < b ? -1 : a > b ? 1 : a === b ? 0 : a !== a ? (b !== b ? 0 : -1) : 1);
const $sorts = (a, less, items = null, from = 0, n = a.length) => {
  $within(a, from, n);
  const swap = (i, j) => { const v = a[i]; a[i] = a[j]; a[j] = v; if (items) { const w = items[i]; items[i] = items[j]; items[j] = w; } }, tidy = (i, j) => { if (less(a[i], a[j]) > 0) swap(i, j); };
  const down = (i, many, lo) => {
    const v = a[lo + i - 1], w = items?.[lo + i - 1];
    while (i <= many >> 1) {
      let c = 2 * i;
      if (c < many && less(a[lo + c - 1], a[lo + c]) < 0) c++;
      if (!(less(v, a[lo + c - 1]) < 0)) break;
      a[lo + i - 1] = a[lo + c - 1];
      if (items) items[lo + i - 1] = items[lo + c - 1];
      i = c;
    }
    a[lo + i - 1] = v;
    if (items) items[lo + i - 1] = w;
  };
  const sort = (lo, many, deep) => {
    while (many > 1) {
      if (many === 2) return tidy(lo, lo + 1);
      if (many === 3) return tidy(lo, lo + 1), tidy(lo, lo + 2), tidy(lo + 1, lo + 2);
      if (many <= 16) {
        for (let i = lo; i < lo + many - 1; i++) {
          const v = a[i + 1], w = items?.[i + 1];
          let j = i;
          for (; j >= lo && less(v, a[j]) < 0; j--) { a[j + 1] = a[j]; if (items) items[j + 1] = items[j]; }
          a[j + 1] = v;
          if (items) items[j + 1] = w;
        }
        return;
      }
      if (deep-- === 0) {
        for (let i = many >> 1; i >= 1; i--) down(i, many, lo);
        for (let i = many; i > 1; i--) { swap(lo, lo + i - 1); down(1, i - 1, lo); }
        return;
      }
      const hi = lo + many - 1, mid = lo + ((many - 1) >> 1);
      tidy(lo, mid), tidy(lo, hi), tidy(mid, hi);
      const pivot = a[mid];
      swap(mid, hi - 1);
      let l = lo, r = hi - 1;
      while (l < r) {
        while (less(a[++l], pivot) < 0);
        while (less(pivot, a[--r]) < 0);
        if (l >= r) break;
        swap(l, r);
      }
      if (l !== hi - 1) swap(l, hi - 1);
      sort(l + 1, hi - l, deep);
      many = l - lo;
    }
  };
  let at = from;
  if (less === $less) for (let i = from; i < from + n; i++) if (a[i] !== a[i]) swap(at++, i);
  n -= at - from;
  if (n > 1) sort(at, n, 2 * (32 - Math.clz32(n)));
};
class $Keyed {
  constructor(by) { this.by = by; this.of = new Map(); }
  get size() { return this.of.size; }
  has(k) { return this.of.has(this.by(k)); }
  get(k) { return this.of.get(this.by(k)); }
  set(k, v) { this.of.set(this.by(k), v); }
  delete(k) { return this.of.delete(this.by(k)); }
  clear() { this.of.clear(); }
}
class $Table {
  constructor(by) { this.where = by ? new $Keyed(by) : new Map(); this.kept = []; this.free = []; }
  get size() { return this.where.size; }
  has(k) { return this.where.has(k ?? $throw('ArgumentNullException')); }
  get(k) { const i = this.where.get(k ?? $throw('ArgumentNullException')); return i === undefined ? $throw('KeyNotFoundException') : this.kept[i].Value; }
  read(k, box, none) { const i = this.where.get(k ?? $throw('ArgumentNullException')); box.v = i === undefined ? none : this.kept[i].Value; return i !== undefined; }
  set(k, Value) {
    const was = this.where.get(k ?? $throw('ArgumentNullException'));
    if (was !== undefined) return (this.kept[was] = { Key: k, Value }).Value;
    const i = this.free.length ? this.free.pop() : this.kept.length;
    this.where.set(k, i);
    return (this.kept[i] = { Key: k, Value }).Value;
  }
  add(k, v) { if (this.has(k)) $throw('ArgumentException'); this.set(k, v); }
  joins(k) { if (this.has(k)) return false; this.set(k, true); return true; }
  delete(k) {
    const i = this.where.get(k ?? $throw('ArgumentNullException'));
    if (i === undefined) return false;
    this.where.delete(k);
    this.kept[i] = null;
    this.free.push(i);
    return true;
  }
  clear() { this.where.clear(); this.kept = []; this.free = []; }
  *$pairs() { for (const e of this.kept) if (e) yield e; }
  [Symbol.iterator]() { return this.$pairs(); }
  values() { return new $Side(this, 'Value'); }
  keys() { return new $Side(this, 'Key'); }
}
class $Side {
  constructor(of, side) { this.of = of; this.side = side; }
  get size() { return this.of.size; }
  *[Symbol.iterator]() { for (const e of this.of.$pairs()) yield e[this.side]; }
}
const $removes = (a, v) => { const i = a.indexOf(v); if (i >= 0) a.splice(i, 1); return i >= 0; };
class Aboard {
  constructor() { this.alike = new Alike(); this.ashore = true; this.follows = false; this.haul = 0; this.late = 0; this.oarPort = 0; this.oarStarboard = 0; this.owed = 0; this.ownSheet = false; this.rowsHard = 0; this.rowsTo = 0; this.said = null; this.sail = null; this.sailors = $made(4, () => null); this.she = null; this.sheetWanted = (-1); this.squall = null; this.steer = 0; }
  $new(told) { { (this.she = Afloat_Told_Singles(told));
(this.sail = new SailSeen().$new(this.she.boat.design));
(this.said = $made((32 + Math.imul(475, 3) | 0), () => 0));
}
return this; }
  Follows(other) { { if ((this.follows === other)) { return;
}(this.follows = other);
this.alike.Forgets();
}
}
  Hears(word, now) { { if ((!this.follows || !HerWord_Sound(word))) { return false;
}this.alike.Hears(this.she, word, now);
return true;
}
}
  Holds(sheet) { { (this.she.boat.step.Sail.SheetParted = !sheet);
}
}
  Pass(seconds, now) { let $1; { (this.owed = (this.owed + (this.follows ? this.alike.Hurry(this.she.boat.time, now, seconds, this.ashore) : seconds)));
let n = 0;
(this.she.ownSheet = (this.follows && this.ownSheet));
{ while ((((this.owed >= 0.02500000037252903) && (n < 24)))) { let still = (((this.she.boat.time - this.alike.settled) < 0.1599999964237213) ? 1 : 0);
let push = (this.follows ? $f(this.she.steerHeard * still) : this.steer);
let hauls = ((this.follows && !this.ownSheet) ? $f(this.she.haulHeard * still) : this.haul);
this.RowsRound();
for (let s of this.sailors) { { if ((s == null)) { continue;
}(s.Steer = (s.HasTiller ? push : 0));
(s.OarPort = ((s === $at(this.sailors, 0)) ? this.oarPort : 0));
(s.OarStarboard = ((s === $at(this.sailors, 0)) ? this.oarStarboard : 0));
}
}
(($1 = this.squall) == null ? null : $1.Step(this.she, this.follows));
if ((!this.follows && (this.sheetWanted >= 0))) { this.she.SheetTo(this.sheetWanted, 0.02500000037252903);
} else { this.she.Sheeted(hauls, 0.02500000037252903);
}if (!this.follows) { this.she.Lingers(0.02500000037252903);
}this.she.Tick(0.02500000037252903);
this.alike.Keeps(this.she.boat);
if (this.follows) { this.alike.Settles_Afloat(this.she);
}(this.owed = (this.owed - 0.02500000037252903));
(n = (n + 1 | 0));
}
}
if (((n === 24) && (this.owed > 0.02500000037252903))) { (this.late = (this.late + $i((this.owed / 0.02500000037252903)) | 0));
(this.owed = 0);
}
this.alike.Fades($f(seconds));
return n;
}
}
  Put(at, v) { return this.Put$(at, v.x, v.y, v.z); }
  Put$(at, v$x, v$y, v$z) { { $put(this.said, at, v$x);
$put(this.said, (at + 1 | 0), v$y);
$put(this.said, (at + 2 | 0), v$z);
}
}
  Rows(ahead, turn) { { (this.oarPort = Mathf_Clamp_Single_Single_Single($f(ahead + turn), (-1), 1));
(this.oarStarboard = Mathf_Clamp_Single_Single_Single($f(ahead + (-turn)), (-1), 1));
(this.rowsHard = 0);
}
}
  RowsRound() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37; { if ((this.rowsHard <= 0)) { return;
}OarsInHand_Toward$($f(this.rowsTo - ($1 = this.she.boat, $f($f(Math.atan2(($2 = $1.body.rotation, $3 = $2.w, $4 = $2.x, $5 = $2.y, $6 = $2.z, $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($6 * 2), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($6 * $9), $13 = $f($4 * $8), $14 = $f($4 * $9), $15 = $f($5 * $9), $16 = $f($3 * $7), $17 = $f($3 * $8), $18 = $f($3 * $9), $f($f($f($f(1 - $f($11 + $12)) * 0) + $f($f($13 - $18) * 0)) + $f($f($14 + $17) * 1))), ($19 = $1.body.rotation, $20 = $19.w, $21 = $19.x, $22 = $19.y, $23 = $19.z, $24 = $f($21 * 2), $25 = $f($22 * 2), $26 = $f($23 * 2), $27 = $f($21 * $24), $28 = $f($22 * $25), $29 = $f($23 * $26), $30 = $f($21 * $25), $31 = $f($21 * $26), $32 = $f($22 * $26), $33 = $f($20 * $24), $34 = $f($20 * $25), $35 = $f($20 * $26), $f($f($f($f($31 - $34) * 0) + $f($f($32 + $33) * 0)) + $f($f(1 - $f($27 + $28)) * 1))))) * 57.295780181884766))), $f(this.she.boat.body.angularVelocity.y * 57.295780181884766), this.rowsHard), $36 = $r[0], $37 = $r[1];
let oars$x = $36, oars$y = $37;
(this.oarPort = oars$x);
(this.oarStarboard = oars$y);
}
}
  RowsTo(yaw, hard) { { (this.rowsTo = yaw);
(this.rowsHard = hard);
if ((hard > 0)) { return;
}(this.oarPort = (this.oarStarboard = 0));
}
}
  Say(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30; { let body = this.she.boat.body;
let step = this.she.boat.step;
this.she.waves.Advance(this.she.boat.time, 0, 0);
this.sail.Shape(this.she.boat, this.she.beats, dt);
let left = $f(this.owed);
$1 = body.angularVelocity, $2 = $f(left * 0.5);
let spun$x = $f($1.x * $2), spun$y = $f($1.y * $2), spun$z = $f($1.z * $2);
$3 = this.alike.turnedOff, $4 = $3.w, $5 = $3.x, $6 = $3.y, $7 = $3.z, $8 = body.rotation, $9 = $8.w, $10 = $8.x, $11 = $8.y, $12 = $8.z, $13 = $f($f($f($f(1 * $9) - $f(spun$x * $10)) - $f(spun$y * $11)) - $f(spun$z * $12)), $14 = $f($f($f($f(1 * $10) + $f(spun$x * $9)) + $f(spun$y * $12)) - $f(spun$z * $11)), $15 = $f($f($f($f(1 * $11) + $f(spun$y * $9)) + $f(spun$z * $10)) - $f(spun$x * $12)), $16 = $f($f($f($f(1 * $12) + $f(spun$z * $9)) + $f(spun$x * $11)) - $f(spun$y * $10));
let turn$w = $f($f($f($f($4 * $13) - $f($5 * $14)) - $f($6 * $15)) - $f($7 * $16)), turn$x = $f($f($f($f($4 * $14) + $f($5 * $13)) + $f($6 * $16)) - $f($7 * $15)), turn$y = $f($f($f($f($4 * $15) + $f($6 * $13)) + $f($7 * $14)) - $f($5 * $16)), turn$z = $f($f($f($f($4 * $16) + $f($7 * $13)) + $f($5 * $15)) - $f($6 * $14));
let l = $f(Math.sqrt($f($f($f($f(turn$x * turn$x) + $f(turn$y * turn$y)) + $f(turn$z * turn$z)) + $f(turn$w * turn$w))));
$17 = $f(turn$w / l), $18 = $f(turn$x / l), $19 = $f(turn$y / l), $20 = $f(turn$z / l), turn$w = $17, turn$x = $18, turn$y = $19, turn$z = $20;
($21 = body.position, $22 = body.velocity, $23 = this.alike.off, this.Put$(0, $f($f($21.x + $f($22.x * left)) + $23.x), $f($f($21.y + $f($22.y * left)) + $23.y), $f($f($21.z + $f($22.z * left)) + $23.z)));
$put(this.said, 3, turn$x);
$put(this.said, 4, turn$y);
$put(this.said, 5, turn$z);
$put(this.said, 6, turn$w);
($24 = body.velocity, this.Put$(7, $24.x, $24.y, $24.z));
($25 = body.position, this.she.Wind$($25.x, $25.y, $25.z), $26 = $r[0], $27 = $r[1], $28 = $r[2], this.Put$(10, $26, $27, $28));
($29 = step.Sail.ApparentWind, this.Put$(13, $29.x, $29.y, $29.z));
$put(this.said, 16, step.Rudder.angle);
$put(this.said, 17, step.Sail.sheet);
$put(this.said, 18, this.sail.turn);
$put(this.said, 19, this.sail.ahead);
$put(this.said, 20, this.sail.fill);
$put(this.said, 21, this.sail.shiver);
$put(this.said, 22, step.Sail.set);
$put(this.said, 23, step.MastStrain);
$put(this.said, 24, (this.she.aground ? 1 : 0));
$put(this.said, 25, (this.she.touching ? 1 : 0));
$put(this.said, 26, this.she.gust);
$put(this.said, 27, $f(this.she.boat.water.Slam / $f(body.mass * 9.8100004196167)));
$put(this.said, 28, body.angularVelocity.y);
$put(this.said, 29, step.Sail.BestSheet());
$put(this.said, 30, $f(this.owed));
$put(this.said, 31, this.she.share);
{ let i = 0;
for (; (i < this.sail.points.length); (i = (i + 1 | 0))) { ($30 = $at(this.sail.points, i), this.Put$((32 + Math.imul(i, 3) | 0), $30.x, $30.y, $30.z));
}}
}
}
  Squalls(dockX, dockZ) { { (this.squall = new FirstSquall().$new(this.she, dockX, dockZ));
}
}
  Stands(who, on, x, z, atTheOar) { let $1; { let s = $at(this.sailors, who);
if ((on && (s == null))) { (s = $put(this.sailors, who, this.she.Aboard$(x, 0, z)));
} else { if ((!on && (s != null))) { this.she.Ashore(s);
$put(this.sailors, who, null);
return;
}
}if ((s == null)) { return;
}$1 = s.Place, $1.x = x, $1.y = 0, $1.z = z;
(s.HasTiller = atTheOar);
}
}
  Word() { let $1, $2; { let w = HerWord_Of(this.she);
$put(w, 17, ($1 = $f(Mathf_Clamp_Single_Single_Single(this.steer, (-1), 1) * 100), $i($round($1))));
$put(w, 18, ($2 = $f(Mathf_Clamp_Single_Single_Single(this.haul, (-1), 1) * 100), $i($round($2))));
return w;
}
}
}
class Afloat {
  constructor() { this.aground = false; this.beats = 0; this.bedAt = null; this.boat = null; this.cay = new Vector2(); this.first = new SeaWeather(); this.furled = false; this.further = []; this.gust = 1; this.gusts = new WindGusts(); this.haulHeard = 0; this.home = new Vector2(); this.lain = 0; this.leg = 0; this.legLaid = 0; this.ownSheet = false; this.posts = []; this.seed = 0; this.share = 1; this.shoal = 1; this.stands = 0; this.steerHeard = 0; this.steered = false; this.touching = false; this.turned = false; this.turnsFrom = (-1); this.waves = new SeaWaves(); this.way = new Vector2(); this.weather = new SeaWeather(); }
  Aboard(place) { return this.Aboard$(place.x, place.y, place.z); }
  Aboard$(place$x, place$y, place$z) { let $1, $2; { let s = ($1 = new Afloat_Sailor(), ($2 = $1.Place, $2.x = place$x, $2.y = place$y, $2.z = place$z, $2), $1);
this.boat.crew.push(s);
return s;
}
}
  $new(seed, weather, clock, at, yaw) { let $1, $2, $3; { (this.seed = seed);
(this.weather = (this.first = weather).$copy());
this.waves.Build(seed, weather);
this.waves.Advance(clock, 0, 0);
let sea = ($1 = new OpenSea().$new(this.waves, 0), ($1.strength = weather.windStrength), ($1.every = 2), $1);
(this.boat = ($2 = new CoreBoat().$new(BoatDesign_get_Raft(), sea, at.$copy(), yaw), ($2.time = clock), $2));
(this.boat.windAt = ($3 = this, $3.Wind.bind($3)));
this.boat.LayOnSea();
(this.boat.step.Sail.set = 1);
(this.boat.step.Sail.SheetParted = true);
}
return this; }
  Ashore(s) { { $removes(this.boat.crew, s);
}
}
  get At() { this.At$(); return new Vector2($r[0], $r[1]); }
  At$() { { $r[0] = this.boat.body.position.x, $r[1] = this.boat.body.position.z;
return;
}
}
  Begins(way) { { (this.leg = way);
(this.turnsFrom = (-1));
this.Blows(way);
}
}
  get Begun() { this.Begun$(); return new Vector2($r[0], $r[1]); }
  Begun$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { ((this.leg === 0) ? ($3 = this.cay, $1 = $3.x, $2 = $3.y) : ((($4 = this.leg, (($4 === 1) || ($4 >= 4))) ? ($7 = this.home, $5 = $7.x, $6 = $7.y) : ($8 = this.leg, $9 = ((($8 - 2 | 0) < this.further.length) ? $at(this.further, ($8 - 2 | 0)).$copy() : this.home.$copy()), $5 = $9.x, $6 = $9.y)), $1 = $5, $2 = $6)), $r[0] = $1, $r[1] = $2;
return;
}
}
  Blows(way) { let $1, $2, $3; { (this.legLaid = way);
(this.steered = false);
(this.weather = this.first.$copy());
if ((way !== 0)) { this.WindOf$(way), $1 = $r[0], $2 = $r[1], $3 = this.weather.windToward, $3.x = $1, $3.y = $2;
}this.waves.Build(this.seed, this.weather.$copy());
this.waves.Advance(this.boat.time, 0, 0);
this.boat.sea.AsksAnew();
(this.turned = true);
}
}
  CastOff() { { (this.boat.step.tied = false);
}
}
  Corner(i) { this.Corner$(i); return new Vector3($r[0], $r[1], $r[2]); }
  Corner$(i) { { $r[0] = $f($f($f(((i % 3 | 0) - 1 | 0)) * this.boat.design.beam) * 0.47999998927116394), $r[1] = (-0.30000001192092896), $r[2] = $f($f($f(((i / 3 | 0) - 1 | 0)) * this.boat.design.length) * 0.5);
return;
}
}
  DrawsRound(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25; { if (((((!(this.further.length > 0) || (this.leg === 0)) || this.boat.step.tied) || ((((this.leg === 0) ? ($3 = this.cay, $1 = $3.x, $2 = $3.y) : ((($4 = this.leg, (($4 === 1) || ($4 >= 4))) ? ($7 = this.home, $5 = $7.x, $6 = $7.y) : ($8 = this.leg, $9 = ((($8 - 2 | 0) < this.further.length) ? $at(this.further, ($8 - 2 | 0)).$copy() : this.home.$copy()), $5 = $9.x, $6 = $9.y)), $1 = $5, $2 = $6)), $10 = $f(this.boat.body.position.x - $1), $11 = $f(this.boat.body.position.z - $2), $f(Math.sqrt($f($f($10 * $10) + $f($11 * $11))))) < (this.steered ? 15 : 40))) || (($13 = (!($12 = this.leg, (($12 === 1) || ($12 >= 4))) ? this.home.$copy() : ((this.Side === (-1)) ? this.cay.$copy() : $at(this.further, this.Side).$copy()).$copy()), $14 = $f(this.boat.body.position.x - $13.x), $15 = $f(this.boat.body.position.z - $13.y), $f(Math.sqrt($f($f($14 * $14) + $f($15 * $15))))) < 40))) { return;
}$17 = (!($16 = this.leg, (($16 === 1) || ($16 >= 4))) ? this.home.$copy() : ((this.Side === (-1)) ? this.cay.$copy() : $at(this.further, this.Side).$copy()).$copy());
let to$x = $f($17.x - this.boat.body.position.x), to$y = $f($17.y - this.boat.body.position.z);
let turns = ((this.steered && (($18 = this.home, $19 = $f(this.boat.body.position.x - $18.x), $20 = $f(this.boat.body.position.z - $18.y), $f(Math.sqrt($f($f($19 * $19) + $f($20 * $20))))) < 240)) ? 5 : 1.5);
let now = $f($f(Math.atan2(this.weather.windToward.x, this.weather.windToward.y)) * 57.295780181884766);
let by = Mathf_DeltaAngle(now, $f($f(Math.atan2(to$x, to$y)) * 57.295780181884766));
let turned = $f($f(now + Mathf_Clamp_Single_Single_Single(by, $f((-turns) * dt), $f(turns * dt))) * 0.01745329238474369);
$24 = ($21 = this.weather.windToward, $22 = $21.x, $23 = $21.y, $f(Math.sqrt($f($f($22 * $22) + $f($23 * $23))))), $25 = this.weather.windToward, $25.x = $f($f(Math.sin(turned)) * $24), $25.y = $f($f(Math.cos(turned)) * $24);
}
}
  get Ends() { this.Ends$(); return new Vector2($r[0], $r[1]); }
  Ends$() { let $1, $2; { $2 = (!($1 = this.leg, (($1 === 1) || ($1 >= 4))) ? this.home.$copy() : ((this.Side === (-1)) ? this.cay.$copy() : $at(this.further, this.Side).$copy()).$copy()), $r[0] = $2.x, $r[1] = $2.y;
return;
}
}
  get Fold() { { return Breakers_FoldAt_Singles_Single(Breakers_BreaksUnder, this.weather.windStrength);
}
}
  Further(x, z) { { this.further.push(new Vector2(x, z));
}
}
  FurtherOf(way) { this.FurtherOf$(way); return new Vector2($r[0], $r[1]); }
  FurtherOf$(way) { let $1; { $1 = (((way - 2 | 0) < this.further.length) ? $at(this.further, (way - 2 | 0)).$copy() : this.home.$copy()), $r[0] = $1.x, $r[1] = $1.y;
return;
}
}
  get GoesFurther() { { return (this.further.length > 0);
}
}
  Ground(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91; { let shoves = ((((((this.leg === 0) || (this.further.length > 0)) && !this.boat.step.tied) && !(this.boat.step.Sail.set < 0.5)) && (this.boat.crew.length > 0)) && ((((this.leg === 0) ? ($3 = this.cay, $1 = $3.x, $2 = $3.y) : ((($4 = this.leg, (($4 === 1) || ($4 >= 4))) ? ($7 = this.home, $5 = $7.x, $6 = $7.y) : ($8 = this.leg, $9 = ((($8 - 2 | 0) < this.further.length) ? $at(this.further, ($8 - 2 | 0)).$copy() : this.home.$copy()), $5 = $9.x, $6 = $9.y)), $1 = $5, $2 = $6)), $10 = $f(this.boat.body.position.x - $1), $11 = $f(this.boat.body.position.z - $2), $f(Math.sqrt($f($f($10 * $10) + $f($11 * $11))))) < 75));
let body = this.boat.body;
{ let i = 0;
for (; (i < 9); (i = (i + 1 | 0))) { $12 = $f($f($f(((i % 3 | 0) - 1 | 0)) * this.boat.design.beam) * 0.47999998927116394), $13 = $f($f($f(((i / 3 | 0) - 1 | 0)) * this.boat.design.length) * 0.5), $14 = body.position, $15 = body.rotation, $16 = $15.w, $17 = $15.x, $18 = $15.y, $19 = $15.z, $20 = $f($17 * 2), $21 = $f($18 * 2), $22 = $f($19 * 2), $23 = $f($17 * $20), $24 = $f($18 * $21), $25 = $f($19 * $22), $26 = $f($17 * $21), $27 = $f($17 * $22), $28 = $f($18 * $22), $29 = $f($16 * $20), $30 = $f($16 * $21), $31 = $f($16 * $22);
let at$x = $f($14.x + $f($f($f($f(1 - $f($24 + $25)) * $12) + $f($f($26 - $31) * (-0.30000001192092896))) + $f($f($27 + $30) * $13))), at$y = $f($14.y + $f($f($f($f($26 + $31) * $12) + $f($f(1 - $f($23 + $25)) * (-0.30000001192092896))) + $f($f($28 - $29) * $13))), at$z = $f($14.z + $f($f($f($f($27 - $30) * $12) + $f($f($28 + $29) * (-0.30000001192092896))) + $f($f(1 - $f($23 + $24)) * $13)));
let deep = $f(this.bedAt(new Vector2(at$x, at$z)) - at$y);
if ((deep <= 0)) { continue;
}(this.aground = true);
let share = $f(body.mass / 9);
$32 = body.velocity, $33 = body.angularVelocity, $34 = $33.x, $35 = $33.y, $36 = $33.z, $37 = body.centerOfMass, $38 = $37.x, $39 = $37.y, $40 = $37.z, $41 = body.position, $42 = body.rotation, $43 = $42.w, $44 = $42.x, $45 = $42.y, $46 = $42.z, $47 = $f($44 * 2), $48 = $f($45 * 2), $49 = $f($46 * 2), $50 = $f($44 * $47), $51 = $f($45 * $48), $52 = $f($46 * $49), $53 = $f($44 * $48), $54 = $f($44 * $49), $55 = $f($45 * $49), $56 = $f($43 * $47), $57 = $f($43 * $48), $58 = $f($43 * $49), $59 = $f(at$x - $f($41.x + $f($f($f($f(1 - $f($51 + $52)) * $38) + $f($f($53 - $58) * $39)) + $f($f($54 + $57) * $40)))), $60 = $f(at$y - $f($41.y + $f($f($f($f($53 + $58) * $38) + $f($f(1 - $f($50 + $52)) * $39)) + $f($f($55 - $56) * $40)))), $61 = $f(at$z - $f($41.z + $f($f($f($f($54 - $57) * $38) + $f($f($55 + $56) * $39)) + $f($f(1 - $f($50 + $51)) * $40))));
let v$x = $f($32.x + $f($f($35 * $61) - $f($36 * $60))), v$y = $f($32.y + $f($f($36 * $59) - $f($34 * $61))), v$z = $f($32.z + $f($f($34 * $60) - $f($35 * $59)));
let up = ($62 = $f(share * $f($f(137.3400115966797 * deep) - $f(5 * v$y))), ((0 > $62) ? 0 : $62));
let along$x = v$x, along$y = 0, along$z = v$z;
let speed = $f(Math.sqrt($f($f($f(along$x * along$x) + $f(along$y * along$y)) + $f(along$z * along$z))));
((speed > 9.999999747378752E-05) ? ($68 = $f((-($66 = $f($f((shoves ? 0.10000000149011612 : 1) * 0.8999999761581421) * up), $67 = $f($f($f(share * speed) / dt) * 0.5), (($66 < $67) ? $66 : $67))) / speed), $63 = $f(along$x * $68), $64 = $f(along$y * $68), $65 = $f(along$z * $68)) : ($63 = 0, $64 = 0, $65 = 0));
let rub$x = $63, rub$y = $64, rub$z = $65;
body.AddForceAtPosition$(rub$x, up, rub$z, at$x, at$y, at$z);
}
}
if ((shoves && ((this.aground || this.touching) || (($69 = body.rotation, $70 = $69.w, $71 = $69.x, $72 = $69.y, $73 = $69.z, $74 = $f($71 * 2), $75 = $f($72 * 2), $76 = $f($73 * 2), $77 = $f($71 * $74), $78 = $f($72 * $75), $79 = $f($73 * $76), $80 = $f($71 * $75), $81 = $f($71 * $76), $82 = $f($72 * $76), $83 = $f($70 * $74), $84 = $f($70 * $75), $85 = $f($70 * $76), $86 = this.weather.windToward.x, $87 = this.weather.windToward.y, $88 = $f(Math.sqrt($f($f($f($86 * $86) + $f(0 * 0)) + $f($87 * $87)))), (($88 > 9.999999747378752E-06) ? ($89 = $f($86 / $88), $90 = $f(0 / $88), $91 = $f($87 / $88)) : ($89 = 0, $90 = 0, $91 = 0)), $f($f($f($f($f($f($f(1 - $f($78 + $79)) * 0) + $f($f($80 - $85) * 0)) + $f($f($81 + $84) * 1)) * $89) + $f($f($f($f($f($80 + $85) * 0) + $f($f(1 - $f($77 + $79)) * 0)) + $f($f($82 - $83) * 1)) * $90)) + $f($f($f($f($f($81 - $84) * 0) + $f($f($82 + $83) * 0)) + $f($f(1 - $f($77 + $78)) * 1)) * $91))) < 0.5)))) { this.ShovesOff();
}}
}
  Hands(dt) { let $1, $2, $3; { if (this.boat.step.MastBroken) { return;
}let sail = this.boat.step.Sail;
(sail.set = ($1 = sail.set, $2 = (this.furled ? 0.14000000059604645 : 1), $3 = $f(dt * (this.furled ? 0.550000011920929 : 0.3499999940395355)), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
}
}
  Lies(cayX, cayZ, homeX, homeZ) { let $1, $2; { $1 = this.cay, $1.x = cayX, $1.y = cayZ;
$2 = this.home, $2.x = homeX, $2.y = homeZ;
}
}
  Lingers(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { if ((this.turnsFrom >= 0)) { return;
}$2 = (!($1 = this.leg, (($1 === 1) || ($1 >= 4))) ? this.home.$copy() : ((this.Side === (-1)) ? this.cay.$copy() : $at(this.further, this.Side).$copy()).$copy());
let to$x = $2.x, to$y = $2.y;
$3 = this.boat.body.position;
let at$x = $3.x, at$y = $3.y, at$z = $3.z;
$4 = this.boat.body.velocity;
let v$x = $4.x, v$y = $4.y, v$z = $4.z;
$5 = this.way, $6 = this.way, $7 = $f(dt / 3), $8 = this.way, $8.x = $f($5.x + $f($f(v$x - $6.x) * $7)), $8.y = $f($5.y + $f($f(v$z - $6.y) * $7));
(this.lain = ((($9 = this.way, $10 = $9.x, $11 = $9.y, $f(Math.sqrt($f($f($10 * $10) + $f($11 * $11))))) < 0.44999998807907104) ? $f(this.lain + dt) : 0));
if (!((($12 = $f(at$x - to$x), $13 = $f(at$z - to$y), $f(Math.sqrt($f($f($12 * $12) + $f($13 * $13))))) < 75) && (this.lain > ((this.boat.crew.length > 0) ? 30 : 12)))) { return;
}(this.turnsFrom = this.boat.time);
(this.lain = 0);
}
}
  get Low() { { return (this.boat.step.Sail.set < 0.5);
}
}
  Next(way) { let $1, $2; { return ((way === 0) ? 1 : (!((way === 1) || (way >= 4)) ? ($2 = $rem(((way - 2 | 0) + 1 | 0), ($1 = this.further.length, ((1 > $1) ? 1 : $1))), (($2 === 0) ? 1 : ((4 + $2 | 0) - 1 | 0))) : ((this.Side === (-1)) ? 0 : (2 + this.Side | 0))));
}
}
  Parts() { let $1, $2, $3; { $1 = this.boat.step.post;
let post$x = $1.x, post$y = $1.y, post$z = $1.z;
if ((this.boat.step.tied && (($2 = $f(post$x - this.boat.body.position.x), $3 = $f(post$z - this.boat.body.position.z), $f(Math.sqrt($f($f($2 * $2) + $f($3 * $3))))) > $f(this.boat.step.tieLength + 25)))) { this.CastOff();
}}
}
  Post(x, z, round) { { this.posts.push(new Vector3(x, z, round));
}
}
  Posts() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95; { let body = this.boat.body;
let wide = $f(this.boat.design.beam * 0.5);
let length = $f(this.boat.design.length * 0.5);
for (let post of this.posts) { { $1 = post.x, $2 = body.position.y, $3 = post.y, $4 = body.rotation, $5 = $4.w, $6 = (-$4.x), $7 = (-$4.y), $8 = (-$4.z), $9 = body.position, $10 = $f($1 - $9.x), $11 = $f($2 - $9.y), $12 = $f($3 - $9.z), $13 = $f($6 * 2), $14 = $f($7 * 2), $15 = $f($8 * 2), $16 = $f($6 * $13), $17 = $f($7 * $14), $18 = $f($8 * $15), $19 = $f($6 * $14), $20 = $f($6 * $15), $21 = $f($7 * $15), $22 = $f($5 * $13), $23 = $f($5 * $14), $24 = $f($5 * $15);
let from$x = $f($f($f($f(1 - $f($17 + $18)) * $10) + $f($f($19 - $24) * $11)) + $f($f($20 + $23) * $12)), from$y = $f($f($f($f($19 + $24) * $10) + $f($f(1 - $f($16 + $18)) * $11)) + $f($f($21 - $22) * $12)), from$z = $f($f($f($f($20 - $23) * $10) + $f($f($21 + $22) * $11)) + $f($f(1 - $f($16 + $17)) * $12));
let x = $f($f(Math.abs(from$x) - wide) - post.z);
let z = $f($f(Math.abs(from$z) - length) - post.z);
if (((x >= 0) || (z >= 0))) { continue;
}(this.touching = true);
let side = (x > z);
let deep = (side ? (-x) : (-z));
(side ? ($25 = (-((from$x >= 0) ? 1 : (-1))), $26 = 0, $27 = 0) : ($25 = 0, $26 = 0, $27 = (-((from$z >= 0) ? 1 : (-1)))));
let away$x = $25, away$y = $26, away$z = $27;
$28 = Mathf_Clamp_Single_Single_Single(from$x, (-wide), wide), $29 = Mathf_Clamp_Single_Single_Single(from$z, (-length), length), $30 = body.position, $31 = body.rotation, $32 = $31.w, $33 = $31.x, $34 = $31.y, $35 = $31.z, $36 = $f($33 * 2), $37 = $f($34 * 2), $38 = $f($35 * 2), $39 = $f($33 * $36), $40 = $f($34 * $37), $41 = $f($35 * $38), $42 = $f($33 * $37), $43 = $f($33 * $38), $44 = $f($34 * $38), $45 = $f($32 * $36), $46 = $f($32 * $37), $47 = $f($32 * $38);
let at$x = $f($30.x + $f($f($f($f(1 - $f($40 + $41)) * $28) + $f($f($42 - $47) * 0)) + $f($f($43 + $46) * $29))), at$y = $f($30.y + $f($f($f($f($42 + $47) * $28) + $f($f(1 - $f($39 + $41)) * 0)) + $f($f($44 - $45) * $29))), at$z = $f($30.z + $f($f($f($f($43 - $46) * $28) + $f($f($44 + $45) * 0)) + $f($f(1 - $f($39 + $40)) * $29)));
$48 = body.rotation, $49 = $48.w, $50 = $48.x, $51 = $48.y, $52 = $48.z, $53 = $f($50 * 2), $54 = $f($51 * 2), $55 = $f($52 * 2), $56 = $f($50 * $53), $57 = $f($51 * $54), $58 = $f($52 * $55), $59 = $f($50 * $54), $60 = $f($50 * $55), $61 = $f($51 * $55), $62 = $f($49 * $53), $63 = $f($49 * $54), $64 = $f($49 * $55);
let way$x = $f($f($f($f(1 - $f($57 + $58)) * away$x) + $f($f($59 - $64) * away$y)) + $f($f($60 + $63) * away$z)), way$y = $f($f($f($f($59 + $64) * away$x) + $f($f(1 - $f($56 + $58)) * away$y)) + $f($f($61 - $62) * away$z)), way$z = $f($f($f($f($60 - $63) * away$x) + $f($f($61 + $62) * away$y)) + $f($f(1 - $f($56 + $57)) * away$z));
let push = $f(body.mass * ($95 = $f($f(22 * deep) - $f(6 * ($65 = body.velocity, $66 = body.angularVelocity, $67 = $66.x, $68 = $66.y, $69 = $66.z, $70 = body.centerOfMass, $71 = $70.x, $72 = $70.y, $73 = $70.z, $74 = body.position, $75 = body.rotation, $76 = $75.w, $77 = $75.x, $78 = $75.y, $79 = $75.z, $80 = $f($77 * 2), $81 = $f($78 * 2), $82 = $f($79 * 2), $83 = $f($77 * $80), $84 = $f($78 * $81), $85 = $f($79 * $82), $86 = $f($77 * $81), $87 = $f($77 * $82), $88 = $f($78 * $82), $89 = $f($76 * $80), $90 = $f($76 * $81), $91 = $f($76 * $82), $92 = $f(at$x - $f($74.x + $f($f($f($f(1 - $f($84 + $85)) * $71) + $f($f($86 - $91) * $72)) + $f($f($87 + $90) * $73)))), $93 = $f(at$y - $f($74.y + $f($f($f($f($86 + $91) * $71) + $f($f(1 - $f($83 + $85)) * $72)) + $f($f($88 - $89) * $73)))), $94 = $f(at$z - $f($74.z + $f($f($f($f($87 - $90) * $71) + $f($f($88 + $89) * $72)) + $f($f(1 - $f($83 + $84)) * $73)))), $f($f($f($f($65.x + $f($f($68 * $94) - $f($69 * $93))) * way$x) + $f($f($65.y + $f($f($69 * $92) - $f($67 * $94))) * way$y)) + $f($f($65.z + $f($f($67 * $93) - $f($68 * $92))) * way$z))))), ((0 > $95) ? 0 : $95)));
body.AddForceAtPosition$($f(way$x * push), $f(way$y * push), $f(way$z * push), at$x, at$y, at$z);
}
}
}
}
  Put(x, z, yaw) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { this.CastOff();
$1 = this.boat.body.position, $1.x = x, $1.y = 0, $1.z = z;
$2 = $f($f(0 * 0.01745329238474369) * 0.5), $3 = $f($f(yaw * 0.01745329238474369) * 0.5), $4 = $f($f(0 * 0.01745329238474369) * 0.5), $5 = $f(Math.sin($2)), $6 = $f(Math.cos($2)), $7 = $f(Math.sin($3)), $8 = $f(Math.cos($3)), $9 = $f(Math.sin($4)), $10 = $f(Math.cos($4)), $11 = this.boat.body.rotation, $11.w = $f($f($f($8 * $6) * $10) + $f($f($7 * $5) * $9)), $11.x = $f($f($f($8 * $5) * $10) + $f($f($7 * $6) * $9)), $11.y = $f($f($f($7 * $6) * $10) - $f($f($8 * $5) * $9)), $11.z = $f($f($f($8 * $6) * $9) - $f($f($7 * $5) * $10));
this.boat.sea.AsksAnew();
this.boat.LayOnSea();
}
}
  SeaAt(x, z) { { let at$x = x, at$y = z;
let there = $f(this.share * ((this.bedAt != null) ? this.Shelter$(at$x, at$y) : 1));
let here = $f(this.share * this.shoal);
return this.waves.Sample(new Vector2(at$x, at$y), 4, $f(there / here))[0];
}
}
  SheetTo(wanted, dt) { let $1, $2, $3; { let sail = this.boat.step.Sail;
(sail.sheet = ($1 = sail.sheet, $2 = Mathf_Clamp_Single_Single_Single(wanted, sail.minBoom, sail.maxBoom), $3 = $f(60 * dt), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
}
}
  Sheeted(push, dt) { { let sail = this.boat.step.Sail;
(sail.sheet = Mathf_Clamp_Single_Single_Single($f(sail.sheet + $f($f(push * 30) * dt)), sail.minBoom, sail.maxBoom));
}
}
  Shelter(at) { return this.Shelter$(at.x, at.y); }
  Shelter$(at$x, at$y) { let $1; { return ($1 = $f($f((-this.bedAt(new Vector2(at$x, at$y))) - 0.20000000298023224) / 3), $f(0.15000000596046448 + $f($f(1 - 0.15000000596046448) * Mathf_Clamp01($1))));
}
}
  get Shoves() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { return ((((((this.leg === 0) || (this.further.length > 0)) && !this.boat.step.tied) && !(this.boat.step.Sail.set < 0.5)) && (this.boat.crew.length > 0)) && ((((this.leg === 0) ? ($3 = this.cay, $1 = $3.x, $2 = $3.y) : ((($4 = this.leg, (($4 === 1) || ($4 >= 4))) ? ($7 = this.home, $5 = $7.x, $6 = $7.y) : ($8 = this.leg, $9 = ((($8 - 2 | 0) < this.further.length) ? $at(this.further, ($8 - 2 | 0)).$copy() : this.home.$copy()), $5 = $9.x, $6 = $9.y)), $1 = $5, $2 = $6)), $10 = $f(this.boat.body.position.x - $1), $11 = $f(this.boat.body.position.z - $2), $f(Math.sqrt($f($f($10 * $10) + $f($11 * $11))))) < 75));
}
}
  ShovesOff() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27; { let body = this.boat.body;
$1 = this.weather.windToward.x, $2 = this.weather.windToward.y, $3 = $f(Math.sqrt($f($f($f($1 * $1) + $f(0 * 0)) + $f($2 * $2)))), (($3 > 9.999999747378752E-06) ? ($4 = $f($1 / $3), $5 = $f(0 / $3), $6 = $f($2 / $3)) : ($4 = 0, $5 = 0, $6 = 0));
let way$x = $4, way$y = $5, way$z = $6;
$7 = body.rotation, $8 = $7.w, $9 = $7.x, $10 = $7.y, $11 = $7.z, $12 = $f($9 * 2), $13 = $f($10 * 2), $14 = $f($11 * 2), $15 = $f($9 * $12), $16 = $f($10 * $13), $17 = $f($11 * $14), $18 = $f($9 * $13), $19 = $f($9 * $14), $20 = $f($10 * $14), $21 = $f($8 * $12), $22 = $f($8 * $13), $23 = $f($8 * $14);
let ahead$x = $f($f($f($f(1 - $f($16 + $17)) * 0) + $f($f($18 - $23) * 0)) + $f($f($19 + $22) * 1)), ahead$y = $f($f($f($f($18 + $23) * 0) + $f($f(1 - $f($15 + $17)) * 0)) + $f($f($20 - $21) * 1)), ahead$z = $f($f($f($f($19 - $22) * 0) + $f($f($20 + $21) * 0)) + $f($f(1 - $f($15 + $16)) * 1));
let off = $f($f($f(ahead$x * way$x) + $f(ahead$y * way$y)) + $f(ahead$z * way$z));
let side = $f($f(ahead$x * way$z) - $f(ahead$z * way$x));
($26 = $f($f(body.mass * ($25 = $f(0.8999999761581421 - ($24 = body.velocity, $f($f($f($24.x * way$x) + $f($24.y * way$y)) + $f($24.z * way$z)))), ((0 > $25) ? 0 : $25))) * 2), body.AddForce$($f(way$x * $26), $f(way$y * $26), $f(way$z * $26)));
if (((off < 0.800000011920929) && !(this.steered && (this.further.length > 0)))) { body.AddTorque$(0, $f($f($f(((side > 0) ? (-1) : 1) * body.mass) * ($27 = $f(0.5 - Math.abs(body.angularVelocity.y)), ((0 > $27) ? 0 : $27))) * 4), 0);
}}
}
  get Side() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30; { $1 = this.home;
let off$x = $f(this.boat.body.position.x - $1.x), off$y = $f(this.boat.body.position.z - $1.y);
if (((((this.further.length > 0) && !this.steered) && ($2 = this.leg, (($2 === 1) || ($2 >= 4)))) && ($f(Math.sqrt($f($f(off$x * off$x) + $f(off$y * off$y)))) < 240))) { return $rem(($3 = this.leg, (($3 === 1) ? 0 : (($3 - 4 | 0) + 1 | 0))), this.further.length);
}$4 = this.boat.body.rotation, $5 = $4.w, $6 = $4.x, $7 = $4.y, $8 = $4.z, $9 = $f($6 * 2), $10 = $f($7 * 2), $11 = $f($8 * 2), $12 = $f($6 * $9), $13 = $f($7 * $10), $14 = $f($8 * $11), $15 = $f($6 * $10), $16 = $f($6 * $11), $17 = $f($7 * $11), $18 = $f($5 * $9), $19 = $f($5 * $10), $20 = $f($5 * $11);
let bow$x = $f($f($f($f(1 - $f($13 + $14)) * 0) + $f($f($15 - $20) * 0)) + $f($f($16 + $19) * 1)), bow$y = $f($f($f($f($15 + $20) * 0) + $f($f(1 - $f($12 + $14)) * 0)) + $f($f($17 - $18) * 1)), bow$z = $f($f($f($f($16 - $19) * 0) + $f($f($17 + $18) * 0)) + $f($f(1 - $f($12 + $13)) * 1));
(($f(Math.sqrt($f($f(off$x * off$x) + $f(off$y * off$y)))) < 240) ? ($21 = bow$x, $22 = bow$z) : ($21 = off$x, $22 = off$y));
let to$x = $21, to$y = $22;
let side = (-1);
let most = (($23 = this.cay, $24 = this.home, new Vector2($f($23.x - $24.x), $f($23.y - $24.y))).normalized$(), $25 = $r[0], $26 = $r[1], $f($f(to$x * $25) + $f(to$y * $26)));
{ let i = 0;
for (; (i < this.further.length); (i = (i + 1 | 0))) { let by = (($27 = $at(this.further, i), $28 = this.home, new Vector2($f($27.x - $28.x), $f($27.y - $28.y))).normalized$(), $29 = $r[0], $30 = $r[1], $f($f(to$x * $29) + $f(to$y * $30)));
if ((by <= most)) { continue;
}(most = by);
(side = i);
}
}
return side;
}
}
  Tick(dt = 0.02500000037252903) { { (this.aground = (this.touching = false));
this.Parts();
this.Weathers();
(this.steered = !!(this.steered | (!this.boat.step.tied && (Math.abs(this.boat.step.Rudder.angle) > 6))));
this.DrawsRound(dt);
this.Hands(dt);
if ((this.bedAt != null)) { this.Ground(dt);
}if ((this.posts.length > 0)) { this.Posts();
}this.boat.Tick(dt);
}
}
  Tied(post, slack, byTheStern = false) { return this.Tied$(post.x, post.y, post.z, slack, byTheStern); }
  Tied$(post$x, post$y, post$z, slack, byTheStern) { let $1, $2; { (this.boat.step.tied = true);
$1 = this.boat.step.post, $1.x = post$x, $1.y = post$y, $1.z = post$z;
(this.boat.step.tieLength = slack);
$2 = this.boat.step.painterCleat, $2.x = 0, $2.y = 0.05000000074505806, $2.z = $f(this.boat.design.length * (byTheStern ? (-0.47999998927116394) : 0.41999998688697815));
}
}
  TiedAt(x, z, slack, byTheStern) { { this.Tied$(x, 1, z, slack, byTheStern);
}
}
  Told_Int32s_Boolean(word, whole) { { let step = this.boat.step;
let is_ = $at(word, 19);
(step.Rudder.set = $f($f($at(word, 13)) * 0.10000000149011612));
(step.Rudder.angle = $f($f($at(word, 14)) * 0.10000000149011612));
(this.steerHeard = $f($f($at(word, 17)) * 0.009999999776482582));
(this.haulHeard = (this.ownSheet ? 0 : $f($f($at(word, 18)) * 0.009999999776482582)));
if ((whole || !this.ownSheet)) { (step.Sail.sheet = $f($f($at(word, 15)) * 0.10000000149011612));
}(step.Sail.SheetParted = ((is_ & 1) === 0));
let noMast = ((is_ & 8) !== 0);
if ((noMast && !step.MastBroken)) { step.BreakMast();
}(this.stands = ((!noMast && step.MastBroken) ? (this.stands + 1 | 0) : 0));
if (((step.MastBroken && !noMast) && (whole || (this.stands > 20)))) { this.Whole();
}(this.furled = ((is_ & 16) !== 0));
if ((whole && !step.MastBroken)) { (step.Sail.set = (this.furled ? 0.14000000059604645 : 1));
}if (whole) { step.Sail.Show($f($f($at(word, 16)) * 0.10000000149011612));
}(this.leg = $at(word, 20));
(this.turnsFrom = (($at(word, 21) < 0) ? (-1) : ($at(word, 21) * 0.001)));
if (((is_ & 2) === 0)) { this.CastOff();
} else { this.TiedAt($f($f($at(word, 22)) * 0.0010000000474974513), $f($f($at(word, 23)) * 0.0010000000474974513), $f($f($at(word, 24)) * 0.0010000000474974513), ((is_ & 4) !== 0));
}if (whole) { this.boat.sea.AsksAnew();
}}
}
  Weathers() { let $1, $2, $3, $4, $5, $6; { let since = (this.boat.time - this.turnsFrom);
if (((this.turnsFrom >= 0) && (since >= 27))) { (this.leg = ($1 = this.leg, (($1 === 0) ? 1 : (!(($1 === 1) || ($1 >= 4)) ? ($3 = $rem((($1 - 2 | 0) + 1 | 0), ($2 = this.further.length, ((1 > $2) ? 1 : $2))), (($3 === 0) ? 1 : ((4 + $3 | 0) - 1 | 0))) : ((this.Side === (-1)) ? 0 : (2 + this.Side | 0))))));
(this.turnsFrom = (-1));
}
let turning = (this.turnsFrom >= 0);
(this.share = (turning ? Lull_Share(since) : 1));
let blows = ((turning && (since >= 10.5)) ? ($4 = this.leg, (($4 === 0) ? 1 : (!(($4 === 1) || ($4 >= 4)) ? ($6 = $rem((($4 - 2 | 0) + 1 | 0), ($5 = this.further.length, ((1 > $5) ? 1 : $5))), (($6 === 0) ? 1 : ((4 + $6 | 0) - 1 | 0))) : ((this.Side === (-1)) ? 0 : (2 + this.Side | 0))))) : this.leg);
if ((blows !== this.legLaid)) { this.Blows(blows);
}(this.shoal = ((this.bedAt != null) ? this.Shelter$(this.boat.body.position.x, this.boat.body.position.z) : 1));
this.waves.Calm($f(this.share * this.shoal));
}
}
  Whole() { { if (this.boat.step.MastBroken) { this.boat.step.StepMast(this.boat.design.sailArea);
}(this.boat.step.Sail.set = 1);
(this.furled = false);
}
}
  Wind(at) { this.Wind$(at.x, at.y, at.z); return new Vector3($r[0], $r[1], $r[2]); }
  Wind$(at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { this.gusts.Set(this.seed, this.boat.time);
(this.gust = this.gusts.At$(at$x, at$y, at$z, this.weather.gusts));
$1 = this.weather, ((($2 = $1.windToward, $3 = $2.x, $4 = $2.y, $f($f($3 * $3) + $f($4 * $4))) > 9.999999974752427E-07) ? ($1.windToward.normalized$(), $7 = $r[0], $8 = $r[1], $5 = $7, $6 = $8) : ($5 = 1, $6 = 0)), $13 = (($1.windStrength >= 1) ? SeaWeather_Table(SeaWeather_Speeds, $1.windStrength) : ($9 = $f($at(SeaWeather_Speeds, 0) * $f(1 - Mathf_Clamp01($1.still))), $10 = $at(SeaWeather_Speeds, 1), $12 = ($11 = $1.windStrength, ((0 > $11) ? 0 : $11)), $f($9 + $f($f($10 - $9) * Mathf_Clamp01($12))))), $14 = $f(this.gust * this.share), $r[0] = $f($f($5 * $13) * $14), $r[1] = $f($f(0 * $13) * $14), $r[2] = $f($f($6 * $13) * $14);
return;
}
}
  WindOf(way) { this.WindOf$(way); return new Vector2($r[0], $r[1]); }
  WindOf$(way) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { if ((way === 0)) { $1 = this.first.windToward, $r[0] = $1.x, $r[1] = $1.y;
return;
}if (!(this.further.length > 0)) { $2 = this.first.windToward, $r[0] = (-$2.x), $r[1] = (-$2.y);
return;
}if (!((way === 1) || (way >= 4))) { ($3 = this.home, $4 = (((way - 2 | 0) < this.further.length) ? $at(this.further, (way - 2 | 0)).$copy() : this.home.$copy()), new Vector2($f($3.x - $4.x), $f($3.y - $4.y))).normalized$(), $5 = $r[0], $6 = $r[1], $r[0] = $5, $r[1] = $6;
return;
}let side = ((($7 = this.home, $8 = $f(this.boat.body.position.x - $7.x), $9 = $f(this.boat.body.position.z - $7.y), $f(Math.sqrt($f($f($8 * $8) + $f($9 * $9))))) < 240) ? (-1) : this.Side);
($10 = $at(this.further, ((side === (-1)) ? $rem(((way === 1) ? 0 : ((way - 4 | 0) + 1 | 0)), this.further.length) : side)), $11 = this.home, new Vector2($f($10.x - $11.x), $f($10.y - $11.y))).normalized$(), $12 = $r[0], $13 = $r[1], $r[0] = $12, $r[1] = $13;
return;
}
}
}
class Afloat_Sailor {
  constructor() { this.HasTiller = false; this.High = 0.550000011920929; this.OarPort = 0; this.OarStarboard = 0; this.Place = new Vector3(); this.Steer = 0; }
  get Anchoring() { { return 0;
}
}
  get Bailing() { { return false;
}
}
  get Throttle() { { return 0;
}
}
}
class Afloat_SkyTold {
  constructor() { this.steering = new Vector2(); }
  Steering(seed) { this.Steering$(seed); return new Vector2($r[0], $r[1]); }
  Steering$(seed) { let $1; { $1 = this.steering, $r[0] = $1.x, $r[1] = $1.y;
return;
}
}
}
class Alike {
  constructor() { this.ahead = 0; this.heard = 0; this.knows = false; this.last = (-1); this.leapt = 0; this.many = 0; this.off = new Vector3(); this.settled = (-1); this.slowBest = 0; this.slowSince = (-1); this.turnedOff = new Quaternion(1, 0, 0, 0); this.waits = []; this.was = $made(320, () => new Alike_Was()); this.wrong = 0; this.wrongTurn = 0; }
  Fades(dt) { let $1, $2, $3, $4, $5, $6, $7, $8; { let left = $f(Math.exp($f((-2.5999999046325684) * dt)));
$1 = this.off, $2 = this.off, $2.x = $f($1.x * left), $2.y = $f($1.y * left), $2.z = $f($1.z * left);
$3 = this.turnedOff, Quaternion_Slerp$(1, 0, 0, 0, $3.w, $3.x, $3.y, $3.z, left), $4 = $r[0], $5 = $r[1], $6 = $r[2], $7 = $r[3], $8 = this.turnedOff, $8.w = $4, $8.x = $5, $8.y = $6, $8.z = $7;
}
}
  FallsBehind(best, now) { { if ((best > (this.ahead - 0.4000000059604645))) { (this.slowSince = (-1));
return;
}
(this.slowBest = ((this.slowSince < 0) ? best : Math.max(this.slowBest, best)));
if ((this.slowSince < 0)) { (this.slowSince = now);
}if (((now - this.slowSince) < 1.600000023841858)) { return;
}(this.ahead = this.slowBest);
(this.slowSince = (-1));
}
}
  Forgets() { { (this.knows = false);
(this.waits.length = 0);
(this.settled = (-1));
(this.slowSince = (-1));
}
}
  Fresh(sea) { { return ((sea - this.settled) < 0.1599999964237213);
}
}
  Hears(she, word, now) { { let time = ($at(word, 0) * 0.001);
let best = (time - now);
(this.ahead = (this.knows ? Math.max(this.ahead, best) : best));
(this.knows = true);
this.FallsBehind(best, now);
(this.heard = (this.heard + 1 | 0));
if ((Math.abs(((now + this.ahead) - she.boat.time)) > 6)) { this.Takes(she, word);
return;
}
this.waits.push(word);
this.Settles_Afloat(she);
}
}
  Hurry(sea, now, seconds, ashore) { { if (!this.knows) { return seconds;
}(this.ahead = (this.ahead - (0.004000000189989805 * seconds)));
let behind = ((now + this.ahead) - sea);
let most = ((behind < (-0.8999999761581421)) ? 0.699999988079071 : (ashore ? 0.5 : 0.11999999731779099));
let hurries = ((behind > 0.4000000059604645) ? 1 : most);
return (seconds * (1 + Math.max((-most), Math.min(hurries, (behind * 0.800000011920929)))));
}
}
  Keeps(boat) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { (this.last = ((this.last + 1 | 0) % 320 | 0));
(this.many = ($1 = (this.many + 1 | 0), (($1 < 320) ? $1 : 320)));
let b = boat.body;
($at(this.was, this.last).time = boat.time);
$2 = b.position, $3 = $at(this.was, this.last).at, $3.x = $2.x, $3.y = $2.y, $3.z = $2.z;
$4 = b.velocity, $5 = $at(this.was, this.last).goes, $5.x = $4.x, $5.y = $4.y, $5.z = $4.z;
$6 = b.angularVelocity, $7 = $at(this.was, this.last).swings, $7.x = $6.x, $7.y = $6.y, $7.z = $6.z;
$8 = b.rotation, $9 = $at(this.was, this.last).turn, $9.w = $8.w, $9.x = $8.x, $9.y = $8.y, $9.z = $8.z;
}
}
  Settles_Afloat(she) { let $1; { let word = null;
{ let k = 0;
for (; (k < this.waits.length); (k = (k + 1 | 0))) { let at = ($at($at(this.waits, k), 0) * 0.001);
if ((at > she.boat.time)) { continue;
}if ((at > this.settled)) { (word = $at(this.waits, k));
(this.settled = at);
}
$removeAt(this.waits, ($1 = k, (k = ($1 - 1 | 0)), $1));
}
}
if ((word != null)) { this.Settles_Afloat_Int32s_Double(she, word, this.settled);
}}
}
  Settles_Afloat_Int32s_Double(she, word, s) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130, $131, $132, $133, $134, $135, $136, $137, $138, $139, $140, $141, $142, $143, $144, $145, $146, $147, $148, $149, $150, $151, $152, $153, $154, $155; { she.Told_Int32s_Boolean(word, false);
if ((this.many < 2)) { return;
}let back = 0;
{ while ((((back < (this.many - 1 | 0)) && ($at(this.was, (((this.last - back | 0) + 320 | 0) % 320 | 0)).time > s)))) { (back = (back + 1 | 0));
}}
let i = (((this.last - back | 0) + 320 | 0) % 320 | 0);
if (($at(this.was, i).time > s)) { return;
}let j = ((back > 0) ? ((i + 1 | 0) % 320 | 0) : i);
let u = ((back > 0) ? $f(((s - $at(this.was, i).time) / ($at(this.was, j).time - $at(this.was, i).time))) : 0);
HerWord_Place$(word), $1 = $r[0], $2 = $r[1], $3 = $r[2], $4 = $at(this.was, i).at, $5 = $4.x, $6 = $4.y, $7 = $4.z, $8 = $at(this.was, j).at, $9 = $f($5 + $f($f($8.x - $5) * u)), $10 = $f($6 + $f($f($8.y - $6) * u)), $11 = $f($7 + $f($f($8.z - $7) * u));
let gap$x = $f($1 - $9), gap$y = $f($2 - $10), gap$z = $f($3 - $11);
HerWord_Speed$(word), $12 = $r[0], $13 = $r[1], $14 = $r[2], $15 = $at(this.was, i).goes, $16 = $15.x, $17 = $15.y, $18 = $15.z, $19 = $at(this.was, j).goes, $20 = $f($16 + $f($f($19.x - $16) * u)), $21 = $f($17 + $f($f($19.y - $17) * u)), $22 = $f($18 + $f($f($19.z - $18) * u));
let goes$x = $f($12 - $20), goes$y = $f($13 - $21), goes$z = $f($14 - $22);
HerWord_Spin$(word), $23 = $r[0], $24 = $r[1], $25 = $r[2], $26 = $at(this.was, i).swings, $27 = $26.x, $28 = $26.y, $29 = $26.z, $30 = $at(this.was, j).swings, $31 = $f($27 + $f($f($30.x - $27) * u)), $32 = $f($28 + $f($f($30.y - $28) * u)), $33 = $f($29 + $f($f($30.z - $29) * u));
let swings$x = $f($23 - $31), swings$y = $f($24 - $32), swings$z = $f($25 - $33);
$34 = $at(this.was, i).turn, $35 = $at(this.was, j).turn, Quaternion_Slerp$($34.w, $34.x, $34.y, $34.z, $35.w, $35.x, $35.y, $35.z, u), $36 = $r[0], $37 = $r[1], $38 = $r[2], $39 = $r[3];
let had$w = $36, had$x = $37, had$y = $38, had$z = $39;
HerWord_Turned$(word), $40 = $r[0], $41 = $r[1], $42 = $r[2], $43 = $r[3], $44 = (-had$x), $45 = (-had$y), $46 = (-had$z);
let turn$w = $f($f($f($f($40 * had$w) - $f($41 * $44)) - $f($42 * $45)) - $f($43 * $46)), turn$x = $f($f($f($f($40 * $44) + $f($41 * had$w)) + $f($42 * $46)) - $f($43 * $45)), turn$y = $f($f($f($f($40 * $45) + $f($42 * had$w)) + $f($43 * $44)) - $f($41 * $46)), turn$z = $f($f($f($f($40 * $46) + $f($43 * had$w)) + $f($41 * $45)) - $f($42 * $44));
(this.wrong = $f(Math.sqrt($f($f($f(gap$x * gap$x) + $f(gap$y * gap$y)) + $f(gap$z * gap$z)))));
(this.wrongTurn = $f($f(2 * ($47 = Mathf_Clamp01(Math.abs($f($f($f($f(turn$x * 0) + $f(turn$y * 0)) + $f(turn$z * 0)) + $f(turn$w * 1)))), $f(Math.acos($47)))) * 57.295780181884766));
if ((this.wrong > 8)) { this.Takes(she, word);
return;
}
let b = she.boat.body;
$48 = b.position, $49 = this.off;
let seen$x = $f($48.x + $49.x), seen$y = $f($48.y + $49.y), seen$z = $f($48.z + $49.z);
$50 = this.turnedOff, $51 = $50.w, $52 = $50.x, $53 = $50.y, $54 = $50.z, $55 = b.rotation, $56 = $55.w, $57 = $55.x, $58 = $55.y, $59 = $55.z;
let faced$w = $f($f($f($f($51 * $56) - $f($52 * $57)) - $f($53 * $58)) - $f($54 * $59)), faced$x = $f($f($f($f($51 * $57) + $f($52 * $56)) + $f($53 * $59)) - $f($54 * $58)), faced$y = $f($f($f($f($51 * $58) + $f($53 * $56)) + $f($54 * $57)) - $f($52 * $59)), faced$z = $f($f($f($f($51 * $59) + $f($54 * $56)) + $f($52 * $58)) - $f($53 * $57));
let since = $f((she.boat.time - s));
let bobs = $f(Math.exp($f((-$f(since / 0.07000000029802322)) * $f(since / 0.07000000029802322))));
let yaws = $f(Math.exp($f((-since) / 0.800000011920929)));
let yaw = Mathf_DeltaAngle(($60 = $f(had$x * 2), $61 = $f(had$y * 2), $62 = $f(had$z * 2), $63 = $f(had$x * $60), $64 = $f(had$y * $61), $65 = $f(had$z * $62), $66 = $f(had$x * $61), $67 = $f(had$x * $62), $68 = $f(had$y * $62), $69 = $f(had$w * $60), $70 = $f(had$w * $61), $71 = $f(had$w * $62), $72 = $f($f($f($f(1 - $f($64 + $65)) * 0) + $f($f($66 - $71) * 0)) + $f($f($67 + $70) * 1)), $73 = $f($f($f($f($66 + $71) * 0) + $f($f(1 - $f($63 + $65)) * 0)) + $f($f($68 - $69) * 1)), $74 = $f($f($f($f($67 - $70) * 0) + $f($f($68 + $69) * 0)) + $f($f(1 - $f($63 + $64)) * 1)), $f($f(Math.atan2($72, $74)) * 57.295780181884766)), (HerWord_Turned$(word), $75 = $r[0], $76 = $r[1], $77 = $r[2], $78 = $r[3], $79 = $f($76 * 2), $80 = $f($77 * 2), $81 = $f($78 * 2), $82 = $f($76 * $79), $83 = $f($77 * $80), $84 = $f($78 * $81), $85 = $f($76 * $80), $86 = $f($76 * $81), $87 = $f($77 * $81), $88 = $f($75 * $79), $89 = $f($75 * $80), $90 = $f($75 * $81), $91 = $f($f($f($f(1 - $f($83 + $84)) * 0) + $f($f($85 - $90) * 0)) + $f($f($86 + $89) * 1)), $92 = $f($f($f($f($85 + $90) * 0) + $f($f(1 - $f($82 + $84)) * 0)) + $f($f($87 - $88) * 1)), $93 = $f($f($f($f($86 - $89) * 0) + $f($f($87 + $88) * 0)) + $f($f(1 - $f($82 + $83)) * 1)), $f($f(Math.atan2($91, $93)) * 57.295780181884766)));
$94 = $f(Math.sqrt($f($f($f(0 * 0) + $f(1 * 1)) + $f(0 * 0)))), (($94 > 9.999999747378752E-06) ? ($95 = $f(0 / $94), $96 = $f(1 / $94), $97 = $f(0 / $94)) : ($95 = 0, $96 = 0, $97 = 0)), $98 = $f($f(yaw * 0.01745329238474369) * 0.5), $99 = $f(Math.sin($98)), Quaternion_Slerp$($f(Math.cos($98)), $f($95 * $99), $f($96 * $99), $f($97 * $99), turn$w, turn$x, turn$y, turn$z, bobs), $100 = $r[0], $101 = $r[1], $102 = $r[2], $103 = $r[3], turn$w = $100, turn$x = $101, turn$y = $102, turn$z = $103;
(gap$y = $f(gap$y * bobs));
(goes$y = $f(goes$y * bobs));
$104 = $f(swings$x * bobs), $105 = $f(swings$y * yaws), $106 = $f(swings$z * bobs), swings$x = $104, swings$y = $105, swings$z = $106;
$107 = b.position, $108 = b.position, $108.x = $f($107.x + $f(gap$x + $f(goes$x * since))), $108.y = $f($107.y + $f(gap$y + $f(goes$y * since))), $108.z = $f($107.z + $f(gap$z + $f(goes$z * since)));
$109 = b.velocity, $110 = b.velocity, $110.x = $f($109.x + goes$x), $110.y = $f($109.y + goes$y), $110.z = $f($109.z + goes$z);
$111 = b.angularVelocity, $112 = b.angularVelocity, $112.x = $f($111.x + swings$x), $112.y = $f($111.y + swings$y), $112.z = $f($111.z + swings$z);
$113 = b.rotation, $114 = $113.w, $115 = $113.x, $116 = $113.y, $117 = $113.z, $118 = $f($f($f($f(turn$w * $114) - $f(turn$x * $115)) - $f(turn$y * $116)) - $f(turn$z * $117)), $119 = $f($f($f($f(turn$w * $115) + $f(turn$x * $114)) + $f(turn$y * $117)) - $f(turn$z * $116)), $120 = $f($f($f($f(turn$w * $116) + $f(turn$y * $114)) + $f(turn$z * $115)) - $f(turn$x * $117)), $121 = $f($f($f($f(turn$w * $117) + $f(turn$z * $114)) + $f(turn$x * $116)) - $f(turn$y * $115)), $122 = $f(Math.sqrt($f($f($f($f($119 * $119) + $f($120 * $120)) + $f($121 * $121)) + $f($118 * $118)))), $123 = b.rotation, $123.w = $f($118 / $122), $123.x = $f($119 / $122), $123.y = $f($120 / $122), $123.z = $f($121 / $122);
{ let k = 0;
for (; (k < this.many); (k = (k + 1 | 0))) { let n = (((this.last - k | 0) + 320 | 0) % 320 | 0);
$124 = $at(this.was, n).at, $126 = ($125 = $f(($at(this.was, n).time - s)), ((0 > $125) ? 0 : $125)), $127 = $at(this.was, n).at, $127.x = $f($124.x + $f(gap$x + $f(goes$x * $126))), $127.y = $f($124.y + $f(gap$y + $f(goes$y * $126))), $127.z = $f($124.z + $f(gap$z + $f(goes$z * $126)));
$128 = $at(this.was, n).goes, $129 = $at(this.was, n).goes, $129.x = $f($128.x + goes$x), $129.y = $f($128.y + goes$y), $129.z = $f($128.z + goes$z);
$130 = $at(this.was, n).swings, $131 = $at(this.was, n).swings, $131.x = $f($130.x + swings$x), $131.y = $f($130.y + swings$y), $131.z = $f($130.z + swings$z);
$132 = $at(this.was, n).turn, $133 = $132.w, $134 = $132.x, $135 = $132.y, $136 = $132.z, $137 = $f($f($f($f(turn$w * $133) - $f(turn$x * $134)) - $f(turn$y * $135)) - $f(turn$z * $136)), $138 = $f($f($f($f(turn$w * $134) + $f(turn$x * $133)) + $f(turn$y * $136)) - $f(turn$z * $135)), $139 = $f($f($f($f(turn$w * $135) + $f(turn$y * $133)) + $f(turn$z * $134)) - $f(turn$x * $136)), $140 = $f($f($f($f(turn$w * $136) + $f(turn$z * $133)) + $f(turn$x * $135)) - $f(turn$y * $134)), $141 = $f(Math.sqrt($f($f($f($f($138 * $138) + $f($139 * $139)) + $f($140 * $140)) + $f($137 * $137)))), $142 = $at(this.was, n).turn, $142.w = $f($137 / $141), $142.x = $f($138 / $141), $142.y = $f($139 / $141), $142.z = $f($140 / $141);
}
}
$143 = b.position, $144 = this.off, $144.x = $f(seen$x - $143.x), $144.y = $f(seen$y - $143.y), $144.z = $f(seen$z - $143.z);
$145 = b.rotation, $146 = $145.w, $147 = (-$145.x), $148 = (-$145.y), $149 = (-$145.z), $150 = $f($f($f($f(faced$w * $146) - $f(faced$x * $147)) - $f(faced$y * $148)) - $f(faced$z * $149)), $151 = $f($f($f($f(faced$w * $147) + $f(faced$x * $146)) + $f(faced$y * $149)) - $f(faced$z * $148)), $152 = $f($f($f($f(faced$w * $148) + $f(faced$y * $146)) + $f(faced$z * $147)) - $f(faced$x * $149)), $153 = $f($f($f($f(faced$w * $149) + $f(faced$z * $146)) + $f(faced$x * $148)) - $f(faced$y * $147)), $154 = $f(Math.sqrt($f($f($f($f($151 * $151) + $f($152 * $152)) + $f($153 * $153)) + $f($150 * $150)))), $155 = this.turnedOff, $155.w = $f($150 / $154), $155.x = $f($151 / $154), $155.y = $f($152 / $154), $155.z = $f($153 / $154);
}
}
  Takes(she, word) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43; { let b = she.boat.body;
$1 = b.position, $2 = this.off;
let at$x = $f($1.x + $2.x), at$y = $f($1.y + $2.y), at$z = $f($1.z + $2.z);
$3 = this.turnedOff, $4 = $3.w, $5 = $3.x, $6 = $3.y, $7 = $3.z, $8 = b.rotation, $9 = $8.w, $10 = $8.x, $11 = $8.y, $12 = $8.z;
let turn$w = $f($f($f($f($4 * $9) - $f($5 * $10)) - $f($6 * $11)) - $f($7 * $12)), turn$x = $f($f($f($f($4 * $10) + $f($5 * $9)) + $f($6 * $12)) - $f($7 * $11)), turn$y = $f($f($f($f($4 * $11) + $f($6 * $9)) + $f($7 * $10)) - $f($5 * $12)), turn$z = $f($f($f($f($4 * $12) + $f($7 * $9)) + $f($5 * $11)) - $f($6 * $10));
(she.boat.time = ($at(word, 0) * 0.001));
she.Told_Int32s_Boolean(word, true);
HerWord_Place$(word), $13 = $r[0], $14 = $r[1], $15 = $r[2], $16 = b.position, $16.x = $13, $16.y = $14, $16.z = $15;
HerWord_Turned$(word), $17 = $r[0], $18 = $r[1], $19 = $r[2], $20 = $r[3], $21 = b.rotation, $21.w = $17, $21.x = $18, $21.y = $19, $21.z = $20;
HerWord_Speed$(word), $22 = $r[0], $23 = $r[1], $24 = $r[2], $25 = b.velocity, $25.x = $22, $25.y = $23, $25.z = $24;
HerWord_Spin$(word), $26 = $r[0], $27 = $r[1], $28 = $r[2], $29 = b.angularVelocity, $29.x = $26, $29.y = $27, $29.z = $28;
$30 = b.position, $31 = this.off, $31.x = $f(at$x - $30.x), $31.y = $f(at$y - $30.y), $31.z = $f(at$z - $30.z);
$32 = b.rotation, $33 = $32.w, $34 = (-$32.x), $35 = (-$32.y), $36 = (-$32.z), $37 = this.turnedOff, $37.w = $f($f($f($f(turn$w * $33) - $f(turn$x * $34)) - $f(turn$y * $35)) - $f(turn$z * $36)), $37.x = $f($f($f($f(turn$w * $34) + $f(turn$x * $33)) + $f(turn$y * $36)) - $f(turn$z * $35)), $37.y = $f($f($f($f(turn$w * $35) + $f(turn$y * $33)) + $f(turn$z * $34)) - $f(turn$x * $36)), $37.z = $f($f($f($f(turn$w * $36) + $f(turn$z * $33)) + $f(turn$x * $35)) - $f(turn$y * $34));
if ((($38 = this.off, $39 = $38.x, $40 = $38.y, $41 = $38.z, $f(Math.sqrt($f($f($f($39 * $39) + $f($40 * $40)) + $f($41 * $41))))) > 8)) { $42 = this.off, $42.x = 0, $42.y = 0, $42.z = 0;
$43 = this.turnedOff, $43.w = 1, $43.x = 0, $43.y = 0, $43.z = 0;
}
(this.many = 0);
(this.waits.length = 0);
(this.settled = she.boat.time);
(this.leapt = (this.leapt + 1 | 0));
this.Keeps(she.boat);
}
}
}
class Alike_Was {
  constructor() { this.at = new Vector3(); this.goes = new Vector3(); this.swings = new Vector3(); this.time = 0; this.turn = new Quaternion(); }
  $copy() { const o = new Alike_Was(); o.at = $copy(this.at); o.goes = $copy(this.goes); o.swings = $copy(this.swings); o.time = this.time; o.turn = $copy(this.turn); return o; }
  $set(o) { this.at = $copy(o.at); this.goes = $copy(o.goes); this.swings = $copy(o.swings); this.time = o.time; this.turn = $copy(o.turn); }
}
class Anchor {
  constructor() { this.Dragging = false; this.DugIn = false; this.Holds = 0; this.OnBed = false; this.Out = 0; this.Pull = 0; this.Stone = new Vector3(); this.cleat = new Vector3(); this.hauls = 1.600000023841858; this.lets = 5; this.line = 36; }
  Step(body, work, bed, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30; { $1 = this.cleat, body.TransformPoint$($1.x, $1.y, $1.z), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let at$x = $2, at$y = $3, at$z = $4;
(this.Pull = 0);
(this.Dragging = false);
if (((this.Out <= 0) && (work <= 0.30000001192092896))) { return;
}if (!this.OnBed) { if ((work > 0.30000001192092896)) { (this.Out = ($5 = this.line, $6 = $f(this.Out + $f(this.lets * dt)), (($5 < $6) ? $5 : $6)));
} else { if ((work < (-0.30000001192092896))) { (this.Out = ($7 = $f(this.Out - $f(this.hauls * dt)), ((0 > $7) ? 0 : $7)));
}}let floor = bed(new Vector2(at$x, at$z));
let y = $f(at$y - this.Out);
if (((this.Out > 0) && (y <= $f(floor + 0.15000000596046448)))) { (this.OnBed = true);
$8 = this.Stone, $8.x = at$x, $8.y = $f(floor + 0.15000000596046448), $8.z = at$z;
}
 else { $9 = this.Stone, $9.x = at$x, $9.y = y, $9.z = at$z;
}return;
}
$10 = this.Stone;
let to$x = $f($10.x - at$x), to$y = $f($10.y - at$y), to$z = $f($10.z - at$z);
let far = $f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z))));
let depth = ($11 = $f(at$y - this.Stone.y), ((0.5 > $11) ? 0.5 : $11));
if ((work > 0.30000001192092896)) { (this.Out = ($12 = this.line, $13 = $f(this.Out + $f(this.lets * dt)), (($12 < $13) ? $12 : $13)));
} else { if (((work < (-0.30000001192092896)) && ($f(far - this.Out) < 0.3499999940395355))) { (this.Out = ($14 = $f(this.Out - $f(this.hauls * dt)), ((0 > $14) ? 0 : $14)));
}}if (((work < (-0.30000001192092896)) && (this.Out <= $f(depth + 0.6000000238418579)))) { (this.OnBed = false);
(this.Out = ($15 = this.Out, (($15 < depth) ? $15 : depth)));
return;
}
if (((far <= this.Out) || (far < 0.0010000000474974513))) { return;
}let along$x = $f(to$x / far), along$y = $f(to$y / far), along$z = $f(to$z / far);
let k = $f(body.Mass * 6);
let c = $f(body.Mass * 3.5);
let pull = ($19 = $f($f(k * $f(far - this.Out)) - $f(c * (body.GetPointVelocity$(at$x, at$y, at$z), $16 = $r[0], $17 = $r[1], $18 = $r[2], $f($f($f($16 * along$x) + $f($17 * along$y)) + $f($18 * along$z))))), ((0 > $19) ? 0 : $19));
(this.Holds = $f(($20 = body.Mass, ($21 = $f($20 * 5), ((1200 > $21) ? 1200 : $21))) * $f(0.30000001192092896 + $f($f(1 - 0.30000001192092896) * Mathf_Clamp01(((1.2000000476837158 !== 3) ? Mathf_Clamp01($f($f($f(this.Out / depth) - 1.2000000476837158) / $f(3 - 1.2000000476837158))) : 0))))));
let flat$x = along$x, flat$y = 0, flat$z = along$z;
let level = $f(pull * $f(Math.sqrt($f($f($f(flat$x * flat$x) + $f(flat$y * flat$y)) + $f(flat$z * flat$z)))));
if (((level > this.Holds) && !this.DugIn)) { (this.Dragging = true);
let slip = ($22 = $f($f(level - this.Holds) / k), $23 = $f(3 * dt), (($22 < $23) ? $22 : $23));
$24 = this.Stone, $25 = $f(Math.sqrt($f($f($f(flat$x * flat$x) + $f(flat$y * flat$y)) + $f(flat$z * flat$z)))), (($25 > 9.999999747378752E-06) ? ($26 = $f(flat$x / $25), $27 = $f(flat$y / $25), $28 = $f(flat$z / $25)) : ($26 = 0, $27 = 0, $28 = 0));
let moved$x = $f($24.x - $f($26 * slip)), moved$y = $f($24.y - $f($27 * slip)), moved$z = $f($24.z - $f($28 * slip));
(moved$y = $f(($29 = bed(new Vector2(moved$x, moved$z)), (($29 > (-200)) ? $29 : (-200))) + 0.15000000596046448));
if (($f(at$y - moved$y) > this.line)) { (this.OnBed = false);
}$30 = this.Stone, $30.x = moved$x, $30.y = moved$y, $30.z = moved$z;
(pull = $f(pull * $f(this.Holds / level)));
}
(this.Pull = pull);
body.AddForceAtPosition$($f(along$x * pull), $f(along$y * pull), $f(along$z * pull), at$x, at$y, at$z);
}
}
}
class Bilge {
  constructor() { this.Battened = false; this.Broke = 0; this.Centre = new Vector3(); this.FloorWetAt = new Vector3(); this.Hold = 0; this.Inflow = 0; this.Outflow = 0; this.SurfacePoint = new Vector3(); this.Water = 0; this.bailers = 0; this.bottom = 0; this.design = null; this.floorLength = 0; this.floorMiddle = 0; this.floorWidth = 0; this.floorY = 0; this.floored = false; this.fought = 0; this.holed = 0; this.lastVelocity = new Vector3(); this.launching = 3; this.port = null; this.ported = 0; this.pumpClock = 0; this.pumpStroke = 0; this.pumpers = 0; this.scoop = 0.00800000037997961; this.scoopClock = 0; this.scoopPeriod = 1.2999999523162842; this.shift = new Vector2(); this.shiftSpeed = new Vector2(); this.sloshes = 0.800000011920929; this.starboard = null; this.started = false; this.tankArea = 0; this.tankBeam = 0; this.tankLength = 0; }
  $new(d, hull) { let $1, $2, $3, $4, $5; { (this.design = d);
(this.pumpStroke = d.pumpStroke);
($1 = HullPlan_Gunwale(), (this.port = $1[0]), (this.starboard = $1[1]));
(this.Hold = ((d.awash || d.shedsWater) ? 0 : ($2 = $f(hull.Volume - $f(d.mass / 1025)), ((0 > $2) ? 0 : $2))));
(this.tankBeam = $f(d.beam * 0.75));
(this.tankLength = $f(d.length * ((d.endSharpness > 0) ? 0.6000000238418579 : 0.8999999761581421)));
(this.tankArea = ($4 = $f(hull.Volume / ($3 = d.depth, (($3 > 0.05000000074505806) ? $3 : 0.05000000074505806))), (($4 > 0.05000000074505806) ? $4 : 0.05000000074505806)));
(this.bottom = $f((-d.depth) * 0.8500000238418579));
(this.floored = d.levels);
if (this.floored) { (this.floorY = (-2.799999952316284));
(this.floorLength = 16.899999618530273);
(this.floorMiddle = (-0.05000019073486328));
let sum = 0;
{ let k = 0;
for (; (k < 16); (k = (k + 1 | 0))) { (sum = $f(sum + $f(2 * $f(HullPlan_HalfWidthAt(ShipPlan_Lines, $f((-8.5) + $f($f(8.399999618530273 - (-8.5)) * Mathf_Clamp01($f($f($f(k) + 0.5) / 16)))), this.floorY) - 0.15000000596046448))));
}}
(this.floorWidth = $f(sum / 16));
(this.bottom = this.floorY);
}
$5 = this.Centre, $5.x = 0, $5.y = this.bottom, $5.z = (this.floored ? this.floorMiddle : 0);
}
return this; }
  BrokenAboard(hull, side, outward) { return this.BrokenAboard$(hull, side, outward.x, outward.y, outward.z); }
  BrokenAboard$(hull, side, outward$x, outward$y, outward$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let facing = ($2 = ($1 = hull.CrestVelocity, Bilge_Facing$(outward$x, outward$y, outward$z, $1.x, $1.y, $1.z)), $3 = ((hull.breakers != null) ? hull.breakers.Square : 1), $f(Math.pow($2, $3)));
if ((facing <= 0)) { return 0;
}let q = 0;
{ let i = 0;
for (; ((i + 1 | 0) < side.length); (i = (i + 1 | 0))) { let b = $f($f(($4 = $at(side, i), (((hull.breaking != null) && ($4 < hull.breaking.length)) ? $at(hull.breaking, $4) : 0)) + ($5 = $at(side, (i + 1 | 0)), (((hull.breaking != null) && ($5 < hull.breaking.length)) ? $at(hull.breaking, $5) : 0))) * 0.5);
if ((b <= 0)) { continue;
}let over = $f((-$f(($6 = $at(side, i), (((hull.depth != null) && ($6 < hull.depth.length)) ? $at(hull.depth, $6) : (-1))) + ($7 = $at(side, (i + 1 | 0)), (((hull.depth != null) && ($7 < hull.depth.length)) ? $at(hull.depth, $7) : (-1))))) * 0.5);
if ((over > ((hull.breakers != null) ? hull.breakers.Reach : 0.4000000059604645))) { continue;
}(q = $f(q + $f($f($f(((hull.breakers != null) ? hull.breakers.Inflow : 0.30000001192092896) * ($8 = $at(hull.world, $at(side, i)), $9 = $at(hull.world, $at(side, (i + 1 | 0))), $10 = $f($8.x - $9.x), $11 = $f($8.y - $9.y), $12 = $f($8.z - $9.z), $f(Math.sqrt($f($f($f($10 * $10) + $f($11 * $11)) + $f($12 * $12)))))) * b) * facing)));
}
}
return q;
}
}
  get Depth() { { return (this.floored ? $f(this.Water / $f(this.floorWidth * this.floorLength)) : $f(this.Water / this.tankArea));
}
}
  get DownTheHatch() { { return (!this.floored ? 1 : (this.Battened ? 0.029999999329447746 : 0.25));
}
}
  get Fill() { { return ((this.Hold > 0) ? $f(this.Water / this.Hold) : 0);
}
}
  Lay(sx, sz) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16; { let yx, wetX, yz, wetZ; ($1 = Bilge_Pool(this.Water, this.floorWidth, this.floorLength, sx), (yx = $1[1]), (wetX = $1[2]));
($2 = Bilge_Pool(this.Water, this.floorLength, this.floorWidth, sz), (yz = $2[1]), (wetZ = $2[2]));
(this.shift.x = Mathf_Clamp_Single_Single_Single(this.shift.x, $f((-this.floorWidth) * 0.5), $f(this.floorWidth * 0.5)));
(this.shift.y = Mathf_Clamp_Single_Single_Single(this.shift.y, $f((-this.floorLength) * 0.5), $f(this.floorLength * 0.5)));
$5 = $f(this.shift.x * this.sloshes), $6 = $f(this.floorY + ($3 = ((yx > yz) ? yx : yz), $4 = (-this.floorY), (($3 < $4) ? $3 : $4))), $7 = $f(this.floorMiddle + $f(this.shift.y * this.sloshes)), $8 = this.Centre, $8.x = $5, $8.y = $6, $8.z = $7;
$9 = this.FloorWetAt, $9.x = wetX, $9.y = this.floorY, $9.z = $f(this.floorMiddle + wetZ);
let fullAcross = (wetX === 0);
let fullAlong = (wetZ === 0);
((fullAcross && fullAlong) ? ($10 = 0, $11 = $f(this.floorY + (this.floored ? $f(this.Water / $f(this.floorWidth * this.floorLength)) : $f(this.Water / this.tankArea))), $12 = this.floorMiddle) : (((!fullAcross && (fullAlong || ($f(Math.abs(sx) * this.floorWidth) >= $f(Math.abs(sz) * this.floorLength)))) ? ($13 = wetX, $14 = this.floorY, $15 = this.floorMiddle) : ($13 = 0, $14 = this.floorY, $15 = $f(this.floorMiddle + wetZ))), $10 = $13, $11 = $14, $12 = $15)), $16 = this.SurfacePoint, $16.x = $10, $16.y = $11, $16.z = $12;
}
}
  Lift(hands, stroke, clock, dt) { let $1; { if ((hands <= 0)) { return 0;
}(clock = $f(clock + $f(dt * $f(hands))));
{ while (((clock >= this.scoopPeriod))) { (clock = $f(clock - this.scoopPeriod));
let out_ = ($1 = this.Water, ((stroke < $1) ? stroke : $1));
(this.Water = $f(this.Water - out_));
(this.Outflow = $f(this.Outflow + $f(out_ / dt)));
}
}
return clock;
}
}
  get Mass() { { return $f(this.Water * 1025);
}
}
  OnTheFloor(body, accel, dt) { return this.OnTheFloor$(body, accel.x, accel.y, accel.z, dt); }
  OnTheFloor$(body, accel$x, accel$y, accel$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16; { let x, yx, wetX, z, yz, wetZ; body.Gravity$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], $4 = $f($1 - accel$x), $5 = $f($2 - accel$y), $6 = $f($3 - accel$z), body.InverseTransformDirection$($4, $5, $6), $7 = $r[0], $8 = $r[1], $9 = $r[2];
let down$x = $7, down$y = $8, down$z = $9;
let level = ($10 = (-down$y), (($10 > 0.10000000149011612) ? $10 : 0.10000000149011612));
let sx = $f(down$x / level);
let sz = $f(down$z / level);
($11 = Bilge_Pool(this.Water, this.floorWidth, this.floorLength, sx), (x = $11[0]), (yx = $11[1]), (wetX = $11[2]));
($12 = Bilge_Pool(this.Water, this.floorLength, this.floorWidth, sz), (z = $12[0]), (yz = $12[1]), (wetZ = $12[2]));
let target$x = x, target$y = z;
let h = ($13 = (this.floored ? $f(this.Water / $f(this.floorWidth * this.floorLength)) : $f(this.Water / this.tankArea)), (($13 > 0.004999999888241291) ? $13 : 0.004999999888241291));
let wx = $f($f(3.1415927410125732 / this.floorWidth) * $f(Math.sqrt($f(9.8100004196167 * h))));
let wz = $f($f(3.1415927410125732 / this.floorLength) * $f(Math.sqrt($f(9.8100004196167 * h))));
(this.shiftSpeed.x = $f(this.shiftSpeed.x + $f($f($f($f(wx * wx) * $f(target$x - this.shift.x)) - $f($f(0.6000000238418579 * wx) * this.shiftSpeed.x)) * dt)));
(this.shiftSpeed.y = $f(this.shiftSpeed.y + $f($f($f($f(wz * wz) * $f(target$y - this.shift.y)) - $f($f(0.6000000238418579 * wz) * this.shiftSpeed.y)) * dt)));
$14 = this.shift, $15 = this.shiftSpeed, $16 = this.shift, $16.x = $f($14.x + $f($15.x * dt)), $16.y = $f($14.y + $f($15.y * dt));
this.Lay(sx, sz);
}
}
  OverTheSide(hull, side) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { let q = 0;
{ let i = 0;
for (; ((i + 1 | 0) < side.length); (i = (i + 1 | 0))) { let a = ($2 = ($1 = $at(side, i), (((hull.depth != null) && ($1 < hull.depth.length)) ? $at(hull.depth, $1) : (-1))), (($2 > 0) ? $2 : 0));
let b = ($4 = ($3 = $at(side, (i + 1 | 0)), (((hull.depth != null) && ($3 < hull.depth.length)) ? $at(hull.depth, $3) : (-1))), (($4 > 0) ? $4 : 0));
if (((a <= 0) && (b <= 0))) { continue;
}let h = $f($f(a + b) * 0.5);
let length = ($5 = $at(hull.world, $at(side, i)), $6 = $at(hull.world, $at(side, (i + 1 | 0))), $7 = $f($5.x - $6.x), $8 = $f($5.y - $6.y), $9 = $f($5.z - $6.z), $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9)))));
(q = $f(q + $f($f($f(1.8306533098220825 * length) * h) * $f(Math.sqrt(h)))));
}
}
return q;
}
}
  Slosh(body, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37; { body.Velocity$(), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let v$x = $1, v$y = $2, v$z = $3;
(this.started ? ($7 = this.lastVelocity, $4 = $f($f(v$x - $7.x) / dt), $5 = $f($f(v$y - $7.y) / dt), $6 = $f($f(v$z - $7.z) / dt)) : ($4 = 0, $5 = 0, $6 = 0));
let accel$x = $4, accel$y = $5, accel$z = $6;
$8 = this.lastVelocity, $8.x = v$x, $8.y = v$y, $8.z = v$z;
(this.started = true);
if ((this.Water <= 9.999999747378752E-06)) { $10 = ($9 = this.shiftSpeed, $9.x = 0, $9.y = 0, $9), $11 = this.shift, $11.x = $10.x, $11.y = $10.y;
$12 = this.Centre, $12.x = 0, $12.y = this.bottom, $12.z = (this.floored ? this.floorMiddle : 0);
$15 = ($13 = this.Centre, $14 = this.SurfacePoint, $14.x = $13.x, $14.y = $13.y, $14.z = $13.z, $14), $16 = this.FloorWetAt, $16.x = $15.x, $16.y = $15.y, $16.z = $15.z;
return;
}
if (this.floored) { this.OnTheFloor$(body, accel$x, accel$y, accel$z, dt);
return;
}
body.Gravity$(), $17 = $r[0], $18 = $r[1], $19 = $r[2], $20 = $f($17 - accel$x), $21 = $f($18 - accel$y), $22 = $f($19 - accel$z), body.InverseTransformDirection$($20, $21, $22), $23 = $r[0], $24 = $r[1], $25 = $r[2];
let down$x = $23, down$y = $24, down$z = $25;
let level = ($26 = (-down$y), (($26 > 0.10000000149011612) ? $26 : 0.10000000149011612));
let halfBeam = $f(this.tankBeam * 0.5);
let deep = this.design.depth;
let h = ($27 = $f(this.Water / this.tankArea), (($27 > 0.004999999888241291) ? $27 : 0.004999999888241291));
let pool = $f(1 - Mathf_Clamp01($f($f(0.6000000238418579 * h) / deep)));
let theta = $f(Math.atan($f($f(halfBeam / deep) * $f(down$x / level))));
let rocker = ((this.design.endSharpness > 0) ? 0.3499999940395355 : 0);
let along = ((rocker > 0) ? $f($f($f($f(down$z / level) * this.design.length) * this.design.length) / $f($f($f(2.799999952316284 * rocker) / 0.3499999940395355) * deep)) : $f(((down$z >= 0) ? 1 : (-1)) * this.tankLength));
$28 = $f($f(halfBeam * $f(Math.sin(theta))) * pool), $29 = Mathf_Clamp_Single_Single_Single($f(along * pool), $f((-this.tankLength) / 3), $f(this.tankLength / 3));
let target$x = $28, target$y = $29;
let wx = $f(Math.sqrt($f(9.8100004196167 / deep)));
let wz = $f($f(3.1415927410125732 / this.tankLength) * $f(Math.sqrt($f(9.8100004196167 * h))));
(this.shiftSpeed.x = $f(this.shiftSpeed.x + $f($f($f($f(wx * wx) * $f(target$x - this.shift.x)) - $f($f(0.30000001192092896 * wx) * this.shiftSpeed.x)) * dt)));
(this.shiftSpeed.y = $f(this.shiftSpeed.y + $f($f($f($f(wz * wz) * $f(target$y - this.shift.y)) - $f($f(0.30000001192092896 * wz) * this.shiftSpeed.y)) * dt)));
$30 = this.shift, $31 = this.shiftSpeed, $32 = this.shift, $32.x = $f($30.x + $f($31.x * dt)), $32.y = $f($30.y + $f($31.y * dt));
let side = $f(halfBeam * pool);
(this.shift.x = Mathf_Clamp_Single_Single_Single(this.shift.x, (-side), side));
(this.shift.y = Mathf_Clamp_Single_Single_Single(this.shift.y, $f((-this.tankLength) / 3), $f(this.tankLength / 3)));
let s = ((side > 0) ? $f(this.shift.x / side) : 0);
$34 = this.shift.x, $35 = $f($f((-deep) * pool) * $f(Math.sqrt(($33 = $f(1 - $f(s * s)), ((0 > $33) ? 0 : $33))))), $36 = this.shift.y, $37 = this.Centre, $37.x = $34, $37.y = $35, $37.z = $36;
}
}
  Step(body, hull, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { if ((this.Hold <= 0)) { return;
}(this.launching = $f(this.launching - dt));
let q = $f($f($f($f(this.design.leak + this.holed) + this.fought) * 0.0010000000474974513) + this.ported);
(this.Broke = 0);
if (((this.launching <= 0) && ((body.Up$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], $f($f($f($1 * 0) + $f($2 * 1)) + $f($3 * 0))) > 0))) { let aboard = $f($f(this.OverTheSide(hull, this.port) + this.OverTheSide(hull, this.starboard)) * (!this.floored ? 1 : (this.Battened ? 0.029999999329447746 : 0.25)));
if (hull.Breaking) { body.TransformDirection$(1, 0, 0), $4 = $r[0], $5 = $r[1], $6 = $r[2];
let outward$x = $4, outward$y = $5, outward$z = $6;
(this.Broke = $f(this.BrokenAboard$(hull, this.port, (-outward$x), (-outward$y), (-outward$z)) + this.BrokenAboard$(hull, this.starboard, outward$x, outward$y, outward$z)));
(aboard = $f(aboard + this.Broke));
}
(q = $f(q + (this.floored ? ($7 = $f($f($f(1.8306533098220825 * $f(2 * $f($f(1.2000000476837158 + $f(ShipPlan_Hatch.foot.z + 0.4000000059604645)) - (-3.9000000953674316)))) * 0.75) * $f(Math.sqrt(0.75))), ((aboard < $7) ? aboard : $7)) : aboard)));
}
(this.Inflow = q);
(this.Water = ($8 = this.Hold, $9 = $f(this.Water + $f(q * dt)), (($8 < $9) ? $8 : $9)));
(this.Outflow = 0);
let deep = (this.Water > $f(this.tankArea * 0.009999999776482582));
(this.scoopClock = this.Lift((deep ? this.bailers : 0), this.scoop, this.scoopClock, dt));
(this.pumpClock = this.Lift(((deep && (this.pumpStroke > 0)) ? this.pumpers : 0), this.pumpStroke, this.pumpClock, dt));
if (((body.Up$(), $10 = $r[0], $11 = $r[1], $12 = $r[2], $f($f($f($10 * 0) + $f($11 * 1)) + $f($12 * 0))) < (-0.20000000298023224))) { (this.Water = ($13 = $f(this.Water - $f(0.5 * dt)), ((0 > $13) ? 0 : $13)));
}this.Slosh(body, dt);
}
}
}
class BoatDesign {
  constructor() { this.awash = false; this.beam = 0.800000011920929; this.bladeArea = 0.20000000298023224; this.bladeHigh = 0.5; this.centreOfMassHeight = 0.18000000715255737; this.crewedOars = false; this.deckBelow = 0; this.depth = 0.44999998807907104; this.endSharpness = 1.600000023841858; this.fins = $made(0, () => null); this.keelDepth = 0; this.keelLength = 0.699999988079071; this.leak = 0; this.length = 5; this.levels = false; this.mass = 250; this.mastForward = 0.4000000059604645; this.mastSpread = 0; this.mastStrength = 0; this.masts = 1; this.motorPush = 0; this.motorSpeed = 12; this.name = "Boat"; this.oarBlades = $made(0, () => new Vector3()); this.oarsFloor = 0; this.placePower = 0; this.planingDrag = 0; this.portArea = 0; this.portLeak = 1; this.ports = $made(0, () => new Vector3()); this.portsShutThemselves = true; this.pumpStroke = 0; this.pushPerRower = 140; this.rowers = 2; this.rudderArea = 0.11999999731779099; this.sailArea = 3; this.sailHeight = 1.600000023841858; this.sailLean = 0; this.seaAnchorArea = 0; this.seaAnchorLine = 36; this.sectionSquareness = 2.200000047683716; this.shedsWater = false; this.sheer = 0.10000000149011612; this.slips = 1; this.slipsAcross = (-1); this.speedWall = 0; this.squareSail = false; this.strokePeriod = 1.600000023841858; this.strokeSpeed = 3.200000047683716; this.transom = 0; this.waterline = 0; this.wheel = false; this.windage = 0; this.windageAhead = 0; }
  get LinearDamping() { let $1, $2; { return $f(0.009999999776482582 * ($2 = $f(14000 / ($1 = this.mass, (($1 > 1) ? $1 : 1))), ((1 < $2) ? 1 : $2)));
}
}
  get MastArm() { { return $f(this.sailHeight + $f(this.depth * 0.5));
}
}
  get MastStrength() { { return ((this.mastStrength > 0) ? this.mastStrength : $f($f($f(this.sailArea * $f(this.sailHeight + $f(this.depth * 0.5))) * (this.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 230));
}
}
  MastStrengthUnder(cloth) { { return ((cloth === 1) ? $f($f($f($f($f($f(((cloth === 1) ? $f(this.sailArea * 1.5) : this.sailArea) * $f(this.sailHeight + $f(this.depth * 0.5))) * (this.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 0.5) * 1.225000023841858) * 36) * 36) : ((this.mastStrength > 0) ? this.mastStrength : $f($f($f(this.sailArea * $f(this.sailHeight + $f(this.depth * 0.5))) * (this.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 230)));
}
}
  SailAreaOf(cloth) { { return ((cloth === 1) ? $f(this.sailArea * 1.5) : this.sailArea);
}
}
  get WaterlineLength() { { return ((this.waterline > 0) ? this.waterline : $f(this.length * ((this.endSharpness > 0) ? 0.8999999761581421 : 1)));
}
}
  get WindageAhead() { { return ((this.windageAhead > 0) ? this.windageAhead : this.windage);
}
}
}
class BoatStep {
  constructor() { this.Anchor = null; this.Bilge = null; this.ConeOnLine = false; this.Crew = null; this.CrewStroke = 0; this.Flying = 0; this.HardestSlam = 0; this.LongestFlight = 0; this.MastBroken = false; this.MastStrain = 0; this.MastStrength = 0; this.Motor = null; this.Oars = null; this.Orders = new WheelOrders(); this.PortsInflow = 0; this.PortsShut = false; this.PortsWater = 0; this.Rudder = null; this.Sail = null; this.SailHeld = null; this.Sails = null; this.SeaAnchor = null; this.Slam = 0; this.TimeFlying = 0; this.Watch = new RollWatch(); this.WindageForce = new Vector3(); this.bedAt = null; this.body = null; this.depthAt = null; this.finsAtOnce = null; this.hull = null; this.mastLoad = 0; this.painterCleat = new Vector3(); this.portsAt = null; this.portsClearFor = 0; this.portsSea = null; this.post = new Vector3(); this.seaHeightAt = null; this.seaHeightsAt = null; this.tieLength = 0; this.tied = false; this.windAt = null; }
  BendOn(design, anchoring) { let $1, $2, $3, $4; { if ((((anchoring <= 0.30000001192092896) || (this.Anchor.Out > 0)) || (this.SeaAnchor.Out > 0))) { return;
}(this.ConeOnLine = ($1 = this.Anchor.cleat, this.body.TransformPoint$($1.x, $1.y, $1.z), $2 = $r[0], $3 = $r[1], $4 = $r[2], this.BendsOnTheCone$(design, $2, $3, $4)));
}
}
  BendsOnTheCone(design, cleat) { return this.BendsOnTheCone$(design, cleat.x, cleat.y, cleat.z); }
  BendsOnTheCone$(design, cleat$x, cleat$y, cleat$z) { { return ((design.seaAnchorArea > 0) && (this.depthAt(new Vector3(cleat$x, cleat$y, cleat$z)) > this.Anchor.line));
}
}
  $new(d, sailArea, hull, crew, body, seaHeightAt, bedAt, windAt) { let $1; { (this.hull = hull);
(this.body = body);
(this.seaHeightAt = seaHeightAt);
(this.bedAt = bedAt);
(this.windAt = windAt);
(this.depthAt = ((at) => { { return $f(seaHeightAt(at.$copy()) - bedAt(new Vector2(at.x, at.z)));
}
}));
(this.Crew = crew);
(this.Bilge = new Bilge().$new(d, hull));
(this.Sails = $made(($1 = d.masts, ((1 > $1) ? 1 : $1)), () => null));
{ let m = 0;
for (; (m < this.Sails.length); (m = (m + 1 | 0))) { $put(this.Sails, m, new Sail().$new(d));
($at(this.Sails, m).area = $f(sailArea / $f(this.Sails.length)));
($at(this.Sails, m).forward = $f(d.mastForward + BoatStep_MastOffset(d, m)));
($at(this.Sails, m).drivesAlong = (d.masts > 1));
($at(this.Sails, m).lean = ((d.masts > 1) ? d.sailLean : 0));
}
}
(this.Sail = $at(this.Sails, 0));
(this.SailHeld = $made(this.Sails.length, () => false));
(this.MastStrength = ((d.mastStrength > 0) ? d.mastStrength : $f($f($f(d.sailArea * $f(d.sailHeight + $f(d.depth * 0.5))) * (d.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 230)));
(this.Oars = new Oars().$new(d));
(this.Motor = new Motor().$new(d));
(this.Anchor = new Anchor());
(this.SeaAnchor = new SeaAnchor().$new(d));
(this.Rudder = new Rudder().$new(d));
}
return this; }
  BreakMast() { { (this.MastBroken = true);
for (let s of this.Sails) { { (s.area = 0);
}}
(this.mastLoad = 0);
}
}
  CrewBail(design) { let $1; { return (((design.crewedOars && !design.wheel) && this.Orders.Given) && (($1 = this.Bilge, (($1.Hold > 0) ? $f($1.Water / $1.Hold) : 0)) > 0.009999999776482582));
}
}
  get CrewRowing() { { return (Math.abs(this.CrewStroke) > 0.009999999776482582);
}
}
  Fly(clear, slam, dt) { let $1, $2, $3, $4; { (this.Flying = (clear ? $f(this.Flying + dt) : 0));
if (clear) { (this.TimeFlying = $f(this.TimeFlying + dt));
}(this.LongestFlight = ($1 = this.LongestFlight, $2 = this.Flying, (($1 > $2) ? $1 : $2)));
(this.Slam = $f(slam / $f(this.body.Mass * 9.8100004196167)));
(this.HardestSlam = ($3 = this.HardestSlam, $4 = this.Slam, (($3 > $4) ? $3 : $4)));
}
}
  HandsAtWork() { { let hands = new BoatStep_Hands();
for (let s of this.Crew) { { (hands.anchoring = $f(hands.anchoring + s.Anchoring));
if (s.HasTiller) { (hands.held = true);
(hands.tiller = $f(hands.tiller + s.Steer));
(hands.lever = s.Throttle);
}
(hands.port = $f(hands.port + s.OarPort));
(hands.starboard = $f(hands.starboard + s.OarStarboard));
if (s.Bailing) { (hands.buckets = (hands.buckets + 1 | 0));
}}
}
return hands;
}
}
  HearTheWheel(design, dt) { { let lever = 0;
for (let s of this.Crew) { { if (s.HasTiller) { (lever = s.Throttle);
break;
}
}}
let sail = this.Orders.Hear(lever, this.Sails, dt);
let oars = this.Orders.HearTheOars(((WheelOrders_OrdersTheOars(design) && !this.tied) ? lever : 0), dt);
return (sail || oars);
}
}
  MastGives(design, pushed, dt) { let $1, $2; { let bending = (this.MastBroken ? 0 : $f(pushed * $f(design.sailHeight + $f(design.depth * 0.5))));
(this.mastLoad = ($1 = this.mastLoad, $2 = Mathf_Clamp01($f(dt / 0.4000000059604645)), $f($1 + $f($f(bending - $1) * Mathf_Clamp01($2)))));
(this.MastStrain = ((this.MastStrength > 0) ? $f(this.mastLoad / this.MastStrength) : 0));
return (!this.MastBroken && (this.MastStrain >= 1));
}
}
  Moor() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { if (!this.tied) { return;
}$1 = this.painterCleat, this.body.TransformPoint$($1.x, $1.y, $1.z), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let at$x = $2, at$y = $3, at$z = $4;
$5 = this.post;
let to$x = $f($5.x - at$x), to$y = $f($5.y - at$y), to$z = $f($5.z - at$z);
let far = $f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z))));
if (((far <= this.tieLength) || (far < 0.0010000000474974513))) { return;
}let along$x = $f(to$x / far), along$y = $f(to$y / far), along$z = $f(to$z / far);
let k = $f(this.body.Mass * 6);
let c = $f(this.body.Mass * 3.5);
let pull = ($9 = $f($f(k * $f(far - this.tieLength)) - $f(c * (this.body.GetPointVelocity$(at$x, at$y, at$z), $6 = $r[0], $7 = $r[1], $8 = $r[2], $f($f($f($6 * along$x) + $f($7 * along$y)) + $f($8 * along$z))))), ((0 > $9) ? 0 : $9));
this.body.AddForceAtPosition$($f(along$x * pull), $f(along$y * pull), $f(along$z * pull), at$x, at$y, at$z);
}
}
  Ports(d, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19; { (this.PortsInflow = 0);
if (((d.ports == null) || (d.ports.length === 0))) { return 0;
}let nearest = (-3.4028234663852886E+38);
let flow = 0;
let wide = $f(Math.sqrt(d.portArea));
this.body.TransformDirection$(1, 0, 0), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let outward$x = $1, outward$y = $2, outward$z = $3;
let n = d.ports.length;
if (((this.portsAt == null) || (this.portsAt.length !== n))) { (this.portsAt = $made(n, () => new Vector3()));
(this.portsSea = $made(n, () => 0));
}
{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $4 = $at(d.ports, i), this.body.TransformPoint$($4.x, $4.y, $4.z), $5 = $r[0], $6 = $r[1], $7 = $r[2], $8 = $at(this.portsAt, i), $8.x = $5, $8.y = $6, $8.z = $7;
}}
if ((this.seaHeightsAt != null)) { this.seaHeightsAt(this.portsAt, n, this.portsSea);
} else { { let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $put(this.portsSea, i, this.seaHeightAt($at(this.portsAt, i).$copy()));
}}
}{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $9 = $at(this.portsAt, i);
let at$x = $9.x, at$y = $9.y, at$z = $9.z;
let deep = $f($at(this.portsSea, i) - at$y);
(nearest = ((nearest > deep) ? nearest : deep));
if ((deep > 0)) { (flow = $f(flow + $f($f(0.6000000238418579 * d.portArea) * $f(Math.sqrt($f(19.6200008392334 * deep))))));
}if ((this.hull.Breaking && (deep > (-($10 = this.hull, (($10.breakers != null) ? $10.breakers.Reach : 0.4000000059604645)))))) { (flow = $f(flow + $f($f($f(($11 = this.hull, (($11.breakers != null) ? $11.breakers.Inflow : 0.30000001192092896)) * wide) * ($12 = this.hull, (($12.Breaking && ($12.breakers != null)) ? $12.breakers.BreakingAt$(at$x, at$y, at$z) : 0))) * ($17 = ((($at(d.ports, i).x < 0) ? ($13 = (-outward$x), $14 = (-outward$y), $15 = (-outward$z)) : ($13 = outward$x, $14 = outward$y, $15 = outward$z)), $16 = this.hull.CrestVelocity, Bilge_Facing$($13, $14, $15, $16.x, $16.y, $16.z)), $19 = ($18 = this.hull, (($18.breakers != null) ? $18.breakers.Square : 1)), $f(Math.pow($17, $19))))));
}}
}
if (d.portsShutThemselves) { if ((nearest > (-0))) { (this.PortsShut = true);
(this.portsClearFor = 0);
}
 else { if ((this.PortsShut && (nearest < (-0.10000000149011612)))) { (this.portsClearFor = $f(this.portsClearFor + dt));
if ((this.portsClearFor >= 6)) { (this.PortsShut = false);
}}
 else { (this.portsClearFor = 0);
}}}
if (this.PortsShut) { return 0;
}(this.PortsInflow = $f(flow * d.portLeak));
(this.PortsWater = $f(this.PortsWater + $f(this.PortsInflow * dt)));
return this.PortsInflow;
}
}
  Pullers() { let $1, $2; { let pullers = 0;
for (let s of this.Crew) { { if (($f(($1 = s.OarPort, Math.abs($1)) + ($2 = s.OarStarboard, Math.abs($2))) > 0.009999999776482582)) { (pullers = (pullers + 1 | 0));
}}}
return pullers;
}
}
  PushedBySails(wind, manned, dt) { return this.PushedBySails$(wind.x, wind.y, wind.z, manned, dt); }
  PushedBySails$(wind$x, wind$y, wind$z, manned, dt) { let $1, $2, $3, $4, $5; { let pushed = 0;
for (let s of this.Sails) { { (s.Flaps = !manned);
s.Apply$(this.body, wind$x, wind$y, wind$z, dt);
(pushed = ($5 = ($1 = s.Carried, $2 = $1.x, $3 = $1.y, $4 = $1.z, $f(Math.sqrt($f($f($f($2 * $2) + $f($3 * $3)) + $f($4 * $4))))), ((pushed > $5) ? pushed : $5)));
}
}
return pushed;
}
}
  SteerAndRow(design, hands, blades, row, steer, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21; { let perSide = ($1 = $f($f(design.rowers) * 0.5), ((1 > $1) ? 1 : $1));
let helm = steer;
if ((blades || design.crewedOars)) { let pullers = this.Pullers();
let rowing = (Math.abs(row) > 0.009999999776482582);
(this.Oars.manned = (((pullers > 0) || rowing) || hands.backs));
(perSide = $f(((1 > pullers) ? 1 : pullers)));
if ((blades && !rowing)) { (steer = 0);
}}
(this.CrewStroke = 0);
let oarTurn = 0;
if (design.crewedOars) { (this.CrewStroke = Mathf_Clamp_Single_Single_Single($f($f($f(hands.port + hands.starboard) * 0.5) / perSide), (-1), 1));
(oarTurn = Mathf_Clamp_Single_Single_Single($f($f($f(hands.port - hands.starboard) * 0.5) / perSide), (-1), 1));
}
if (hands.held) { this.Rudder.Turn(hands.tiller, dt);
} else { if ((Math.abs(oarTurn) > 0.009999999776482582)) { this.Rudder.Turn(oarTurn, dt);
}}(this.Rudder.angle = ($2 = this.Rudder.angle, $3 = Mathf_Clamp_Single_Single_Single($f(this.Rudder.set + $f(helm * 35)), (-35), 35), $4 = $f(90 * dt), ((Math.abs($f($3 - $2)) <= $4) ? $3 : $f($2 + $f((($f($3 - $2) >= 0) ? 1 : (-1)) * $4)))));
(this.Oars.port = Mathf_Clamp_Single_Single_Single($f($f(row + $f(steer * 0.6000000238418579)) + $f(hands.port / perSide)), (-1), 1));
(this.Oars.starboard = Mathf_Clamp_Single_Single_Single($f($f(row - $f(steer * 0.6000000238418579)) + $f(hands.starboard / perSide)), (-1), 1));
if ((((!blades && (Math.abs(row) < 0.009999999776482582)) && (Math.abs(steer) > 0.009999999776482582)) && ((this.body.Velocity$(), $5 = $r[0], $6 = $r[1], $7 = $r[2], $f(Math.sqrt($f($f($f($5 * $5) + $f($6 * $6)) + $f($7 * $7))))) < 0.6000000238418579))) { (this.Oars.port = $f(steer * 0.699999988079071));
(this.Oars.starboard = $f((-steer) * 0.699999988079071));
}
if (((((blades && design.wheel) || ((Math.abs(this.CrewStroke) > 0.009999999776482582) && design.crewedOars)) && this.Oars.manned) && !hands.backs)) { this.Oars.SteerBy($f(this.Rudder.angle / 35), ($21 = (this.body.Velocity$(), $8 = $r[0], $9 = $r[1], $10 = $r[2], $11 = this.hull.WaterVelocity, $12 = $11.x, $13 = $11.y, $14 = $11.z, $15 = $f($8 - $12), $16 = $f($9 - $13), $17 = $f($10 - $14), this.body.Forward$(), $18 = $r[0], $19 = $r[1], $20 = $r[2], $f($f($f($15 * $18) + $f($16 * $19)) + $f($17 * $20))), Math.abs($21)), !blades);
}}
}
  Step(design, row, throttle, steer, bailing, manned, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { $4 = this.windAt((this.body.Position$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], new Vector3($1, $2, $3)));
let wind$x = $4.x, wind$y = $4.y, wind$z = $4.z;
if (WheelOrders_SailsFrom(design)) { this.Orders.Work(this.Sails, this.SailHeld, dt);
}let hands = this.HandsAtWork();
let blades = (this.Oars.blades.length > 0);
let wheelBacks = ((this.Orders.OarsBack && hands.held) && ($f(Math.abs(hands.port) + Math.abs(hands.starboard)) < 0.009999999776482582));
if (wheelBacks) { ($5 = WheelOrders_Backed(hands.tiller), (hands.port = $5[0]), (hands.starboard = $5[1]));
}(hands.backs = wheelBacks);
this.SteerAndRow(design, hands, blades, row, steer, dt);
(this.Bilge.bailers = ((bailing + hands.buckets | 0) + (this.CrewBail(design) ? 1 : 0) | 0));
(this.Bilge.ported = this.Ports(design, dt));
if (design.awash) { ($6 = this.hull.SteadyFlow, BoatStep_DampedInTheWater$(this.body, design, $6.x, $6.y, $6.z));
}this.Bilge.Step(this.body, this.hull, dt);
this.Watch.Step(this.body, this.Bilge, dt);
this.Oars.Swift($f(Math.sqrt($f($f(wind$x * wind$x) + $f(wind$z * wind$z)))));
if ((blades && !this.PortsShut)) { ($7 = this.hull.WaterVelocity, this.Oars.ApplyBlades$(this.body, dt, this.seaHeightAt, $7.x, $7.y, $7.z, this.seaHeightsAt));
} else { this.Oars.Apply(this.body, BoatStep_WaterlineOf(design), dt, this.depthAt);
}($8 = this.hull.WaterVelocity, this.Rudder.Apply$(this.body, $8.x, $8.y, $8.z));
if ((design.fins != null)) { if ((this.seaHeightsAt != null)) { ($9 = this.hull.WaterVelocity, (this.finsAtOnce ?? (this.finsAtOnce = new FinsAtOnce().$new(design.fins))).Apply$(this.body, $9.x, $9.y, $9.z, this.seaHeightsAt));
} else { for (let f of design.fins) { { ($10 = this.hull.WaterVelocity, f.Apply$(this.body, $10.x, $10.y, $10.z, this.seaHeightAt));
}}
}}
this.BendOn(design, hands.anchoring);
if (this.ConeOnLine) { this.SeaAnchor.Step(this.body, Mathf_Clamp_Single_Single_Single(hands.anchoring, (-1), 1), this.seaHeightAt, dt);
} else { this.Anchor.Step(this.body, Mathf_Clamp_Single_Single_Single(hands.anchoring, (-1), 1), this.bedAt, dt);
}this.Moor();
(this.Motor.throttle = Mathf_Clamp_Single_Single_Single($f(throttle + hands.lever), (-1), 1));
this.Motor.Apply(this.body, this.seaHeightAt, this.Rudder.angle);
for (let s of this.Sails) { { (s.Spilled = (!manned || s.SheetParted));
}}
this.Windage$(design, wind$x, wind$y, wind$z, manned);
($11 = this.Oars, $12 = this.body, $13 = BoatStep_WaterlineOf(design), $14 = this.hull.WaterVelocity, $15 = $14.x, $16 = $14.y, $17 = $14.z, $11.HoldFloor$($12, $13, $15, $16, $17, wind$x, wind$y, wind$z, dt));
return this.MastGives(design, this.PushedBySails$(wind$x, wind$y, wind$z, manned, dt), dt);
}
}
  StepMast(area) { { let everyMast = this.MastBroken;
(this.MastBroken = false);
for (let s of this.Sails) { { if ((!everyMast && !s.Split)) { continue;
}s.MendMast();
(s.area = $f($f(area / $f(this.Sails.length)) * $f(1 - s.Burnt)));
(s.set = 0);
}
}
(this.mastLoad = 0);
}
}
  Windage(d, wind, manned) { return this.Windage$(d, wind.x, wind.y, wind.z, manned); }
  Windage$(d, wind$x, wind$y, wind$z, manned) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29; { let set = 0;
for (let s of this.Sails) { { if ((manned && (s.area > 0))) { (set = ($1 = s.set, ((set > $1) ? set : $1)));
}}}
this.body.Velocity$(), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let apparent$x = $f(wind$x - $2), apparent$y = $f(wind$y - $3), apparent$z = $f(wind$z - $4);
(apparent$y = 0);
this.body.Forward$(), $5 = $r[0], $6 = $r[1], $7 = $r[2], Vector3_ProjectOnPlane$($5, $6, $7, 0, 1, 0), $8 = $r[0], $9 = $r[1], $10 = $r[2];
let ahead$x = $8, ahead$y = $9, ahead$z = $10;
(($f($f($f(ahead$x * ahead$x) + $f(ahead$y * ahead$y)) + $f(ahead$z * ahead$z)) > 9.999999974752427E-07) ? ($14 = $f(Math.sqrt($f($f($f(ahead$x * ahead$x) + $f(ahead$y * ahead$y)) + $f(ahead$z * ahead$z)))), (($14 > 9.999999747378752E-06) ? ($15 = $f(ahead$x / $14), $16 = $f(ahead$y / $14), $17 = $f(ahead$z / $14)) : ($15 = 0, $16 = 0, $17 = 0)), $11 = $15, $12 = $16, $13 = $17) : ($11 = 0, $12 = 0, $13 = 1)), ahead$x = $11, ahead$y = $12, ahead$z = $13;
$18 = $f($f($f(apparent$x * ahead$x) + $f(apparent$y * ahead$y)) + $f(apparent$z * ahead$z));
let along$x = $f(ahead$x * $18), along$y = $f(ahead$y * $18), along$z = $f(ahead$z * $18);
$19 = $f($f($f(0.612500011920929 * d.windage) * $f(1 - set)) * $f(Math.sqrt($f($f($f(apparent$x * apparent$x) + $f(apparent$y * apparent$y)) + $f(apparent$z * apparent$z))))), $20 = $f($f($f(0.612500011920929 * $f(((d.windageAhead > 0) ? d.windageAhead : d.windage) - d.windage)) * $f(1 - set)) * $f(Math.sqrt($f($f($f(apparent$x * apparent$x) + $f(apparent$y * apparent$y)) + $f(apparent$z * apparent$z))))), $21 = this.WindageForce, $21.x = $f($f(apparent$x * $19) + $f(along$x * $20)), $21.y = $f($f(apparent$y * $19) + $f(along$y * $20)), $21.z = $f($f(apparent$z * $19) + $f(along$z * $20));
if ((d.windage > 0)) { ($22 = this.body, $23 = this.WindageForce, $24 = $23.x, $25 = $23.y, $26 = $23.z, this.body.TransformPoint$(0, 0, 0), $27 = $r[0], $28 = $r[1], $29 = $r[2], $22.AddForceAtPosition$($24, $25, $26, $27, $28, $29));
}}
}
}
class BoatStep_Hands {
  constructor() { this.anchoring = 0; this.backs = false; this.buckets = 0; this.held = false; this.lever = 0; this.port = 0; this.starboard = 0; this.tiller = 0; }
  $copy() { const o = new BoatStep_Hands(); o.anchoring = this.anchoring; o.backs = this.backs; o.buckets = this.buckets; o.held = this.held; o.lever = this.lever; o.port = this.port; o.starboard = this.starboard; o.tiller = this.tiller; return o; }
  $set(o) { this.anchoring = o.anchoring; this.backs = o.backs; this.buckets = o.buckets; this.held = o.held; this.lever = o.lever; this.port = o.port; this.starboard = o.starboard; this.tiller = o.tiller; }
}
class BoatWeight {
  constructor() { this.Centre = new Vector3(); this.Inertia = new Vector3(); this.Mass = 0; this.hulls = 0; this.loaded = false; this.parts = []; }
  Beam(mass, at) { return this.Beam$(mass, at.x, at.y, at.z); }
  Beam$(mass, at$x, at$y, at$z) { let $1, $2; { this.parts.push(($1 = new BoatWeight_Part(), ($1.mass = mass), ($2 = $1.at, $2.x = at$x, $2.y = at$y, $2.z = at$z, $2), $1));
}
}
  Clear() { { (this.parts.length = 0);
(this.hulls = 0);
(this.loaded = false);
}
}
  Hull(mass, at, wet, wetAt, dryInertia, designMass) { return this.Hull$(mass, at.x, at.y, at.z, wet, wetAt.x, wetAt.y, wetAt.z, dryInertia.x, dryInertia.y, dryInertia.z, designMass); }
  Hull$(mass, at$x, at$y, at$z, wet, wetAt$x, wetAt$y, wetAt$z, dryInertia$x, dryInertia$y, dryInertia$z, designMass) { let $1, $2, $3, $4; { this.parts.push(($1 = new BoatWeight_Part(), ($1.hull = true), ($1.mass = mass), ($2 = $1.at, $2.x = at$x, $2.y = at$y, $2.z = at$z, $2), ($1.wet = wet), ($3 = $1.wetAt, $3.x = wetAt$x, $3.y = wetAt$y, $3.z = wetAt$z, $3), ($4 = $1.inertia, $4.x = dryInertia$x, $4.y = dryInertia$y, $4.z = dryInertia$z, $4), ($1.designMass = designMass), $1));
(this.hulls = (this.hulls + 1 | 0));
}
}
  Load(mass, at) { return this.Load$(mass, at.x, at.y, at.z); }
  Load$(mass, at$x, at$y, at$z) { let $1, $2; { this.parts.push(($1 = new BoatWeight_Part(), ($1.mass = mass), ($2 = $1.at, $2.x = at$x, $2.y = at$y, $2.z = at$z, $2), $1));
(this.loaded = true);
}
}
  get Spread() { { return ((this.hulls > 1) || this.loaded);
}
}
  Sum() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22; { let dry = 0;
let wet = 0;
let dryMoment$x = 0, dryMoment$y = 0, dryMoment$z = 0;
let wetMoment$x = 0, wetMoment$y = 0, wetMoment$z = 0;
{ let i = 0;
for (; (i < this.parts.length); (i = (i + 1 | 0))) { let p = $at(this.parts, i);
(dry = $f(dry + p.mass));
$1 = p.at, $2 = p.mass, dryMoment$x = $f(dryMoment$x + $f($1.x * $2)), dryMoment$y = $f(dryMoment$y + $f($1.y * $2)), dryMoment$z = $f(dryMoment$z + $f($1.z * $2));
if (!p.hull) { continue;
}(wet = $f(wet + p.wet));
$3 = p.wetAt, $4 = p.wet, wetMoment$x = $f(wetMoment$x + $f($3.x * $4)), wetMoment$y = $f(wetMoment$y + $f($3.y * $4)), wetMoment$z = $f(wetMoment$z + $f($3.z * $4));
}
}
let dryAt$x = $f(dryMoment$x / dry), dryAt$y = $f(dryMoment$y / dry), dryAt$z = $f(dryMoment$z / dry);
let first = $at(this.parts, 0);
$5 = first.inertia, $6 = $f(first.mass / first.designMass);
let inertia$x = $f($5.x * $6), inertia$y = $f($5.y * $6), inertia$z = $f($5.z * $6);
if (((this.hulls > 1) || this.loaded)) { inertia$x = 0, inertia$y = 0, inertia$z = 0;
{ let i = 0;
for (; (i < this.parts.length); (i = (i + 1 | 0))) { let p = $at(this.parts, i);
if (p.hull) { $7 = p.inertia, $8 = $f(p.mass / p.designMass), $9 = p.at, $10 = $f($9.x - dryAt$x), $11 = $f($9.y - dryAt$y), $12 = $f($9.z - dryAt$z), $13 = p.mass, inertia$x = $f(inertia$x + $f($f($7.x * $8) + $f($f($f($11 * $11) + $f($12 * $12)) * $13))), inertia$y = $f(inertia$y + $f($f($7.y * $8) + $f($f($f($10 * $10) + $f($12 * $12)) * $13))), inertia$z = $f(inertia$z + $f($f($7.z * $8) + $f($f($f($10 * $10) + $f($11 * $11)) * $13)));
} else { $14 = p.at, $15 = $f($14.x - dryAt$x), $16 = $f($14.y - dryAt$y), $17 = $f($14.z - dryAt$z), $18 = p.mass, inertia$x = $f(inertia$x + $f($f($f($16 * $16) + $f($17 * $17)) * $18)), inertia$y = $f(inertia$y + $f($f($f($15 * $15) + $f($17 * $17)) * $18)), inertia$z = $f(inertia$z + $f($f($f($15 * $15) + $f($16 * $16)) * $18));
}}
}
}
(this.Mass = $f(dry + wet));
$19 = $f(dry + wet), $20 = this.Centre, $20.x = $f($f(dryMoment$x + wetMoment$x) / $19), $20.y = $f($f(dryMoment$y + wetMoment$y) / $19), $20.z = $f($f(dryMoment$z + wetMoment$z) / $19);
$21 = $f(1 + $f($f(0.5 * wet) / dry)), $22 = this.Inertia, $22.x = $f(inertia$x * $21), $22.y = $f(inertia$y * $21), $22.z = $f(inertia$z * $21);
}
}
}
class BoatWeight_Part {
  constructor() { this.at = new Vector3(); this.designMass = 0; this.hull = false; this.inertia = new Vector3(); this.mass = 0; this.wet = 0; this.wetAt = new Vector3(); }
  $copy() { const o = new BoatWeight_Part(); o.at = $copy(this.at); o.designMass = this.designMass; o.hull = this.hull; o.inertia = $copy(this.inertia); o.mass = this.mass; o.wet = this.wet; o.wetAt = $copy(this.wetAt); return o; }
  $set(o) { this.at = $copy(o.at); this.designMass = o.designMass; this.hull = o.hull; this.inertia = $copy(o.inertia); this.mass = o.mass; this.wet = o.wet; this.wetAt = $copy(o.wetAt); }
}
class CoreBoat {
  constructor() { this.bailing = 0; this.beamStrength = 800; this.bedAt = ((_) => { { return (-1000);
}
}); this.body = new CoreBody(); this.crew = []; this.design = null; this.dryCentre = new Vector3(); this.dryInertia = new Vector3(); this.lashed = []; this.mostStrain = 0; this.passengers = []; this.pumping = 0; this.row = 0; this.sea = null; this.steer = 0; this.step = null; this.throttle = 0; this.time = 0; this.water = null; this.weight = new BoatWeight(); this.wind = new Vector3(); this.windAt = null; }
  get BeamStrain() { let $1; { let most = 0;
for (let l of this.lashed) { { (most = ($1 = ((this.beamStrength > 0) ? $f(l.load / this.beamStrength) : 0), ((most > $1) ? most : $1)));
}}
return most;
}
}
  $new(d, sea, at, yaw) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27; { (this.design = d);
(this.sea = sea);
(this.water = CoreBoat_WaterOf(d));
CoreBoat_DryCentre$(d), $1 = $r[0], $2 = $r[1], $3 = $r[2], $4 = this.dryCentre, $4.x = $1, $4.y = $2, $4.z = $3;
CoreBoat_DryInertia$(d), $5 = $r[0], $6 = $r[1], $7 = $r[2], $8 = this.dryInertia, $8.x = $5, $8.y = $6, $8.z = $7;
(this.body.mass = d.mass);
(this.body.linearDamping = $f(0.009999999776482582 * ($10 = $f(14000 / ($9 = d.mass, (($9 > 1) ? $9 : 1))), ((1 < $10) ? 1 : $10))));
(this.body.angularDamping = 0.004999999888241291);
$11 = this.dryCentre, $12 = this.body.centerOfMass, $12.x = $11.x, $12.y = $11.y, $12.z = $11.z;
$13 = this.dryInertia, $14 = this.body.inertiaTensor, $14.x = $13.x, $14.y = $13.y, $14.z = $13.z;
$15 = d.depth, $16 = this.body.position, $16.x = $f(at.x + $f($f(0 * $15) * 0.4000000059604645)), $16.y = $f(at.y + $f($f(1 * $15) * 0.4000000059604645)), $16.z = $f(at.z + $f($f(0 * $15) * 0.4000000059604645));
$17 = $f($f(0 * 0.01745329238474369) * 0.5), $18 = $f($f(yaw * 0.01745329238474369) * 0.5), $19 = $f($f(0 * 0.01745329238474369) * 0.5), $20 = $f(Math.sin($17)), $21 = $f(Math.cos($17)), $22 = $f(Math.sin($18)), $23 = $f(Math.cos($18)), $24 = $f(Math.sin($19)), $25 = $f(Math.cos($19)), $26 = this.body.rotation, $26.w = $f($f($f($23 * $21) * $25) + $f($f($22 * $20) * $24)), $26.x = $f($f($f($23 * $20) * $25) + $f($f($22 * $21) * $24)), $26.y = $f($f($f($22 * $21) * $25) - $f($f($23 * $20) * $24)), $26.z = $f($f($f($23 * $21) * $24) - $f($f($22 * $20) * $25));
(this.step = new BoatStep().$new(d, d.sailArea, this.water, this.crew, this.body, ($27 = this, $27.HeightAt.bind($27)), ((xz) => { { return this.bedAt(xz.$copy());
}
}), ((p) => { { return ((this.windAt != null) ? this.windAt(p.$copy()).$copy() : this.wind.$copy()).$copy();
}
})));
}
return this; }
  Fit(cloth) { let $1, $2; { (this.step.MastStrength = ($1 = this.design, ((cloth === 1) ? $f($f($f($f($f($f(((cloth === 1) ? $f($1.sailArea * 1.5) : $1.sailArea) * $f($1.sailHeight + $f($1.depth * 0.5))) * ($1.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 0.5) * 1.225000023841858) * 36) * 36) : (($1.mastStrength > 0) ? $1.mastStrength : $f($f($f($1.sailArea * $f($1.sailHeight + $f($1.depth * 0.5))) * ($1.squareSail ? 1.149999976158142 : 1.2999999523162842)) * 230)))));
if (!this.step.MastBroken) { (this.step.Sail.area = ($2 = this.design, ((cloth === 1) ? $f($2.sailArea * 1.5) : $2.sailArea)));
}}
}
  HeightAt(at) { return this.HeightAt$(at.x, at.y, at.z); }
  HeightAt$(at$x, at$y, at$z) { { return this.sea.HeightAt$(at$x, at$y, at$z);
}
}
  LayOnSea() { let $1, $2, $3, $4, $5, $6; { this.Weigh();
(this.body.position.y = $f(($1 = this.body.position, $2 = $1.x, $3 = $1.y, $4 = $1.z, this.sea.HeightAt$($2, $3, $4)) + this.water.Afloat(this.body.mass)));
$5 = this.body.velocity, $5.x = 0, $5.y = 0, $5.z = 0;
$6 = this.body.angularVelocity, $6.x = 0, $6.y = 0, $6.z = 0;
}
}
  Strain(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86; { for (let l of this.lashed) { { $1 = this.body, $2 = this.body, $3 = l.at, $4 = l.dryCentre, $5 = $f($3.x + $4.x), $6 = $f($3.y + $4.y), $7 = $f($3.z + $4.z), $8 = $2.position, $9 = $2.rotation, $10 = $9.w, $11 = $9.x, $12 = $9.y, $13 = $9.z, $14 = $f($11 * 2), $15 = $f($12 * 2), $16 = $f($13 * 2), $17 = $f($11 * $14), $18 = $f($12 * $15), $19 = $f($13 * $16), $20 = $f($11 * $15), $21 = $f($11 * $16), $22 = $f($12 * $16), $23 = $f($10 * $14), $24 = $f($10 * $15), $25 = $f($10 * $16), $26 = $f($8.x + $f($f($f($f(1 - $f($18 + $19)) * $5) + $f($f($20 - $25) * $6)) + $f($f($21 + $24) * $7))), $27 = $f($8.y + $f($f($f($f($20 + $25) * $5) + $f($f(1 - $f($17 + $19)) * $6)) + $f($f($22 - $23) * $7))), $28 = $f($8.z + $f($f($f($f($21 - $24) * $5) + $f($f($22 + $23) * $6)) + $f($f(1 - $f($17 + $18)) * $7))), $29 = $1.velocity, $30 = $1.angularVelocity, $31 = $30.x, $32 = $30.y, $33 = $30.z, $34 = $1.centerOfMass, $35 = $34.x, $36 = $34.y, $37 = $34.z, $38 = $1.position, $39 = $1.rotation, $40 = $39.w, $41 = $39.x, $42 = $39.y, $43 = $39.z, $44 = $f($41 * 2), $45 = $f($42 * 2), $46 = $f($43 * 2), $47 = $f($41 * $44), $48 = $f($42 * $45), $49 = $f($43 * $46), $50 = $f($41 * $45), $51 = $f($41 * $46), $52 = $f($42 * $46), $53 = $f($40 * $44), $54 = $f($40 * $45), $55 = $f($40 * $46), $56 = $f($26 - $f($38.x + $f($f($f($f(1 - $f($48 + $49)) * $35) + $f($f($50 - $55) * $36)) + $f($f($51 + $54) * $37)))), $57 = $f($27 - $f($38.y + $f($f($f($f($50 + $55) * $35) + $f($f(1 - $f($47 + $49)) * $36)) + $f($f($52 - $53) * $37)))), $58 = $f($28 - $f($38.z + $f($f($f($f($51 - $54) * $35) + $f($f($52 + $53) * $36)) + $f($f(1 - $f($47 + $48)) * $37))));
let v$x = $f($29.x + $f($f($32 * $58) - $f($33 * $57))), v$y = $f($29.y + $f($f($33 * $56) - $f($31 * $58))), v$z = $f($29.z + $f($f($31 * $57) - $f($32 * $56)));
(l.measured ? ($62 = l.lastVelocity, $59 = $f($f(v$x - $62.x) / dt), $60 = $f($f(v$y - $62.y) / dt), $61 = $f($f(v$z - $62.z) / dt)) : ($59 = 0, $60 = 0, $61 = 0));
let accel$x = $59, accel$y = $60, accel$z = $61;
$63 = l.lastVelocity, $63.x = v$x, $63.y = v$y, $63.z = v$z;
(l.measured = true);
if ((l.beams.length === 0)) { continue;
}let m = l.design.mass;
$64 = l.water.Force, $65 = this.body.gravity;
let held$x = $f($f(accel$x * m) - $f($64.x + $f($65.x * m))), held$y = $f($f(accel$y * m) - $f($64.y + $f($65.y * m))), held$z = $f($f(accel$z * m) - $f($64.z + $f($65.z * m)));
let bending = $f($f(Math.abs(($66 = this.body.rotation, $67 = $66.w, $68 = $66.x, $69 = $66.y, $70 = $66.z, $71 = $f($68 * 2), $72 = $f($69 * 2), $73 = $f($70 * 2), $74 = $f($68 * $71), $75 = $f($69 * $72), $76 = $f($70 * $73), $77 = $f($68 * $72), $78 = $f($68 * $73), $79 = $f($69 * $73), $80 = $f($67 * $71), $81 = $f($67 * $72), $82 = $f($67 * $73), $f($f($f(held$x * $f($f($f($f(1 - $f($75 + $76)) * 0) + $f($f($77 - $82) * 1)) + $f($f($78 + $81) * 0))) + $f(held$y * $f($f($f($f($77 + $82) * 0) + $f($f(1 - $f($74 + $76)) * 1)) + $f($f($79 - $80) * 0)))) + $f(held$z * $f($f($f($f($78 - $81) * 0) + $f($f($79 + $80) * 1)) + $f($f(1 - $f($74 + $75)) * 0)))))) * Math.abs(l.at.x)) / $f(l.beams.length));
(l.age = $f(l.age + dt));
if ((l.age > 2)) { (l.load = ($83 = l.load, $84 = Mathf_Clamp01($f(dt / 0.30000001192092896)), $f($83 + $f($f(bending - $83) * Mathf_Clamp01($84)))));
}}
}
(this.mostStrain = ($85 = this.mostStrain, $86 = this.BeamStrain, (($85 > $86) ? $85 : $86)));
}
}
  Tick(dt) { { this.sea.waves.Advance(this.time, 0, 0);
(this.sea.now = this.time);
this.Weigh();
this.Strain(dt);
this.water.Step(this.body, this.sea, true, dt);
let clear = (this.water.Submerged <= 0.0005000000237487257);
let slam = this.water.Slam;
for (let l of this.lashed) { { l.water.Step(l.body, this.sea, false, dt);
(clear = !!(clear & (l.water.Submerged <= 0.0005000000237487257)));
(slam = $f(slam + l.water.Slam));
}
}
this.step.Fly(clear, slam, dt);
(this.step.Bilge.pumpers = this.pumping);
if (WheelOrders_SailsFrom(this.design)) { this.step.HearTheWheel(this.design, dt);
}if (this.step.Step(this.design, this.row, this.throttle, this.steer, this.bailing, (this.crew.length > 0), dt)) { this.step.BreakMast();
}this.body.Integrate(dt);
(this.time = (this.time + dt));
}
}
  Weigh() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52; { this.weight.Clear();
($1 = this.weight, $2 = BoatWeight_HullMass(this.design), $3 = this.dryCentre, $4 = $3.x, $5 = $3.y, $6 = $3.z, $7 = $f(this.step.Bilge.Water * 1025), $8 = this.step.Bilge.Centre, $9 = $8.x, $10 = $8.y, $11 = $8.z, $12 = this.dryInertia, $13 = $12.x, $14 = $12.y, $15 = $12.z, $16 = this.design.mass, $1.Hull$($2, $4, $5, $6, $7, $9, $10, $11, $13, $14, $15, $16));
for (let c of this.crew) { { ($17 = this.weight, $18 = this.design, $19 = c.Place, $20 = $19.x, $21 = $19.y, $22 = $19.z, BoatWeight_OnDeck$($18, $20, $21, $22), $23 = $r[0], $24 = $r[1], $25 = $r[2], $26 = c.High, $27 = $f($23 + $f(0 * $26)), $28 = $f($24 + $f(1 * $26)), $29 = $f($25 + $f(0 * $26)), $17.Load$(75, $27, $28, $29));
}}
for (let $it of this.passengers) { let mass, at; $30 = $it; (mass = $30[0]); (at = $30[1]); { this.weight.Load$(mass, at.x, at.y, at.z);
}}
for (let l of this.lashed) { { ($31 = this.weight, $32 = BoatWeight_HullMass(l.design), $33 = l.at, $34 = l.dryCentre, $35 = $f($33.x + $34.x), $36 = $f($33.y + $34.y), $37 = $f($33.z + $34.z), $38 = l.at, $39 = l.dryCentre, $40 = $f($38.x + $39.x), $41 = $f($38.y + $39.y), $42 = $f($38.z + $39.z), $43 = l.dryInertia, $44 = $43.x, $45 = $43.y, $46 = $43.z, $47 = l.design.mass, $31.Hull$($32, $35, $36, $37, 0, $40, $41, $42, $44, $45, $46, $47));
}}
for (let l of this.lashed) { { for (let b of l.beams) { { this.weight.Beam$(18, b.x, b.y, b.z);
}}
}}
this.weight.Sum();
(this.body.mass = this.weight.Mass);
$48 = this.weight.Centre, $49 = this.body.centerOfMass, $49.x = $48.x, $49.y = $48.y, $49.z = $48.z;
$50 = this.body.inertiaTensorRotation, $50.w = 1, $50.x = 0, $50.y = 0, $50.z = 0;
$51 = this.weight.Inertia, $52 = this.body.inertiaTensor, $52.x = $51.x, $52.y = $51.y, $52.z = $51.z;
}
}
  get Yaw() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34; { return $f($f(Math.atan2(($1 = this.body.rotation, $2 = $1.w, $3 = $1.x, $4 = $1.y, $5 = $1.z, $6 = $f($3 * 2), $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($3 * $6), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($3 * $7), $13 = $f($3 * $8), $14 = $f($4 * $8), $15 = $f($2 * $6), $16 = $f($2 * $7), $17 = $f($2 * $8), $f($f($f($f(1 - $f($10 + $11)) * 0) + $f($f($12 - $17) * 0)) + $f($f($13 + $16) * 1))), ($18 = this.body.rotation, $19 = $18.w, $20 = $18.x, $21 = $18.y, $22 = $18.z, $23 = $f($20 * 2), $24 = $f($21 * 2), $25 = $f($22 * 2), $26 = $f($20 * $23), $27 = $f($21 * $24), $28 = $f($22 * $25), $29 = $f($20 * $24), $30 = $f($20 * $25), $31 = $f($21 * $25), $32 = $f($19 * $23), $33 = $f($19 * $24), $34 = $f($19 * $25), $f($f($f($f($30 - $33) * 0) + $f($f($31 + $32) * 0)) + $f($f(1 - $f($26 + $27)) * 1))))) * 57.295780181884766);
}
}
}
class CoreBoat_LashedHull {
  constructor() { this.age = 0; this.at = new Vector3(); this.beams = []; this.body = null; this.design = null; this.dryCentre = new Vector3(); this.dryInertia = new Vector3(); this.lastVelocity = new Vector3(); this.load = 0; this.measured = false; this.water = null; }
}
class CoreBody {
  constructor() { this.angularDamping = 0.05000000074505806; this.angularVelocity = new Vector3(); this.centerOfMass = new Vector3(); this.force = new Vector3(); this.freezeYaw = false; this.gravity = new Vector3(0, (-9.8100004196167), 0); this.heldHeading = NaN; this.holdHeading = false; this.inertiaTensor = new Vector3(1, 1, 1); this.inertiaTensorRotation = new Quaternion(1, 0, 0, 0); this.linearDamping = 0.009999999776482582; this.mass = 1; this.maxAngularVelocity = 7; this.position = new Vector3(); this.rotation = new Quaternion(1, 0, 0, 0); this.torque = new Vector3(); this.velocity = new Vector3(); }
  AddForce(f) { return this.AddForce$(f.x, f.y, f.z); }
  AddForce$(f$x, f$y, f$z) { let $1, $2; { $1 = this.force, $2 = this.force, $2.x = $f($1.x + f$x), $2.y = $f($1.y + f$y), $2.z = $f($1.z + f$z);
}
}
  AddForceAtPosition(f, at) { return this.AddForceAtPosition$(f.x, f.y, f.z, at.x, at.y, at.z); }
  AddForceAtPosition$(f$x, f$y, f$z, at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29; { $1 = this.force, $2 = this.force, $2.x = $f($1.x + f$x), $2.y = $f($1.y + f$y), $2.z = $f($1.z + f$z);
$3 = this.torque, $4 = this.centerOfMass, $5 = $4.x, $6 = $4.y, $7 = $4.z, $8 = this.position, $9 = this.rotation, $10 = $9.w, $11 = $9.x, $12 = $9.y, $13 = $9.z, $14 = $f($11 * 2), $15 = $f($12 * 2), $16 = $f($13 * 2), $17 = $f($11 * $14), $18 = $f($12 * $15), $19 = $f($13 * $16), $20 = $f($11 * $15), $21 = $f($11 * $16), $22 = $f($12 * $16), $23 = $f($10 * $14), $24 = $f($10 * $15), $25 = $f($10 * $16), $26 = $f(at$x - $f($8.x + $f($f($f($f(1 - $f($18 + $19)) * $5) + $f($f($20 - $25) * $6)) + $f($f($21 + $24) * $7)))), $27 = $f(at$y - $f($8.y + $f($f($f($f($20 + $25) * $5) + $f($f(1 - $f($17 + $19)) * $6)) + $f($f($22 - $23) * $7)))), $28 = $f(at$z - $f($8.z + $f($f($f($f($21 - $24) * $5) + $f($f($22 + $23) * $6)) + $f($f(1 - $f($17 + $18)) * $7)))), $29 = this.torque, $29.x = $f($3.x + $f($f($27 * f$z) - $f($28 * f$y))), $29.y = $f($3.y + $f($f($28 * f$x) - $f($26 * f$z))), $29.z = $f($3.z + $f($f($26 * f$y) - $f($27 * f$x)));
}
}
  AddTorque(t) { return this.AddTorque$(t.x, t.y, t.z); }
  AddTorque$(t$x, t$y, t$z) { let $1, $2; { $1 = this.torque, $2 = this.torque, $2.x = $f($1.x + t$x), $2.y = $f($1.y + t$y), $2.z = $f($1.z + t$z);
}
}
  get Forward() { this.Forward$(); return new Vector3($r[0], $r[1], $r[2]); }
  Forward$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { $1 = this.rotation, $2 = $1.w, $3 = $1.x, $4 = $1.y, $5 = $1.z, $6 = $f($3 * 2), $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($3 * $6), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($3 * $7), $13 = $f($3 * $8), $14 = $f($4 * $8), $15 = $f($2 * $6), $16 = $f($2 * $7), $17 = $f($2 * $8), $r[0] = $f($f($f($f(1 - $f($10 + $11)) * 0) + $f($f($12 - $17) * 0)) + $f($f($13 + $16) * 1)), $r[1] = $f($f($f($f($12 + $17) * 0) + $f($f(1 - $f($9 + $11)) * 0)) + $f($f($14 - $15) * 1)), $r[2] = $f($f($f($f($13 - $16) * 0) + $f($f($14 + $15) * 0)) + $f($f(1 - $f($9 + $10)) * 1));
return;
}
}
  GetPointVelocity(at) { this.GetPointVelocity$(at.x, at.y, at.z); return new Vector3($r[0], $r[1], $r[2]); }
  GetPointVelocity$(at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30; { $1 = this.velocity, $2 = this.angularVelocity, $3 = $2.x, $4 = $2.y, $5 = $2.z, $6 = this.centerOfMass, $7 = $6.x, $8 = $6.y, $9 = $6.z, $10 = this.position, $11 = this.rotation, $12 = $11.w, $13 = $11.x, $14 = $11.y, $15 = $11.z, $16 = $f($13 * 2), $17 = $f($14 * 2), $18 = $f($15 * 2), $19 = $f($13 * $16), $20 = $f($14 * $17), $21 = $f($15 * $18), $22 = $f($13 * $17), $23 = $f($13 * $18), $24 = $f($14 * $18), $25 = $f($12 * $16), $26 = $f($12 * $17), $27 = $f($12 * $18), $28 = $f(at$x - $f($10.x + $f($f($f($f(1 - $f($20 + $21)) * $7) + $f($f($22 - $27) * $8)) + $f($f($23 + $26) * $9)))), $29 = $f(at$y - $f($10.y + $f($f($f($f($22 + $27) * $7) + $f($f(1 - $f($19 + $21)) * $8)) + $f($f($24 - $25) * $9)))), $30 = $f(at$z - $f($10.z + $f($f($f($f($23 - $26) * $7) + $f($f($24 + $25) * $8)) + $f($f(1 - $f($19 + $20)) * $9)))), $r[0] = $f($1.x + $f($f($4 * $30) - $f($5 * $29))), $r[1] = $f($1.y + $f($f($5 * $28) - $f($3 * $30))), $r[2] = $f($1.z + $f($f($3 * $29) - $f($4 * $28)));
return;
}
}
  get Gravity() { this.Gravity$(); return new Vector3($r[0], $r[1], $r[2]); }
  Gravity$() { let $1; { $1 = this.gravity, $r[0] = $1.x, $r[1] = $1.y, $r[2] = $1.z;
return;
}
}
  Held(q) { this.Held$(q.w, q.x, q.y, q.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
  Held$(q$w, q$x, q$y, q$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23; { $1 = $f(q$x * 2), $2 = $f(q$y * 2), $3 = $f(q$z * 2), $4 = $f(q$x * $1), $5 = $f(q$y * $2), $6 = $f(q$z * $3), $7 = $f(q$x * $2), $8 = $f(q$x * $3), $9 = $f(q$y * $3), $10 = $f(q$w * $1), $11 = $f(q$w * $2), $12 = $f(q$w * $3);
let f$x = $f($f($f($f(1 - $f($5 + $6)) * 0) + $f($f($7 - $12) * 0)) + $f($f($8 + $11) * 1)), f$y = $f($f($f($f($7 + $12) * 0) + $f($f(1 - $f($4 + $6)) * 0)) + $f($f($9 - $10) * 1)), f$z = $f($f($f($f($8 - $11) * 0) + $f($f($9 + $10) * 0)) + $f($f(1 - $f($4 + $5)) * 1));
if (($f($f(f$x * f$x) + $f(f$z * f$z)) < 9.999999974752427E-07)) { $r[0] = q$w, $r[1] = q$x, $r[2] = q$y, $r[3] = q$z;
return;
}let now = $f($f(Math.atan2(f$x, f$z)) * 57.295780181884766);
if (Number.isNaN(this.heldHeading)) { (this.heldHeading = now);
}$13 = Mathf_DeltaAngle(now, this.heldHeading), $14 = $f(Math.sqrt($f($f($f(0 * 0) + $f(1 * 1)) + $f(0 * 0)))), (($14 > 9.999999747378752E-06) ? ($15 = $f(0 / $14), $16 = $f(1 / $14), $17 = $f(0 / $14)) : ($15 = 0, $16 = 0, $17 = 0)), $18 = $f($f($13 * 0.01745329238474369) * 0.5), $19 = $f(Math.sin($18)), $20 = $f(Math.cos($18)), $21 = $f($15 * $19), $22 = $f($16 * $19), $23 = $f($17 * $19), $r[0] = $f($f($f($f($20 * q$w) - $f($21 * q$x)) - $f($22 * q$y)) - $f($23 * q$z)), $r[1] = $f($f($f($f($20 * q$x) + $f($21 * q$w)) + $f($22 * q$z)) - $f($23 * q$y)), $r[2] = $f($f($f($f($20 * q$y) + $f($22 * q$w)) + $f($23 * q$x)) - $f($21 * q$z)), $r[3] = $f($f($f($f($20 * q$z) + $f($23 * q$w)) + $f($21 * q$y)) - $f($22 * q$x));
return;
}
}
  Integrate(dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90, $91, $92, $93, $94, $95, $96, $97, $98, $99, $100, $101, $102, $103, $104, $105, $106, $107, $108, $109, $110, $111, $112, $113, $114, $115, $116, $117, $118, $119, $120, $121, $122, $123, $124, $125, $126, $127, $128, $129, $130; { $1 = this.velocity, $2 = this.force, $3 = this.mass, $4 = this.gravity, $5 = this.velocity, $5.x = $f($1.x + $f($f($f($2.x / $3) + $4.x) * dt)), $5.y = $f($1.y + $f($f($f($2.y / $3) + $4.y) * dt)), $5.z = $f($1.z + $f($f($f($2.z / $3) + $4.z) * dt));
$6 = this.rotation, $7 = $6.w, $8 = $6.x, $9 = $6.y, $10 = $6.z, $11 = this.inertiaTensorRotation, $12 = $11.w, $13 = $11.x, $14 = $11.y, $15 = $11.z;
let axes$w = $f($f($f($f($7 * $12) - $f($8 * $13)) - $f($9 * $14)) - $f($10 * $15)), axes$x = $f($f($f($f($7 * $13) + $f($8 * $12)) + $f($9 * $15)) - $f($10 * $14)), axes$y = $f($f($f($f($7 * $14) + $f($9 * $12)) + $f($10 * $13)) - $f($8 * $15)), axes$z = $f($f($f($f($7 * $15) + $f($10 * $12)) + $f($8 * $14)) - $f($9 * $13));
$16 = (-axes$x), $17 = (-axes$y), $18 = (-axes$z), $19 = this.torque, $20 = $19.x, $21 = $19.y, $22 = $19.z, $23 = $f($16 * 2), $24 = $f($17 * 2), $25 = $f($18 * 2), $26 = $f($16 * $23), $27 = $f($17 * $24), $28 = $f($18 * $25), $29 = $f($16 * $24), $30 = $f($16 * $25), $31 = $f($17 * $25), $32 = $f(axes$w * $23), $33 = $f(axes$w * $24), $34 = $f(axes$w * $25);
let t$x = $f($f($f($f(1 - $f($27 + $28)) * $20) + $f($f($29 - $34) * $21)) + $f($f($30 + $33) * $22)), t$y = $f($f($f($f($29 + $34) * $20) + $f($f(1 - $f($26 + $28)) * $21)) + $f($f($31 - $32) * $22)), t$z = $f($f($f($f($30 - $33) * $20) + $f($f($31 + $32) * $21)) + $f($f(1 - $f($26 + $27)) * $22));
let turn$x = $f(t$x / this.inertiaTensor.x), turn$y = $f(t$y / this.inertiaTensor.y), turn$z = $f(t$z / this.inertiaTensor.z);
$35 = this.angularVelocity, $36 = $f(axes$x * 2), $37 = $f(axes$y * 2), $38 = $f(axes$z * 2), $39 = $f(axes$x * $36), $40 = $f(axes$y * $37), $41 = $f(axes$z * $38), $42 = $f(axes$x * $37), $43 = $f(axes$x * $38), $44 = $f(axes$y * $38), $45 = $f(axes$w * $36), $46 = $f(axes$w * $37), $47 = $f(axes$w * $38), $48 = this.angularVelocity, $48.x = $f($35.x + $f($f($f($f($f(1 - $f($40 + $41)) * turn$x) + $f($f($42 - $47) * turn$y)) + $f($f($43 + $46) * turn$z)) * dt)), $48.y = $f($35.y + $f($f($f($f($f($42 + $47) * turn$x) + $f($f(1 - $f($39 + $41)) * turn$y)) + $f($f($44 - $45) * turn$z)) * dt)), $48.z = $f($35.z + $f($f($f($f($f($43 - $46) * turn$x) + $f($f($44 + $45) * turn$y)) + $f($f(1 - $f($39 + $40)) * turn$z)) * dt));
$49 = this.velocity, $51 = ($50 = $f(1 - $f(this.linearDamping * dt)), ((0 > $50) ? 0 : $50)), $52 = this.velocity, $52.x = $f($49.x * $51), $52.y = $f($49.y * $51), $52.z = $f($49.z * $51);
$53 = this.angularVelocity, $55 = ($54 = $f(1 - $f(this.angularDamping * dt)), ((0 > $54) ? 0 : $54)), $56 = this.angularVelocity, $56.x = $f($53.x * $55), $56.y = $f($53.y * $55), $56.z = $f($53.z * $55);
if (this.freezeYaw) { (this.angularVelocity.y = 0);
}if ((($57 = this.angularVelocity, $58 = $57.x, $59 = $57.y, $60 = $57.z, $f(Math.sqrt($f($f($f($58 * $58) + $f($59 * $59)) + $f($60 * $60))))) > this.maxAngularVelocity)) { $61 = this.angularVelocity, $62 = $61.x, $63 = $61.y, $64 = $61.z, $65 = $f(Math.sqrt($f($f($f($62 * $62) + $f($63 * $63)) + $f($64 * $64)))), (($65 > 9.999999747378752E-06) ? ($66 = $f($62 / $65), $67 = $f($63 / $65), $68 = $f($64 / $65)) : ($66 = 0, $67 = 0, $68 = 0)), $69 = this.maxAngularVelocity, $70 = this.angularVelocity, $70.x = $f($66 * $69), $70.y = $f($67 * $69), $70.z = $f($68 * $69);
}$71 = this.centerOfMass, $72 = $71.x, $73 = $71.y, $74 = $71.z, $75 = this.position, $76 = this.rotation, $77 = $76.w, $78 = $76.x, $79 = $76.y, $80 = $76.z, $81 = $f($78 * 2), $82 = $f($79 * 2), $83 = $f($80 * 2), $84 = $f($78 * $81), $85 = $f($79 * $82), $86 = $f($80 * $83), $87 = $f($78 * $82), $88 = $f($78 * $83), $89 = $f($79 * $83), $90 = $f($77 * $81), $91 = $f($77 * $82), $92 = $f($77 * $83), $93 = this.velocity;
let centre$x = $f($f($75.x + $f($f($f($f(1 - $f($85 + $86)) * $72) + $f($f($87 - $92) * $73)) + $f($f($88 + $91) * $74))) + $f($93.x * dt)), centre$y = $f($f($75.y + $f($f($f($f($87 + $92) * $72) + $f($f(1 - $f($84 + $86)) * $73)) + $f($f($89 - $90) * $74))) + $f($93.y * dt)), centre$z = $f($f($75.z + $f($f($f($f($88 - $91) * $72) + $f($f($89 + $90) * $73)) + $f($f(1 - $f($84 + $85)) * $74))) + $f($93.z * dt));
$94 = this.rotation, $95 = this.angularVelocity, CoreBody_Turned$($94.w, $94.x, $94.y, $94.z, $f($95.x * dt), $f($95.y * dt), $f($95.z * dt)), $96 = $r[0], $97 = $r[1], $98 = $r[2], $99 = $r[3], $100 = this.rotation, $100.w = $96, $100.x = $97, $100.y = $98, $100.z = $99;
if (this.holdHeading) { $101 = this.rotation, this.Held$($101.w, $101.x, $101.y, $101.z), $102 = $r[0], $103 = $r[1], $104 = $r[2], $105 = $r[3], $106 = this.rotation, $106.w = $102, $106.x = $103, $106.y = $104, $106.z = $105;
}$107 = this.rotation, $108 = $107.w, $109 = $107.x, $110 = $107.y, $111 = $107.z, $112 = this.centerOfMass, $113 = $112.x, $114 = $112.y, $115 = $112.z, $116 = $f($109 * 2), $117 = $f($110 * 2), $118 = $f($111 * 2), $119 = $f($109 * $116), $120 = $f($110 * $117), $121 = $f($111 * $118), $122 = $f($109 * $117), $123 = $f($109 * $118), $124 = $f($110 * $118), $125 = $f($108 * $116), $126 = $f($108 * $117), $127 = $f($108 * $118), $128 = this.position, $128.x = $f(centre$x - $f($f($f($f(1 - $f($120 + $121)) * $113) + $f($f($122 - $127) * $114)) + $f($f($123 + $126) * $115))), $128.y = $f(centre$y - $f($f($f($f($122 + $127) * $113) + $f($f(1 - $f($119 + $121)) * $114)) + $f($f($124 - $125) * $115))), $128.z = $f(centre$z - $f($f($f($f($123 - $126) * $113) + $f($f($124 + $125) * $114)) + $f($f(1 - $f($119 + $120)) * $115)));
$129 = this.force, $129.x = 0, $129.y = 0, $129.z = 0;
$130 = this.torque, $130.x = 0, $130.y = 0, $130.z = 0;
}
}
  InverseTransformDirection(world) { this.InverseTransformDirection$(world.x, world.y, world.z); return new Vector3($r[0], $r[1], $r[2]); }
  InverseTransformDirection$(world$x, world$y, world$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { $1 = this.rotation, $2 = $1.w, $3 = (-$1.x), $4 = (-$1.y), $5 = (-$1.z), $6 = $f($3 * 2), $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($3 * $6), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($3 * $7), $13 = $f($3 * $8), $14 = $f($4 * $8), $15 = $f($2 * $6), $16 = $f($2 * $7), $17 = $f($2 * $8), $r[0] = $f($f($f($f(1 - $f($10 + $11)) * world$x) + $f($f($12 - $17) * world$y)) + $f($f($13 + $16) * world$z)), $r[1] = $f($f($f($f($12 + $17) * world$x) + $f($f(1 - $f($9 + $11)) * world$y)) + $f($f($14 - $15) * world$z)), $r[2] = $f($f($f($f($13 - $16) * world$x) + $f($f($14 + $15) * world$y)) + $f($f(1 - $f($9 + $10)) * world$z));
return;
}
}
  InverseTransformPoint(world) { this.InverseTransformPoint$(world.x, world.y, world.z); return new Vector3($r[0], $r[1], $r[2]); }
  InverseTransformPoint$(world$x, world$y, world$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21; { $1 = this.rotation, $2 = $1.w, $3 = (-$1.x), $4 = (-$1.y), $5 = (-$1.z), $6 = this.position, $7 = $f(world$x - $6.x), $8 = $f(world$y - $6.y), $9 = $f(world$z - $6.z), $10 = $f($3 * 2), $11 = $f($4 * 2), $12 = $f($5 * 2), $13 = $f($3 * $10), $14 = $f($4 * $11), $15 = $f($5 * $12), $16 = $f($3 * $11), $17 = $f($3 * $12), $18 = $f($4 * $12), $19 = $f($2 * $10), $20 = $f($2 * $11), $21 = $f($2 * $12), $r[0] = $f($f($f($f(1 - $f($14 + $15)) * $7) + $f($f($16 - $21) * $8)) + $f($f($17 + $20) * $9)), $r[1] = $f($f($f($f($16 + $21) * $7) + $f($f(1 - $f($13 + $15)) * $8)) + $f($f($18 - $19) * $9)), $r[2] = $f($f($f($f($17 - $20) * $7) + $f($f($18 + $19) * $8)) + $f($f(1 - $f($13 + $14)) * $9));
return;
}
}
  get LocalToWorld() { let $1, $2; { return ($1 = this.position, $2 = this.rotation, Matrix4x4_TRS$($1.x, $1.y, $1.z, $2.w, $2.x, $2.y, $2.z, 1, 1, 1));
}
}
  get Mass() { { return this.mass;
}
}
  get Position() { this.Position$(); return new Vector3($r[0], $r[1], $r[2]); }
  Position$() { let $1; { $1 = this.position, $r[0] = $1.x, $r[1] = $1.y, $r[2] = $1.z;
return;
}
}
  TransformDirection(local) { this.TransformDirection$(local.x, local.y, local.z); return new Vector3($r[0], $r[1], $r[2]); }
  TransformDirection$(local$x, local$y, local$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { $1 = this.rotation, $2 = $1.w, $3 = $1.x, $4 = $1.y, $5 = $1.z, $6 = $f($3 * 2), $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($3 * $6), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($3 * $7), $13 = $f($3 * $8), $14 = $f($4 * $8), $15 = $f($2 * $6), $16 = $f($2 * $7), $17 = $f($2 * $8), $r[0] = $f($f($f($f(1 - $f($10 + $11)) * local$x) + $f($f($12 - $17) * local$y)) + $f($f($13 + $16) * local$z)), $r[1] = $f($f($f($f($12 + $17) * local$x) + $f($f(1 - $f($9 + $11)) * local$y)) + $f($f($14 - $15) * local$z)), $r[2] = $f($f($f($f($13 - $16) * local$x) + $f($f($14 + $15) * local$y)) + $f($f(1 - $f($9 + $10)) * local$z));
return;
}
}
  TransformPoint(local) { this.TransformPoint$(local.x, local.y, local.z); return new Vector3($r[0], $r[1], $r[2]); }
  TransformPoint$(local$x, local$y, local$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { $1 = this.position, $2 = this.rotation, $3 = $2.w, $4 = $2.x, $5 = $2.y, $6 = $2.z, $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($6 * 2), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($6 * $9), $13 = $f($4 * $8), $14 = $f($4 * $9), $15 = $f($5 * $9), $16 = $f($3 * $7), $17 = $f($3 * $8), $18 = $f($3 * $9), $r[0] = $f($1.x + $f($f($f($f(1 - $f($11 + $12)) * local$x) + $f($f($13 - $18) * local$y)) + $f($f($14 + $17) * local$z))), $r[1] = $f($1.y + $f($f($f($f($13 + $18) * local$x) + $f($f(1 - $f($10 + $12)) * local$y)) + $f($f($15 - $16) * local$z))), $r[2] = $f($1.z + $f($f($f($f($14 - $17) * local$x) + $f($f($15 + $16) * local$y)) + $f($f(1 - $f($10 + $11)) * local$z)));
return;
}
}
  get Up() { this.Up$(); return new Vector3($r[0], $r[1], $r[2]); }
  Up$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17; { $1 = this.rotation, $2 = $1.w, $3 = $1.x, $4 = $1.y, $5 = $1.z, $6 = $f($3 * 2), $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($3 * $6), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($3 * $7), $13 = $f($3 * $8), $14 = $f($4 * $8), $15 = $f($2 * $6), $16 = $f($2 * $7), $17 = $f($2 * $8), $r[0] = $f($f($f($f(1 - $f($10 + $11)) * 0) + $f($f($12 - $17) * 1)) + $f($f($13 + $16) * 0)), $r[1] = $f($f($f($f($12 + $17) * 0) + $f($f(1 - $f($9 + $11)) * 1)) + $f($f($14 - $15) * 0)), $r[2] = $f($f($f($f($13 - $16) * 0) + $f($f($14 + $15) * 1)) + $f($f(1 - $f($9 + $10)) * 0));
return;
}
}
  get Velocity() { this.Velocity$(); return new Vector3($r[0], $r[1], $r[2]); }
  Velocity$() { let $1; { $1 = this.velocity, $r[0] = $1.x, $r[1] = $1.y, $r[2] = $1.z;
return;
}
}
  get WorldCenterOfMass() { this.WorldCenterOfMass$(); return new Vector3($r[0], $r[1], $r[2]); }
  WorldCenterOfMass$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22; { $1 = this.centerOfMass, $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = this.position, $6 = this.rotation, $7 = $6.w, $8 = $6.x, $9 = $6.y, $10 = $6.z, $11 = $f($8 * 2), $12 = $f($9 * 2), $13 = $f($10 * 2), $14 = $f($8 * $11), $15 = $f($9 * $12), $16 = $f($10 * $13), $17 = $f($8 * $12), $18 = $f($8 * $13), $19 = $f($9 * $13), $20 = $f($7 * $11), $21 = $f($7 * $12), $22 = $f($7 * $13), $r[0] = $f($5.x + $f($f($f($f(1 - $f($15 + $16)) * $2) + $f($f($17 - $22) * $3)) + $f($f($18 + $21) * $4))), $r[1] = $f($5.y + $f($f($f($f($17 + $22) * $2) + $f($f(1 - $f($14 + $16)) * $3)) + $f($f($19 - $20) * $4))), $r[2] = $f($5.z + $f($f($f($f($18 - $21) * $2) + $f($f($19 + $20) * $3)) + $f($f(1 - $f($14 + $15)) * $4)));
return;
}
}
}
class Fin {
  constructor() { this.area = 0; this.aspect = 0; this.forward = 0; this.low = 0; this.slope = 0; this.span = 0; }
  Apply(body, water, seaHeightAt) { return this.Apply$(body, water.x, water.y, water.z, seaHeightAt); }
  Apply$(body, water$x, water$y, water$z, seaHeightAt) { let $1; { if (this.Works$(body, water$x, water$y, water$z)) { ($1 = this.WetShare_IBody_FuncOfVector3Single(body, seaHeightAt), this.Push$(body, water$x, water$y, water$z, $1));
}}
}
  $new() { { }
return this; }
  $new_Single_Single_Single_Single_Single_Single(forward, low, area, slope, aspect, span) { { (this.forward = forward);
(this.low = low);
(this.area = area);
(this.slope = slope);
(this.aspect = aspect);
(this.span = span);
}
return this; }
  Flow(body, water, at) { this.Flow$(body, water.x, water.y, water.z, at.x, at.y, at.z); return new Vector3($r[0], $r[1], $r[2]); }
  Flow$(body, water$x, water$y, water$z, at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { body.GetPointVelocity$(at$x, at$y, at$z), $1 = $r[0], $2 = $r[1], $3 = $r[2], $4 = $f(water$x - $1), $5 = $f(water$y - $2), $6 = $f(water$z - $3), body.InverseTransformDirection$($4, $5, $6), $7 = $r[0], $8 = $r[1], $9 = $r[2];
let flow$x = $7, flow$y = $8, flow$z = $9;
(flow$y = 0);
$r[0] = flow$x, $r[1] = flow$y, $r[2] = flow$z;
return;
}
}
  Foot(body) { this.Foot$(body); return new Vector3($r[0], $r[1], $r[2]); }
  Foot$(body) { let $1, $2, $3; { body.TransformPoint$(0, $f(this.low - $f(this.span * 0.5)), this.forward), $1 = $r[0], $2 = $r[1], $3 = $r[2], $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  Push(body, water, wet) { return this.Push$(body, water.x, water.y, water.z, wet); }
  Push$(body, water$x, water$y, water$z, wet) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { if ((wet <= 0)) { return;
}body.TransformPoint$(0, this.low, this.forward), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
this.Flow$(body, water$x, water$y, water$z, at$x, at$y, at$z), $4 = $r[0], $5 = $r[1], $6 = $r[2];
let flow$x = $4, flow$y = $5, flow$z = $6;
let speed = $f(Math.sqrt($f($f($f(flow$x * flow$x) + $f(flow$y * flow$y)) + $f(flow$z * flow$z))));
let f$x = $f(flow$x / speed), f$y = $f(flow$y / speed), f$z = $f(flow$z / speed);
let alpha = ($7 = Mathf_Clamp_Single_Single_Single((-f$x), (-1), 1), $f(Math.asin($7)));
let q = $f($f($f($f(512.5 * speed) * speed) * this.area) * wet);
let cl = Fin_LiftOf(this.slope, alpha);
$8 = $f(q * cl);
let lift$x = $f(f$z * $8), lift$y = $f(0 * $8), lift$z = $f((-f$x) * $8);
$12 = $f(q * ($9 = this.aspect, $10 = (($9 > 0) ? $f($f(cl * cl) / $f($f(3.1415927410125732 * $9) * 0.800000011920929)) : 0), $11 = $f(Math.sin(alpha)), $f($10 + ((Math.abs(alpha) > 0.3141592741012573) ? $f($f(1.2000000476837158 * $11) * $11) : 0))));
let drag$x = $f(f$x * $12), drag$y = $f(f$y * $12), drag$z = $f(f$z * $12);
(body.TransformDirection$($f(lift$x + drag$x), $f(lift$y + drag$y), $f(lift$z + drag$z)), $13 = $r[0], $14 = $r[1], $15 = $r[2], body.AddForceAtPosition$($13, $14, $15, at$x, at$y, at$z));
}
}
  WetShare_IBody_FuncOfVector3Single(body, seaHeightAt) { let $1, $2, $3; { if (((this.span <= 0) || (seaHeightAt == null))) { return 1;
}return this.WetShare_IBody_Single(body, seaHeightAt((this.Foot$(body), $1 = $r[0], $2 = $r[1], $3 = $r[2], new Vector3($1, $2, $3))));
}
}
  WetShare_IBody_Single(body, seaAtFoot) { let $1, $2, $3, $4, $5, $6; { if ((this.span <= 0)) { return 1;
}this.Foot$(body), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let bottom$x = $1, bottom$y = $2, bottom$z = $3;
body.TransformPoint$(0, $f(this.low + $f(this.span * 0.5)), this.forward), $4 = $r[0], $5 = $r[1], $6 = $r[2];
let top$x = $4, top$y = $5, top$z = $6;
let tall = $f(top$y - bottom$y);
if ((tall <= 0.0010000000474974513)) { return ((seaAtFoot > bottom$y) ? 1 : 0);
}return Mathf_Clamp01($f($f(seaAtFoot - bottom$y) / tall));
}
}
  Works(body, water) { return this.Works$(body, water.x, water.y, water.z); }
  Works$(body, water$x, water$y, water$z) { let $1, $2, $3, $4, $5, $6; { return ((this.area > 0) && ((body.TransformPoint$(0, this.low, this.forward), $1 = $r[0], $2 = $r[1], $3 = $r[2], this.Flow$(body, water$x, water$y, water$z, $1, $2, $3), $4 = $r[0], $5 = $r[1], $6 = $r[2], $f(Math.sqrt($f($f($f($4 * $4) + $f($5 * $5)) + $f($6 * $6))))) >= 0.05000000074505806));
}
}
}
class FinsAtOnce {
  constructor() { this.feet = null; this.fins = null; this.sea = null; }
  Apply(body, water, seaHeightsAt) { return this.Apply$(body, water.x, water.y, water.z, seaHeightsAt); }
  Apply$(body, water$x, water$y, water$z, seaHeightsAt) { let $1, $2, $3, $4, $5; { let n = 0;
for (let f of this.fins) { { if (!f.Works$(body, water$x, water$y, water$z)) { continue;
}f.Foot$(body), $1 = $r[0], $2 = $r[1], $3 = $r[2], $4 = $at(this.feet, n), $4.x = $1, $4.y = $2, $4.z = $3;
(n = (n + 1 | 0));
}
}
if ((n === 0)) { return;
}seaHeightsAt(this.feet, n, this.sea);
(n = 0);
for (let f of this.fins) { { if (!f.Works$(body, water$x, water$y, water$z)) { continue;
}($5 = f.WetShare_IBody_Single(body, $at(this.sea, n)), f.Push$(body, water$x, water$y, water$z, $5));
(n = (n + 1 | 0));
}
}
}
}
  $new(fins) { { (this.fins = fins);
(this.feet = $made(fins.length, () => new Vector3()));
(this.sea = $made(fins.length, () => 0));
}
return this; }
}
class FirstSquall {
  constructor() { this.breeze = 0; this.dock = new Vector2(); this.due = true; this.first = new WeatherHere_FirstBreeze(); this.gustPlace = new Vector2(); this.over = false; this.place = new Vector2(); this.said = $made(18, () => 0); }
  $new(she, dockX, dockZ) { let $1, $2, $3; { $1 = this.dock, $1.x = dockX, $1.y = dockZ;
(this.breeze = she.weather.windStrength);
$2 = she.weather.windToward, $3 = this.first.toward, $3.x = $2.x, $3.y = $2.y;
(this.first.strength = this.breeze);
(this.first.gustStrength = 5);
(this.first.gustLeaves = 0.5);
(this.first.gustStrikes = (this.first.smallGust = NaN));
(this.first.warns = true);
she.boat.Fit(0);
}
return this; }
  Say(she) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25; { let time = she.boat.time;
if ((this.due && Number.isNaN(this.first.smallGust))) { return;
}this.first.Told$(), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let told$gust = $1, told$strength = $2, told$strikes = $3;
let s = (this.due ? ($4 = this.gustPlace, $5 = this.first.toward, SquallSigns_SmallGust$(time, told$gust, told$strength, told$strikes, $4.x, $4.y, $5.x, $5.y)) : ($6 = this.place, WeatherHereNow_SquallOf$(time, this.first.$copy(), $6.x, $6.y)));
let since = (this.due ? (-1000) : (time - this.first.gustStrikes));
$put(this.said, 0, 1);
$put(this.said, 1, $f(since));
$put(this.said, 2, s.at.x);
$put(this.said, 3, s.at.y);
$put(this.said, 4, s.at.z);
$put(this.said, 5, s.at.w);
$put(this.said, 6, s.way.x);
$put(this.said, 7, s.way.y);
$put(this.said, 8, s.way.z);
$put(this.said, 9, s.way.w);
if ((!this.due && (since < 0))) { let off = Mathf_Clamp01($f($f(((-since) - 4)) / 26));
this.first.toward.normalized$(), $7 = $r[0], $8 = $r[1];
let way$x = $7, way$y = $8;
$put(this.said, 2, this.place.x);
$put(this.said, 3, this.place.y);
$put(this.said, 4, $f($f((-since)) * 14));
$put(this.said, 5, ($9 = $at(this.said, 5), $13 = (((since < (-30)) || (since > 0)) ? 0 : ($10 = $f($f((since + 30)) / 5), $11 = Mathf_Clamp01($10), $12 = $f($f($f($f((-2) * $11) * $11) * $11) + $f($f(3 * $11) * $11)), $f($f(1 * $12) + $f(0 * $f(1 - $12))))), (($9 > $13) ? $9 : $13)));
$put(this.said, 6, way$x);
$put(this.said, 7, way$y);
$put(this.said, 8, $f(70 + $f($f(260 - 70) * Mathf_Clamp01(off))));
$put(this.said, 9, $f(56 + $f($f(900 - 56) * Mathf_Clamp01(off))));
}
$put(this.said, 10, (((!this.due && (((!false && (5 >= 4)) && (since >= 0)) && (since < 0.5))) && !(she.boat.step.Sail.set < 0.5)) ? 1 : 0));
$put(this.said, 11, ($14 = $f($f(she.boat.step.MastStrain - 0.550000011920929) / 0.3999999761581421), (($14 < 0) ? 0 : (($14 > 1) ? 1 : $14))));
$put(this.said, 12, (she.boat.step.MastBroken ? 1 : 0));
$put(this.said, 13, (Number.isNaN(this.first.smallGust) ? (-1000) : $f((time - this.first.smallGust))));
$put(this.said, 14, SquallSigns_Light$(time, told$gust, told$strength, told$strikes));
$put(this.said, 15, ($15 = (Number.isNaN(told$strikes) ? (-Infinity) : $f((time - told$strikes))), ((($15 < (-5)) || ($15 > 0.5)) ? 0 : $f($f(($16 = Mathf_Clamp01($f($f($15 + 5) / 2.5)), $17 = Mathf_Clamp01($16), $18 = $f($f($f($f((-2) * $17) * $17) * $17) + $f($f(3 * $17) * $17)), $f($f(1 * $18) + $f(0 * $f(1 - $18)))) * $f(1 - ($19 = Mathf_Clamp01($f($15 / 0.5)), $20 = Mathf_Clamp01($19), $21 = $f($f($f($f((-2) * $20) * $20) * $20) + $f($f(3 * $20) * $20)), $f($f(1 * $21) + $f(0 * $f(1 - $21)))))) * Mathf_Clamp01($f($f(told$strength - 2) / 3))))));
$put(this.said, 16, SquallSigns_RibbonPulled$(time, told$gust, told$strength, told$strikes, ($22 = she.boat.step.Sail.ApparentWind, $23 = $22.x, $24 = $22.y, $25 = $22.z, $f(Math.sqrt($f($f($f($23 * $23) + $f($24 * $24)) + $f($25 * $25)))))));
$put(this.said, 17, SquallSigns_Heard$(time, told$gust, told$strength, told$strikes));
}
}
  Step(she, follows) { let $1, $2, $3, $4, $5, $6, $7, $8; { let sail = she.boat.step.Sail;
if (she.boat.step.MastBroken) { (sail.set = ($1 = sail.set, ((Math.abs($f(0.2199999988079071 - $1)) <= 0.012500000186264515) ? 0.2199999988079071 : $f($1 + $f((($f(0.2199999988079071 - $1) >= 0) ? 1 : (-1)) * 0.012500000186264515)))));
}(she.beats = 0);
if (this.over) { return;
}let body = she.boat.body;
let at$x = body.position.x, at$y = body.position.z;
let going$x = body.velocity.x, going$y = body.velocity.z;
let far = ($2 = this.dock, $3 = $f(at$x - $2.x), $4 = $f(at$y - $2.y), $f(Math.sqrt($f($f($3 * $3) + $f($4 * $4)))));
if (((this.due && (she.leg === 0)) && !she.boat.step.tied)) { if ((Number.isNaN(this.first.smallGust) && (far < 240))) { (this.first.smallGust = (she.boat.time + 5));
$5 = this.gustPlace, $5.x = $f(at$x + $f(going$x * 5)), $5.y = $f(at$y + $f(going$y * 5));
}
if (($6 = $f(far - $f(22 * Mathf_Clamp_Single_Single_Single($f(Math.sqrt($f($f(going$x * going$x) + $f(going$y * going$y)))), 1, 3))), ($6 < 120))) { (this.due = false);
(this.first.gustStrikes = (she.boat.time + 30));
$7 = this.place, $7.x = $f(at$x + $f(going$x * 30)), $7.y = $f(at$y + $f(going$y * 30));
}
}
if (((!this.due && she.boat.step.tied) && (she.boat.time > (this.first.gustStrikes + 30)))) { (this.over = true);
(she.weather.windStrength = this.breeze);
return;
}
let since = (she.boat.time - this.first.gustStrikes);
if ((!this.due && !she.furled)) { (she.beats = ($8 = $f(since), ((($8 < (-20)) || ($8 > (-6))) ? 0 : Mathf_Clamp01($f($f(Math.sin($f($f($8 + 20) * 1.5))) * 1.600000023841858)))));
}if ((((((!follows && (since >= 3)) && (since < 4)) && !(she.boat.step.Sail.set < 0.5)) && !she.boat.step.MastBroken) && !she.boat.step.Sail.SheetParted)) { she.boat.step.BreakMast();
}if ((!this.due || !Number.isNaN(this.first.smallGust))) { (she.weather.windStrength = WeatherHere_BreezeNow(she.boat.time, this.first.$copy(), true));
}}
}
}
class HullWater {
  constructor() { this.Breaking = false; this.Capped = 0; this.CrestVelocity = new Vector3(); this.Force = new Vector3(); this.ForceByKind = $made(7, () => new Vector3()); this.Slam = 0; this.SteadyFlow = new Vector3(); this.Submerged = 0; this.Torque = new Vector3(); this.TorqueByKind = $made(4, () => new Vector3()); this.Volume = 0; this.WaterVelocity = new Vector3(); this.WettedArea = 0; this.afloatFor = NaN; this.breakers = null; this.breaking = null; this.depth = null; this.edgesAt = null; this.edgesBreaking = null; this.flow = null; this.length = 0; this.local = null; this.pieces = []; this.totalArea = 0; this.tris = null; this.tuning = HullWaterParameters_get_Default(); this.wentBefore = null; this.wetBefore = null; this.wetNow = null; this.world = null; }
  Add(a, b, c, da, db, dc, water) { return this.Add$(a.x, a.y, a.z, b.x, b.y, b.z, c.x, c.y, c.z, da, db, dc, water.x, water.y, water.z); }
  Add$(a$x, a$y, a$z, b$x, b$y, b$z, c$x, c$y, c$z, da, db, dc, water$x, water$y, water$z) { let $1, $2, $3, $4, $5; { this.pieces.push(($1 = new HullWater_Piece(), ($2 = $1.a, $2.x = a$x, $2.y = a$y, $2.z = a$z, $2), ($3 = $1.b, $3.x = b$x, $3.y = b$y, $3.z = b$z, $3), ($4 = $1.c, $4.x = c$x, $4.y = c$y, $4.z = c$z, $4), ($1.da = ((da > 0) ? da : 0)), ($1.db = ((db > 0) ? db : 0)), ($1.dc = ((dc > 0) ? dc : 0)), ($5 = $1.water, $5.x = water$x, $5.y = water$y, $5.z = water$z, $5), $1));
}
}
  Afloat(mass) { let $1, $2, $3; { let low = 3.4028234663852886E+38;
let high = (-3.4028234663852886E+38);
for (let v of this.local) { { ($1 = [($2 = v.y, ((low < $2) ? low : $2)), ($3 = v.y, ((high > $3) ? high : $3))], (low = $1[0]), (high = $1[1]));
}}
let under = (-high);
let over = (-low);
{ let i = 0;
for (; (i < 40); (i = (i + 1 | 0))) { let mid = $f($f(under + over) * 0.5);
if ((this.StillBuoyancy(mid) > $f(mass * 9.8100004196167))) { (under = mid);
} else { (over = mid);
}}
}
return $f($f(under + over) * 0.5);
}
}
  Area(first) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { let area = 0;
{ let i = first;
for (; (i < this.pieces.length); (i = (i + 1 | 0))) { let p = $at(this.pieces, i);
(area = $f(area + $f(($1 = p.b, $2 = p.a, $3 = $f($1.x - $2.x), $4 = $f($1.y - $2.y), $5 = $f($1.z - $2.z), $6 = p.c, $7 = p.a, $8 = $f($6.x - $7.x), $9 = $f($6.y - $7.y), $10 = $f($6.z - $7.z), $11 = $f($f($4 * $10) - $f($5 * $9)), $12 = $f($f($5 * $8) - $f($3 * $10)), $13 = $f($f($3 * $9) - $f($4 * $8)), $f(Math.sqrt($f($f($f($11 * $11) + $f($12 * $12)) + $f($13 * $13))))) * 0.5)));
}
}
return area;
}
}
  AskTheSea(body, sea) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16; { let steady; let m = body.LocalToWorld;
{ let i = 0;
for (; (i < this.local.length); (i = (i + 1 | 0))) { $1 = $at(this.local, i), $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = $at(this.world, i), $5.x = $f($f($f($f(m.m00 * $2) + $f(m.m01 * $3)) + $f(m.m02 * $4)) + m.m03), $5.y = $f($f($f($f(m.m10 * $2) + $f(m.m11 * $3)) + $f(m.m12 * $4)) + m.m13), $5.z = $f($f($f($f(m.m20 * $2) + $f(m.m21 * $3)) + $f(m.m22 * $4)) + m.m23);
}}
sea.SampleMany(this.world, this.local.length, this.depth, this.flow);
(($6 = sea, ($6?.$is_ISteadyWater === true && ((steady = $6), true))) ? (body.WorldCenterOfMass$(), $10 = $r[0], $11 = $r[1], $12 = $r[2], steady.SteadyFlow$($10, $11, $12), $13 = $r[0], $14 = $r[1], $15 = $r[2], $7 = $13, $8 = $14, $9 = $15) : ($7 = 0, $8 = 0, $9 = 0)), $16 = this.SteadyFlow, $16.x = $7, $16.y = $8, $16.z = $9;
{ let i = 0;
for (; (i < this.local.length); (i = (i + 1 | 0))) { $put(this.depth, i, $f($at(this.depth, i) - $at(this.world, i).y));
}}
this.Surge(sea);
}
}
  BreakingAt(at) { return this.BreakingAt$(at.x, at.y, at.z); }
  BreakingAt$(at$x, at$y, at$z) { { return ((this.Breaking && (this.breakers != null)) ? this.breakers.BreakingAt$(at$x, at$y, at$z) : 0);
}
}
  BreakingOf(vertex) { { return (((this.breaking != null) && (vertex < this.breaking.length)) ? $at(this.breaking, vertex) : 0);
}
}
  CornerOf(vertex) { this.CornerOf$(vertex); return new Vector3($r[0], $r[1], $r[2]); }
  CornerOf$(vertex) { let $1; { $1 = $at(this.world, vertex), $r[0] = $1.x, $r[1] = $1.y, $r[2] = $1.z;
return;
}
}
  Cross(under, out_) { this.Cross$(under, out_); return new Vector3($r[0], $r[1], $r[2]); }
  Cross$(under, out_) { let $1, $2, $3, $4, $5, $6; { let t = $f($at(this.depth, under) / $f($at(this.depth, under) - $at(this.depth, out_)));
$1 = $at(this.world, under), $2 = $1.x, $3 = $1.y, $4 = $1.z, $5 = $at(this.world, out_), $6 = Mathf_Clamp01(t), $r[0] = $f($2 + $f($f($5.x - $2) * $6)), $r[1] = $f($3 + $f($f($5.y - $3) * $6)), $r[2] = $f($4 + $f($f($5.z - $4) * $6));
return;
}
}
  Cut() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45; { (this.pieces.length = 0);
{ let t = 0;
for (; (t < this.tris.length); (t = (t + 3 | 0))) { let first = this.pieces.length;
let i0 = $at(this.tris, t);
let i1 = $at(this.tris, (t + 1 | 0));
let i2 = $at(this.tris, (t + 2 | 0));
let u0 = ($at(this.depth, i0) > 0);
let u1 = ($at(this.depth, i1) > 0);
let u2 = ($at(this.depth, i2) > 0);
let under = (((u0 ? 1 : 0) + (u1 ? 1 : 0) | 0) + (u2 ? 1 : 0) | 0);
if ((under === 0)) { $put(this.wetNow, (t / 3 | 0), 0);
continue;
}
if ((under === 3)) { ($1 = $at(this.world, i0), $2 = $at(this.world, i1), $3 = $at(this.world, i2), $4 = $at(this.flow, i0), $5 = $at(this.flow, i1), $6 = $at(this.flow, i2), this.Add$($1.x, $1.y, $1.z, $2.x, $2.y, $2.z, $3.x, $3.y, $3.z, $at(this.depth, i0), $at(this.depth, i1), $at(this.depth, i2), $f($f($f($4.x + $5.x) + $6.x) / 3), $f($f($f($4.y + $5.y) + $6.y) / 3), $f($f($f($4.z + $5.z) + $6.z) / 3)));
$put(this.wetNow, (t / 3 | 0), this.Area(first));
continue;
}
let a = i0;
let b = i1;
let c = i2;
if ((under === 1)) { if (u1) { ($7 = [i1, i2, i0], (a = $7[0]), (b = $7[1]), (c = $7[2]));
} else { if (u2) { ($8 = [i2, i0, i1], (a = $8[0]), (b = $8[1]), (c = $8[2]));
}}$9 = $f($at(this.depth, a) / $f($at(this.depth, a) - $at(this.depth, b))), $10 = $at(this.world, a), $11 = $10.x, $12 = $10.y, $13 = $10.z, $14 = $at(this.world, b), $15 = Mathf_Clamp01($9);
let ab$x = $f($11 + $f($f($14.x - $11) * $15)), ab$y = $f($12 + $f($f($14.y - $12) * $15)), ab$z = $f($13 + $f($f($14.z - $13) * $15));
$16 = $f($at(this.depth, a) / $f($at(this.depth, a) - $at(this.depth, c))), $17 = $at(this.world, a), $18 = $17.x, $19 = $17.y, $20 = $17.z, $21 = $at(this.world, c), $22 = Mathf_Clamp01($16);
let ac$x = $f($18 + $f($f($21.x - $18) * $22)), ac$y = $f($19 + $f($f($21.y - $19) * $22)), ac$z = $f($20 + $f($f($21.z - $20) * $22));
($23 = $at(this.world, a), $24 = $at(this.flow, a), this.Add$($23.x, $23.y, $23.z, ab$x, ab$y, ab$z, ac$x, ac$y, ac$z, $at(this.depth, a), 0, 0, $24.x, $24.y, $24.z));
}
 else { if (!u1) { ($25 = [i1, i2, i0], (a = $25[0]), (b = $25[1]), (c = $25[2]));
} else { if (!u2) { ($26 = [i2, i0, i1], (a = $26[0]), (b = $26[1]), (c = $26[2]));
}}$27 = $f($at(this.depth, b) / $f($at(this.depth, b) - $at(this.depth, a))), $28 = $at(this.world, b), $29 = $28.x, $30 = $28.y, $31 = $28.z, $32 = $at(this.world, a), $33 = Mathf_Clamp01($27);
let ab$x = $f($29 + $f($f($32.x - $29) * $33)), ab$y = $f($30 + $f($f($32.y - $30) * $33)), ab$z = $f($31 + $f($f($32.z - $31) * $33));
$34 = $f($at(this.depth, c) / $f($at(this.depth, c) - $at(this.depth, a))), $35 = $at(this.world, c), $36 = $35.x, $37 = $35.y, $38 = $35.z, $39 = $at(this.world, a), $40 = Mathf_Clamp01($34);
let ac$x = $f($36 + $f($f($39.x - $36) * $40)), ac$y = $f($37 + $f($f($39.y - $37) * $40)), ac$z = $f($38 + $f($f($39.z - $38) * $40));
$41 = $at(this.flow, b), $42 = $at(this.flow, c);
let w$x = $f($f($41.x + $42.x) * 0.5), w$y = $f($f($41.y + $42.y) * 0.5), w$z = $f($f($41.z + $42.z) * 0.5);
($43 = $at(this.world, b), $44 = $at(this.world, c), this.Add$(ab$x, ab$y, ab$z, $43.x, $43.y, $43.z, $44.x, $44.y, $44.z, 0, $at(this.depth, b), $at(this.depth, c), w$x, w$y, w$z));
($45 = $at(this.world, c), this.Add$(ab$x, ab$y, ab$z, $45.x, $45.y, $45.z, ac$x, ac$y, ac$z, 0, $at(this.depth, c), 0, w$x, w$y, w$z));
}
$put(this.wetNow, (t / 3 | 0), this.Area(first));
}
}
}
}
  DepthOf(vertex) { { return (((this.depth != null) && (vertex < this.depth.length)) ? $at(this.depth, vertex) : (-1));
}
}
  Friction(speed) { let $1; { let reynolds = ($1 = $f($f(speed * this.length) / 9.999999974752427E-07), (($1 > 1000) ? $1 : 1000));
let lg = $f($f(Math.log10(reynolds)) - 2);
return $f(0.07500000298023224 / $f(lg * lg));
}
}
  Gunwale(corners, into) { let $1, $2, $3, $4; { let ring = 13;
{ let s = 0;
for (; (s <= 18); (s = (s + 1 | 0))) { $1 = $at(corners, Math.imul(s, ring)), $2 = $at(into, Math.imul(s, 2)), $2.x = $1.x, $2.y = $1.y, $2.z = $1.z;
$3 = $at(corners, ((Math.imul(s, ring) + ring | 0) - 1 | 0)), $4 = $at(into, (Math.imul(s, 2) + 1 | 0)), $4.x = $3.x, $4.y = $3.y, $4.z = $3.z;
}
}
}
}
  get GunwaleCount() { { return (((this.local != null) && (this.local.length >= 247)) ? 38 : 0);
}
}
  get Inflow() { { return ((this.breakers != null) ? this.breakers.Inflow : 0.30000001192092896);
}
}
  Load(vertices, triangles, shapeLength) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { (this.local = vertices);
(this.tris = triangles);
(this.world = $made(this.local.length, () => new Vector3()));
(this.depth = $made(this.local.length, () => 0));
(this.flow = $made(this.local.length, () => new Vector3()));
(this.breaking = $made(this.local.length, () => 0));
(this.wetNow = $made((this.tris.length / 3 | 0), () => 0));
(this.wetBefore = $made((this.tris.length / 3 | 0), () => 0));
(this.wentBefore = $made((this.tris.length / 3 | 0), () => new Vector3()));
(this.totalArea = 0);
let volume = 0;
{ let i = 0;
for (; (i < this.tris.length); (i = (i + 3 | 0))) { $1 = $at(this.local, $at(this.tris, i));
let a$x = $1.x, a$y = $1.y, a$z = $1.z;
$2 = $at(this.local, $at(this.tris, (i + 1 | 0)));
let b$x = $2.x, b$y = $2.y, b$z = $2.z;
$3 = $at(this.local, $at(this.tris, (i + 2 | 0)));
let c$x = $3.x, c$y = $3.y, c$z = $3.z;
(this.totalArea = $f(this.totalArea + $f(($4 = $f(b$x - a$x), $5 = $f(b$y - a$y), $6 = $f(b$z - a$z), $7 = $f(c$x - a$x), $8 = $f(c$y - a$y), $9 = $f(c$z - a$z), $10 = $f($f($5 * $9) - $f($6 * $8)), $11 = $f($f($6 * $7) - $f($4 * $9)), $12 = $f($f($4 * $8) - $f($5 * $7)), $f(Math.sqrt($f($f($f($10 * $10) + $f($11 * $11)) + $f($12 * $12))))) * 0.5)));
(volume = $f(volume + $f($f($f($f(a$x * $f($f(b$y * c$z) - $f(b$z * c$y))) + $f(a$y * $f($f(b$z * c$x) - $f(b$x * c$z)))) + $f(a$z * $f($f(b$x * c$y) - $f(b$y * c$x)))) / 6)));
}
}
(this.Volume = volume);
($13 = [shapeLength, NaN], (this.length = $13[0]), (this.afloatFor = $13[1]));
}
}
  get Parameters() { { return this.tuning;
}
}
  set Parameters(value) { { (this.tuning = value.Validated());
}
}
  PressedBack(v, vm, cos, area, starboard) { return this.PressedBack$(v.x, v.y, v.z, vm, cos, area, starboard.x, starboard.y, starboard.z); }
  PressedBack$(v$x, v$y, v$z, vm, cos, area, starboard$x, starboard$y, starboard$z) { { let r = $f(vm / this.tuning.referenceSpeed);
let slide = this.tuning.slips;
if ((this.tuning.slipsAcross >= 0)) { let across = $f($f($f($f(v$x * starboard$x) + $f(v$y * starboard$y)) + $f(v$z * starboard$z)) / vm);
(slide = $f(this.tuning.slips + $f($f($f(this.tuning.slipsAcross - this.tuning.slips) * across) * across)));
}
return ((cos > 0) ? $f($f($f((-$f($f(this.tuning.pressureLinear * r) + $f($f(this.tuning.pressureQuadratic * r) * r))) * slide) * area) * $f(Math.pow(cos, this.tuning.pressureFalloff))) : $f($f($f($f($f(this.tuning.suctionLinear * r) + $f($f(this.tuning.suctionQuadratic * r) * r)) * slide) * area) * $f(Math.pow((-cos), this.tuning.suctionFalloff))));
}
}
  Push(body, p, n, area, now, forceSum, torqueSum) { return this.Push$(body, p, n.x, n.y, n.z, area, now, forceSum, torqueSum); }
  Push$(body, p, n$x, n$y, n$z, area, now, forceSum, torqueSum) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48; { $1 = p.a, $2 = p.b, $3 = p.c;
let at$x = $f($f($f($1.x + $2.x) + $3.x) / 3), at$y = $f($f($f($1.y + $2.y) + $3.y) / 3), at$z = $f($f($f($1.z + $2.z) + $3.z) / 3);
$4 = $f($f((-10055.25) * $f($f($f(p.da + p.db) + p.dc) / 3)) * area);
let held$x = $f(n$x * $4), held$y = $f(n$y * $4), held$z = $f(n$z * $4);
let deep = $f($f(p.da + p.db) + p.dc);
((deep > 9.999999974752427E-07) ? ($8 = p.a, $9 = p.da, $10 = p.b, $11 = p.db, $12 = p.c, $13 = p.dc, $14 = p.a, $15 = p.b, $16 = p.c, $17 = $f(4 * deep), $5 = $f($f($f($f($f($8.x * $9) + $f($10.x * $11)) + $f($12.x * $13)) + $f($f($f($14.x + $15.x) + $16.x) * deep)) / $17), $6 = $f($f($f($f($f($8.y * $9) + $f($10.y * $11)) + $f($12.y * $13)) + $f($f($f($14.y + $15.y) + $16.y) * deep)) / $17), $7 = $f($f($f($f($f($8.z * $9) + $f($10.z * $11)) + $f($12.z * $13)) + $f($f($f($14.z + $15.z) + $16.z) * deep)) / $17)) : ($5 = at$x, $6 = at$y, $7 = at$z));
let pressed$x = $5, pressed$y = $6, pressed$z = $7;
$18 = now.centre, $19 = $f(pressed$x - $18.x), $20 = $f(pressed$y - $18.y), $21 = $f(pressed$z - $18.z);
let heldTurn$x = $f($f($20 * held$z) - $f($21 * held$y)), heldTurn$y = $f($f($21 * held$x) - $f($19 * held$z)), heldTurn$z = $f($f($19 * held$y) - $f($20 * held$x));
$22 = $at(this.TorqueByKind, 0), $23 = $at(this.TorqueByKind, 0), $23.x = $f($22.x + heldTurn$x), $23.y = $f($22.y + heldTurn$y), $23.z = $f($22.z + heldTurn$z);
$24 = $at(this.ForceByKind, 0), $25 = $at(this.ForceByKind, 0), $25.x = $f($24.x + held$x), $25.y = $f($24.y + held$y), $25.z = $f($24.z + held$z);
body.AddForceAtPosition$(held$x, held$y, held$z, pressed$x, pressed$y, pressed$z);
body.GetPointVelocity$(at$x, at$y, at$z), $26 = $r[0], $27 = $r[1], $28 = $r[2];
let pointVelocity$x = $26, pointVelocity$y = $27, pointVelocity$z = $28;
$29 = now.centre;
let arm$x = $f(at$x - $29.x), arm$y = $f(at$y - $29.y), arm$z = $f(at$z - $29.z);
$30 = p.water;
let v$x = $f(pointVelocity$x - $30.x), v$y = $f(pointVelocity$y - $30.y), v$z = $f(pointVelocity$z - $30.z);
let swirled$x = 0, swirled$y = 0, swirled$z = 0;
let rubbed$x = 0, rubbed$y = 0, rubbed$z = 0;
let pressedBack$x = 0, pressedBack$y = 0, pressedBack$z = 0;
if ((this.tuning.eddy > 0)) { let vr = ($31 = now.velocity, $f($f($f($f(pointVelocity$x - $31.x) * n$x) + $f($f(pointVelocity$y - $31.y) * n$y)) + $f($f(pointVelocity$z - $31.z) * n$z)));
$32 = $f($f($f($f((-1025) * this.tuning.eddy) * area) * Math.abs(vr)) * vr), swirled$x = $f(n$x * $32), swirled$y = $f(n$y * $32), swirled$z = $f(n$z * $32);
$33 = $at(this.TorqueByKind, 2), $34 = $at(this.TorqueByKind, 2), $34.x = $f($33.x + $f($f(arm$y * swirled$z) - $f(arm$z * swirled$y))), $34.y = $f($33.y + $f($f(arm$z * swirled$x) - $f(arm$x * swirled$z))), $34.z = $f($33.z + $f($f(arm$x * swirled$y) - $f(arm$y * swirled$x)));
}
let vm = $f(Math.sqrt($f($f($f(v$x * v$x) + $f(v$y * v$y)) + $f(v$z * v$z))));
let cos = 0;
if ((vm > 9.999999747378752E-05)) { $35 = $f($f($f(v$x * n$x) + $f(v$y * n$y)) + $f(v$z * n$z));
let vt$x = $f(v$x - $f(n$x * $35)), vt$y = $f(v$y - $f(n$y * $35)), vt$z = $f(v$z - $f(n$z * $35));
$36 = $f($f($f((-512.5) * now.friction) * area) * $f(Math.sqrt($f($f($f(vt$x * vt$x) + $f(vt$y * vt$y)) + $f(vt$z * vt$z))))), rubbed$x = $f(vt$x * $36), rubbed$y = $f(vt$y * $36), rubbed$z = $f(vt$z * $36);
$37 = $at(this.TorqueByKind, 1), $38 = $at(this.TorqueByKind, 1), $38.x = $f($37.x + $f($f(arm$y * rubbed$z) - $f(arm$z * rubbed$y))), $38.y = $f($37.y + $f($f(arm$z * rubbed$x) - $f(arm$x * rubbed$z))), $38.z = $f($37.z + $f($f(arm$x * rubbed$y) - $f(arm$y * rubbed$x)));
(cos = $f($f($f($f(v$x / vm) * n$x) + $f($f(v$y / vm) * n$y)) + $f($f(v$z / vm) * n$z)));
$40 = ($39 = now.starboard, this.PressedBack$(v$x, v$y, v$z, vm, cos, area, $39.x, $39.y, $39.z)), pressedBack$x = $f(n$x * $40), pressedBack$y = $f(n$y * $40), pressedBack$z = $f(n$z * $40);
$41 = $at(this.TorqueByKind, ((cos > 0) ? 2 : 3)), $42 = $at(this.TorqueByKind, ((cos > 0) ? 2 : 3)), $42.x = $f($41.x + $f($f(arm$y * pressedBack$z) - $f(arm$z * pressedBack$y))), $42.y = $f($41.y + $f($f(arm$z * pressedBack$x) - $f(arm$x * pressedBack$z))), $42.z = $f($41.z + $f($f(arm$x * pressedBack$y) - $f(arm$y * pressedBack$x)));
}
let force$x = $f($f($f(0 + swirled$x) + rubbed$x) + pressedBack$x), force$y = $f($f($f(0 + swirled$y) + rubbed$y) + pressedBack$y), force$z = $f($f($f(0 + swirled$z) + rubbed$z) + pressedBack$z);
let stops = ((now.wetAll > 0) ? $f($f($f($f(now.mass * area) / now.wetAll) * vm) / now.dt) : 0);
let kept = 1;
if (($f($f($f(force$x * force$x) + $f(force$y * force$y)) + $f(force$z * force$z)) > $f(stops * stops))) { (kept = $f(stops / $f(Math.sqrt($f($f($f(force$x * force$x) + $f(force$y * force$y)) + $f(force$z * force$z))))));
force$x = $f(force$x * kept), force$y = $f(force$y * kept), force$z = $f(force$z * kept);
(this.Capped = (this.Capped + 1 | 0));
}
$43 = $at(this.ForceByKind, 4), $44 = $at(this.ForceByKind, 4), $44.x = $f($43.x + $f(swirled$x * kept)), $44.y = $f($43.y + $f(swirled$y * kept)), $44.z = $f($43.z + $f(swirled$z * kept));
$45 = $at(this.ForceByKind, 1), $46 = $at(this.ForceByKind, 1), $46.x = $f($45.x + $f(rubbed$x * kept)), $46.y = $f($45.y + $f(rubbed$y * kept)), $46.z = $f($45.z + $f(rubbed$z * kept));
$47 = $at(this.ForceByKind, ((cos > 0) ? 2 : 3)), $48 = $at(this.ForceByKind, ((cos > 0) ? 2 : 3)), $48.x = $f($47.x + $f(pressedBack$x * kept)), $48.y = $f($47.y + $f(pressedBack$y * kept)), $48.z = $f($47.z + $f(pressedBack$z * kept));
body.AddForceAtPosition$(force$x, force$y, force$z, at$x, at$y, at$z);
forceSum.$set(new Vector3($f(forceSum.x + $f(held$x + force$x)), $f(forceSum.y + $f(held$y + force$y)), $f(forceSum.z + $f(held$z + force$z))));
torqueSum.$set(new Vector3($f(torqueSum.x + $f(heldTurn$x + $f($f(arm$y * force$z) - $f(arm$z * force$y)))), $f(torqueSum.y + $f(heldTurn$y + $f($f(arm$z * force$x) - $f(arm$x * force$z)))), $f(torqueSum.z + $f(heldTurn$z + $f($f(arm$x * force$y) - $f(arm$y * force$x))))));
}
}
  get Reach() { { return ((this.breakers != null) ? this.breakers.Reach : 0.4000000059604645);
}
}
  Slamming(body, centre, dt) { this.Slamming$(body, centre.x, centre.y, centre.z, dt); return new Vector3($r[0], $r[1], $r[2]); }
  Slamming$(body, centre$x, centre$y, centre$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32; { let mass = ((this.tuning.dragMass > 0) ? this.tuning.dragMass : body.Mass);
let sum$x = 0, sum$y = 0, sum$z = 0;
{ let t = 0;
for (; (t < this.wetNow.length); (t = (t + 1 | 0))) { let wet = $at(this.wetNow, t);
let before = $at(this.wetBefore, t);
if ((wet === 0)) { $put(this.wetBefore, t, 0);
$1 = $at(this.wentBefore, t), $1.x = 0, $1.y = 0, $1.z = 0;
continue;
}
let i0 = $at(this.tris, Math.imul(t, 3));
let i1 = $at(this.tris, (Math.imul(t, 3) + 1 | 0));
let i2 = $at(this.tris, (Math.imul(t, 3) + 2 | 0));
$2 = $at(this.world, i0), $3 = $at(this.world, i1), $4 = $at(this.world, i2);
let at$x = $f($f($f($2.x + $3.x) + $4.x) / 3), at$y = $f($f($f($2.y + $3.y) + $4.y) / 3), at$z = $f($f($f($2.z + $3.z) + $4.z) / 3);
body.GetPointVelocity$(at$x, at$y, at$z), $5 = $r[0], $6 = $r[1], $7 = $r[2], $8 = $at(this.flow, i0), $9 = $at(this.flow, i1), $10 = $at(this.flow, i2), $11 = $f($f($f($8.x + $9.x) + $10.x) / 3), $12 = $f($f($f($8.y + $9.y) + $10.y) / 3), $13 = $f($f($f($8.z + $9.z) + $10.z) / 3);
let v$x = $f($5 - $11), v$y = $f($6 - $12), v$z = $f($7 - $13);
$14 = $at(this.wentBefore, t);
let went$x = $14.x, went$y = $14.y, went$z = $14.z;
$put(this.wetBefore, t, wet);
$15 = $at(this.wentBefore, t), $15.x = v$x, $15.y = v$y, $15.z = v$z;
if ((wet <= 9.999999747378752E-06)) { continue;
}$16 = $at(this.world, i1), $17 = $at(this.world, i0), $18 = $f($16.x - $17.x), $19 = $f($16.y - $17.y), $20 = $f($16.z - $17.z), $21 = $at(this.world, i2), $22 = $at(this.world, i0), $23 = $f($21.x - $22.x), $24 = $f($21.y - $22.y), $25 = $f($21.z - $22.z);
let n$x = $f($f($19 * $25) - $f($20 * $24)), n$y = $f($f($20 * $23) - $f($18 * $25)), n$z = $f($f($18 * $24) - $f($19 * $23));
let whole = $f($f(Math.sqrt($f($f($f(n$x * n$x) + $f(n$y * n$y)) + $f(n$z * n$z)))) * 0.5);
if ((whole < 9.999999974752427E-07)) { continue;
}$26 = $f(whole * 2), n$x = $f(n$x / $26), n$y = $f(n$y / $26), n$z = $f(n$z / $26);
let vm = $f(Math.sqrt($f($f($f(v$x * v$x) + $f(v$y * v$y)) + $f(v$z * v$z))));
let cos = ((vm > 0.0010000000474974513) ? $f($f($f($f(v$x / vm) * n$x) + $f($f(v$y / vm) * n$y)) + $f($f(v$z / vm) * n$z)) : 0);
if ((cos <= 0)) { continue;
}let growing = $f($f($f(wet * vm) - $f(before * $f(Math.sqrt($f($f($f(went$x * went$x) + $f(went$y * went$y)) + $f(went$z * went$z)))))) / $f(whole * dt));
if ((growing <= 0)) { continue;
}let share = ($27 = Mathf_Clamp01($f(growing / this.tuning.slamAt)), $28 = this.tuning.slamPower, $f(Math.pow($27, $28)));
$29 = $f($f($f($f($f(share * cos) * mass) * vm) * $f($f(2 * wet) / this.totalArea)) / dt);
let force$x = $f((-n$x) * $29), force$y = $f((-n$y) * $29), force$z = $f((-n$z) * $29);
body.AddForceAtPosition$(force$x, force$y, force$z, at$x, at$y, at$z);
sum$x = $f(sum$x + force$x), sum$y = $f(sum$y + force$y), sum$z = $f(sum$z + force$z);
}
}
let most = $f($f(mass * 9.8100004196167) * this.tuning.slamMost);
if (($f(Math.sqrt($f($f($f(sum$x * sum$x) + $f(sum$y * sum$y)) + $f(sum$z * sum$z)))) > most)) { ($30 = $f($f(most / $f(Math.sqrt($f($f($f(sum$x * sum$x) + $f(sum$y * sum$y)) + $f(sum$z * sum$z))))) - 1), body.AddForce$($f(sum$x * $30), $f(sum$y * $30), $f(sum$z * $30)));
$31 = $f(most / $f(Math.sqrt($f($f($f(sum$x * sum$x) + $f(sum$y * sum$y)) + $f(sum$z * sum$z))))), sum$x = $f(sum$x * $31), sum$y = $f(sum$y * $31), sum$z = $f(sum$z * $31);
}
(this.Slam = $f(Math.sqrt($f($f($f(sum$x * sum$x) + $f(sum$y * sum$y)) + $f(sum$z * sum$z)))));
$32 = $at(this.ForceByKind, 5), $32.x = sum$x, $32.y = sum$y, $32.z = sum$z;
$r[0] = sum$x, $r[1] = sum$y, $r[2] = sum$z;
return;
}
}
  get Square() { { return ((this.breakers != null) ? this.breakers.Square : 1);
}
}
  Step(body, sea, ownBody, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47; { (this.Capped = 0);
this.AskTheSea(body, sea);
this.Cut();
let now = ($1 = new HullWater_Moment(), (body.WorldCenterOfMass$(), $2 = $r[0], $3 = $r[1], $4 = $r[2], $5 = $1.centre, $5.x = $2, $5.y = $3, $5.z = $4, $5), (body.Velocity$(), $6 = $r[0], $7 = $r[1], $8 = $r[2], $9 = $1.velocity, $9.x = $6, $9.y = $7, $9.z = $8, $9), (body.TransformDirection$(1, 0, 0), $10 = $r[0], $11 = $r[1], $12 = $r[2], $13 = $1.starboard, $13.x = $10, $13.y = $11, $13.z = $12, $13), ($1.friction = ($17 = (body.Velocity$(), $14 = $r[0], $15 = $r[1], $16 = $r[2], $f(Math.sqrt($f($f($f($14 * $14) + $f($15 * $15)) + $f($16 * $16))))), $19 = ($18 = $f($f($17 * this.length) / 9.999999974752427E-07), (($18 > 1000) ? $18 : 1000)), $20 = $f($f(Math.log10($19)) - 2), $f(0.07500000298023224 / $f($20 * $20)))), ($1.wetAll = this.Area(0)), ($1.mass = body.Mass), ($1.dt = dt), $1);
{ let k = 0;
for (; (k < this.TorqueByKind.length); (k = (k + 1 | 0))) { $21 = $at(this.TorqueByKind, k), $21.x = 0, $21.y = 0, $21.z = 0;
}}
{ let k = 0;
for (; (k < this.ForceByKind.length); (k = (k + 1 | 0))) { $22 = $at(this.ForceByKind, k), $22.x = 0, $22.y = 0, $22.z = 0;
}}
let forceSum = new Vector3(0, 0, 0);
let torqueSum = new Vector3(0, 0, 0);
let waterSum$x = 0, waterSum$y = 0, waterSum$z = 0;
let wet = 0;
for (let p of this.pieces) { { $23 = p.b, $24 = p.a, $25 = $f($23.x - $24.x), $26 = $f($23.y - $24.y), $27 = $f($23.z - $24.z), $28 = p.c, $29 = p.a, $30 = $f($28.x - $29.x), $31 = $f($28.y - $29.y), $32 = $f($28.z - $29.z);
let n$x = $f($f($26 * $32) - $f($27 * $31)), n$y = $f($f($27 * $30) - $f($25 * $32)), n$z = $f($f($25 * $31) - $f($26 * $30));
let area = $f($f(Math.sqrt($f($f($f(n$x * n$x) + $f(n$y * n$y)) + $f(n$z * n$z)))) * 0.5);
if ((area < 9.999999974752427E-07)) { continue;
}$33 = $f(area * 2), n$x = $f(n$x / $33), n$y = $f(n$y / $33), n$z = $f(n$z / $33);
(wet = $f(wet + area));
$34 = p.water, waterSum$x = $f(waterSum$x + $f($34.x * area)), waterSum$y = $f(waterSum$y + $f($34.y * area)), waterSum$z = $f(waterSum$z + $f($34.z * area));
this.Push(body, p, new Vector3(n$x, n$y, n$z), area, now, forceSum, torqueSum);
}
}
($35 = forceSum.x, $36 = forceSum.y, $37 = forceSum.z, $38 = now.centre, this.Slamming$(body, $38.x, $38.y, $38.z, dt), $39 = $r[0], $40 = $r[1], $41 = $r[2], forceSum.$set(new Vector3($f($35 + $39), $f($36 + $40), $f($37 + $41))));
this.WaveDrag(body, ownBody, dt);
$42 = this.Force, $42.x = forceSum.x, $42.y = forceSum.y, $42.z = forceSum.z;
$43 = this.Torque, $43.x = torqueSum.x, $43.y = torqueSum.y, $43.z = torqueSum.z;
(this.WettedArea = wet);
(this.Submerged = ((this.totalArea > 0) ? $f(wet / this.totalArea) : 0));
((wet > 0) ? ($44 = $f(waterSum$x / wet), $45 = $f(waterSum$y / wet), $46 = $f(waterSum$z / wet)) : ($44 = 0, $45 = 0, $46 = 0)), $47 = this.WaterVelocity, $47.x = $44, $47.y = $45, $47.z = $46;
}
}
  StillBuoyancy(height) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { { let i = 0;
for (; (i < this.local.length); (i = (i + 1 | 0))) { $1 = $at(this.local, i), $2 = $at(this.world, i), $2.x = $f($1.x + $f(0 * height)), $2.y = $f($1.y + $f(1 * height)), $2.z = $f($1.z + $f(0 * height));
$put(this.depth, i, (-$at(this.world, i).y));
$3 = $at(this.flow, i), $3.x = 0, $3.y = 0, $3.z = 0;
}
}
this.Cut();
let lift = 0;
for (let p of this.pieces) { { $4 = p.b, $5 = p.a, $6 = $f($4.x - $5.x), $7 = $f($4.y - $5.y), $8 = $f($4.z - $5.z), $9 = p.c, $10 = p.a, $11 = $f($9.x - $10.x), $12 = $f($9.y - $10.y), $13 = $f($9.z - $10.z);
let n$x = $f($f($7 * $13) - $f($8 * $12)), n$y = $f($f($8 * $11) - $f($6 * $13)), n$z = $f($f($6 * $12) - $f($7 * $11));
let area = $f($f(Math.sqrt($f($f($f(n$x * n$x) + $f(n$y * n$y)) + $f(n$z * n$z)))) * 0.5);
if ((area < 9.999999974752427E-07)) { continue;
}(lift = $f(lift - $f($f($f($f(10055.25 * $f($f(p.da + p.db) + p.dc)) / 3) * n$y) * 0.5)));
}
}
(this.pieces.length = 0);
return lift;
}
}
  Surge(sea) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21; { (this.breakers = ($1 = sea, $1?.$is_IBreakingWater === true ? $1 : null));
let ring = 13;
let stations = 18;
(this.Breaking = (((this.breakers != null) && this.breakers.Breaks) && (this.local.length >= Math.imul((stations + 1 | 0), ring))));
if (!this.Breaking) { $2 = this.CrestVelocity, $2.x = 0, $2.y = 0, $2.z = 0;
return;
}
this.breakers.CrestVelocity$(), $3 = $r[0], $4 = $r[1], $5 = $r[2], $6 = this.CrestVelocity, $6.x = $3, $6.y = $4, $6.z = $5;
let edges = (((this.local != null) && (this.local.length >= 247)) ? 38 : 0);
if (((this.edgesAt == null) || (this.edgesAt.length !== edges))) { (this.edgesAt = $made(edges, () => new Vector3()));
(this.edgesBreaking = $made(edges, () => 0));
}
this.Gunwale(this.world, this.edgesAt);
this.breakers.BreakingMany(this.edgesAt, edges, this.edgesBreaking);
{ let s = 0;
for (; (s <= stations); (s = (s + 1 | 0))) { let port = Math.imul(s, ring);
let starboard = ((port + ring | 0) - 1 | 0);
let bp = $at(this.edgesBreaking, Math.imul(s, 2));
let bs = $at(this.edgesBreaking, (Math.imul(s, 2) + 1 | 0));
$put(this.breaking, port, bp);
$put(this.breaking, starboard, bs);
if (((bp <= 0) && (bs <= 0))) { continue;
}{ let j = 0;
for (; (j < ring); (j = (j + 1 | 0))) { let i = (port + j | 0);
if (($at(this.depth, i) <= 0)) { continue;
}let b = ((j < 6) ? bp : ((j > 6) ? bs : ((bp > bs) ? bp : bs)));
$7 = $at(this.flow, i), $8 = $7.x, $9 = $7.y, $10 = $7.z, $11 = this.CrestVelocity, $12 = $11.x, $13 = $11.y, $14 = $11.z, $17 = ($15 = $at(this.depth, i), $16 = this.breakers.Surge, $f($f($16 * b) * $f(Math.exp($f((-(($15 > 0) ? $15 : 0)) / 0.4000000059604645))))), $18 = $f($12 * $17), $19 = $f($13 * $17), $20 = $f($14 * $17), $21 = $at(this.flow, i), $21.x = $f($8 + $18), $21.y = $f($9 + $19), $21.z = $f($10 + $20);
}
}
}
}
}
}
  WaveDrag(body, ownBody, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23; { if (((this.tuning.waterlineLength <= 0) || (this.Submerged <= 0))) { return;
}body.Forward$(), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let fwd$x = $1, fwd$y = $2, fwd$z = $3;
body.Velocity$(), $4 = $r[0], $5 = $r[1], $6 = $r[2], $7 = this.WaterVelocity, $8 = $7.x, $9 = $7.y, $10 = $7.z;
let v$x = $f($4 - $8), v$y = $f($5 - $9), v$z = $f($6 - $10);
let along = $f($f($f(v$x * fwd$x) + $f(v$y * fwd$y)) + $f(v$z * fwd$z));
let fn = $f($f(Math.abs(along) / 2) / $f(Math.sqrt($f(9.8100004196167 * this.tuning.waterlineLength))));
let x = $f(fn / 0.4000000059604645);
let share = $f($f($f($f($f(this.tuning.waveDragAtHullSpeed * x) * x) * x) * x) * ((x > 1) ? x : 1));
if ((this.tuning.planingDrag > 0)) { (share = ($11 = this.tuning.planingDrag, ((share < $11) ? share : $11)));
}if ((this.tuning.speedWall > 0)) { (share = $f(share + $f(this.tuning.speedWall * $f(Math.pow(x, 24)))));
}let drag = ($12 = $f($f(((this.tuning.dragMass > 0) ? this.tuning.dragMass : body.Mass) * 9.8100004196167) * share), $13 = $f($f(body.Mass * Math.abs(along)) / dt), (($12 < $13) ? $12 : $13));
$14 = $f((-((along >= 0) ? 1 : (-1))) * drag), $15 = $at(this.ForceByKind, 6), $15.x = $f(fwd$x * $14), $15.y = $f(fwd$y * $14), $15.z = $f(fwd$z * $14);
if (ownBody) { ($16 = $f((-((along >= 0) ? 1 : (-1))) * drag), body.AddForce$($f(fwd$x * $16), $f(fwd$y * $16), $f(fwd$z * $16)));
} else { ($17 = $f((-((along >= 0) ? 1 : (-1))) * drag), $18 = $f(fwd$x * $17), $19 = $f(fwd$y * $17), $20 = $f(fwd$z * $17), body.Position$(), $21 = $r[0], $22 = $r[1], $23 = $r[2], body.AddForceAtPosition$($18, $19, $20, $21, $22, $23));
}}
}
  get dragMass() { { return this.tuning.dragMass;
}
}
  set dragMass(value) { { let t = this.tuning.$copy();
(t.dragMass = value);
(this.Parameters = t.$copy());
}
}
  get planingDrag() { { return this.tuning.planingDrag;
}
}
  set planingDrag(value) { { let t = this.tuning.$copy();
(t.planingDrag = value);
(this.Parameters = t.$copy());
}
}
  get slips() { { return this.tuning.slips;
}
}
  set slips(value) { { let t = this.tuning.$copy();
(t.slips = value);
(this.Parameters = t.$copy());
}
}
  get slipsAcross() { { return this.tuning.slipsAcross;
}
}
  set slipsAcross(value) { { let t = this.tuning.$copy();
(t.slipsAcross = value);
(this.Parameters = t.$copy());
}
}
  get speedWall() { { return this.tuning.speedWall;
}
}
  set speedWall(value) { { let t = this.tuning.$copy();
(t.speedWall = value);
(this.Parameters = t.$copy());
}
}
  get waterlineLength() { { return this.tuning.waterlineLength;
}
}
  set waterlineLength(value) { { let t = this.tuning.$copy();
(t.waterlineLength = value);
(this.Parameters = t.$copy());
}
}
}
class HullWater_Moment {
  constructor() { this.centre = new Vector3(); this.dt = 0; this.friction = 0; this.mass = 0; this.starboard = new Vector3(); this.velocity = new Vector3(); this.wetAll = 0; }
  $copy() { const o = new HullWater_Moment(); o.centre = $copy(this.centre); o.dt = this.dt; o.friction = this.friction; o.mass = this.mass; o.starboard = $copy(this.starboard); o.velocity = $copy(this.velocity); o.wetAll = this.wetAll; return o; }
  $set(o) { this.centre = $copy(o.centre); this.dt = o.dt; this.friction = o.friction; this.mass = o.mass; this.starboard = $copy(o.starboard); this.velocity = $copy(o.velocity); this.wetAll = o.wetAll; }
}
class HullWater_Piece {
  constructor() { this.a = new Vector3(); this.b = new Vector3(); this.c = new Vector3(); this.da = 0; this.db = 0; this.dc = 0; this.water = new Vector3(); }
  $copy() { const o = new HullWater_Piece(); o.a = $copy(this.a); o.b = $copy(this.b); o.c = $copy(this.c); o.da = this.da; o.db = this.db; o.dc = this.dc; o.water = $copy(this.water); return o; }
  $set(o) { this.a = $copy(o.a); this.b = $copy(o.b); this.c = $copy(o.c); this.da = o.da; this.db = o.db; this.dc = o.dc; this.water = $copy(o.water); }
}
class HullWaterParameters {
  constructor() { this.dragMass = 0; this.eddy = 0; this.planingDrag = 0; this.pressureFalloff = 0; this.pressureLinear = 0; this.pressureQuadratic = 0; this.referenceSpeed = 0; this.slamAt = 0; this.slamMost = 0; this.slamPower = 0; this.slips = 0; this.slipsAcross = 0; this.speedWall = 0; this.suctionFalloff = 0; this.suctionLinear = 0; this.suctionQuadratic = 0; this.waterlineLength = 0; this.waveDragAtHullSpeed = 0; }
  $copy() { const o = new HullWaterParameters(); o.dragMass = this.dragMass; o.eddy = this.eddy; o.planingDrag = this.planingDrag; o.pressureFalloff = this.pressureFalloff; o.pressureLinear = this.pressureLinear; o.pressureQuadratic = this.pressureQuadratic; o.referenceSpeed = this.referenceSpeed; o.slamAt = this.slamAt; o.slamMost = this.slamMost; o.slamPower = this.slamPower; o.slips = this.slips; o.slipsAcross = this.slipsAcross; o.speedWall = this.speedWall; o.suctionFalloff = this.suctionFalloff; o.suctionLinear = this.suctionLinear; o.suctionQuadratic = this.suctionQuadratic; o.waterlineLength = this.waterlineLength; o.waveDragAtHullSpeed = this.waveDragAtHullSpeed; return o; }
  $set(o) { this.dragMass = o.dragMass; this.eddy = o.eddy; this.planingDrag = o.planingDrag; this.pressureFalloff = o.pressureFalloff; this.pressureLinear = o.pressureLinear; this.pressureQuadratic = o.pressureQuadratic; this.referenceSpeed = o.referenceSpeed; this.slamAt = o.slamAt; this.slamMost = o.slamMost; this.slamPower = o.slamPower; this.slips = o.slips; this.slipsAcross = o.slipsAcross; this.speedWall = o.speedWall; this.suctionFalloff = o.suctionFalloff; this.suctionLinear = o.suctionLinear; this.suctionQuadratic = o.suctionQuadratic; this.waterlineLength = o.waterlineLength; this.waveDragAtHullSpeed = o.waveDragAtHullSpeed; }
  Fault() { { return (HullWaterParameters_NotAtLeastNothing("slips", this.slips) ?? (HullWaterParameters_NotANumber("slipsAcross", this.slipsAcross) ?? (HullWaterParameters_NotAtLeastNothing("pressureLinear", this.pressureLinear) ?? (HullWaterParameters_NotAtLeastNothing("pressureQuadratic", this.pressureQuadratic) ?? (HullWaterParameters_NotOverNothing("pressureFalloff", this.pressureFalloff) ?? (HullWaterParameters_NotAtLeastNothing("suctionLinear", this.suctionLinear) ?? (HullWaterParameters_NotAtLeastNothing("suctionQuadratic", this.suctionQuadratic) ?? (HullWaterParameters_NotOverNothing("suctionFalloff", this.suctionFalloff) ?? (HullWaterParameters_NotAtLeastNothing("eddy", this.eddy) ?? (HullWaterParameters_NotOverNothing("slamAt", this.slamAt) ?? (HullWaterParameters_NotOverNothing("slamPower", this.slamPower) ?? (HullWaterParameters_NotAtLeastNothing("slamMost", this.slamMost) ?? (HullWaterParameters_NotAtLeastNothing("waterlineLength", this.waterlineLength) ?? (HullWaterParameters_NotAtLeastNothing("waveDragAtHullSpeed", this.waveDragAtHullSpeed) ?? (HullWaterParameters_NotOverNothing("referenceSpeed", this.referenceSpeed) ?? (HullWaterParameters_NotAtLeastNothing("dragMass", this.dragMass) ?? (HullWaterParameters_NotAtLeastNothing("planingDrag", this.planingDrag) ?? HullWaterParameters_NotAtLeastNothing("speedWall", this.speedWall))))))))))))))))));
}
}
  Validated() { { let fault = this.Fault();
if ((fault != null)) { $throw("ArgumentOutOfRangeException");
}return this;
}
}
}
class Motor {
  constructor() { this.InWater = false; this.aft = 0; this.low = 0; this.push = 0; this.throttle = 0; this.topSpeed = 0; }
  Apply(body, seaHeightAt, rudderAngle) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35; { (this.InWater = false);
if ((this.push <= 0)) { return;
}body.TransformPoint$(0, this.low, this.aft), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
(this.InWater = (seaHeightAt(new Vector3(at$x, at$y, at$z)) > at$y));
if ((!this.InWater || (Math.abs(this.throttle) < 0.009999999776482582))) { return;
}$4 = $f($f(0 * 0.01745329238474369) * 0.5), $5 = $f($f($f((-rudderAngle) * 0.699999988079071) * 0.01745329238474369) * 0.5), $6 = $f($f(0 * 0.01745329238474369) * 0.5), $7 = $f(Math.sin($4)), $8 = $f(Math.cos($4)), $9 = $f(Math.sin($5)), $10 = $f(Math.cos($5)), $11 = $f(Math.sin($6)), $12 = $f(Math.cos($6)), $13 = $f($f($f($10 * $8) * $12) + $f($f($9 * $7) * $11)), $14 = $f($f($f($10 * $7) * $12) + $f($f($9 * $8) * $11)), $15 = $f($f($f($9 * $8) * $12) - $f($f($10 * $7) * $11)), $16 = $f($f($f($10 * $8) * $11) - $f($f($9 * $7) * $12)), $17 = $f($14 * 2), $18 = $f($15 * 2), $19 = $f($16 * 2), $20 = $f($14 * $17), $21 = $f($15 * $18), $22 = $f($16 * $19), $23 = $f($14 * $18), $24 = $f($14 * $19), $25 = $f($15 * $19), $26 = $f($13 * $17), $27 = $f($13 * $18), $28 = $f($13 * $19), body.TransformDirection$($f($f($f($f(1 - $f($21 + $22)) * 0) + $f($f($23 - $28) * 0)) + $f($f($24 + $27) * 1)), $f($f($f($f($23 + $28) * 0) + $f($f(1 - $f($20 + $22)) * 0)) + $f($f($25 - $26) * 1)), $f($f($f($f($24 - $27) * 0) + $f($f($25 + $26) * 0)) + $f($f(1 - $f($20 + $21)) * 1))), $29 = $r[0], $30 = $r[1], $31 = $r[2];
let way$x = $29, way$y = $30, way$z = $31;
let speed = $f((body.GetPointVelocity$(at$x, at$y, at$z), $32 = $r[0], $33 = $r[1], $34 = $r[2], $f($f($f($32 * way$x) + $f($33 * way$y)) + $f($34 * way$z))) * ((this.throttle >= 0) ? 1 : (-1)));
let grip = Mathf_Clamp01($f(1 - $f(speed / this.topSpeed)));
($35 = $f($f($f(this.throttle * ((this.throttle < 0) ? 0.3499999940395355 : 1)) * this.push) * grip), body.AddForceAtPosition$($f(way$x * $35), $f(way$y * $35), $f(way$z * $35), at$x, at$y, at$z));
}
}
  $new(d) { let $1; { (this.push = d.motorPush);
(this.topSpeed = ($1 = d.motorSpeed, (($1 > 0.10000000149011612) ? $1 : 0.10000000149011612)));
(this.aft = $f((-d.length) * 0.5));
(this.low = $f((-d.depth) - 0.25));
}
return this; }
}
class NewPart {
  constructor() { this.flag = null; this.what = null; }
  $copy() { const o = new NewPart(); o.flag = this.flag; o.what = this.what; return o; }
  $set(o) { this.flag = o.flag; this.what = o.what; }
  $new(name, what) { { (this.flag = ("-" + (name ?? '')));
(this.what = what);
}
return this; }
}
class Oars {
  constructor() { this.Catches = 0; this.Dig = 0; this.Dips = 0; this.Floored = 0; this.Pull = 0; this.Stroke = 0; this.Way = 0; this.beam = 0; this.bladeArea = 0; this.bladeHigh = 0; this.blades = null; this.bladesAt = null; this.bladesSea = null; this.caught = false; this.floor = 0; this.forward = 0; this.manned = false; this.period = 0; this.placePower = 0; this.port = 0; this.powerAlone = 0; this.push = 0; this.pushAlone = 0; this.rowers = 0; this.starboard = 0; this.strokeAlone = 0; this.strokeSpeed = 0; this.time = 0; this.wet = null; }
  get Ahead() { { return Mathf_Clamp01($f($f(this.port + this.starboard) * 0.5));
}
}
  Apply(body, waterline, dt, depthAt) { { if (((this.rowers <= 0) || ((Math.abs(this.port) < 0.009999999776482582) && (Math.abs(this.starboard) < 0.009999999776482582)))) { (this.Stroke = 0);
(this.time = 0);
return;
}
(this.time = $f(this.time + dt));
(this.Stroke = $f($f(this.time / this.period) % 1));
let surge = $f(1 + $f(0.8500000238418579 * $f(Math.sin($f($f(this.Stroke * 2) * 3.1415927410125732)))));
let perSide = $f($f($f(this.push * $f(this.rowers)) * 0.5) * surge);
this.Side(body, (-this.beam), this.port, perSide, waterline, depthAt);
this.Side(body, this.beam, this.starboard, perSide, waterline, depthAt);
}
}
  ApplyBlades(body, dt, seaHeightAt, water, seaHeightsAt) { return this.ApplyBlades$(body, dt, seaHeightAt, water.x, water.y, water.z, seaHeightsAt); }
  ApplyBlades$(body, dt, seaHeightAt, water$x, water$y, water$z, seaHeightsAt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16; { (this.Pull = 0);
if ((!this.manned || ((Math.abs(this.port) < 0.009999999776482582) && (Math.abs(this.starboard) < 0.009999999776482582)))) { (this.Stroke = 0);
(this.time = 0);
(this.caught = false);
return;
}
(this.time = $f(this.time + dt));
(this.Stroke = $f($f(this.time / this.period) % 1));
if ((this.Stroke >= 0.5)) { (this.caught = false);
return;
}
let middle = (this.Stroke >= 0.25);
body.Forward$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], Vector3_ProjectOnPlane$($1, $2, $3, 0, 1, 0), $4 = $r[0], $5 = $r[1], $6 = $r[2], $7 = $f(Math.sqrt($f($f($f($4 * $4) + $f($5 * $5)) + $f($6 * $6)))), (($7 > 9.999999747378752E-06) ? ($8 = $f($4 / $7), $9 = $f($5 / $7), $10 = $f($6 / $7)) : ($8 = 0, $9 = 0, $10 = 0));
let ahead$x = $8, ahead$y = $9, ahead$z = $10;
{ let i = 0;
for (; (i < this.blades.length); (i = (i + 1 | 0))) { $11 = $at(this.blades, i), body.TransformPoint$($11.x, $11.y, $11.z), $12 = $r[0], $13 = $r[1], $14 = $r[2], $15 = $at(this.bladesAt, i), $15.x = $12, $15.y = $13, $15.z = $14;
if ((seaHeightsAt == null)) { $put(this.bladesSea, i, seaHeightAt($at(this.bladesAt, i).$copy()));
}}
}
(($16 = seaHeightsAt) == null ? null : $16(this.bladesAt, this.blades.length, this.bladesSea));
{ let i = 0;
for (; (i < this.blades.length); (i = (i + 1 | 0))) { $put(this.wet, i, Mathf_Clamp01($f($f($f($at(this.bladesSea, i) - $at(this.bladesAt, i).y) / this.bladeHigh) + 0.5)));
}}
if ((middle && !this.caught)) { (this.caught = true);
for (let w of this.wet) { { (this.Catches = (this.Catches + 1 | 0));
if ((w > 0.5)) { (this.Dips = (this.Dips + 1 | 0));
}}
}
}
this.SideBlades$(body, (-1), this.port, ahead$x, ahead$y, ahead$z, water$x, water$y, water$z);
this.SideBlades$(body, 1, this.starboard, ahead$x, ahead$y, ahead$z, water$x, water$y, water$z);
}
}
  get Bladed() { { return (this.blades.length > 0);
}
}
  HoldFloor(body, waterline, water, wind, dt) { return this.HoldFloor$(body, waterline, water.x, water.y, water.z, wind.x, wind.y, wind.z, dt); }
  HoldFloor$(body, waterline, water$x, water$y, water$z, wind$x, wind$y, wind$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41; { (this.Floored = 0);
body.Forward$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], Vector3_ProjectOnPlane$($1, $2, $3, 0, 1, 0), $4 = $r[0], $5 = $r[1], $6 = $r[2], $7 = $f(Math.sqrt($f($f($f($4 * $4) + $f($5 * $5)) + $f($6 * $6)))), (($7 > 9.999999747378752E-06) ? ($8 = $f($4 / $7), $9 = $f($5 / $7), $10 = $f($6 / $7)) : ($8 = 0, $9 = 0, $10 = 0));
let ahead$x = $8, ahead$y = $9, ahead$z = $10;
(this.Way = $f(this.Way + $f($f((body.Velocity$(), $11 = $r[0], $12 = $r[1], $13 = $r[2], $14 = $f($11 - water$x), $15 = $f($12 - water$y), $16 = $f($13 - water$z), $f($f($f($14 * ahead$x) + $f($15 * ahead$y)) + $f($16 * ahead$z))) - this.Way) * Mathf_Clamp01($f(dt / 1)))));
let rowed = ((this.blades.length > 0) ? this.manned : (this.rowers > 0));
let strength = Oars_FloorStrength($f(Math.sqrt($f($f(wind$x * wind$x) + $f(wind$z * wind$z)))));
let want = $f(this.floor * Mathf_Clamp01(($17 = this.port, $18 = this.starboard, (($17 > $18) ? $17 : $18))));
if ((((!rowed || (Mathf_Clamp01($f($f(this.port + this.starboard) * 0.5)) <= 0)) || (want <= 0)) || (strength <= 0))) { (this.Dig = 0);
return;
}
let lacking = ($19 = $f($f(want - this.Way) / want), ((1 < $19) ? 1 : $19));
(this.Dig = Mathf_Clamp01($f(this.Dig + $f($f(((lacking > 0) ? lacking : (-1)) * dt) / 2))));
let pull = Mathf_Clamp01($f(this.Dig + lacking));
if ((pull <= 0)) { return;
}(this.Floored = $f($f($f(strength * body.Mass) * 1) * pull));
let portPull = ($20 = this.port, ((0 > $20) ? 0 : $20));
let starboardPull = ($21 = this.starboard, ((0 > $21) ? 0 : $21));
let both = $f(portPull + starboardPull);
($22 = $f($f(this.Floored * portPull) / both), $23 = $f(ahead$x * $22), $24 = $f(ahead$y * $22), $25 = $f(ahead$z * $22), this.PullAt$((-1), waterline), $26 = $r[0], $27 = $r[1], $28 = $r[2], body.TransformPoint$($26, $27, $28), $29 = $r[0], $30 = $r[1], $31 = $r[2], body.AddForceAtPosition$($23, $24, $25, $29, $30, $31));
($32 = $f($f(this.Floored * starboardPull) / both), $33 = $f(ahead$x * $32), $34 = $f(ahead$y * $32), $35 = $f(ahead$z * $32), this.PullAt$(1, waterline), $36 = $r[0], $37 = $r[1], $38 = $r[2], body.TransformPoint$($36, $37, $38), $39 = $r[0], $40 = $r[1], $41 = $r[2], body.AddForceAtPosition$($33, $34, $35, $39, $40, $41));
}
}
  $new(d) { { (this.rowers = d.rowers);
(this.pushAlone = d.pushPerRower);
(this.push = $f(this.pushAlone * 2.799999952316284));
(this.strokeAlone = d.strokeSpeed);
(this.strokeSpeed = $f(this.strokeAlone * 2));
(this.period = d.strokePeriod);
(this.beam = $f(d.beam * 0.5));
(this.forward = 0);
(this.blades = (d.oarBlades ?? $made(0, () => new Vector3())));
(this.bladeArea = d.bladeArea);
(this.bladeHigh = d.bladeHigh);
(this.powerAlone = d.placePower);
(this.placePower = $f(this.powerAlone * 5.599999904632568));
(this.wet = $made(this.blades.length, () => 0));
(this.bladesSea = $made(this.blades.length, () => 0));
(this.bladesAt = $made(this.blades.length, () => new Vector3()));
(this.floor = $f($f(d.oarsFloor * 2) / 1.9438400268554688));
}
return this; }
  PullAt(side, waterline) { this.PullAt$(side, waterline); return new Vector3($r[0], $r[1], $r[2]); }
  PullAt$(side, waterline) { let $1, $2, $3, $4; { if (!(this.blades.length > 0)) { $r[0] = $f(side * this.beam), $r[1] = waterline, $r[2] = this.forward;
return;
}let sum$x = 0, sum$y = 0, sum$z = 0;
let n = 0;
for (let b of this.blades) { { if ((((b.x >= 0) ? 1 : (-1)) === side)) { sum$x = $f(sum$x + b.x), sum$y = $f(sum$y + b.y), sum$z = $f(sum$z + b.z);
(n = (n + 1 | 0));
}
}}
((n > 0) ? ($4 = $f(n), $1 = $f(sum$x / $4), $2 = $f(sum$y / $4), $3 = $f(sum$z / $4)) : ($1 = $f(side * this.beam), $2 = waterline, $3 = this.forward)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  Side(body, x, effort, perSide, waterline, depthAt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { if ((Math.abs(effort) < 0.009999999776482582)) { return;
}body.TransformPoint$(x, waterline, this.forward), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
body.Forward$(), $4 = $r[0], $5 = $r[1], $6 = $r[2], Vector3_ProjectOnPlane$($4, $5, $6, 0, 1, 0), $7 = $r[0], $8 = $r[1], $9 = $r[2], $10 = $f(Math.sqrt($f($f($f($7 * $7) + $f($8 * $8)) + $f($9 * $9)))), (($10 > 9.999999747378752E-06) ? ($11 = $f($7 / $10), $12 = $f($8 / $10), $13 = $f($9 / $10)) : ($11 = 0, $12 = 0, $13 = 0));
let ahead$x = $11, ahead$y = $12, ahead$z = $13;
let speed = $f((body.GetPointVelocity$(at$x, at$y, at$z), $14 = $r[0], $15 = $r[1], $16 = $r[2], $f($f($f($14 * ahead$x) + $f($15 * ahead$y)) + $f($16 * ahead$z))) * ((effort >= 0) ? 1 : (-1)));
let grip = Mathf_Clamp01($f(1 - $f(speed / this.strokeSpeed)));
if (((depthAt != null) && (depthAt(new Vector3(at$x, at$y, at$z)) < 1.600000023841858))) { (grip = ($17 = $f(3 * Mathf_Clamp01($f(1 - $f(speed / 1.2000000476837158)))), ((grip > $17) ? grip : $17)));
}($18 = $f($f(effort * perSide) * grip), body.AddForceAtPosition$($f(ahead$x * $18), $f(ahead$y * $18), $f(ahead$z * $18), at$x, at$y, at$z));
}
}
  SideBlades(body, side, effort, ahead, water) { return this.SideBlades$(body, side, effort, ahead.x, ahead.y, ahead.z, water.x, water.y, water.z); }
  SideBlades$(body, side, effort, ahead$x, ahead$y, ahead$z, water$x, water$y, water$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24; { if ((Math.abs(effort) < 0.009999999776482582)) { return;
}let way = ((effort >= 0) ? 1 : (-1));
let k = 0;
let s = 0;
let plate = $f(615 * this.bladeArea);
{ let i = 0;
for (; (i < this.blades.length); (i = (i + 1 | 0))) { if ((((($at(this.blades, i).x >= 0) ? 1 : (-1)) !== side) || ($at(this.wet, i) <= 0))) { continue;
}$1 = $at(this.blades, i), body.TransformPoint$($1.x, $1.y, $1.z), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let at$x = $2, at$y = $3, at$z = $4;
(k = $f(k + $f(plate * $at(this.wet, i))));
(s = $f(s + $f($f($f(plate * $at(this.wet, i)) * (body.GetPointVelocity$(at$x, at$y, at$z), $5 = $r[0], $6 = $r[1], $7 = $r[2], $8 = $f($5 - water$x), $9 = $f($6 - water$y), $10 = $f($7 - water$z), $f($f($f($8 * ahead$x) + $f($9 * ahead$y)) + $f($10 * ahead$z)))) * way)));
}
}
if ((k <= 0)) { return;
}(s = $f(s / k));
let power = $f(this.placePower * ($11 = $f(Math.abs(this.port) + Math.abs(this.starboard)), (($11 > 0) ? $f($f(Math.abs(effort) / $11) * ($12 = Math.abs(this.port), $13 = Math.abs(this.starboard), (($12 > $13) ? $12 : $13))) : 0)));
let low = ((0 > s) ? 0 : s);
let high = $f(low + 20);
{ let n = 0;
for (; (n < 30); (n = (n + 1 | 0))) { let u = $f($f(low + high) * 0.5);
let rel = $f(u - s);
if (($f($f($f(k * rel) * Math.abs(rel)) * u) > power)) { (high = u);
} else { (low = u);
}}
}
let sweep = $f($f(low + high) * 0.5);
{ let i = 0;
for (; (i < this.blades.length); (i = (i + 1 | 0))) { if ((((($at(this.blades, i).x >= 0) ? 1 : (-1)) !== side) || ($at(this.wet, i) <= 0))) { continue;
}$14 = $at(this.blades, i), body.TransformPoint$($14.x, $14.y, $14.z), $15 = $r[0], $16 = $r[1], $17 = $r[2];
let at$x = $15, at$y = $16, at$z = $17;
let rel = $f(sweep - $f((body.GetPointVelocity$(at$x, at$y, at$z), $18 = $r[0], $19 = $r[1], $20 = $r[2], $21 = $f($18 - water$x), $22 = $f($19 - water$y), $23 = $f($20 - water$z), $f($f($f($21 * ahead$x) + $f($22 * ahead$y)) + $f($23 * ahead$z))) * way));
let f = $f($f($f(plate * $at(this.wet, i)) * rel) * Math.abs(rel));
(this.Pull = $f(this.Pull + f));
($24 = $f(way * f), body.AddForceAtPosition$($f(ahead$x * $24), $f(ahead$y * $24), $f(ahead$z * $24), at$x, at$y, at$z));
}
}
}
}
  SteerBy(wheel, speed, atAnySpeed) { let $1, $2; { let most = ($1 = Math.abs(this.port), $2 = Math.abs(this.starboard), (($1 > $2) ? $1 : $2));
let ease = $f($f($f(2 * Mathf_Clamp_Single_Single_Single(Math.abs(wheel), 0, 1)) * (atAnySpeed ? 1 : $f(1 - Mathf_Clamp01($f($f(speed * speed) / 4))))) * most);
if (((wheel > 0) && (Math.abs(this.starboard) > 0.009999999776482582))) { (this.starboard = Mathf_Clamp_Single_Single_Single($f(this.starboard - ease), (-most), most));
}if (((wheel < 0) && (Math.abs(this.port) > 0.009999999776482582))) { (this.port = Mathf_Clamp_Single_Single_Single($f(this.port - ease), (-most), most));
}}
}
  Strength(effort) { let $1, $2; { let both = $f(Math.abs(this.port) + Math.abs(this.starboard));
return ((both > 0) ? $f($f(Math.abs(effort) / both) * ($1 = Math.abs(this.port), $2 = Math.abs(this.starboard), (($1 > $2) ? $1 : $2))) : 0);
}
}
  Swift(wind) { { let s = Oars_SwiftIn(wind);
(this.push = $f(this.pushAlone * $f(1 + $f($f(2.799999952316284 - 1) * Mathf_Clamp01(s)))));
(this.placePower = $f(this.powerAlone * $f(1 + $f($f(5.599999904632568 - 1) * Mathf_Clamp01(s)))));
(this.strokeSpeed = $f(this.strokeAlone * $f(1 + $f($f(2 - 1) * Mathf_Clamp01(s)))));
}
}
}
class OpenSea {
  constructor() { this.apart = 1; this.asked = 0; this.breaking0 = $made(0, () => 0); this.currents = null; this.every = 1; this.height0 = $made(0, () => 0); this.height1 = $made(0, () => 0); this.level = 0; this.now = 0; this.step = 0; this.strength = (-1); this.velocity0 = $made(0, () => new Vector3()); this.velocity1 = $made(0, () => new Vector3()); this.waves = null; this.whirlpools = null; this.worldFrom = 0; }
  get $is_IBreakingWater() { return true; }
  get $is_ISteadyWater() { return true; }
  Asked(places, n, height, velocity) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { this.waves.SampleMany(places, n, height, velocity, this.level);
(($1 = this.currents) == null ? null : $1.AddFlow(places, n, velocity));
{ let i = 0;
for (; ((this.whirlpools != null) && (i < n)); (i = (i + 1 | 0))) { $put(height, i, $f($at(height, i) + ($2 = $at(places, i), this.whirlpools.Dip$($2.x, $2.y, $2.z, (this.worldFrom + this.now)))));
$3 = $at(velocity, i), $4 = $3.x, $5 = $3.y, $6 = $3.z, $7 = $at(places, i), this.whirlpools.Flow$($7.x, $7.y, $7.z, (this.worldFrom + this.now)), $8 = $r[0], $9 = $r[1], $10 = $r[2], $11 = $at(velocity, i), $11.x = $f($4 + $8), $11.y = $f($5 + $9), $11.z = $f($6 + $10);
}
}
CavesHere_Over(places, n, height, velocity);
}
}
  AsksAnew() { { (this.asked = 0);
}
}
  BreakingAt(at) { return this.BreakingAt$(at.x, at.y, at.z); }
  BreakingAt$(at$x, at$y, at$z) { { return ((this.strength >= 0) ? Breakers_BreakingAt$(this.waves, at$x, at$z, this.strength) : 0);
}
}
  BreakingEach(at, n, into) { let $1; const $quick = $breakingMany(this, at, n, into, Breakers_FoldAt_Single); if ($quick !== undefined) return $quick; { { let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $put(into, i, ($1 = $at(at, i), ((this.strength >= 0) ? Breakers_BreakingAt$(this.waves, $1.x, $1.z, this.strength) : 0)));
}}
}
}
  BreakingMany(at, n, into) { { if ((((this.every > 1) && (this.step !== 0)) && (this.breaking0.length === n))) { $copies(this.breaking0, 0, into, 0, n, false);
return;
}
this.BreakingEach(at, n, into);
if ((this.every <= 1)) { return;
}if ((this.breaking0.length !== n)) { (this.breaking0 = $made(n, () => 0));
}$copies(into, 0, this.breaking0, 0, n, false);
}
}
  get Breaks() { { return (this.strength >= 0);
}
}
  Carried(places, n, height, velocity) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { if ((this.height0.length !== n)) { (this.height0 = $made(n, () => 0));
(this.height1 = $made(n, () => 0));
(this.velocity0 = $made(n, () => new Vector3()));
(this.velocity1 = $made(n, () => new Vector3()));
(this.asked = 0);
}
(this.step = ((this.asked < 2) ? 0 : $rem((this.step + 1 | 0), this.every)));
if ((this.step === 0)) { this.Asked(places, n, height, velocity);
{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $put(this.height1, i, ((this.asked === 0) ? $at(height, i) : $at(this.height0, i)));
$1 = ((this.asked === 0) ? $at(velocity, i).$copy() : $at(this.velocity0, i).$copy()), $2 = $at(this.velocity1, i), $2.x = $1.x, $2.y = $1.y, $2.z = $1.z;
$put(this.height0, i, $at(height, i));
$3 = $at(velocity, i), $4 = $at(this.velocity0, i), $4.x = $3.x, $4.y = $3.y, $4.z = $3.z;
}
}
(this.apart = ((this.asked < 2) ? 1 : this.every));
(this.asked = ((this.asked < 2) ? (this.asked + 1 | 0) : this.asked));
return;
}
let on = $f(1 + $f($f(this.step) / $f(this.apart)));
{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { $put(height, i, $f($at(this.height1, i) + $f($f($at(this.height0, i) - $at(this.height1, i)) * on)));
$5 = $at(this.velocity1, i), $6 = $5.x, $7 = $5.y, $8 = $5.z, $9 = $at(this.velocity0, i), $10 = $at(velocity, i), $10.x = $f($6 + $f($f($9.x - $6) * on)), $10.y = $f($7 + $f($f($9.y - $7) * on)), $10.z = $f($8 + $f($f($9.z - $8) * on));
}
}
}
}
  get CrestVelocity() { this.CrestVelocity$(); return new Vector3($r[0], $r[1], $r[2]); }
  CrestVelocity$() { let $1, $2, $3; { Breakers_CrestVelocity$(this.waves), $1 = $r[0], $2 = $r[1], $3 = $r[2], $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  HeightAt(at) { return this.HeightAt$(at.x, at.y, at.z); }
  HeightAt$(at$x, at$y, at$z) { let $1, $2, $3; { let inside; if (($3 = CavesHere_Water(new Vector3(at$x, at$y, at$z), ($1 = { v: null }), ($2 = { v: null })), (inside = $1.v), $3)) { return inside;
}let h = $f(this.level + this.waves.Sample(new Vector2(at$x, at$z), 4, 1)[0]);
return ((this.whirlpools != null) ? $f(h + this.whirlpools.Dip$(at$x, at$y, at$z, (this.worldFrom + this.now))) : h);
}
}
  get Inflow() { let $1; { return ($1 = this.strength, $f($f(0.30000001192092896 * $f(1 + $f($f(8 - 1) * Mathf_Clamp01($f($f($1 - 4) / 1.5))))) * $f(0.15000000596046448 + $f($f(1 - 0.15000000596046448) * Mathf_Clamp01($f($f($1 - 2.5) / 1.5))))));
}
}
  $new(waves, level) { { (this.waves = waves);
(this.level = level);
}
return this; }
  get Reach() { { return $f(0.4000000059604645 * $f(1 + $f($f(8.5 - 1) * Mathf_Clamp01($f($f(this.strength - 4) / 1.5)))));
}
}
  SampleMany(places, n, height, velocity) { { if ((this.every > 1)) { this.Carried(places, n, height, velocity);
} else { this.Asked(places, n, height, velocity);
}}
}
  get Square() { { return $f(1 + $f($f(3 - 1) * Mathf_Clamp01($f($f(this.strength - 4) / 1.5))));
}
}
  SteadyFlow(at) { this.SteadyFlow$(at.x, at.y, at.z); return new Vector3($r[0], $r[1], $r[2]); }
  SteadyFlow$(at$x, at$y, at$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let carries; (($3 = CavesHere_Water(new Vector3(at$x, at$y, at$z), ($1 = { v: null }), ($2 = { v: null })), (carries = $2.v), $3) ? ($4 = carries.x, $5 = carries.y, $6 = carries.z) : (((this.currents != null) ? (this.currents.Flow$(at$x, at$y, at$z), $10 = $r[0], $11 = $r[1], $12 = $r[2], $7 = $10, $8 = $11, $9 = $12) : ($7 = 0, $8 = 0, $9 = 0)), $4 = $7, $5 = $8, $6 = $9)), $r[0] = $4, $r[1] = $5, $r[2] = $6;
return;
}
}
  get Surge() { { return $f(0.6000000238418579 * $f(1 + $f($f(0.25 - 1) * Mathf_Clamp01($f($f(this.strength - 4) / 1.5)))));
}
}
  get WorldTime() { { return (this.worldFrom + this.now);
}
}
}
class RollWatch {
  constructor() { this.Fill = 0; this.Water = 0; this.aboard = $made(120, () => 0); this.aboardNow = 0; this.at = 0; this.clock = 0; this.filled = 0; this.most = $made(120, () => 0); this.mostNow = 0; this.squares = $made(120, () => 0); this.steps = 0; this.sumSquares = 0; }
  Step(body, bilge, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let roll = $f(($4 = (body.TransformDirection$(1, 0, 0), $1 = $r[0], $2 = $r[1], $3 = $r[2], $2), $8 = (body.Up$(), $5 = $r[0], $6 = $r[1], $7 = $r[2], $6), $f(Math.atan2($4, $8))) * 57.295780181884766);
(this.sumSquares = $f(this.sumSquares + $f(roll * roll)));
(this.mostNow = ($9 = this.mostNow, $10 = Math.abs(roll), (($9 > $10) ? $9 : $10)));
if ((bilge.Inflow > 0.009999999776482582)) { (this.aboardNow = $f(this.aboardNow + dt));
}(this.steps = (this.steps + 1 | 0));
(this.Water = bilge.Water);
(this.Fill = ((bilge.Hold > 0) ? $f(bilge.Water / bilge.Hold) : 0));
(this.clock = $f(this.clock + dt));
if ((this.clock < 1)) { return;
}$put(this.squares, this.at, $f(this.sumSquares / $f(this.steps)));
$put(this.most, this.at, this.mostNow);
$put(this.aboard, this.at, $f(this.aboardNow / this.clock));
(this.at = $rem((this.at + 1 | 0), this.squares.length));
(this.filled = ($11 = (this.filled + 1 | 0), $12 = this.squares.length, (($11 < $12) ? $11 : $12)));
(this.clock = $f(this.clock - 1));
(this.sumSquares = (this.mostNow = (this.aboardNow = 0)));
(this.steps = 0);
}
}
}
class Rudder {
  constructor() { this.aft = 0; this.angle = 0; this.area = 0; this.aspect = 0; this.low = 0; this.rate = 40; this.set = 0; this.slope = 0; }
  Apply(body, water) { return this.Apply$(body, water.x, water.y, water.z); }
  Apply$(body, water$x, water$y, water$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18; { body.TransformPoint$(0, this.low, this.aft), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
body.GetPointVelocity$(at$x, at$y, at$z), $4 = $r[0], $5 = $r[1], $6 = $r[2];
let flowWorld$x = $f(water$x - $4), flowWorld$y = $f(water$y - $5), flowWorld$z = $f(water$z - $6);
body.InverseTransformDirection$(flowWorld$x, flowWorld$y, flowWorld$z), $7 = $r[0], $8 = $r[1], $9 = $r[2];
let flow$x = $7, flow$y = $8, flow$z = $9;
(flow$y = 0);
let speed = $f(Math.sqrt($f($f($f(flow$x * flow$x) + $f(flow$y * flow$y)) + $f(flow$z * flow$z))));
if (((speed < 0.05000000074505806) || (this.area <= 0))) { return;
}let rad = $f((-this.angle) * 0.01745329238474369);
let chord$x = $f(Math.sin(rad)), chord$y = 0, chord$z = $f(Math.cos(rad));
let f$x = $f(flow$x / speed), f$y = $f(flow$y / speed), f$z = $f(flow$z / speed);
let alpha = ($10 = Mathf_Clamp_Single_Single_Single($f($f(chord$x * f$z) - $f(chord$z * f$x)), (-1), 1), $f(Math.asin($10)));
let q = $f($f($f(512.5 * speed) * speed) * this.area);
let cl = Fin_LiftOf(this.slope, alpha);
$11 = $f(q * cl);
let lift$x = $f(f$z * $11), lift$y = $f(0 * $11), lift$z = $f((-f$x) * $11);
$15 = $f(q * $f(0.009999999776482582 + ($12 = this.aspect, $13 = (($12 > 0) ? $f($f(cl * cl) / $f($f(3.1415927410125732 * $12) * 0.800000011920929)) : 0), $14 = $f(Math.sin(alpha)), $f($13 + ((Math.abs(alpha) > 0.3141592741012573) ? $f($f(1.2000000476837158 * $14) * $14) : 0)))));
let drag$x = $f(f$x * $15), drag$y = $f(f$y * $15), drag$z = $f(f$z * $15);
(body.TransformDirection$($f(lift$x + drag$x), $f(lift$y + drag$y), $f(lift$z + drag$z)), $16 = $r[0], $17 = $r[1], $18 = $r[2], body.AddForceAtPosition$($16, $17, $18, at$x, at$y, at$z));
}
}
  $new(d) { let $1, $2; { (this.area = d.rudderArea);
(this.rate = (d.wheel ? 14 : 40));
(this.aft = $f((-d.length) * 0.5));
(this.low = $f((-d.depth) * 0.800000011920929));
let span = $f(Math.sqrt($f(($1 = this.area, (($1 > 0) ? $1 : 0)) * 2)));
let chord = $f(span / 2);
(this.slope = ($2 = $f($f(2 * span) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513)), $f($f(6.2831854820251465 * $2) / $f(2 + $f(Math.sqrt($f($f($2 * $2) + 4)))))));
(this.aspect = $f($f(2 * span) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513)));
}
return this; }
  Turn(push, dt) { { (this.set = Mathf_Clamp_Single_Single_Single($f(this.set + $f($f(Mathf_Clamp_Single_Single_Single(push, (-1), 1) * this.rate) * dt)), (-35), 35));
}
}
}
class Sail {
  constructor() { this.AngleOfAttack = 0; this.ApparentWind = new Vector3(); this.Boom = 0; this.Burnt = 0; this.Carried = new Vector3(); this.Flaps = false; this.Force = new Vector3(); this.SheetParted = false; this.Spilled = false; this.Split = false; this.area = 0; this.drivesAlong = false; this.forward = 0; this.height = 0; this.lean = 0; this.maxBoom = 0; this.minBoom = 0; this.normalCoefficient = 0; this.set = 1; this.sheet = 40; this.side = 0; this.wholeArea = 0; }
  Apply(body, wind, dt) { return this.Apply$(body, wind.x, wind.y, wind.z, dt); }
  Apply$(body, wind$x, wind$y, wind$z, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66; { body.TransformPoint$(0, this.height, this.forward), $1 = $r[0], $2 = $r[1], $3 = $r[2];
let at$x = $1, at$y = $2, at$z = $3;
body.GetPointVelocity$(at$x, at$y, at$z), $4 = $r[0], $5 = $r[1], $6 = $r[2];
let apparent$x = $f(wind$x - $4), apparent$y = $f(wind$y - $5), apparent$z = $f(wind$z - $6);
body.InverseTransformDirection$(apparent$x, apparent$y, apparent$z), $7 = $r[0], $8 = $r[1], $9 = $r[2];
let local$x = $7, local$y = $8, local$z = $9;
(local$y = 0);
$10 = this.ApparentWind, $10.x = local$x, $10.y = local$y, $10.z = local$z;
(this.sheet = Mathf_Clamp_Single_Single_Single(this.sheet, this.minBoom, this.maxBoom));
if ((((this.area <= 0) || (this.set <= 0.009999999776482582)) || ($f($f($f(local$x * local$x) + $f(local$y * local$y)) + $f(local$z * local$z)) < 9.999999747378752E-05))) { $12 = ($11 = this.Carried, $11.x = 0, $11.y = 0, $11.z = 0, $11), $13 = this.Force, $13.x = $12.x, $13.y = $12.y, $13.z = $12.z;
(this.AngleOfAttack = 0);
if ((this.minBoom < 30)) { (this.Boom = ($14 = this.Boom, ((Math.abs($f(0 - $14)) <= 1) ? 0 : $f($14 + $f((($f(0 - $14) >= 0) ? 1 : (-1)) * 1)))));
} else { if ((Math.abs(this.Boom) < this.minBoom)) { (this.Boom = ($15 = this.Boom, $16 = $f(((this.Boom < 0) ? (-1) : 1) * this.minBoom), ((Math.abs($f($16 - $15)) <= 1) ? $16 : $f($15 + $f((($f($16 - $15) >= 0) ? 1 : (-1)) * 1)))));
}}return;
}
let free = $f($f(Math.atan2(local$x, (-local$z))) * 57.295780181884766);
let wants = ((((free === 0) ? 1 : free) >= 0) ? 1 : (-1));
if ((this.side === 0)) { (this.side = wants);
} else { if ((((wants !== this.side) && (Math.abs(free) > 12)) && (Math.abs(free) < $f(180 - ($17 = Math.abs(this.Boom), ((12 > $17) ? 12 : $17)))))) { (this.side = wants);
}}let boom = ($18 = this.Boom, $19 = $f(this.side * Mathf_Clamp_Single_Single_Single(Math.abs(free), this.minBoom, this.sheet)), $20 = $f(140 * dt), ((Math.abs($f($19 - $18)) <= $20) ? $19 : $f($18 + $f((($f($19 - $18) >= 0) ? 1 : (-1)) * $20))));
(this.Boom = boom);
let rad = $f(boom * 0.01745329238474369);
let chord$x = $f(Math.sin(rad)), chord$y = 0, chord$z = (-$f(Math.cos(rad)));
$21 = $f(Math.sqrt($f($f($f(local$x * local$x) + $f(local$y * local$y)) + $f(local$z * local$z)))), (($21 > 9.999999747378752E-06) ? ($22 = $f(local$x / $21), $23 = $f(local$y / $21), $24 = $f(local$z / $21)) : ($22 = 0, $23 = 0, $24 = 0));
let w$x = $22, w$y = $23, w$z = $24;
let alpha = $f(($25 = Mathf_Clamp_Single_Single_Single($f($f($f(w$x * chord$x) + $f(w$y * chord$y)) + $f(w$z * chord$z)), (-1), 1), $f(Math.acos($25))) * 57.295780181884766);
if ((alpha > 90)) { (alpha = $f(180 - alpha));
}(this.AngleOfAttack = alpha);
if (this.Spilled) { (this.AngleOfAttack = 0);
$27 = ($26 = this.Carried, $26.x = 0, $26.y = 0, $26.z = 0, $26), $28 = this.Force, $28.x = $27.x, $28.y = $27.y, $28.z = $27.z;
if (!this.Flaps) { return;
}$34 = (body.TransformDirection$(local$x, local$y, local$z), $29 = $r[0], $30 = $r[1], $31 = $r[2], $32 = $f($f($f($f(0.612500011920929 * $f(Math.sqrt($f($f($f(local$x * local$x) + $f(local$y * local$y)) + $f(local$z * local$z))))) * this.area) * this.set) * 0.10000000149011612), $33 = this.Carried, $33.x = $f($29 * $32), $33.y = $f($30 * $32), $33.z = $f($31 * $32), $33), $35 = this.Force, $35.x = $34.x, $35.y = $34.y, $35.z = $34.z;
($36 = this.Force, body.AddForceAtPosition$($36.x, $36.y, $36.z, at$x, at$y, at$z));
return;
}
let cn = $f(this.normalCoefficient * $f(Math.sin($f(($37 = $f(alpha * 2.200000047683716), (($37 < 90) ? $37 : 90)) * 0.01745329238474369))));
let normal$x = chord$z, normal$y = 0, normal$z = (-chord$x);
if (($f($f($f(normal$x * w$x) + $f(normal$y * w$y)) + $f(normal$z * w$z)) < 0)) { $38 = (-normal$x), $39 = (-normal$y), $40 = (-normal$z), normal$x = $38, normal$y = $39, normal$z = $40;
}let q = $f(0.612500011920929 * $f($f($f(local$x * local$x) + $f(local$y * local$y)) + $f(local$z * local$z)));
$41 = $f($f($f(q * this.area) * this.set) * cn), $42 = $f($f($f(q * this.area) * this.set) * 0.05000000074505806);
let pushLocal$x = $f($f(normal$x * $41) + $f(w$x * $42)), pushLocal$y = $f($f(normal$y * $41) + $f(w$y * $42)), pushLocal$z = $f($f(normal$z * $41) + $f(w$z * $42));
body.TransformDirection$(pushLocal$x, pushLocal$y, pushLocal$z), $43 = $r[0], $44 = $r[1], $45 = $r[2], $46 = this.Force, $46.x = $43, $46.y = $44, $46.z = $45;
body.TransformDirection$(pushLocal$x, pushLocal$y, $f(pushLocal$z * 1.5)), $47 = $r[0], $48 = $r[1], $49 = $r[2], $50 = this.Carried, $50.x = $47, $50.y = $48, $50.z = $49;
((this.drivesAlong ? (body.TransformDirection$(0, 0, pushLocal$z), $54 = $r[0], $55 = $r[1], $56 = $r[2], $51 = $54, $52 = $55, $53 = $56) : ($57 = this.Force, $51 = $57.x, $52 = $57.y, $53 = $57.z)), body.AddForceAtPosition$($51, $52, $53, at$x, at$y, at$z));
(body.TransformDirection$(0, 0, $f(pushLocal$z * 3)), $58 = $r[0], $59 = $r[1], $60 = $r[2], body.AddForce$($58, $59, $60));
if ((this.drivesAlong && (this.lean > 0))) { (body.TransformDirection$($f(pushLocal$x * this.lean), 0, 0), $61 = $r[0], $62 = $r[1], $63 = $r[2], body.TransformPoint$(0, this.height, 0), $64 = $r[0], $65 = $r[1], $66 = $r[2], body.AddForceAtPosition$($61, $62, $63, $64, $65, $66));
}}
}
  BestSheet() { let $1; { $1 = this.ApparentWind;
let w$x = $1.x, w$y = $1.y, w$z = $1.z;
if (($f($f($f(w$x * w$x) + $f(w$y * w$y)) + $f(w$z * w$z)) < 0.009999999776482582)) { return this.sheet;
}let free = Math.abs($f($f(Math.atan2(w$x, (-w$z))) * 57.295780181884766));
return Mathf_Clamp_Single_Single_Single($f(free - 20), this.minBoom, this.maxBoom);
}
}
  get Luffing() { { return ((this.set > 0.009999999776482582) && (this.AngleOfAttack < 4));
}
}
  MendMast() { { if (!this.Split) { return;
}(this.Split = false);
(this.area = this.wholeArea);
(this.set = 0);
}
}
  $new(d) { { (this.area = d.sailArea);
(this.height = d.sailHeight);
(this.forward = d.mastForward);
(this.minBoom = (d.squareSail ? 38 : 12));
(this.maxBoom = 88);
(this.normalCoefficient = (d.squareSail ? 1.149999976158142 : 1.2999999523162842));
(this.sheet = Mathf_Clamp_Single_Single_Single(45, this.minBoom, this.maxBoom));
}
return this; }
  Show(boom) { { (this.Boom = boom);
}
}
}
class SailSeen {
  constructor() { this.ahead = 1; this.fill = 0; this.hang = new SailShape_Hang(); this.points = $made(475, () => new Vector3()); this.shiver = 0; this.tall = 0; this.turn = 0; this.wide = 0; }
  get Ahead() { { return this.ahead;
}
}
  $new(d) { { (this.tall = $f(Math.sqrt(d.sailArea)));
(this.wide = $f(d.sailArea / this.tall));
}
return this; }
  Shape(boat, beats, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28; { let sail = boat.step.Sail;
let beat = $f((boat.time % 1000));
let loose = ((((sail.set > 0.009999999776482582) && (sail.AngleOfAttack < 4)) || sail.SheetParted) || (beats > 0.5));
let flutter = $f((loose ? $f($f($f(Math.sin($f(beat * 23))) * 2) + $f(Math.sin($f(beat * 37)))) : 0) + $f($f(beats * 7) * $f(Math.sin($f(beat * 9)))));
(this.turn = (-$f(SailShape_Braced(sail.Boom, true, 37) + flutter)));
let rad = $f(this.turn * 0.01745329238474369);
let right$x = $f(Math.cos(rad)), right$y = 0, right$z = (-$f(Math.sin(rad)));
let across = ($1 = sail.Force, $2 = boat.body.rotation, $3 = $2.w, $4 = $2.x, $5 = $2.y, $6 = $2.z, $7 = $f($4 * 2), $8 = $f($5 * 2), $9 = $f($6 * 2), $10 = $f($4 * $7), $11 = $f($5 * $8), $12 = $f($6 * $9), $13 = $f($4 * $8), $14 = $f($4 * $9), $15 = $f($5 * $9), $16 = $f($3 * $7), $17 = $f($3 * $8), $18 = $f($3 * $9), $f($f($f($1.x * $f($f($f($f(1 - $f($11 + $12)) * right$x) + $f($f($13 - $18) * right$y)) + $f($f($14 + $17) * right$z))) + $f($1.y * $f($f($f($f($13 + $18) * right$x) + $f($f(1 - $f($10 + $12)) * right$y)) + $f($f($15 - $16) * right$z)))) + $f($1.z * $f($f($f($f($14 - $17) * right$x) + $f($f($15 + $16) * right$y)) + $f($f(1 - $f($10 + $11)) * right$z)))));
(this.fill = ($22 = this.fill, $f($22 + $f($f($f(($20 = $f(across / ($19 = $f(boat.design.sailArea * sail.set), (($19 > 0.10000000149011612) ? $19 : 0.10000000149011612))), (false ? 0 : $f((($20 >= 0) ? 1 : (-1)) * ($21 = Mathf_Clamp01($f(Math.abs($20) / 22)), $f(Math.sqrt($21)))))) * $f(1 - $f(0.75 * beats))) - $22) * Mathf_Clamp01(((dt <= 0) ? 1 : $f(1 - $f(Math.exp($f((-dt) / 0.2199999988079071))))))))));
(this.shiver = ($23 = this.shiver, $f($23 + $f($f((loose ? 1 : 0) - $23) * Mathf_Clamp01(((dt <= 0) ? 1 : $f(1 - $f(Math.exp($f((-dt) / 0.30000001192092896))))))))));
if ((Math.abs(right$z) > 0.20000000298023224)) { (this.ahead = ((right$z > 0) ? 1 : (-1)));
}let side = ((this.fill >= 0) ? 1 : (-1));
this.hang.Even(this.wide, $f(this.tall * ($24 = sail.set, (($24 > 0.019999999552965164) ? $24 : 0.019999999552965164))), 0.4000000059604645, $f(this.ahead * 0.17999999225139618), 0, 0.07000000029802322);
(this.hang.tuck = $f(1.7000000476837158 * sail.set));
SailShape_Shape_Vector3s_Boolean_Single_Single_Single_Single_Hang_Boolean_Single(this.points, true, this.fill, this.shiver, Mathf_Clamp01($f(($25 = sail.ApparentWind, $26 = $25.x, $27 = $25.y, $28 = $25.z, $f(Math.sqrt($f($f($f($26 * $26) + $f($27 * $27)) + $f($28 * $28))))) / 12)), beat, this.hang, ($f(side * this.ahead) < 0), 0.6000000238418579);
}
}
}
class SailShape_Hang {
  constructor() { this.arch = 0; this.back = Infinity; this.clear = $made(19, () => 0); this.luff = 0; this.tuck = 0; this.wide = $made(19, () => 0); this.y = $made(19, () => 0); }
  Even(wide, tall, foot, clear, luff, back) { { { let j = 0;
for (; (j <= 18); (j = (j + 1 | 0))) { $put(this.y, j, $f(foot + $f($f(tall * $f(j)) / 18)));
$put(this.wide, j, wide);
$put(this.clear, j, clear);
}
}
(this.luff = luff);
(this.back = back);
(this.arch = 0);
return this;
}
}
  get Widest() { { let most = 0;
for (let w of this.wide) { { (most = ((most > w) ? most : w));
}}
return most;
}
}
}
class SailShape_Spots {
  constructor() { this.along = $made(475, () => 0); this.free = $made(475, () => 0); this.hold = $made(475, () => 0); this.up = $made(475, () => 0); }
  $new(square) { let $1, $2, $3; { let looseFoot = (square ? 1 : 0.07999999821186066);
{ let j = 0;
let k = 0;
for (; (j <= 18); (j = (j + 1 | 0))) { { let i = 0;
for (; (i <= 24); (i = (i + 1 | 0)), (k = (k + 1 | 0))) { let u = $f($f(i) / 24);
let v = $f($f(j) / 18);
if (square) { let out_ = Math.abs($f($f(2 * u) - 1));
let corner = $f($f(Math.pow(out_, 3)) * $f(Math.pow($f(1 - v), 3)));
$put(this.hold, k, $f($f(0.4000000059604645 + $f(0.6000000238418579 * $f(Math.cos($f($f(out_ * 3.1415927410125732) * 0.5))))) * $f(1 - corner)));
$put(this.up, k, $f(Math.sin($f(1.5707963705062866 * $f(Math.pow($f(1 - v), 0.699999988079071))))));
$put(this.free, k, $f($at(this.hold, k) * $at(this.up, k)));
$put(this.along, k, $f(u - 0.5));
}
 else { $put(this.hold, k, $f($f(Math.sin($f(3.1415927410125732 * $f(Math.pow(u, 0.800000011920929))))) * $f(0.25 + $f(0.75 * u))));
$put(this.up, k, $f(Math.sin($f(3.1415927410125732 * ($1 = $f(looseFoot * 0.5), $f($1 + $f($f(1 - $1) * Mathf_Clamp01(v))))))));
$put(this.free, k, ($2 = $f($at(this.hold, k) * $at(this.up, k)), $3 = $f($f(u * $f(1 - v)) * looseFoot), (($2 > $3) ? $2 : $3)));
$put(this.along, k, u);
}
}
}
}}
}
return this; }
}
class SeaAnchor {
  constructor() { this.Cone = new Vector3(); this.Out = 0; this.Pull = 0; this.Taut = false; this.Wet = 0; this.area = 0; this.cleat = new Vector3(); this.hauls = 1.600000023841858; this.lets = 5; this.line = 36; this.stem = new Vector3(); this.stretch = 0.05000000074505806; }
  get DragFactor() { { return $f(666.25 * this.area);
}
}
  $new(d) { let $1, $2, $3, $4, $5; { (this.area = d.seaAnchorArea);
(this.line = d.seaAnchorLine);
$1 = this.cleat, $1.x = 0, $1.y = 0, $1.z = $f(d.length * 0.5);
SeaAnchor_StemOf$(d), $2 = $r[0], $3 = $r[1], $4 = $r[2], $5 = this.stem, $5.x = $2, $5.y = $3, $5.z = $4;
}
return this; }
  Step(body, work, seaHeightAt, dt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19; { (this.Pull = 0);
(this.Taut = false);
if ((this.area <= 0)) { return;
}$1 = this.stem, body.TransformPoint$($1.x, $1.y, $1.z), $2 = $r[0], $3 = $r[1], $4 = $r[2];
let at$x = $2, at$y = $3, at$z = $4;
if ((this.Out <= 0)) { if ((work <= 0.30000001192092896)) { return;
}$5 = this.Cone, $5.x = at$x, $5.y = at$y, $5.z = at$z;
}
let paying = (work > 0.30000001192092896);
if (paying) { (this.Out = ($6 = this.line, $7 = $f(this.Out + $f(this.lets * dt)), (($6 < $7) ? $6 : $7)));
} else { if ((work < (-0.30000001192092896))) { (this.Out = ($8 = $f(this.Out - $f(this.hauls * dt)), ((0 > $8) ? 0 : $8)));
}}if ((this.Out <= 0)) { (this.Wet = 0);
return;
}
$9 = this.Cone;
let cone$x = $9.x, cone$y = $9.y, cone$z = $9.z;
(cone$y = $f(seaHeightAt(new Vector3(cone$x, cone$y, cone$z)) - 2));
let to$x = $f(cone$x - at$x), to$y = $f(cone$y - at$y), to$z = $f(cone$z - at$z);
let far = $f(Math.sqrt($f($f($f(to$x * to$x) + $f(to$y * to$y)) + $f(to$z * to$z))));
if (((far <= this.Out) || (far < 0.0010000000474974513))) { $10 = this.Cone, $10.x = cone$x, $10.y = cone$y, $10.z = cone$z;
(this.Wet = SeaAnchor_WetAt$(cone$x, cone$y, cone$z, seaHeightAt));
return;
}
let along$x = $f(to$x / far), along$y = $f(to$y / far), along$z = $f(to$z / far);
$11 = this.Out;
let reach$x = $f(at$x + $f(along$x * $11)), reach$y = $f(at$y + $f(along$y * $11)), reach$z = $f(at$z + $f(along$z * $11));
(this.Wet = SeaAnchor_WetAt$(reach$x, reach$y, reach$z, seaHeightAt));
if ((this.Wet <= 0)) { $12 = this.Cone, $12.x = reach$x, $12.y = reach$y, $12.z = reach$z;
return;
}
if (paying) { (this.Out = ($13 = this.line, (($13 < far) ? $13 : far)));
$14 = this.Out, reach$x = $f(at$x + $f(along$x * $14)), reach$y = $f(at$y + $f(along$y * $14)), reach$z = $f(at$z + $f(along$z * $14));
if ((far <= this.Out)) { $15 = this.Cone, $15.x = cone$x, $15.y = cone$y, $15.z = cone$z;
return;
}
}
let stretched = $f(far - this.Out);
let k = $f($f($f($f($f(666.25 * this.area) * 2) * 2) / this.stretch) / ($16 = this.Out, (($16 > 1) ? $16 : 1)));
let u = $f(Math.sqrt($f($f(k * stretched) / $f($f(666.25 * this.area) * this.Wet))));
(stretched = $f(stretched - ($17 = $f(u * dt), (($17 < stretched) ? $17 : stretched))));
$18 = this.Cone, $18.x = $f(reach$x + $f(along$x * stretched)), $18.y = $f(reach$y + $f(along$y * stretched)), $18.z = $f(reach$z + $f(along$z * stretched));
(this.Taut = true);
(this.Pull = $f(k * stretched));
($19 = this.Pull, body.AddForceAtPosition$($f(along$x * $19), $f(along$y * $19), $f(along$z * $19), at$x, at$y, at$z));
}
}
  get Stiffness() { { return $f($f($f($f(666.25 * this.area) * 2) * 2) / this.stretch);
}
}
}
class SeaCurrentWaters {
  constructor() { this.now = null; }
  AddFlow(places, n, velocity) { let $1, $2, $3, $4, $5, $6, $7; { if (((this.now == null) || (n <= 0))) { return;
}let reach = 0;
{ let i = 1;
for (; (i < n); (i = (i + 1 | 0))) { (reach = ($3 = ($1 = Math.abs($f($at(places, i).x - $at(places, 0).x)), $2 = Math.abs($f($at(places, i).z - $at(places, 0).z)), (($1 > $2) ? $1 : $2)), ((reach > $3) ? reach : $3)));
}}
let streamNear = this.now.StreamWithin$($f($at(places, 0).x + World_By.x), $f($at(places, 0).z + World_By.y), reach);
if ((!streamNear && (this.now.channels.length === 0))) { return;
}{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { this.now.At_Vector2_Boolean$($f($at(places, i).x + World_By.x), $f($at(places, i).z + World_By.y), streamNear), $4 = $r[0], $5 = $r[1];
let f$x = $4, f$y = $5;
$6 = $at(velocity, i), $7 = $at(velocity, i), $7.x = $f($6.x + f$x), $7.y = $f($6.y + 0), $7.z = $f($6.z + f$y);
}
}
}
}
  Flow(at) { this.Flow$(at.x, at.y, at.z); return new Vector3($r[0], $r[1], $r[2]); }
  Flow$(at$x, at$y, at$z) { let $1, $2, $3, $4; { if ((this.now == null)) { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}$1 = $f(at$x + World_By.x), $2 = $f(at$z + World_By.y), this.now.At_Vector2_Boolean$($1, $2, true), $3 = $r[0], $4 = $r[1];
let f$x = $3, f$y = $4;
$r[0] = f$x, $r[1] = 0, $r[2] = f$y;
return;
}
}
  $new() { { }
return this; }
}
class SeaCurrents {
  constructor() { this.belts = null; this.channels = []; }
  At_Vector2(at) { this.At_Vector2$(at.x, at.y); return new Vector2($r[0], $r[1]); }
  At_Vector2$(at$x, at$y) { let $1, $2; { this.At_Vector2_Boolean$(at$x, at$y, true), $1 = $r[0], $2 = $r[1], $r[0] = $1, $r[1] = $2;
return;
}
}
  At_Vector2_Boolean(at, streamNear) { this.At_Vector2_Boolean$(at.x, at.y, streamNear); return new Vector2($r[0], $r[1]); }
  At_Vector2_Boolean$(at$x, at$y, streamNear) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { (streamNear ? (this.Stream$(at$x, at$y), $3 = $r[0], $4 = $r[1], $1 = $3, $2 = $4) : ($1 = 0, $2 = 0));
let flow$x = $1, flow$y = $2;
for (let c of this.channels) { { let way; if ((($5 = c.a, $6 = $f(at$x - $5.x), $7 = $f(at$y - $5.y), $f($f($6 * $6) + $f($7 * $7))) > $f($f($f($f(c.ra + c.gap) + c.rb) + c.half) * $f($f($f(c.ra + c.gap) + c.rb) + c.half)))) { continue;
}let share = ($9 = this.ChannelShare(c, new Vector2(at$x, at$y), ($8 = { v: null })), (way = $8.v), $9);
if ((share > 0)) { $10 = c.speed, flow$x = $f(flow$x + $f($f(way.x * $10) * share)), flow$y = $f(flow$y + $f($f(way.y * $10) * share));
}}
}
$r[0] = flow$x, $r[1] = flow$y;
return;
}
}
  ChannelShare(c, at, way) { return this.ChannelShare$(c, at.x, at.y, way); }
  ChannelShare$(c, at$x, at$y, way) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { (way.v = c.way.$copy());
$1 = c.b, $2 = c.a;
let d$x = $f($1.x - $2.x), d$y = $f($1.y - $2.y);
let length = $f(Math.sqrt($f($f(d$x * d$x) + $f(d$y * d$y))));
let along$x = $f(d$x / length), along$y = $f(d$y / length);
$3 = c.a;
let off$x = $f(at$x - $3.x), off$y = $f(at$y - $3.y);
let s = $f($f(off$x * along$x) + $f(off$y * along$y));
let lateral = Math.abs($f($f(off$x * (-along$y)) + $f(off$y * along$x)));
let tail = $f(c.gap * 0.30000001192092896);
let inGap = ($7 = ($4 = $f($f($f(s - c.ra) + tail) / tail), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))), $11 = ($8 = $f($f($f($f(length - c.rb) + tail) - s) / tail), $9 = Mathf_Clamp01($8), $10 = $f($f($f($f((-2) * $9) * $9) * $9) + $f($f(3 * $9) * $9)), $f($f(1 * $10) + $f(0 * $f(1 - $10)))), (($7 < $11) ? $7 : $11));
let inWidth = $f(1 - ($12 = $f($f(lateral - c.half) / $f(0.5 * c.half)), $13 = Mathf_Clamp01($12), $14 = $f($f($f($f((-2) * $13) * $13) * $13) + $f($f(3 * $13) * $13)), $f($f(1 * $14) + $f(0 * $f(1 - $14)))));
return $f(Mathf_Clamp01(inGap) * Mathf_Clamp01(inWidth));
}
}
  FromMiddle(at, band) { return this.FromMiddle$(at.x, at.y, band); }
  FromMiddle$(at$x, at$y, band) { let $1; { let across = ($1 = this.belts.bands, $f($f($f(at$y - $1.offset) - $f(3000 * $f(Math.sin($f($f($f($f($f(at$x / 240000) * 3.1415927410125732) * 2) * $f($1.waves)) + $1.phase))))) / $1.width));
(band.v = $i(Math.floor(across)));
return $f(Math.abs($f($f(across - $f(band.v)) - 0.5)) * this.belts.width);
}
}
  Stream(at) { this.Stream$(at.x, at.y); return new Vector2($r[0], $r[1]); }
  Stream$(at$x, at$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15; { let band; let share = ($3 = ($2 = this.FromMiddle(new Vector2(at$x, at$y), ($1 = { v: null })), (band = $1.v), $2), $f(1 - ($4 = $f($f($3 - 1500) / 1000), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))))));
((share <= 0) ? ($7 = 0, $8 = 0) : ($11 = $f($f(($9 = this.belts.bands, $f(3000 * $f(Math.sin($f($f($f($f($f($f(at$x + 200) / 240000) * 3.1415927410125732) * 2) * $f($9.waves)) + $9.phase))))) - ($10 = this.belts.bands, $f(3000 * $f(Math.sin($f($f($f($f($f($f(at$x - 200) / 240000) * 3.1415927410125732) * 2) * $f($10.waves)) + $10.phase)))))) / 400), new Vector2(1, $11).normalized$(), $12 = $r[0], $13 = $r[1], (((band & 1) === 0) ? ($14 = (-$12), $15 = (-$13)) : ($14 = $12, $15 = $13)), $7 = $f($f($14 * 0.8999999761581421) * share), $8 = $f($f($15 * 0.8999999761581421) * share))), $r[0] = $7, $r[1] = $8;
return;
}
}
  StreamWay_Single_Boolean(x, trade) { this.StreamWay_Single_Boolean$(x, trade); return new Vector2($r[0], $r[1]); }
  StreamWay_Single_Boolean$(x, trade) { let $1, $2, $3, $4, $5, $6; { let slope = $f($f(($1 = this.belts.bands, $f(3000 * $f(Math.sin($f($f($f($f($f($f(x + 200) / 240000) * 3.1415927410125732) * 2) * $f($1.waves)) + $1.phase))))) - ($2 = this.belts.bands, $f(3000 * $f(Math.sin($f($f($f($f($f($f(x - 200) / 240000) * 3.1415927410125732) * 2) * $f($2.waves)) + $2.phase)))))) / 400);
new Vector2(1, slope).normalized$(), $3 = $r[0], $4 = $r[1];
let way$x = $3, way$y = $4;
(trade ? ($5 = (-way$x), $6 = (-way$y)) : ($5 = way$x, $6 = way$y)), $r[0] = $5, $r[1] = $6;
return;
}
}
  StreamWithin(at, reach) { return this.StreamWithin$(at.x, at.y, reach); }
  StreamWithin$(at$x, at$y, reach) { let $1; { return ($f($f(this.FromMiddle(new Vector2(at$x, at$y), ($1 = { v: null })) - $f(reach * $f(1 + $f($f(18849.556640625 * $f(this.belts.waves)) / 240000)))) - 1) < 2500);
}
}
}
class SeaCurrents_Channel {
  constructor() { this.a = new Vector2(); this.b = new Vector2(); this.gap = 0; this.half = 0; this.ra = 0; this.rb = 0; this.speed = 0; this.way = new Vector2(); }
}
class SeaWaves {
  constructor() { this.atX = 0; this.atZ = 0; this.bandNarrow = $made(24, () => 0); this.bandWide = $made(24, () => 0); this.bank = WaveBank_Unmade(); this.bend = null; this.calmed = 1; this.count = 0; this.drawn = 0; this.drawnWaves = $made(64, () => new SeaWaves_Wave()); this.drifts = SeaWaves_DriftsByDefault; this.flat = $made(64, () => new SeaWaves_FlatWave()); this.flatHere = $made(64, () => new SeaWaves_FlatWave()); this.floatA = $made(64, () => 0); this.meanPeriod = 2.5; this.meanToward = new Vector2(); this.phaseAcross = $made(64, () => 0); this.phaseHere = $made(64, () => 0); this.seamEast = false; this.seamNow = 0; this.shareNow = $made(64, () => 0); this.shared = 0; this.significant = 0; this.sortIndex = $made(560, () => 0); this.sortKey = $made(560, () => 0); this.storms = null; this.surfBlend = 0; this.surfPeriodA = 2.5; this.surfPeriodB = 3.125; this.surfPhaseA = 0; this.surfPhaseB = 0; this.surfWashA = 0; this.surfWashB = 0; this.swell = $made(15, () => new SeaWaves_Wave()); this.swellCount = 0; this.wholeA = $made(64, () => 0); this.windShadow = null; }
  AddSwell(angle, wavelength, a, phase) { let $1, $2, $3; { let k = $f(6.2831854820251465 / ((wavelength > 1) ? wavelength : 1));
let r = $f(angle * 0.01745329238474369);
$at(this.swell, ($3 = this.swellCount, (this.swellCount = ($3 + 1 | 0)), $3)).$set(($1 = new SeaWaves_Wave(), ($2 = $1.dir, $2.x = $f(Math.cos(r)), $2.y = $f(Math.sin(r)), $2), ($1.k = k), ($1.a = a), ($1.omega = $f(Math.sqrt($f(9.8100004196167 * k)))), ($1.phase0 = $f(phase * 6.2831854820251465)), ($1.tag = 0), $1));
}
}
  Advance(time, originX, originZ) { let $1, $2, $3, $4, $5, $6; { (this.atX = originX);
(this.atZ = originZ);
(this.seamEast = ((originX + World_By.x) >= (-3000)));
let otherX = (originX + (this.seamEast ? (-240000) : 240000));
{ let i = 0;
for (; (i < this.drawn); (i = (i + 1 | 0))) { let w = $at(this.drawnWaves, i);
$put(this.phaseHere, i, SeaWaves_PhaseAt(w, time, originX, originZ));
$put(this.phaseAcross, i, ((w.tag > 7.5) ? $at(this.phaseHere, i) : SeaWaves_PhaseAt(w, time, otherX, originZ)));
}
}
let rung = Mathf_Clamp_Single_Single_Single($f($f(Math.log($f(this.meanPeriod / 2.5))) / $f(Math.log(1.25))), 0, 10);
let low = ($1 = $i(rung), (($1 < 9) ? $1 : 9));
(this.surfPeriodA = $f(2.5 * $f(Math.pow(1.25, $f(low)))));
(this.surfPeriodB = $f(this.surfPeriodA * 1.25));
(this.surfBlend = ($2 = Mathf_Clamp01($f($f($f(rung - $f(low)) - 0.25) / 0.5)), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4)))));
(this.surfPhaseA = ((time / this.surfPeriodA) - Math.floor((time / this.surfPeriodA))));
(this.surfPhaseB = ((time / this.surfPeriodB) - Math.floor((time / this.surfPeriodB))));
(this.surfWashA = ($5 = Math.floor((time / this.surfPeriodA)), ($5 - (Math.floor(($5 / 4096)) * 4096))));
(this.surfWashB = ($6 = Math.floor((time / this.surfPeriodB)), ($6 - (Math.floor(($6 / 4096)) * 4096))));
}
}
  BandSpreads(windAngle, lp, narrow) { let $1, $2, $3, $4; { $clear(this.bandWide, () => 0, 0, 24);
$clear(this.bandNarrow, () => 0, 0, 24);
let bankLength = this.bank.Lengths;
let bankAngle = this.bank.Angles;
{ let i = 0;
for (; (i < 560); (i = (i + 1 | 0))) { let off = ($1 = Mathf_DeltaAngle(windAngle, $seen(bankAngle, i)), Math.abs($1));
if ((off >= 90)) { continue;
}let c = $f(Math.cos($f(off * 0.01745329238474369)));
let n = ($2 = Mathf_Clamp01($f($seen(bankLength, i) / lp)), $f(2 + $f($f(6 - 2) * Mathf_Clamp01($2))));
($3 = ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0)), $put(this.bandWide, $3, $f($at(this.bandWide, $3) + $f(Math.pow(c, n)))));
($4 = ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0)), $put(this.bandNarrow, $4, $f($at(this.bandNarrow, $4) + $f(Math.pow(c, $f(n * narrow))))));
}
}
}
}
  Bank_Int32(seed) { { if ((this.bank.Made && (this.bank.Seed === seed))) { return;
}(this.bank = new WaveBank().$new_Int32(seed));
}
}
  Build(seed, weather) { { this.Bank_Int32(seed);
let energy = $made(560, () => 0);
this.WindSea(weather, energy);
this.Set(energy, weather);
}
}
  Calm(share) { { if ((share === this.calmed)) { return;
}if ((this.calmed === 1)) { $copies(this.floatA, 0, this.wholeA, 0, this.drawn, false);
}(this.calmed = share);
{ let i = 0;
for (; (i < this.drawn); (i = (i + 1 | 0))) { $put(this.floatA, i, $f($at(this.wholeA, i) * share));
}}
}
}
  Displaced(x0) { this.Displaced$(x0.x, x0.y); return new Vector3($r[0], $r[1], $r[2]); }
  Displaced$(x0$x, x0$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19; { ((this.seamNow <= 0) ? (this.DisplacedBy$(this.phaseHere, x0$x, x0$y), $4 = $r[0], $5 = $r[1], $6 = $r[2], $1 = $4, $2 = $5, $3 = $6) : (((this.seamNow >= 1) ? (this.DisplacedBy$(this.phaseAcross, x0$x, x0$y), $10 = $r[0], $11 = $r[1], $12 = $r[2], $7 = $10, $8 = $11, $9 = $12) : (this.DisplacedBy$(this.phaseHere, x0$x, x0$y), $13 = $r[0], $14 = $r[1], $15 = $r[2], this.DisplacedBy$(this.phaseAcross, x0$x, x0$y), $16 = $r[0], $17 = $r[1], $18 = $r[2], $19 = this.seamNow, $7 = $f($13 + $f($f($16 - $13) * $19)), $8 = $f($14 + $f($f($17 - $14) * $19)), $9 = $f($15 + $f($f($18 - $15) * $19)))), $1 = $7, $2 = $8, $3 = $9)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
  DisplacedBy(phase, x0) { this.DisplacedBy$(phase, x0.x, x0.y); return new Vector3($r[0], $r[1], $r[2]); }
  DisplacedBy$(phase, x0$x, x0$y) { { let o$x = 0, o$y = 0, o$z = 0;
{ let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { let w = $at(this.drawnWaves, i);
let f = $f($f(w.k * $f($f(w.dir.x * x0$x) + $f(w.dir.y * x0$y))) - $at(phase, i));
let c = $f(Math.cos(f));
let s = $f(Math.sin(f));
let a = $f($at(this.floatA, i) * ((i < this.shared) ? $at(this.shareNow, i) : 1));
(o$x = $f(o$x + $f($f($f(w.q * a) * w.dir.x) * c)));
(o$z = $f(o$z + $f($f($f(w.q * a) * w.dir.y) * c)));
(o$y = $f(o$y + $f(a * s)));
}
}
$r[0] = o$x, $r[1] = o$y, $r[2] = o$z;
return;
}
}
  Flatten(into, i, a) { { let w = $at(this.drawnWaves, i);
let qa = $f(w.q * a);
(into.k = w.k);
(into.dirX = w.dir.x);
(into.dirZ = w.dir.y);
(into.sideX = $f(qa * w.dir.x));
(into.sideZ = $f(qa * w.dir.y));
(into.up = a);
(into.flowX = $f($f(a * w.dir.x) * w.omega));
(into.flowZ = $f($f(a * w.dir.y) * w.omega));
(into.flowDown = $f(a * w.omega));
}
}
  FlowBy_Singles_Vector2_Single(phase, xz, rough) { this.FlowBy_Singles_Vector2_Single$(phase, xz.x, xz.y, rough); return new Vector2($r[0], $r[1]); }
  FlowBy_Singles_Vector2_Single$(phase, xz$x, xz$y, rough) { { let x = 0;
let z = 0;
{ let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { let w = $at(this.drawnWaves, i);
let a = $f($f($at(this.floatA, i) * ((i < this.shared) ? $at(this.shareNow, i) : 1)) * rough);
let s = $f($sin($f($f(w.k * $f($f(w.dir.x * xz$x) + $f(w.dir.y * xz$y))) - $at(phase, i))) + $f($f(0.5 * a) * w.k));
(x = $f(x + $f($f($f(a * w.dir.x) * w.omega) * s)));
(z = $f(z + $f($f($f(a * w.dir.y) * w.omega) * s)));
}
}
$r[0] = x, $r[1] = z;
return;
}
}
  GatherSets(energy, lp, sets) { let $1, $2, $3, $4; { let open = 208;
let bankLength = this.bank.Lengths;
let gathered = 0;
let spike = 0;
{ let i = 0;
for (; (i < open); (i = (i + 1 | 0))) { let take = $f($f($at(energy, i) * sets) * ($1 = $f($f($f($seen(bankLength, i) / lp) - 0.30000001192092896) / 0.11999999731779099), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
$put(energy, i, $f($at(energy, i) - take));
(gathered = $f(gathered + take));
}
}
{ let i = open;
for (; (i < 560); (i = (i + 1 | 0))) { $put(energy, i, $f($at(energy, i) * $f(Math.exp($f((-0.5) * ($4 = $f($f(Math.log($f($seen(bankLength, i) / lp))) / 0.07999999821186066), $f($4 * $4)))))));
(spike = $f(spike + $at(energy, i)));
}
}
let into = ((spike > 9.999999960041972E-13) ? $f(gathered / spike) : 0);
{ let i = open;
for (; (i < 560); (i = (i + 1 | 0))) { $put(energy, i, $f($at(energy, i) * into));
}}
}
}
  HeightBy_Singles_Vector2(phase, x0) { return this.HeightBy_Singles_Vector2$(phase, x0.x, x0.y); }
  HeightBy_Singles_Vector2$(phase, x0$x, x0$y) { { let height = 0;
let v$x = 0, v$y = 0, v$z = 0;
{ let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { let w = $at(this.drawnWaves, i);
let f = $f($f(w.k * $f($f(w.dir.x * x0$x) + $f(w.dir.y * x0$y))) - $at(phase, i));
let c = $f(Math.cos(f));
let s = $f(Math.sin(f));
let a = $f($at(this.floatA, i) * ((i < this.shared) ? $at(this.shareNow, i) : 1));
(height = $f(height + $f(a * s)));
(v$x = $f(v$x + $f($f($f(a * w.dir.x) * w.omega) * s)));
(v$z = $f(v$z + $f($f($f(a * w.dir.y) * w.omega) * s)));
(v$y = $f(v$y - $f($f(a * w.omega) * c)));
}
}
return [height, new Vector3(v$x, v$y, v$z)];
}
}
  Sample(xz, iterations, rough) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33; const $quick = $sampleOne(this, xz, iterations, rough, Vector3); if ($quick !== undefined) return $quick; { let height, v; let x0$x = xz.x, x0$y = xz.y;
let d$x = 0, d$y = 0, d$z = 0;
this.Shares_Vector2$(xz.x, xz.y);
{ let i = 0;
for (; (i < iterations); (i = (i + 1 | 0))) { ((this.seamNow <= 0) ? (this.DisplacedBy$(this.phaseHere, x0$x, x0$y), $4 = $r[0], $5 = $r[1], $6 = $r[2], $1 = $4, $2 = $5, $3 = $6) : (((this.seamNow >= 1) ? (this.DisplacedBy$(this.phaseAcross, x0$x, x0$y), $10 = $r[0], $11 = $r[1], $12 = $r[2], $7 = $10, $8 = $11, $9 = $12) : (this.DisplacedBy$(this.phaseHere, x0$x, x0$y), $13 = $r[0], $14 = $r[1], $15 = $r[2], this.DisplacedBy$(this.phaseAcross, x0$x, x0$y), $16 = $r[0], $17 = $r[1], $18 = $r[2], $19 = this.seamNow, $7 = $f($13 + $f($f($16 - $13) * $19)), $8 = $f($14 + $f($f($17 - $14) * $19)), $9 = $f($15 + $f($f($18 - $15) * $19)))), $1 = $7, $2 = $8, $3 = $9)), d$x = $f($1 * rough), d$y = $f($2 * rough), d$z = $f($3 * rough);
x0$x = $f(xz.x - d$x), x0$y = $f(xz.y - d$z);
}
}
($20 = ((this.seamNow <= 0) ? this.HeightBy_Singles_Vector2$(this.phaseHere, x0$x, x0$y) : ((this.seamNow >= 1) ? this.HeightBy_Singles_Vector2$(this.phaseAcross, x0$x, x0$y) : SeaWaves_Faded(this.HeightBy_Singles_Vector2$(this.phaseHere, x0$x, x0$y), this.HeightBy_Singles_Vector2$(this.phaseAcross, x0$x, x0$y), this.seamNow))), (height = $20[0]), (v = $20[1]));
if (!this.drifts) { return [$f(height * rough), new Vector3($f(v.x * rough), $f(v.y * rough), $f(v.z * rough))];
}((this.seamNow <= 0) ? (this.FlowBy_Singles_Vector2_Single$(this.phaseHere, xz.x, xz.y, rough), $23 = $r[0], $24 = $r[1], $21 = $23, $22 = $24) : (((this.seamNow >= 1) ? (this.FlowBy_Singles_Vector2_Single$(this.phaseAcross, xz.x, xz.y, rough), $27 = $r[0], $28 = $r[1], $25 = $27, $26 = $28) : (this.FlowBy_Singles_Vector2_Single$(this.phaseHere, xz.x, xz.y, rough), $29 = $r[0], $30 = $r[1], this.FlowBy_Singles_Vector2_Single$(this.phaseAcross, xz.x, xz.y, rough), $31 = $r[0], $32 = $r[1], $33 = this.seamNow, $25 = $f($29 + $f($f($31 - $29) * $33)), $26 = $f($30 + $f($f($32 - $30) * $33)))), $21 = $25, $22 = $26));
let flow$x = $21, flow$y = $22;
return [$f(height * rough), new Vector3(flow$x, $f(v.y * rough), flow$y)];
}
}
  SampleMany(places, n, height, velocity, level) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31; { { let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { this.Flatten($at(this.flat, i), i, $at(this.floatA, i));
$at(this.flatHere, i).$set($copy($at(this.flat, i).$copy()));
}
}
let sampled = false;
$sampleSideBySide(this, places, n, height, velocity, level, { get v() { return sampled; }, set v($q) { (sampled = $q); } });
if (sampled) { return;
}let phaseNow = $span(this.phaseHere, 0, this.count);
let phaseThere = $span(this.phaseAcross, 0, this.count);
let stale = 0;
let low = ((n > 0) ? ((this.windShadow != null) ? ($1 = $f((this.atX + $at(places, 0).x)), $2 = $f((this.atZ + $at(places, 0).z)), ($3 = $f(this.windShadow.At$($1, $2)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($3))))) : 1) : 1);
{ let p = 0;
for (; (p < n); (p = (p + 1 | 0))) { let h, v; let xz$x = $at(places, p).x, xz$y = $at(places, p).z;
this.Shares_Vector2_Single$(xz$x, xz$y, low);
{ let i = this.shared;
for (; (i < stale); (i = (i + 1 | 0))) { $at(this.flatHere, i).$set($copy($at(this.flat, i).$copy()));
}}
{ let i = 0;
for (; (i < this.shared); (i = (i + 1 | 0))) { this.Flatten($at(this.flatHere, i), i, $f($at(this.floatA, i) * $at(this.shareNow, i)));
}}
(stale = this.shared);
let here = $span(((this.shared > 0) ? this.flatHere : this.flat), 0, this.count);
let x0$x = xz$x, x0$y = xz$y;
{ let step = 0;
for (; (step < 4); (step = (step + 1 | 0))) { ((this.seamNow <= 0) ? (SeaWaves_SideBy$(here, phaseNow, x0$x, x0$y), $6 = $r[0], $7 = $r[1], $4 = $6, $5 = $7) : (((this.seamNow >= 1) ? (SeaWaves_SideBy$(here, phaseThere, x0$x, x0$y), $10 = $r[0], $11 = $r[1], $8 = $10, $9 = $11) : (SeaWaves_SideBy$(here, phaseNow, x0$x, x0$y), $12 = $r[0], $13 = $r[1], SeaWaves_SideBy$(here, phaseThere, x0$x, x0$y), $14 = $r[0], $15 = $r[1], $16 = this.seamNow, $8 = $f($12 + $f($f($14 - $12) * $16)), $9 = $f($13 + $f($f($15 - $13) * $16)))), $4 = $8, $5 = $9));
let side$x = $4, side$y = $5;
x0$x = $f(xz$x - side$x), x0$y = $f(xz$y - side$y);
}
}
($17 = ((this.seamNow <= 0) ? SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseNow, x0$x, x0$y) : ((this.seamNow >= 1) ? SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseThere, x0$x, x0$y) : SeaWaves_Faded(SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseNow, x0$x, x0$y), SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseThere, x0$x, x0$y), this.seamNow))), (h = $17[0]), (v = $copy($17[1])));
$put(height, p, $f(level + h));
if (this.drifts) { ((this.seamNow <= 0) ? (SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseNow, xz$x, xz$y), $20 = $r[0], $21 = $r[1], $18 = $20, $19 = $21) : (((this.seamNow >= 1) ? (SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseThere, xz$x, xz$y), $24 = $r[0], $25 = $r[1], $22 = $24, $23 = $25) : (SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseNow, xz$x, xz$y), $26 = $r[0], $27 = $r[1], SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phaseThere, xz$x, xz$y), $28 = $r[0], $29 = $r[1], $30 = this.seamNow, $22 = $f($26 + $f($f($28 - $26) * $30)), $23 = $f($27 + $f($f($29 - $27) * $30)))), $18 = $22, $19 = $23));
let flow$x = $18, flow$y = $19;
(v.x = flow$x);
(v.z = flow$y);
}
$31 = $at(velocity, p), $31.x = v.x, $31.y = v.y, $31.z = v.z;
}
}
}
}
  SeamShare(worldX) { { let u = ((worldX + World_By.x) + (this.seamEast ? 0 : 240000));
let t = ((u - 97000) / 40000);
let s = ((t <= 0) ? 0 : ((t >= 1) ? 1 : $f(((t * t) * (3 - (2 * t))))));
return (this.seamEast ? s : $f(1 - s));
}
}
  Set(energy, weather) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28; { (this.swellCount = 0);
if ((weather.swellHeight > 0.009999999776482582)) { let a = $f(weather.swellHeight * 0.5);
let angle = ((($1 = weather.swellToward, $2 = $1.x, $3 = $1.y, $f($f($2 * $2) + $f($3 * $3))) > 9.999999974752427E-07) ? $f($f(Math.atan2(weather.swellToward.y, weather.swellToward.x)) * 57.295780181884766) : 0);
this.AddSwell(angle, weather.swellLength, $f(a * 0.8399999737739563), Seeded_Unit_Int32_Int32(this.bank.Seed, 99));
this.AddSwell($f(angle + 6), $f(weather.swellLength * 1.1200000047683716), $f(a * 0.41999998688697815), Seeded_Unit_Int32_Int32(this.bank.Seed, 98));
this.AddSwell($f(angle - 5), $f(weather.swellLength * 0.8999999761581421), $f(a * 0.3499999940395355), Seeded_Unit_Int32_Int32(this.bank.Seed, 97));
{ let i = 0;
for (; (i < this.swellCount); (i = (i + 1 | 0))) { ($at(this.swell, i).tag = 1);
}}
if ((this.bend != null)) { { let i = 0;
for (; (i < this.bend.count); (i = (i + 1 | 0))) { { let side = 1;
for (; (side >= (-1)); (side = (side - 2 | 0))) { $4 = this.bend.toward, $5 = $4.x, $6 = $4.y, $7 = $f(Math.cos(0.5235987901687622)), $8 = $f(Math.sin(0.5235987901687622)), $9 = (-$6), $10 = $f($f(side) * $8);
let way$x = $f($f($5 * $7) - $f($9 * $10)), way$y = $f($f($6 * $7) - $f($5 * $10));
this.AddSwell($f($f(Math.atan2(way$y, way$x)) * 57.295780181884766), weather.swellLength, $f(a * 0.8399999737739563), $f(SwellBend_BentPhase($at(this.bend.islands, i), $f(side)) / 6.2831854820251465));
($at(this.swell, (this.swellCount - 1 | 0)).tag = $f($f(2 + $f(2 * $f(i))) + (($f(side) > 0) ? 0 : 1)));
}
}
}}
}}
if ((this.storms != null)) { { let i = 0;
for (; (i < this.storms.count); (i = (i + 1 | 0))) { { let band = 0;
for (; (band < 2); (band = (band + 1 | 0))) { let toward, length, a, phase; ($11 = this.storms.Wave(i, band), (toward = $11[0]), (length = $11[1]), (a = $11[2]), (phase = $11[3]));
if ((a < 0.0010000000474974513)) { continue;
}this.AddSwell($f($f(Math.atan2(toward.y, toward.x)) * 57.295780181884766), length, a, $f(phase / 6.2831854820251465));
($at(this.swell, (this.swellCount - 1 | 0)).tag = $f(((8 + Math.imul(i, 2) | 0) + band | 0)));
}
}
}}
}{ let i = 0;
for (; (i < 560); (i = (i + 1 | 0))) { $put(this.sortKey, i, (-$at(energy, i)));
$put(this.sortIndex, i, i);
}
}
$sorts(this.sortKey, $less, this.sortIndex);
let room = (64 - this.swellCount | 0);
let floatRoom = (64 - this.swellCount | 0);
let drawCut = $f(Math.sqrt(($12 = (-$at(this.sortKey, room)), ((0 > $12) ? 0 : $12))));
let floatCut = $f(Math.sqrt(($13 = (-$at(this.sortKey, floatRoom)), ((0 > $13) ? 0 : $13))));
(this.drawn = 0);
let steep = 0;
let sumSq = 0;
{ let i = 0;
for (; (i < this.swellCount); (i = (i + 1 | 0))) { $at(this.drawnWaves, this.drawn).$set($copy($at(this.swell, i).$copy()));
$put(this.floatA, ($14 = this.drawn, (this.drawn = ($14 + 1 | 0)), $14), $at(this.swell, i).a);
if (($15 = $at(this.swell, i).tag, (($15 > 1.5) && ($15 < 7.5)))) { continue;
}(steep = $f(steep + $f($f($f($at(this.swell, i).a * $at(this.swell, i).k) * $at(this.swell, i).a) * $at(this.swell, i).k)));
(sumSq = $f(sumSq + $f($at(this.swell, i).a * $at(this.swell, i).a)));
}
}
(this.count = this.swellCount);
(this.calmed = 1);
{ let n = 0;
for (; (n < room); (n = (n + 1 | 0))) { let a = $f(Math.sqrt(($16 = (-$at(this.sortKey, n)), ((0 > $16) ? 0 : $16))));
(a = $f(a * ((drawCut <= 0) ? 1 : Mathf_Clamp01($f($f(a - drawCut) / drawCut)))));
if ((a < 9.999999747378752E-05)) { break;
}let w = $seen(this.bank.Waves, $at(this.sortIndex, n)).$copy();
(w.a = a);
$at(this.drawnWaves, this.drawn).$set($copy(w.$copy()));
$put(this.floatA, this.drawn, ((floatRoom >= room) ? a : ((n < floatRoom) ? $f(a * ((floatCut <= 0) ? 1 : Mathf_Clamp01($f($f(a - floatCut) / floatCut)))) : 0)));
if (($at(this.floatA, this.drawn) > 9.999999747378752E-05)) { (this.count = (this.drawn + 1 | 0));
}(this.drawn = (this.drawn + 1 | 0));
(steep = $f(steep + $f($f($f(a * w.k) * a) * w.k)));
(sumSq = $f(sumSq + $f(a * a)));
}
}
(this.significant = $f(4 * $f(Math.sqrt($f(sumSq * 0.5)))));
let weighed = 0;
let periods = 0;
{ let i = 0;
for (; (i < this.drawn); (i = (i + 1 | 0))) { let e = (($17 = $at(this.drawnWaves, i).tag, (($17 > 1.5) && ($17 < 7.5))) ? 0 : $f($at(this.drawnWaves, i).a * $at(this.drawnWaves, i).a));
(weighed = $f(weighed + e));
(periods = $f(periods + $f($f($f(e * 2) * 3.1415927410125732) / $at(this.drawnWaves, i).omega)));
}
}
(this.meanPeriod = ((weighed > 9.999999717180685E-10) ? $f(periods / weighed) : 2.5));
$18 = this.meanToward, $18.x = 0, $18.y = 0;
{ let i = 0;
for (; (i < this.drawn); (i = (i + 1 | 0))) { if (!($19 = $at(this.drawnWaves, i).tag, (($19 > 1.5) && ($19 < 7.5)))) { $20 = this.meanToward, $21 = $at(this.drawnWaves, i).dir, $22 = $f($at(this.drawnWaves, i).a * $at(this.drawnWaves, i).a), $23 = this.meanToward, $23.x = $f($20.x + $f($21.x * $22)), $23.y = $f($20.y + $f($21.y * $22));
}}}
if ((weighed > 9.999999717180685E-10)) { $24 = this.meanToward, $25 = this.meanToward, $25.x = $f($24.x / weighed), $25.y = $f($24.y / weighed);
}let usual = $f(Math.sqrt($f(steep * 0.5)));
let q = ((usual > 9.999999974752427E-07) ? ($28 = $f($f(($27 = Mathf_Clamp01($f(($26 = $f(weather.windStrength - weather.seaBelow), ((0 > $26) ? 0 : $26)) - 4)), $f(1 + $f($f(0.949999988079071 - 1) * Mathf_Clamp01($27)))) * SeaWaves_Chop(this.significant)) / $f(3 * usual)), (($28 < 4) ? $28 : 4)) : 0);
this.SetSharpness(q);
}
}
  SetSharpness(q) { { { let i = 0;
for (; (i < this.drawn); (i = (i + 1 | 0))) { ($at(this.drawnWaves, i).q = q);
}}
}
}
  Share_Single_Vector2(tag, world) { return this.Share_Single_Vector2$(tag, world.x, world.y); }
  Share_Single_Vector2$(tag, world$x, world$y) { let $1, $2, $3, $4; { if ((tag < 0.5)) { return ((this.windShadow != null) ? ($1 = $f(this.windShadow.At$(world$x, world$y)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($1)))) : 1);
}if ((tag > 7.5)) { return ((this.storms != null) ? ($2 = this.storms, $3 = ($i($f(tag + 0.5)) - 8 | 0), $4 = ($3 / 2 | 0), ((($3 >= 0) && ($4 < $2.count)) ? $at($2.lees, $4).Lee_Vector2$(world$x, world$y) : 0)) : 1);
}return ((this.bend != null) ? this.bend.Share$(tag, world$x, world$y) : 1);
}
}
  ShareNow(i) { { return ((i < this.shared) ? $at(this.shareNow, i) : 1);
}
}
  Shares_Vector2(x0) { return this.Shares_Vector2$(x0.x, x0.y); }
  Shares_Vector2$(x0$x, x0$y) { let $1, $2, $3; { this.Shares_Vector2_Single$(x0$x, x0$y, ((this.windShadow != null) ? ($1 = $f((this.atX + x0$x)), $2 = $f((this.atZ + x0$y)), ($3 = $f(this.windShadow.At$($1, $2)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($3))))) : 1));
}
}
  Shares_Vector2_Single(x0, low) { return this.Shares_Vector2_Single$(x0.x, x0.y, low); }
  Shares_Vector2_Single$(x0$x, x0$y, low) { let $1, $2, $3; { (this.shared = 0);
(this.seamNow = ($1 = (((this.atX + x0$x) + World_By.x) + (this.seamEast ? 0 : 240000)), $2 = (($1 - 97000) / 40000), $3 = (($2 <= 0) ? 0 : (($2 >= 1) ? 1 : $f((($2 * $2) * (3 - (2 * $2)))))), (this.seamEast ? $3 : $f(1 - $3))));
if ((((this.bend == null) && (this.storms == null)) && (this.windShadow == null))) { return;
}let world$x = $f((this.atX + x0$x)), world$y = $f((this.atZ + x0$y));
{ let i = 0;
for (; ((i < this.count) && ($at(this.drawnWaves, i).tag > 0.5)); (i = (i + 1 | 0))) { $put(this.shareNow, i, this.Share_Single_Vector2$($at(this.drawnWaves, i).tag, world$x, world$y));
(this.shared = (i + 1 | 0));
}
}
if ((low === 1)) { return;
}{ for (; (this.shared < this.count); (this.shared = (this.shared + 1 | 0))) { $put(this.shareNow, this.shared, low);
}}
}
}
  Sheltered(world) { return this.Sheltered$(world.x, world.y); }
  Sheltered$(world$x, world$y) { let $1; { return ((this.windShadow != null) ? ($1 = $f(this.windShadow.At$(world$x, world$y)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($1)))) : 1);
}
}
  ShelteredHere(x0) { return this.ShelteredHere$(x0.x, x0.y); }
  ShelteredHere$(x0$x, x0$y) { let $1, $2, $3; { return ((this.windShadow != null) ? ($1 = $f((this.atX + x0$x)), $2 = $f((this.atZ + x0$y)), ($3 = $f(this.windShadow.At$($1, $2)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($3))))) : 1);
}
}
  WindSea(weather, energy) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { let hs, lp; ($1 = SeaWaves_ForStrength(($2 = $f(weather.windStrength - weather.seaBelow), ((0 > $2) ? 0 : $2))), (hs = $1[0]), (lp = $1[1]));
let windAngle = $f($f(Math.atan2(weather.windToward.y, weather.windToward.x)) * 57.295780181884766);
let narrow = ($4 = ($3 = $f(weather.windStrength - weather.seaBelow), ((0 > $3) ? 0 : $3)), $f(($5 = Mathf_Clamp01($f($4 - 4)), $f(1 + $f($f(7 - 1) * Mathf_Clamp01($5)))) + $f(2 * Mathf_Clamp01($f($4 - 5)))));
let sets = Mathf_Clamp01($f(($6 = $f(weather.windStrength - weather.seaBelow), ((0 > $6) ? 0 : $6)) - 4));
if ((narrow !== 1)) { this.BandSpreads(windAngle, lp, narrow);
}let bankLength = this.bank.Lengths;
let bankAngle = this.bank.Angles;
let sum = 0;
{ let i = 0;
for (; (i < 560); (i = (i + 1 | 0))) { if (((sets <= 0) && (i >= 208))) { $put(energy, i, 0);
continue;
}
let x = $f($seen(bankLength, i) / lp);
let shape = ((x <= 1) ? $f(Math.pow(x, 2.200000047683716)) : $f(Math.exp($f($f((-$f(x - 1)) * $f(x - 1)) / 0.09000000357627869))));
let off = ($7 = Mathf_DeltaAngle(windAngle, $seen(bankAngle, i)), Math.abs($7));
let e = ((off < 90) ? $f(shape * ($8 = $f(Math.cos($f(off * 0.01745329238474369))), $10 = $f(($9 = Mathf_Clamp01(x), $f(2 + $f($f(6 - 2) * Mathf_Clamp01($9)))) * narrow), $f(Math.pow($8, $10)))) : 0);
if (((narrow !== 1) && ($at(this.bandNarrow, ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0))) > 0))) { (e = $f(e * $f($at(this.bandWide, ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0))) / $at(this.bandNarrow, ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0))))));
}$put(energy, i, e);
}
}
if ((sets > 0)) { this.GatherSets(energy, lp, sets);
}{ let i = 0;
for (; (i < 560); (i = (i + 1 | 0))) { (sum = $f(sum + $at(energy, i)));
}}
let scale = ((sum > 9.999999717180685E-10) ? $f($f(hs * hs) / $f(8 * sum)) : 0);
{ let i = 0;
for (; (i < 560); (i = (i + 1 | 0))) { $put(energy, i, $f($at(energy, i) * scale));
}}
}
}
  get phase() { { return $span(this.phaseHere);
}
}
  get waves() { { return $span(this.drawnWaves);
}
}
}
class SeaWaves_FlatWave {
  constructor() { this.dirX = 0; this.dirZ = 0; this.flowDown = 0; this.flowX = 0; this.flowZ = 0; this.k = 0; this.sideX = 0; this.sideZ = 0; this.up = 0; }
  $copy() { const o = new SeaWaves_FlatWave(); o.dirX = this.dirX; o.dirZ = this.dirZ; o.flowDown = this.flowDown; o.flowX = this.flowX; o.flowZ = this.flowZ; o.k = this.k; o.sideX = this.sideX; o.sideZ = this.sideZ; o.up = this.up; return o; }
  $set(o) { this.dirX = o.dirX; this.dirZ = o.dirZ; this.flowDown = o.flowDown; this.flowX = o.flowX; this.flowZ = o.flowZ; this.k = o.k; this.sideX = o.sideX; this.sideZ = o.sideZ; this.up = o.up; }
}
class SeaWaves_Wave {
  constructor() { this.a = 0; this.dir = new Vector2(); this.k = 0; this.omega = 0; this.phase0 = 0; this.q = 0; this.tag = 0; }
  $copy() { const o = new SeaWaves_Wave(); o.a = this.a; o.dir = $copy(this.dir); o.k = this.k; o.omega = this.omega; o.phase0 = this.phase0; o.q = this.q; o.tag = this.tag; return o; }
  $set(o) { this.a = o.a; this.dir = $copy(o.dir); this.k = o.k; this.omega = o.omega; this.phase0 = o.phase0; this.q = o.q; this.tag = o.tag; }
}
class SeaWeather {
  constructor() { this.gusts = 0; this.seaBelow = 0; this.still = 0; this.swellHeight = 0; this.swellLength = 0; this.swellToward = new Vector2(); this.windStrength = 0; this.windToward = new Vector2(); }
  $copy() { const o = new SeaWeather(); o.gusts = this.gusts; o.seaBelow = this.seaBelow; o.still = this.still; o.swellHeight = this.swellHeight; o.swellLength = this.swellLength; o.swellToward = $copy(this.swellToward); o.windStrength = this.windStrength; o.windToward = $copy(this.windToward); return o; }
  $set(o) { this.gusts = o.gusts; this.seaBelow = o.seaBelow; this.still = o.still; this.swellHeight = o.swellHeight; this.swellLength = o.swellLength; this.swellToward = $copy(o.swellToward); this.windStrength = o.windStrength; this.windToward = $copy(o.windToward); }
  get FeltSpeed() { let $1, $2, $3, $4; { return ((this.windStrength >= 1) ? SeaWeather_Table(SeaWeather_Speeds, this.windStrength) : ($1 = $f($at(SeaWeather_Speeds, 0) * $f(1 - Mathf_Clamp01(this.still))), $2 = $at(SeaWeather_Speeds, 1), $4 = ($3 = this.windStrength, ((0 > $3) ? 0 : $3)), $f($1 + $f($f($2 - $1) * Mathf_Clamp01($4)))));
}
}
  get SeaStrength() { let $1; { return ($1 = $f(this.windStrength - this.seaBelow), ((0 > $1) ? 0 : $1));
}
}
  get Wind() { this.Wind$(); return new Vector3($r[0], $r[1], $r[2]); }
  Wind$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { ((($1 = this.windToward, $2 = $1.x, $3 = $1.y, $f($f($2 * $2) + $f($3 * $3))) > 9.999999974752427E-07) ? (this.windToward.normalized$(), $6 = $r[0], $7 = $r[1], $4 = $6, $5 = $7) : ($4 = 1, $5 = 0));
let d$x = $4, d$y = $5;
$12 = ((this.windStrength >= 1) ? SeaWeather_Table(SeaWeather_Speeds, this.windStrength) : ($8 = $f($at(SeaWeather_Speeds, 0) * $f(1 - Mathf_Clamp01(this.still))), $9 = $at(SeaWeather_Speeds, 1), $11 = ($10 = this.windStrength, ((0 > $10) ? 0 : $10)), $f($8 + $f($f($9 - $8) * Mathf_Clamp01($11))))), $r[0] = $f(d$x * $12), $r[1] = $f(0 * $12), $r[2] = $f(d$y * $12);
return;
}
}
  get WindSpeed() { { return SeaWeather_Table(SeaWeather_Speeds, this.windStrength);
}
}
}
class ShipPlan_Box {
  constructor(xMax = 0, xMin = 0, zMax = 0, zMin = 0) { this.xMax = xMax; this.xMin = xMin; this.zMax = zMax; this.zMin = zMin; }
  $copy() { return new ShipPlan_Box(this.xMax, this.xMin, this.zMax, this.zMin); }
  $set(o) { this.xMax = o.xMax; this.xMin = o.xMin; this.zMax = o.zMax; this.zMin = o.zMin; }
  $new(xMin, zMin, xMax, zMax) { { (this.xMin = xMin);
(this.zMin = zMin);
(this.xMax = xMax);
(this.zMax = zMax);
}
return this; }
  get MiddleX() { { return $f($f(this.xMin + this.xMax) * 0.5);
}
}
  get MiddleZ() { { return $f($f(this.zMin + this.zMax) * 0.5);
}
}
}
class ShipPlan_Door {
  constructor() { this.high = 0; this.name = null; this.one = null; this.other = null; this.width = 0; this.x = 0; this.z = 0; }
  $copy() { const o = new ShipPlan_Door(); o.high = this.high; o.name = this.name; o.one = this.one; o.other = this.other; o.width = this.width; o.x = this.x; o.z = this.z; return o; }
  $set(o) { this.high = o.high; this.name = o.name; this.one = o.one; this.other = o.other; this.width = o.width; this.x = o.x; this.z = o.z; }
  $new(name, one, other, x, z, width, high) { { (this.name = name);
(this.one = one);
(this.other = other);
(this.x = x);
(this.z = z);
(this.width = width);
(this.high = high);
}
return this; }
  Side(r) { this.Side$(r); return new Vector3($r[0], $r[1], $r[2]); }
  Side$(r) { { $r[0] = this.x, $r[1] = r.floor, $r[2] = $f(this.z + ((r.aft >= $f(this.z - 0.009999999776482582)) ? 0.5 : (-0.5)));
return;
}
}
}
class ShipPlan_Ladder {
  constructor() { this.foot = new Vector3(); this.head = new Vector3(); this.mast = null; this.side = 0; this.stand = new Vector3(); }
  $copy() { const o = new ShipPlan_Ladder(); o.foot = $copy(this.foot); o.head = $copy(this.head); o.mast = this.mast; o.side = this.side; o.stand = $copy(this.stand); return o; }
  $set(o) { this.foot = $copy(o.foot); this.head = $copy(o.head); this.mast = o.mast; this.side = o.side; this.stand = $copy(o.stand); }
  $new(mast, side, foot, head, stand) { let $1, $2, $3; { (this.mast = mast);
(this.side = side);
$1 = this.foot, $1.x = foot.x, $1.y = foot.y, $1.z = foot.z;
$2 = this.head, $2.x = head.x, $2.y = head.y, $2.z = head.z;
$3 = this.stand, $3.x = stand.x, $3.y = stand.y, $3.z = stand.z;
}
return this; }
}
class ShipPlan_Mast {
  constructor() { this.bracedShort = 0; this.diameter = 0; this.index = 0; this.name = null; this.shrouds = 0; this.truck = 0; this.yards = null; this.z = 0; }
}
class ShipPlan_Opening {
  constructor() { this.high = 0; this.middle = new Vector3(); this.name = null; this.round = false; this.wide = 0; }
  $copy() { const o = new ShipPlan_Opening(); o.high = this.high; o.middle = $copy(this.middle); o.name = this.name; o.round = this.round; o.wide = this.wide; return o; }
  $set(o) { this.high = o.high; this.middle = $copy(o.middle); this.name = o.name; this.round = o.round; this.wide = o.wide; }
  $new(name, middle, wide, high, round) { let $1; { (this.name = name);
$1 = this.middle, $1.x = middle.x, $1.y = middle.y, $1.z = middle.z;
(this.wide = wide);
(this.high = high);
(this.round = round);
}
return this; }
}
class ShipPlan_Room {
  constructor() { this.aft = 0; this.blocks = []; this.ceiling = 0; this.deck = 0; this.floor = 0; this.fore = 0; this.name = null; this.places = []; this.rounds = []; }
}
class ShipPlan_Stair {
  constructor() { this.above = null; this.below = null; this.foot = new Vector3(); this.head = new Vector3(); this.name = null; this.risers = 0; this.width = 0; }
  $copy() { const o = new ShipPlan_Stair(); o.above = this.above; o.below = this.below; o.foot = $copy(this.foot); o.head = $copy(this.head); o.name = this.name; o.risers = this.risers; o.width = this.width; return o; }
  $set(o) { this.above = o.above; this.below = o.below; this.foot = $copy(o.foot); this.head = $copy(o.head); this.name = o.name; this.risers = o.risers; this.width = o.width; }
  get Above() { this.Above$(); return new Vector3($r[0], $r[1], $r[2]); }
  Above$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { $1 = this.head, $2 = this.head, $3 = this.foot, $4 = $f($2.x - $3.x), $5 = $f($2.z - $3.z), $6 = $f(Math.sqrt($f($f($f($4 * $4) + $f(0 * 0)) + $f($5 * $5)))), (($6 > 9.999999747378752E-06) ? ($7 = $f($4 / $6), $8 = $f(0 / $6), $9 = $f($5 / $6)) : ($7 = 0, $8 = 0, $9 = 0)), $r[0] = $f($1.x + $f($7 * 0.5)), $r[1] = $f($1.y + $f($8 * 0.5)), $r[2] = $f($1.z + $f($9 * 0.5));
return;
}
}
  get Below() { this.Below$(); return new Vector3($r[0], $r[1], $r[2]); }
  Below$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { $1 = this.foot, $2 = this.head, $3 = this.foot, $4 = $f($2.x - $3.x), $5 = $f($2.z - $3.z), $6 = $f(Math.sqrt($f($f($f($4 * $4) + $f(0 * 0)) + $f($5 * $5)))), (($6 > 9.999999747378752E-06) ? ($7 = $f($4 / $6), $8 = $f(0 / $6), $9 = $f($5 / $6)) : ($7 = 0, $8 = 0, $9 = 0)), $r[0] = $f($1.x - $f($7 * 0.5)), $r[1] = $f($1.y - $f($8 * 0.5)), $r[2] = $f($1.z - $f($9 * 0.5));
return;
}
}
  get Footprint() { this.Footprint$(); return new ShipPlan_Box($r[0], $r[1], $r[2], $r[3]); }
  Footprint$() { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29; { $17 = $f(this.width * 0.5);
let side$x = $f(($1 = this.head, $2 = this.foot, $3 = $f($1.x - $2.x), $4 = $f($1.z - $2.z), $5 = $f(Math.sqrt($f($f($f($3 * $3) + $f(0 * 0)) + $f($4 * $4)))), (($5 > 9.999999747378752E-06) ? ($6 = $f($3 / $5), $7 = $f(0 / $5), $8 = $f($4 / $5)) : ($6 = 0, $7 = 0, $8 = 0)), $8) * $17), side$y = $f(0 * $17), side$z = $f((-($9 = this.head, $10 = this.foot, $11 = $f($9.x - $10.x), $12 = $f($9.z - $10.z), $13 = $f(Math.sqrt($f($f($f($11 * $11) + $f(0 * 0)) + $f($12 * $12)))), (($13 > 9.999999747378752E-06) ? ($14 = $f($11 / $13), $15 = $f(0 / $13), $16 = $f($12 / $13)) : ($14 = 0, $15 = 0, $16 = 0)), $14)) * $17);
$18 = this.foot;
let a$x = $f($18.x + side$x), a$y = $f($18.y + side$y), a$z = $f($18.z + side$z);
$19 = this.foot;
let b$x = $f($19.x - side$x), b$y = $f($19.y - side$y), b$z = $f($19.z - side$z);
$20 = this.head;
let c$x = $f($20.x + side$x), c$y = $f($20.y + side$y), c$z = $f($20.z + side$z);
$21 = this.head;
let d$x = $f($21.x - side$x), d$y = $f($21.y - side$y), d$z = $f($21.z - side$z);
$r[0] = ($26 = ((a$x > b$x) ? a$x : b$x), $27 = ((c$x > d$x) ? c$x : d$x), (($26 > $27) ? $26 : $27)), $r[1] = ($22 = ((a$x < b$x) ? a$x : b$x), $23 = ((c$x < d$x) ? c$x : d$x), (($22 < $23) ? $22 : $23)), $r[2] = ($28 = ((a$z > b$z) ? a$z : b$z), $29 = ((c$z > d$z) ? c$z : d$z), (($28 > $29) ? $28 : $29)), $r[3] = ($24 = ((a$z < b$z) ? a$z : b$z), $25 = ((c$z < d$z) ? c$z : d$z), (($24 < $25) ? $24 : $25));
return;
}
}
  $new(name, below, above, foot, head, risers, width) { let $1, $2; { (this.name = name);
(this.below = below);
(this.above = above);
$1 = this.foot, $1.x = foot.x, $1.y = foot.y, $1.z = foot.z;
$2 = this.head, $2.x = head.x, $2.y = head.y, $2.z = head.z;
(this.risers = risers);
(this.width = width);
}
return this; }
  get Way() { this.Way$(); return new Vector3($r[0], $r[1], $r[2]); }
  Way$() { let $1, $2, $3, $4, $5, $6, $7, $8; { $1 = this.head, $2 = this.foot, $3 = $f($1.x - $2.x), $4 = $f($1.z - $2.z), $5 = $f(Math.sqrt($f($f($f($3 * $3) + $f(0 * 0)) + $f($4 * $4)))), (($5 > 9.999999747378752E-06) ? ($6 = $f($3 / $5), $7 = $f(0 / $5), $8 = $f($4 / $5)) : ($6 = 0, $7 = 0, $8 = 0)), $r[0] = $6, $r[1] = $7, $r[2] = $8;
return;
}
}
}
class SquallSigns_Told {
  constructor(gust = 0, strength = 0, strikes = 0) { this.gust = gust; this.strength = strength; this.strikes = strikes; }
  $copy() { return new SquallSigns_Told(this.gust, this.strength, this.strikes); }
  $set(o) { this.gust = o.gust; this.strength = o.strength; this.strikes = o.strikes; }
}
class StormSwell {
  constructor() { this.bands = $made(6, () => new StormSwell_BandAt()); this.count = 0; this.lees = $made(3, () => null); this.swells = $made(3, () => new StormSwell_Swell()); }
  Share(tag, world) { return this.Share$(tag, world.x, world.y); }
  Share$(tag, world$x, world$y) { { let n = ($i($f(tag + 0.5)) - 8 | 0);
let swell = (n / 2 | 0);
return (((n >= 0) && (swell < this.count)) ? $at(this.lees, swell).Lee_Vector2$(world$x, world$y) : 0);
}
}
  $new() { { { let i = 0;
for (; (i < 3); (i = (i + 1 | 0))) { $put(this.lees, i, new SwellBend());
}}
}
return this; }
  Wave(swell, band) { let $1; { let b = $at(this.bands, (Math.imul(swell, 2) + band | 0));
let length = ($1 = $at(StormSwell_BandPeriod, band), $f($f($f(9.8100004196167 * $1) * $1) / 6.2831854820251465));
let k = (6.283185307179586 / length);
let p = ($f(Seeded_Short($at(this.swells, swell).key, band) * 6.2831854820251465) + (k * ((b.toward.x * b.from.x) + (b.toward.y * b.from.y))));
(p = (p - (Math.floor((p / 6.283185307179586)) * 6.283185307179586)));
return [b.toward.$copy(), length, $f(0.5 * b.height), $f(p)];
}
}
}
class StormSwell_BandAt {
  constructor() { this.from = new Vector2(); this.height = 0; this.toward = new Vector2(); }
  $copy() { const o = new StormSwell_BandAt(); o.from = $copy(this.from); o.height = this.height; o.toward = $copy(this.toward); return o; }
  $set(o) { this.from = $copy(o.from); this.height = o.height; this.toward = $copy(o.toward); }
}
class StormSwell_Swell {
  constructor() { this.key = 0; }
  $copy() { const o = new StormSwell_Swell(); o.key = this.key; return o; }
  $set(o) { this.key = o.key; }
}
class SwellBend {
  constructor() { this.count = 0; this.islands = $made(3, () => new SwellBend_Island()); this.toward = new Vector2(1, 0); }
  Lee_Vector2(xz) { return this.Lee_Vector2$(xz.x, xz.y); }
  Lee_Vector2$(xz$x, xz$y) { let $1; { let lee = 1;
{ let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { (lee = $f(lee * ($1 = this.toward, SwellBend_Lee_Island_Vector2_Vector2$($at(this.islands, i), $1.x, $1.y, xz$x, xz$y))));
}}
return lee;
}
}
  Share(tag, world) { return this.Share$(tag, world.x, world.y); }
  Share$(tag, world$x, world$y) { let $1; { if ((tag < 0.5)) { return 1;
}if ((tag < 1.5)) { return this.Lee_Vector2$(world$x, world$y);
}let n = ($i($f(tag + 0.5)) - 2 | 0);
let island = (n / 2 | 0);
return ((island < this.count) ? ($1 = this.toward, SwellBend_Bent_Island_Vector2_Vector2_Single$($at(this.islands, island), $1.x, $1.y, world$x, world$y, (((n & 1) === 0) ? 1 : (-1)))) : 0);
}
}
}
class SwellBend_Island {
  constructor() { this.centre = new Vector2(); this.lee = 0; this.reach = 0; this.seed = 0; this.width = 0; }
  $copy() { const o = new SwellBend_Island(); o.centre = $copy(this.centre); o.lee = this.lee; o.reach = this.reach; o.seed = this.seed; o.width = this.width; return o; }
  $set(o) { this.centre = $copy(o.centre); this.lee = o.lee; this.reach = o.reach; this.seed = o.seed; this.width = o.width; }
}
class Matrix4x4 {
  constructor() { this.m00 = 0; this.m01 = 0; this.m02 = 0; this.m03 = 0; this.m10 = 0; this.m11 = 0; this.m12 = 0; this.m13 = 0; this.m20 = 0; this.m21 = 0; this.m22 = 0; this.m23 = 0; this.m33 = 0; }
  $copy() { const o = new Matrix4x4(); o.m00 = this.m00; o.m01 = this.m01; o.m02 = this.m02; o.m03 = this.m03; o.m10 = this.m10; o.m11 = this.m11; o.m12 = this.m12; o.m13 = this.m13; o.m20 = this.m20; o.m21 = this.m21; o.m22 = this.m22; o.m23 = this.m23; o.m33 = this.m33; return o; }
  $set(o) { this.m00 = o.m00; this.m01 = o.m01; this.m02 = o.m02; this.m03 = o.m03; this.m10 = o.m10; this.m11 = o.m11; this.m12 = o.m12; this.m13 = o.m13; this.m20 = o.m20; this.m21 = o.m21; this.m22 = o.m22; this.m23 = o.m23; this.m33 = o.m33; }
  MultiplyPoint3x4(point) { this.MultiplyPoint3x4$(point.x, point.y, point.z); return new Vector3($r[0], $r[1], $r[2]); }
  MultiplyPoint3x4$(point$x, point$y, point$z) { { $r[0] = $f($f($f($f(this.m00 * point$x) + $f(this.m01 * point$y)) + $f(this.m02 * point$z)) + this.m03), $r[1] = $f($f($f($f(this.m10 * point$x) + $f(this.m11 * point$y)) + $f(this.m12 * point$z)) + this.m13), $r[2] = $f($f($f($f(this.m20 * point$x) + $f(this.m21 * point$y)) + $f(this.m22 * point$z)) + this.m23);
return;
}
}
}
class Quaternion {
  constructor(w = 0, x = 0, y = 0, z = 0) { this.w = w; this.x = x; this.y = y; this.z = z; }
  $copy() { return new Quaternion(this.w, this.x, this.y, this.z); }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(x, y, z, w) { { (this.x = x);
(this.y = y);
(this.z = z);
(this.w = w);
}
return this; }
}
class Vector2 {
  constructor(x = 0, y = 0) { this.x = x; this.y = y; }
  $copy() { return new Vector2(this.x, this.y); }
  $set(o) { this.x = o.x; this.y = o.y; }
  Normalize() { let $1, $2; { let mag = ($1 = this.x, $2 = this.y, $f(Math.sqrt($f($f($1 * $1) + $f($2 * $2)))));
if ((mag > 9.999999747378752E-06)) { this.$set(new Vector2($f(this.x / mag), $f(this.y / mag)));
} else { this.$set(new Vector2(0, 0));
}}
}
  $new(x, y) { { (this.x = x);
(this.y = y);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f(this.x * this.x) + $f(this.y * this.y))));
}
}
  get normalized() { this.normalized$(); return new Vector2($r[0], $r[1]); }
  normalized$() { { let v = new Vector2(this.x, this.y);
v.Normalize();
$r[0] = v.x, $r[1] = v.y;
return;
}
}
  get sqrMagnitude() { { return $f($f(this.x * this.x) + $f(this.y * this.y));
}
}
}
class Vector3 {
  constructor(x = 0, y = 0, z = 0) { this.x = x; this.y = y; this.z = z; }
  $copy() { return new Vector3(this.x, this.y, this.z); }
  $set(o) { this.x = o.x; this.y = o.y; this.z = o.z; }
  $new_Single_Single_Single(x, y, z) { { (this.x = x);
(this.y = y);
(this.z = z);
}
return this; }
  get magnitude() { { return $f(Math.sqrt($f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z))));
}
}
  get normalized() { this.normalized$(); return new Vector3($r[0], $r[1], $r[2]); }
  normalized$() { let $1, $2, $3, $4, $5, $6, $7; { $1 = this.x, $2 = this.y, $3 = this.z, $4 = $f(Math.sqrt($f($f($f($1 * $1) + $f($2 * $2)) + $f($3 * $3)))), (($4 > 9.999999747378752E-06) ? ($5 = $f($1 / $4), $6 = $f($2 / $4), $7 = $f($3 / $4)) : ($5 = 0, $6 = 0, $7 = 0)), $r[0] = $5, $r[1] = $6, $r[2] = $7;
return;
}
}
  get sqrMagnitude() { { return $f($f($f(this.x * this.x) + $f(this.y * this.y)) + $f(this.z * this.z));
}
}
}
class Vector4 {
  constructor(w = 0, x = 0, y = 0, z = 0) { this.w = w; this.x = x; this.y = y; this.z = z; }
  $copy() { return new Vector4(this.w, this.x, this.y, this.z); }
  $set(o) { this.w = o.w; this.x = o.x; this.y = o.y; this.z = o.z; }
  $new(x, y, z, w) { { (this.x = x);
(this.y = y);
(this.z = z);
(this.w = w);
}
return this; }
}
class WaveBank {
  constructor() { this.Made = false; this.Seed = 0; this.angles = $made(560, () => 0); this.lengths = $made(560, () => 0); this.waves = $made(560, () => new SeaWaves_Wave()); }
  get Angles() { { return $span(this.angles);
}
}
  get Lengths() { { return $span(this.lengths);
}
}
  $new() { { }
return this; }
  $new_Int32(seed) { let $1, $2, $3, $4; { { let b = 0;
for (; (b < 24); (b = (b + 1 | 0))) { let turn = Seeded_Unit_Int32_Int32(seed, (1000 + b | 0));
let ways = ((b < 13) ? 16 : 32);
{ let w = 0;
for (; (w < ways); (w = (w + 1 | 0))) { let dir, k; let i = (((b < 13) ? Math.imul(b, 16) : (208 + Math.imul((b - 13 | 0), 32) | 0)) + w | 0);
let length = ($1 = $f($f(b) + $f($f(Seeded_Unit_Int32_Int32(seed, (2000 + i | 0)) - 0.5) * 0.699999988079071)), (($1 < 12.5) ? $f(1.600000023841858 * $f(Math.pow(1.5499999523162842, $1))) : $f(80 * $f(Math.pow(1.1299999952316284, $f($1 - 13))))));
let angle = $f($f($f($f(w) + turn) + $f($f(Seeded_Unit_Int32_Int32(seed, (3000 + i | 0)) - 0.5) * 0.699999988079071)) * $f(360 / $f(ways)));
($2 = SeaWaves_AroundTheWorld(length, angle), (dir = $2[0]), (k = $2[1]));
$put(this.lengths, i, $f(6.2831854820251465 / k));
$put(this.angles, i, $f($f(Math.atan2(dir.y, dir.x)) * 57.295780181884766));
$at(this.waves, i).$set(($3 = new SeaWaves_Wave(), ($4 = $3.dir, $4.x = dir.x, $4.y = dir.y, $4), ($3.k = k), ($3.omega = $f(Math.sqrt($f(9.8100004196167 * k)))), ($3.phase0 = $f(Seeded_Unit_Int32_Int32(seed, (4000 + i | 0)) * 6.2831854820251465)), $3));
}
}
}
}
(this.Seed = seed);
(this.Made = true);
}
return this; }
  get Waves() { { return $span(this.waves);
}
}
}
class WeatherHere_FirstBreeze {
  constructor() { this.gustLeaves = 0; this.gustStrength = 0; this.gustStrikes = 0; this.smallGust = 0; this.strength = 0; this.toward = new Vector2(); this.warns = false; }
  $copy() { const o = new WeatherHere_FirstBreeze(); o.gustLeaves = this.gustLeaves; o.gustStrength = this.gustStrength; o.gustStrikes = this.gustStrikes; o.smallGust = this.smallGust; o.strength = this.strength; o.toward = $copy(this.toward); o.warns = this.warns; return o; }
  $set(o) { this.gustLeaves = o.gustLeaves; this.gustStrength = o.gustStrength; this.gustStrikes = o.gustStrikes; this.smallGust = o.smallGust; this.strength = o.strength; this.toward = $copy(o.toward); this.warns = o.warns; }
  get Told() { this.Told$(); return new SquallSigns_Told($r[0], $r[1], $r[2]); }
  Told$() { let $1, $2, $3, $4, $5, $6, $7, $8; { (this.warns ? ($5 = ($4 = new SquallSigns_Told(), ($4.strikes = this.gustStrikes), ($4.gust = this.smallGust), ($4.strength = this.gustStrength), $4), $1 = $5.gust, $2 = $5.strength, $3 = $5.strikes) : (SquallSigns_Told_get_None$(), $6 = $r[0], $7 = $r[1], $8 = $r[2], $1 = $6, $2 = $7, $3 = $8)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
}
class WeatherHereNow {
  constructor() { }
  $copy() { const o = new WeatherHereNow(); return o; }
  $set(o) { }
}
class WeatherHereNow_Squall {
  constructor() { this.at = new Vector4(); this.way = new Vector4(); }
  $copy() { const o = new WeatherHereNow_Squall(); o.at = $copy(this.at); o.way = $copy(this.way); return o; }
  $set(o) { this.at = $copy(o.at); this.way = $copy(o.way); }
}
class WheelOrders {
  constructor() { this.CastOffAsked = false; this.Changes = 0; this.Given = false; this.OarsBack = false; this.Wanted = 0; this.heldBack = 0; }
  Hear(lever, sails, dt) { let $1, $2; { if ((Math.abs(lever) < 0.15000000596046448)) { return false;
}let was = (this.Given ? ($1 = this.Wanted, (($1 >= 0.75) ? 2 : (($1 >= 0.25) ? 1 : 0))) : (-1));
if (!this.Given) { (this.Wanted = WheelOrders_MostSet(sails));
}this.Want($f(this.Wanted + $f($f(lever * 0.5) * dt)));
return (($2 = this.Wanted, (($2 >= 0.75) ? 2 : (($2 >= 0.25) ? 1 : 0))) !== was);
}
}
  HearTheOars(lever, dt) { { let was = this.OarsBack;
(this.heldBack = ((((lever <= (-0.15000000596046448)) && this.Given) && (this.Wanted <= 0)) ? $f(this.heldBack + dt) : 0));
(this.OarsBack = (this.heldBack >= 0.6000000238418579));
return (this.OarsBack && !was);
}
}
  get Order() { let $1; { return ($1 = this.Wanted, (($1 >= 0.75) ? 2 : (($1 >= 0.25) ? 1 : 0)));
}
}
  Want(wanted) { let $1, $2; { let was = (this.Given ? ($1 = this.Wanted, (($1 >= 0.75) ? 2 : (($1 >= 0.25) ? 1 : 0))) : (-1));
(this.Given = true);
(this.Wanted = Mathf_Clamp01(wanted));
if ((this.Wanted > 0)) { (this.CastOffAsked = true);
}if ((($2 = this.Wanted, (($2 >= 0.75) ? 2 : (($2 >= 0.25) ? 1 : 0))) !== was)) { (this.Changes = (this.Changes + 1 | 0));
}}
}
  Work(sails, handsOn, dt) { let $1, $2, $3, $4, $5, $6; { if (!this.Given) { return;
}{ let m = 0;
for (; (m < sails.length); (m = (m + 1 | 0))) { if ((((handsOn != null) && (m < handsOn.length)) && $at(handsOn, m))) { continue;
}let s = $at(sails, m);
(s.set = ($1 = s.set, $2 = this.Wanted, $3 = $f(0.3499999940395355 * dt), ((Math.abs($f($2 - $1)) <= $3) ? $2 : $f($1 + $f((($f($2 - $1) >= 0) ? 1 : (-1)) * $3)))));
(s.sheet = ($4 = s.sheet, $5 = s.BestSheet(), $6 = $f(40 * dt), ((Math.abs($f($5 - $4)) <= $6) ? $5 : $f($4 + $f((($f($5 - $4) >= 0) ? 1 : (-1)) * $6)))));
}
}
}
}
}
class Whirlpool {
  constructor() { this.centre = new Vector2(); this.phase = 0; this.turning = 1; }
  Dip(xz, world) { return this.Dip$(xz.x, xz.y, world); }
  Dip$(xz$x, xz$y, world) { let $1, $2, $3, $4, $5; { $1 = this.centre;
let off$x = ($2 = $f(xz$x - $1.x), ((($2 >= (-120000)) && ($2 < 120000)) ? $2 : $f($2 - $f(240000 * $f(Math.floor($f($f($2 + 120000) / 240000))))))), off$y = $f(xz$y - $1.y);
let q = $f($f($f(off$x * off$x) + $f(off$y * off$y)) / 784);
if ((q > 25)) { return 0;
}return $f($f((-0.5) * ($3 = ((world / 1800) + this.phase), $4 = $f(($3 - Math.floor($3))), $5 = $f(0.5 - $f(0.5 * $f(Math.cos($f($f($4 * 2) * 3.1415927410125732))))), $f(0.11999999731779099 + $f($f($f(0.8799999952316284 * $5) * $5) * $5)))) * $f(Math.exp((-q))));
}
}
  Flow(xz, world) { this.Flow$(xz.x, xz.y, world); return new Vector3($r[0], $r[1], $r[2]); }
  Flow$(xz$x, xz$y, world) { let $1, $2, $3, $4, $5, $6, $7; { $1 = this.centre;
let off$x = ($2 = $f(xz$x - $1.x), ((($2 >= (-120000)) && ($2 < 120000)) ? $2 : $f($2 - $f(240000 * $f(Math.floor($f($f($2 + 120000) / 240000))))))), off$y = $f(xz$y - $1.y);
let r = $f(Math.sqrt($f($f(off$x * off$x) + $f(off$y * off$y))));
if (((r >= 260) || (r < 0.0010000000474974513))) { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}let outward$x = $f(off$x / r), outward$y = $f(off$y / r);
$3 = this.turning;
let round$x = $f((-outward$y) * $3), round$y = $f(outward$x * $3);
let s = ($4 = ((world / 1800) + this.phase), $5 = $f(($4 - Math.floor($4))), $6 = $f(0.5 - $f(0.5 * $f(Math.cos($f($f($5 * 2) * 3.1415927410125732))))), $f(0.11999999731779099 + $f($f($f(0.8799999952316284 * $6) * $6) * $6)));
let pull = $f($f(Whirlpool_Pull(r) * 6.5) * s);
$7 = $f(pull * 0.800000011920929);
let flat$x = $f($f(round$x * pull) - $f(outward$x * $7)), flat$y = $f($f(round$y * pull) - $f(outward$y * $7));
let down = $f($f(0.11999999731779099 * s) * $f(Math.exp($f((-$f(r * r)) / 784))));
$r[0] = flat$x, $r[1] = (-down), $r[2] = flat$y;
return;
}
}
  Strength(world) { { let cycle = ((world / 1800) + this.phase);
let u = $f((cycle - Math.floor(cycle)));
let swell = $f(0.5 - $f(0.5 * $f(Math.cos($f($f(u * 2) * 3.1415927410125732)))));
return $f(0.11999999731779099 + $f($f($f(0.8799999952316284 * swell) * swell) * swell));
}
}
}
class WhirlpoolWaters {
  constructor() { this.pools = []; }
  Dip(at, world) { return this.Dip$(at.x, at.y, at.z, world); }
  Dip$(at$x, at$y, at$z, world) { { let sum = 0;
let xz$x = at$x, xz$y = at$z;
{ let i = 0;
for (; (i < this.pools.length); (i = (i + 1 | 0))) { (sum = $f(sum + $at(this.pools, i).Dip$(xz$x, xz$y, world)));
}}
return sum;
}
}
  Flow(at, world) { this.Flow$(at.x, at.y, at.z, world); return new Vector3($r[0], $r[1], $r[2]); }
  Flow$(at$x, at$y, at$z, world) { let $1, $2, $3; { let sum$x = 0, sum$y = 0, sum$z = 0;
let xz$x = at$x, xz$y = at$z;
{ let i = 0;
for (; (i < this.pools.length); (i = (i + 1 | 0))) { $at(this.pools, i).Flow$(xz$x, xz$y, world), $1 = $r[0], $2 = $r[1], $3 = $r[2], sum$x = $f(sum$x + $1), sum$y = $f(sum$y + $2), sum$z = $f(sum$z + $3);
}}
$r[0] = sum$x, $r[1] = sum$y, $r[2] = sum$z;
return;
}
}
  $new() { { }
return this; }
}
class WindBands {
  constructor() { this.offset = 0; this.phase = 0; this.waves = 0; this.width = 0; }
  Across(at) { return this.Across$(at.x, at.y); }
  Across$(at$x, at$y) { { return $f($f($f(at$y - this.offset) - $f(3000 * $f(Math.sin($f($f($f($f($f(at$x / 240000) * 3.1415927410125732) * 2) * $f(this.waves)) + this.phase))))) / this.width);
}
}
  Edge(x) { { return $f(3000 * $f(Math.sin($f($f($f($f($f(x / 240000) * 3.1415927410125732) * 2) * $f(this.waves)) + this.phase))));
}
}
}
class WindBelts {
  constructor() { this.bands = null; this.waves = 0; this.width = 0; }
  Across(at) { return this.Across$(at.x, at.y); }
  Across$(at$x, at$y) { let $1; { return ($1 = this.bands, $f($f($f(at$y - $1.offset) - $f(3000 * $f(Math.sin($f($f($f($f($f(at$x / 240000) * 3.1415927410125732) * 2) * $f($1.waves)) + $1.phase))))) / $1.width));
}
}
  Edge(x) { let $1; { return ($1 = this.bands, $f(3000 * $f(Math.sin($f($f($f($f($f(x / 240000) * 3.1415927410125732) * 2) * $f($1.waves)) + $1.phase)))));
}
}
  get Steepest() { { return $f($f(18849.556640625 * $f(this.waves)) / 240000);
}
}
}
class WindGusts {
  constructor() { this.phase0 = null; this.seedOf = (-2147483648); this.waves = $made(5, () => new Vector4()); this.way = null; }
  At(at, gusts) { return this.At$(at.x, at.y, at.z, gusts); }
  At$(at$x, at$y, at$z, gusts) { let $1; { let n = 0;
{ let i = 0;
for (; (i < 5); (i = (i + 1 | 0))) { (n = $f(n + $f($at(this.waves, i).w * $f(Math.sin($f($f($f($at(this.waves, i).x * at$x) + $f($at(this.waves, i).y * at$z)) + $at(this.waves, i).z))))));
}}
return ($1 = $f(1 + $f(((gusts < 0.2857142686843872) ? gusts : 0.2857142686843872) * Mathf_Clamp_Single_Single_Single($f(n * 2.4000000953674316), (-1), 1.399999976158142))), ((0.3499999940395355 > $1) ? 0.3499999940395355 : $1));
}
}
  Set(seed, now) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { if (((this.seedOf !== seed) || (this.way == null))) { (this.way = $made(5, () => new Vector2()));
(this.phase0 = $made(5, () => 0));
{ let i = 0;
for (; (i < 5); (i = (i + 1 | 0))) { let dir, k; ($1 = Swells_AroundTheWorld($at(WindGusts_Length, i), $f(Seeded_Unit_Int32_Int32(seed, ((500 + i | 0) + 7918 | 0)) * 360)), (dir = $1[0]), (k = $1[1]));
$2 = $at(this.way, i), $2.x = $f(dir.x * k), $2.y = $f(dir.y * k);
$put(this.phase0, i, $f($f(Seeded_Unit_Int32_Int32(seed, ((520 + i | 0) + 7918 | 0)) * 3.1415927410125732) * 2));
}
}
(this.seedOf = seed);
}
SkyFaces_get_Plan().Steering$(seed), $3 = $r[0], $4 = $r[1];
let drift$x = $f($3 * 11), drift$y = $f($4 * 11);
{ let i = 0;
for (; (i < 5); (i = (i + 1 | 0))) { let p = ($at(this.phase0, i) - ((($at(this.way, i).x * drift$x) + ($at(this.way, i).y * drift$y)) * now));
(p = (p - (Math.floor((p / 6.283185307179586)) * 6.283185307179586)));
$5 = $at(WindGusts_Share, i), $6 = $at(this.way, i).x, $7 = $at(this.way, i).y, $8 = $f(p), $9 = $at(this.waves, i), $9.w = $5, $9.x = $6, $9.y = $7, $9.z = $8;
}
}
}
}
}
class WindRound {
  constructor() { this.gaps = null; this.near = new $Table(JSON.stringify); this.posts = null; }
  At(xz, toward, now) { return this.At$(xz.x, xz.y, toward.x, toward.y, now); }
  At$(xz$x, xz$y, toward$x, toward$y, now) { let $1, $2; { let some; if (!($2 = this.near.read([$i(Math.floor($f(xz$x / 256))), $i(Math.floor($f(xz$y / 256)))], ($1 = { v: null }), [null, null]), (some = $1.v), $2)) { return [1, 0, 0];
}let open = 1;
let beside = 0;
let gust = 0;
let turn = 0;
for (let k of some[0]) { { WindRound_Behind($at(this.posts, k), new Vector2(xz$x, xz$y), new Vector2(toward$x, toward$y), now, { get v() { return open; }, set v($q) { (open = $q); } }, { get v() { return beside; }, set v($q) { (beside = $q); } }, { get v() { return gust; }, set v($q) { (gust = $q); } }, { get v() { return turn; }, set v($q) { (turn = $q); } });
}}
let blown = $f($f(open * $f(1 + beside)) * $f(1 + $f(0.5 * Mathf_Clamp_Single_Single_Single(gust, (-1), 1))));
for (let k of some[1]) { { WindRound_Through($at(this.gaps, k), new Vector2(xz$x, xz$y), new Vector2(toward$x, toward$y), { get v() { return blown; }, set v($q) { (blown = $q); } }, { get v() { return turn; }, set v($q) { (turn = $q); } });
}}
return [blown, Mathf_Clamp_Single_Single_Single(turn, (-80), 80), $f(1 - open)];
}
}
}
class WindRound_Gap {
  constructor() { this.along = new Vector2(); this.half = 0; this.middle = new Vector2(); this.wide = 0; }
  $copy() { const o = new WindRound_Gap(); o.along = $copy(this.along); o.half = this.half; o.middle = $copy(this.middle); o.wide = this.wide; return o; }
  $set(o) { this.along = $copy(o.along); this.half = o.half; this.middle = $copy(o.middle); this.wide = o.wide; }
}
class WindRound_Post {
  constructor() { this.at = new Vector2(); this.round = 0; }
  $copy() { const o = new WindRound_Post(); o.at = $copy(this.at); o.round = this.round; return o; }
  $set(o) { this.at = $copy(o.at); this.round = o.round; }
}
class WindShadow {
  constructor() { this.clock = 0; this.count = 0; this.hills = $made(24, () => new WindShadow_Hill()); this.phaseFine = 0; this.phaseLong = 0; this.round = null; this.share = 1; this.toward = new Vector2(1, 0); }
  At(xz) { return this.At$(xz.x, xz.y); }
  At$(xz$x, xz$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23; { let close, aside, still; let open = 1;
let beside = 0;
let gust = 0;
let turn = 0;
let falls = 0;
{ let i = 0;
for (; (i < this.count); (i = (i + 1 | 0))) { let h = $at(this.hills, i);
$1 = h.top;
let d$x = $f(xz$x - $1.x), d$y = $f(xz$y - $1.y);
let along = ($2 = this.toward, $f($f(d$x * $2.x) + $f(d$y * $2.y)));
let across = $f($f(this.toward.x * d$y) - $f(this.toward.y * d$x));
let off = Math.abs(across);
if (((along <= $f((-h.deep) - $f(2 * h.reach))) || (along >= $f(26.5 * h.reach)))) { continue;
}let outside = $f(1.5 * ($3 = h.reach, $4 = h.wide, (($3 > $4) ? $3 : $4)));
let lee = ($5 = h.wide, (($5 < 300) ? $5 : 300));
let edge = $f($f(0.15000000596046448 * lee) + $f(0.09000000357627869 * ((along > 0) ? along : 0)));
if ((off >= ($6 = $f($f(2 * h.wide) + outside), $7 = $f(lee + edge), (($6 > $7) ? $6 : $7)))) { continue;
}let runs = $f(Math.abs(along) / $f(h.deep + $f(2 * h.reach)));
(beside = $f(beside + $f($f($f(h.squeeze * ($8 = Mathf_Clamp01($f($f(runs - 1) / $f(0.4000000059604645 - 1))), $f($f($8 * $8) * $f(3 - $f(2 * $8))))) * ($9 = $f(1.2000000476837158 * h.wide), $10 = Mathf_Clamp01($f($f(off - $9) / $f($f(2 * h.wide) - $9))), $f($f($10 * $10) * $f(3 - $f(2 * $10))))) * ($11 = $f($f(2 * h.wide) + outside), $12 = Mathf_Clamp01($f($f(off - $11) / $f($f(2 * h.wide) - $11))), $f($f($12 * $12) * $f(3 - $f(2 * $12)))))));
let heights = $f(along / h.reach);
let behind = $f($f(h.whole * ($13 = Mathf_Clamp01($f($f(heights - 0.5) / $f(4.5 - 0.5))), $f($f($13 * $13) * $f(3 - $f(2 * $13))))) * ($14 = Mathf_Clamp01($f($f(heights - 26) / $f(10 - 26))), $f($f($14 * $14) * $f(3 - $f(2 * $14)))));
if ((behind <= 0)) { continue;
}let inside = ($15 = $f(lee + edge), $16 = Mathf_Clamp01($f($f(off - $15) / $f($f(lee - edge) - $15))), $f($f($16 * $16) * $f(3 - $f(2 * $16))));
let border = $f($f($f(4 * inside) * $f(1 - inside)) * behind);
(open = $f(open * $f(1 - $f($f(0.699999988079071 * behind) * inside))));
if ((border > 0)) { let bends = $f(h.phase + $f(1.399999976158142 * $f(Math.sin($f($f(along / 170) + h.phase)))));
let a = $f(Math.sin($f($f($f($f(along * 0.014959965832531452) - this.phaseLong) + h.phase) + $f(2.5999999046325684 * $f(Math.sin($f($f(across / 30) + bends)))))));
let b = $f(Math.sin($f($f($f(along * 0.02327105775475502) - this.phaseFine) + $f(1.7999999523162842 * $f(Math.sin($f($f(across / 51) - $f(2 * bends))))))));
(gust = $f(gust + $f(border * $f($f(0.6000000238418579 * a) + $f(0.4000000059604645 * b)))));
(turn = $f(turn + $f(border * $f($f(24 * $f($f(0.4000000059604645 * a) - $f(0.6000000238418579 * b))) - $f(10 * ((across >= 0) ? 1 : (-1)))))));
}
if ((h.fan > 0)) { let out_ = $f(along - h.foot);
let ahead = $f(h.fanRun - out_);
let half = $f(22 + $f(0.30000001192092896 * ((out_ > 0) ? out_ : 0)));
let length = $f(60 + $f(0.3499999940395355 * h.fanRun));
(falls = ($21 = $f($f($f($f(h.fan * ($17 = Mathf_Clamp01($f($f(ahead - 0) / $f(12 - 0))), $f($f($17 * $17) * $f(3 - $f(2 * $17))))) * ($18 = Mathf_Clamp01($f($f(ahead - length) / $f($f(0.4000000059604645 * length) - length))), $f($f($18 * $18) * $f(3 - $f(2 * $18))))) * ($19 = Mathf_Clamp01($f($f(Math.abs($f(across - h.fanAcross)) - half) / $f($f(0.5 * half) - half))), $f($f($19 * $19) * $f(3 - $f(2 * $19))))) * ($20 = Mathf_Clamp01($f($f(out_ - (-20)) / $f(20 - (-20)))), $f($f($20 * $20) * $f(3 - $f(2 * $20))))), ((falls > $21) ? falls : $21)));
}
}
}
let shade = $f(this.share * $f(1 - open));
let blown = $f($f($f(1 - shade) * $f(1 + $f(this.share * ((beside < 0.6000000238418579) ? beside : 0.6000000238418579)))) * $f(1 + $f($f(this.share * 0.44999998807907104) * Mathf_Clamp_Single_Single_Single(gust, (-1), 1))));
(blown = $f(blown + $f($f(((blown > 1.2000000476837158) ? blown : 1.2000000476837158) - blown) * Mathf_Clamp01($f(this.share * falls)))));
(turn = $f(this.share * Mathf_Clamp_Single_Single_Single(turn, (-45), 45)));
if ((this.round == null)) { return [blown, turn, shade];
}($22 = ($23 = this.toward, this.round.At$(xz$x, xz$y, $23.x, $23.y, this.clock)), (close = $22[0]), (aside = $22[1]), (still = $22[2]));
return [$f(blown * $f(1 + $f($f(close - 1) * Mathf_Clamp01(this.share)))), $f(turn + $f(this.share * aside)), $f(1 - $f($f(1 - shade) * $f(1 - $f(this.share * still))))];
}
}
  Waves(xz) { return this.Waves$(xz.x, xz.y); }
  Waves$(xz$x, xz$y) { let $1; { return ($1 = $f(this.At$(xz$x, xz$y)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($1))));
}
}
}
class WindShadow_Hill {
  constructor() { this.deep = 0; this.fan = 0; this.fanAcross = 0; this.fanRun = 0; this.foot = 0; this.phase = 0; this.reach = 0; this.squeeze = 0; this.top = new Vector2(); this.whole = 0; this.wide = 0; }
  $copy() { const o = new WindShadow_Hill(); o.deep = this.deep; o.fan = this.fan; o.fanAcross = this.fanAcross; o.fanRun = this.fanRun; o.foot = this.foot; o.phase = this.phase; o.reach = this.reach; o.squeeze = this.squeeze; o.top = $copy(this.top); o.whole = this.whole; o.wide = this.wide; return o; }
  $set(o) { this.deep = o.deep; this.fan = o.fan; this.fanAcross = o.fanAcross; this.fanRun = o.fanRun; this.foot = o.foot; this.phase = o.phase; this.reach = o.reach; this.squeeze = o.squeeze; this.top = $copy(o.top); this.whole = o.whole; this.wide = o.wide; }
}
function Afloat_Aims(way) { { return ((way === 1) ? 0 : ((way - 4 | 0) + 1 | 0));
}
}
function Afloat_IsOut(way) { { return ((way === 1) || (way >= 4));
}
}
function Afloat_OutTo(side) { { return ((side === 0) ? 1 : ((4 + side | 0) - 1 | 0));
}
}
function Afloat_Told_Singles(t) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { if (!(SkyFaces_plan != null)) { SkyFaces_FillPlan(($1 = new Afloat_SkyTold(), ($2 = $at(t, 13), $3 = $at(t, 14), $4 = $1.steering, $4.x = $2, $4.y = $3, $4), $1));
}return new Afloat().$new($i($at(t, 0)), ($5 = new SeaWeather(), ($5.windStrength = $at(t, 1)), ($5.gusts = $at(t, 2)), ($6 = $at(t, 3), $7 = $at(t, 4), $8 = $5.windToward, $8.x = $6, $8.y = $7, $8), ($5.swellHeight = $at(t, 5)), ($5.swellLength = $at(t, 6)), ($9 = $at(t, 7), $10 = $at(t, 8), $11 = $5.swellToward, $11.x = $9, $11.y = $10, $11), $5), $at(t, 9), new Vector3($at(t, 10), 0, $at(t, 11)), $at(t, 12));
}
}
function Alike_Between(a, b) { return Alike_Between$(a.w, a.x, a.y, a.z, b.w, b.x, b.y, b.z); }
function Alike_Between$(a$w, a$x, a$y, a$z, b$w, b$x, b$y, b$z) { let $1; { return $f($f(2 * ($1 = Mathf_Clamp01(Math.abs($f($f($f($f(a$x * b$x) + $f(a$y * b$y)) + $f(a$z * b$z)) + $f(a$w * b$w)))), $f(Math.acos($1)))) * 57.295780181884766);
}
}
function Alike_Ways(q) { return Alike_Ways$(q.w, q.x, q.y, q.z); }
function Alike_Ways$(q$w, q$x, q$y, q$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { $1 = $f(q$x * 2), $2 = $f(q$y * 2), $3 = $f(q$z * 2), $4 = $f(q$x * $1), $5 = $f(q$y * $2), $6 = $f(q$z * $3), $7 = $f(q$x * $2), $8 = $f(q$x * $3), $9 = $f(q$y * $3), $10 = $f(q$w * $1), $11 = $f(q$w * $2), $12 = $f(q$w * $3);
let f$x = $f($f($f($f(1 - $f($5 + $6)) * 0) + $f($f($7 - $12) * 0)) + $f($f($8 + $11) * 1)), f$y = $f($f($f($f($7 + $12) * 0) + $f($f(1 - $f($4 + $6)) * 0)) + $f($f($9 - $10) * 1)), f$z = $f($f($f($f($8 - $11) * 0) + $f($f($9 + $10) * 0)) + $f($f(1 - $f($4 + $5)) * 1));
return $f($f(Math.atan2(f$x, f$z)) * 57.295780181884766);
}
}
function Alike_Whole(q) { Alike_Whole$(q.w, q.x, q.y, q.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Alike_Whole$(q$w, q$x, q$y, q$z) { { let l = $f(Math.sqrt($f($f($f($f(q$x * q$x) + $f(q$y * q$y)) + $f(q$z * q$z)) + $f(q$w * q$w))));
$r[0] = $f(q$w / l), $r[1] = $f(q$x / l), $r[2] = $f(q$y / l), $r[3] = $f(q$z / l);
return;
}
}
function AllNew_FlagOf(name) { { return (name.startsWith("-") ? name : ("-" + (name ?? '')));
}
}
function AllNew_Given(typed) { { if (!AllNew_Typed(typed, "-all-new")) { return AllNew_Weathered(typed, typed);
}let left = AllNew_LeftOut(typed);
let all = typed.slice();
for (let p of AllNew_Parts) { { if ((!AllNew_Typed(typed, p.flag) && !left.includes(p.flag))) { all.push(p.flag);
}}}
return AllNew_Weathered(all.slice(), typed);
}
}
function AllNew_LeftOut(args) { { let names = [];
{ let i = 0;
for (; (i < args.length); (i = (i + 1 | 0))) { if (($at(args, i) === "-not")) { { let k = (i + 1 | 0);
for (; (((k < args.length) && ($at(args, k).length > 0)) && ($code($at(args, k), 0) !== 45)); (k = (k + 1 | 0))) { names.push(AllNew_FlagOf($at(args, k)));
}}
}}}
return names;
}
}
function AllNew_Started(typed, normal) { { let nothing = AllNew_Typed(typed, "-nothing-new");
let all = AllNew_Typed(typed, "-all-new");
if ((nothing ? !all : (all || !normal))) { return AllNew_Given(typed);
}let words = [];
for (let w of typed) { { if ((w !== "-all-new")) { words.push(w);
}}}
if (!nothing) { words.push("-all-new");
}return AllNew_Given(words.slice());
}
}
function AllNew_Typed(args, flag) { { return (args.indexOf(flag) >= 0);
}
}
function AllNew_Weathered(given, typed) { { if (!AllNew_Typed(given, AllNew_FlagOf("village-weather"))) { return given;
}let left = AllNew_LeftOut(typed);
let all = given.slice();
for (let name of AllNew_VillageWeatherTurnsOn) { { if ((!AllNew_Typed(given, AllNew_FlagOf(name)) && !left.includes(AllNew_FlagOf(name)))) { all.push(AllNew_FlagOf(name));
}}}
return all.slice();
}
}
function Anchor_Grip(mass) { let $1; { return ($1 = $f(mass * 5), ((1200 > $1) ? 1200 : $1));
}
}
function Bilge_Below(aboard, decked) { let $1; { return (decked ? ($1 = $f($f($f(1.8306533098220825 * $f(2 * $f($f(1.2000000476837158 + $f(ShipPlan_Hatch.foot.z + 0.4000000059604645)) - (-3.9000000953674316)))) * 0.75) * $f(Math.sqrt(0.75))), ((aboard < $1) ? aboard : $1)) : aboard);
}
}
function Bilge_Facing(outward, crest) { return Bilge_Facing$(outward.x, outward.y, outward.z, crest.x, crest.y, crest.z); }
function Bilge_Facing$(outward$x, outward$y, outward$z, crest$x, crest$y, crest$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { (outward$y = 0);
(crest$y = 0);
if ((($f($f($f(outward$x * outward$x) + $f(outward$y * outward$y)) + $f(outward$z * outward$z)) < 9.999999974752427E-07) || ($f($f($f(crest$x * crest$x) + $f(crest$y * crest$y)) + $f(crest$z * crest$z)) < 9.999999974752427E-07))) { return 0;
}return ($9 = (-($1 = $f(Math.sqrt($f($f($f(outward$x * outward$x) + $f(outward$y * outward$y)) + $f(outward$z * outward$z)))), (($1 > 9.999999747378752E-06) ? ($2 = $f(outward$x / $1), $3 = $f(outward$y / $1), $4 = $f(outward$z / $1)) : ($2 = 0, $3 = 0, $4 = 0)), $5 = $f(Math.sqrt($f($f($f(crest$x * crest$x) + $f(crest$y * crest$y)) + $f(crest$z * crest$z)))), (($5 > 9.999999747378752E-06) ? ($6 = $f(crest$x / $5), $7 = $f(crest$y / $5), $8 = $f(crest$z / $5)) : ($6 = 0, $7 = 0, $8 = 0)), $f($f($f($2 * $6) + $f($3 * $7)) + $f($4 * $8)))), ((0 > $9) ? 0 : $9));
}
}
function Bilge_get_HatchRim() { { return $f(2 * $f($f(1.2000000476837158 + $f(ShipPlan_Hatch.foot.z + 0.4000000059604645)) - (-3.9000000953674316)));
}
}
function Bilge_get_HatchTakesMost() { { return $f($f($f(1.8306533098220825 * $f(2 * $f($f(1.2000000476837158 + $f(ShipPlan_Hatch.foot.z + 0.4000000059604645)) - (-3.9000000953674316)))) * 0.75) * $f(Math.sqrt(0.75)));
}
}
function Bilge_Pool(water, width, length, slope) { { let h = $f(water / $f(width * length));
let s = Math.abs(slope);
let sign = ((slope >= 0) ? 1 : (-1));
if ((s < 9.999999747378752E-05)) { return [0, $f(h * 0.5), 0];
}if ((h >= $f($f(width * s) * 0.5))) { return [$f($f($f($f(sign * width) * width) * s) / $f(12 * h)), $f(h * 0.5), 0];
}let b = $f(Math.sqrt($f($f(2 * water) / $f(length * s))));
return [$f(sign * $f($f(width * 0.5) - $f(b / 3))), $f($f(b * s) / 3), $f(sign * $f($f(width * 0.5) - b))];
}
}
function BoatDesign_Finned(d) { let $1; { let verts, tris; ($1 = HullPlan_Shell_BoatDesign(d), (verts = $1[0]), (tris = $1[1]));
let water = new HullWater();
water.Load(verts.slice().map($copy), tris.slice(), d.length);
(d.fins = Fin_LateralPlane(d, (-water.Afloat(d.mass)), Mathf_Clamp_Int32_Int32_Int32($i($round($f(d.length / 2))), 3, 14)));
return d;
}
}
function BoatDesign_get_Raft() { let $1; { return BoatDesign_Finned(($1 = new BoatDesign(), ($1.name = "Log raft"), ($1.length = 4), ($1.beam = 2.4000000953674316), ($1.depth = 0.4000000059604645), ($1.sectionSquareness = 10), ($1.endSharpness = 0), ($1.sheer = 0), ($1.keelDepth = 0), ($1.mass = 820), ($1.centreOfMassHeight = 0.20000000298023224), ($1.awash = true), ($1.slips = 0.10000000149011612), ($1.rowers = 2), ($1.pushPerRower = 150), ($1.strokeSpeed = 2.5999999046325684), ($1.strokePeriod = 2.200000047683716), ($1.oarsFloor = 1.5), ($1.rudderArea = 0.4000000059604645), ($1.windage = 1.5), ($1.sailArea = 12), ($1.sailHeight = 1.899999976158142), ($1.mastForward = 1.399999976158142), ($1.squareSail = true), $1));
}
}
function BoatStep_DampedInTheWater(body, d, water) { return BoatStep_DampedInTheWater$(body, d, water.x, water.y, water.z); }
function BoatStep_DampedInTheWater$(body, d, water$x, water$y, water$z) { let $1, $2, $3, $4, $5, $6; { ($3 = $f(body.Mass * $f(0.009999999776482582 * ($2 = $f(14000 / ($1 = d.mass, (($1 > 1) ? $1 : 1))), ((1 < $2) ? 1 : $2)))), $4 = $f(water$x * $3), $5 = $f(0 * $3), $6 = $f(water$z * $3), body.AddForce$($4, $5, $6));
}
}
function BoatStep_MastOffset(d, m) { { return ((m === 0) ? 0 : $f($f((((m % 2 | 0) === 1) ? 1 : (-1)) * $f(((m + 1 | 0) / 2 | 0))) * d.mastSpread));
}
}
function BoatStep_WaterlineOf(d) { { return $f((-d.depth) * 0.5);
}
}
function BoatWeight_CrewAt_Vector3_Single(place, high) { BoatWeight_CrewAt_Vector3_Single$(place.x, place.y, place.z, high); return new Vector3($r[0], $r[1], $r[2]); }
function BoatWeight_CrewAt_Vector3_Single$(place$x, place$y, place$z, high) { { $r[0] = $f(place$x + $f(0 * high)), $r[1] = $f(place$y + $f(1 * high)), $r[2] = $f(place$z + $f(0 * high));
return;
}
}
function BoatWeight_HullMass(d) { let $1, $2; { return ((((d.rowers > 0) || (d.sailArea > 0)) || (d.motorPush > 0)) ? ($1 = $f(d.mass - 75), $2 = $f(d.mass * 0.5), (($1 > $2) ? $1 : $2)) : d.mass);
}
}
function BoatWeight_OnDeck(d, place) { BoatWeight_OnDeck$(d, place.x, place.y, place.z); return new Vector3($r[0], $r[1], $r[2]); }
function BoatWeight_OnDeck$(d, place$x, place$y, place$z) { let $1, $2, $3; { $1 = Mathf_Clamp_Single_Single_Single(place$x, $f((-d.beam) * 0.5), $f(d.beam * 0.5)), $2 = Mathf_Clamp_Single_Single_Single(place$y, (-d.depth), $f(d.depth + 1)), $3 = Mathf_Clamp_Single_Single_Single(place$z, $f((-d.length) * 0.5), $f(d.length * 0.5)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function BoatWeight_Parallel(m, d) { BoatWeight_Parallel$(m, d.x, d.y, d.z); return new Vector3($r[0], $r[1], $r[2]); }
function BoatWeight_Parallel$(m, d$x, d$y, d$z) { { $r[0] = $f($f($f(d$y * d$y) + $f(d$z * d$z)) * m), $r[1] = $f($f($f(d$x * d$x) + $f(d$z * d$z)) * m), $r[2] = $f($f($f(d$x * d$x) + $f(d$y * d$y)) * m);
return;
}
}
function Breakers_Bigger(strength) { { return $f(1 + $f($f(8 - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5))));
}
}
function Breakers_BreakingAt(sea, xz, strength) { return Breakers_BreakingAt$(sea, xz.x, xz.y, strength); }
function Breakers_BreakingAt$(sea, xz$x, xz$y, strength) { let $1, $2; { return (Breakers_Rest$(sea, xz$x, xz$y, 3), $1 = $r[0], $2 = $r[1], Breakers_FoldsAt$(sea, $1, $2, strength));
}
}
function Breakers_CrestVelocity(sea) { Breakers_CrestVelocity$(sea); return new Vector3($r[0], $r[1], $r[2]); }
function Breakers_CrestVelocity$(sea) { let $1, $2; { let sum$x = 0, sum$y = 0;
let weight = 0;
{ let i = 0;
for (; (i < sea.drawn); (i = (i + 1 | 0))) { let w = $seen(sea.waves, i).$copy();
if ((w.k <= 0)) { continue;
}let steep = $f($f($f(w.a * w.k) * w.a) * w.k);
$1 = w.dir, $2 = $f($f(steep * w.omega) / w.k), sum$x = $f(sum$x + $f($1.x * $2)), sum$y = $f(sum$y + $f($1.y * $2));
(weight = $f(weight + steep));
}
}
if ((weight < 9.999999960041972E-13)) { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}sum$x = $f(sum$x / weight), sum$y = $f(sum$y / weight);
$r[0] = sum$x, $r[1] = 0, $r[2] = sum$y;
return;
}
}
function Breakers_FoldAt_Single(strength) { { return Breakers_FoldAt_Singles_Single(Breakers_BreaksUnder, strength);
}
}
function Breakers_FoldAt_Singles_Single(under, strength) { let $1; { let at = Mathf_Clamp_Single_Single_Single(strength, 0, $f($f(under.length) - 1.0010000467300415));
return ($1 = $at(under, $i(at)), $f($1 + $f($f($at(under, ($i(at) + 1 | 0)) - $1) * Mathf_Clamp01($f(at - $f($i(at)))))));
}
}
function Breakers_FoldsAt(sea, x0, strength) { return Breakers_FoldsAt$(sea, x0.x, x0.y, strength); }
function Breakers_FoldsAt$(sea, x0$x, x0$y, strength) { { let fold = Breakers_FoldAt_Singles_Single(Breakers_BreaksUnder, strength);
return ((fold > 0) ? Mathf_Clamp01($f($f(fold - Breakers_Jacobian$(sea, x0$x, x0$y)) / fold)) : 0);
}
}
function Breakers_Gentler(strength) { { return $f(0.15000000596046448 + $f($f(1 - 0.15000000596046448) * Mathf_Clamp01($f($f(strength - 2.5) / 1.5))));
}
}
function Breakers_InflowAt(strength) { { return $f($f(0.30000001192092896 * $f(1 + $f($f(8 - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5))))) * $f(0.15000000596046448 + $f($f(1 - 0.15000000596046448) * Mathf_Clamp01($f($f(strength - 2.5) / 1.5)))));
}
}
function Breakers_Jacobian(sea, x0) { return Breakers_Jacobian$(sea, x0.x, x0.y); }
function Breakers_Jacobian$(sea, x0$x, x0$y) { let $1, $2, $3, $4; { let jxx = 1;
let jxz = 0;
let jzz = 1;
let low = ((sea.windShadow != null) ? ($1 = $f((sea.atX + x0$x)), $2 = $f((sea.atZ + x0$y)), ($3 = $f(sea.windShadow.At$($1, $2)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($3))))) : 1);
{ let i = 0;
for (; (i < sea.drawn); (i = (i + 1 | 0))) { let w = $seen(sea.waves, i).$copy();
let s = ($4 = $f($f(w.k * $f($f(w.dir.x * x0$x) + $f(w.dir.y * x0$y))) - $seen(sea.phase, i)), $f(Math.sin($4)));
let fold = $f($f($f(w.q * $f(w.a * ((w.tag < 0.5) ? low : 1))) * w.k) * s);
(jxx = $f(jxx - $f($f(fold * w.dir.x) * w.dir.x)));
(jxz = $f(jxz - $f($f(fold * w.dir.x) * w.dir.y)));
(jzz = $f(jzz - $f($f(fold * w.dir.y) * w.dir.y)));
}
}
return $f($f(jxx * jzz) - $f(jxz * jxz));
}
}
function Breakers_ReachAt(strength) { { return $f(0.4000000059604645 * $f(1 + $f($f(8.5 - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5)))));
}
}
function Breakers_Rest(sea, xz, iterations) { Breakers_Rest$(sea, xz.x, xz.y, iterations); return new Vector2($r[0], $r[1]); }
function Breakers_Rest$(sea, xz$x, xz$y, iterations) { let $1, $2, $3, $4, $5, $6; { let x0$x = xz$x, x0$y = xz$y;
let low = ((sea.windShadow != null) ? ($1 = $f((sea.atX + xz$x)), $2 = $f((sea.atZ + xz$y)), ($3 = $f(sea.windShadow.At$($1, $2)[2] / 0.699999988079071), $f(1 + $f($f(0.3499999940395355 - 1) * Mathf_Clamp01($3))))) : 1);
{ let n = 0;
for (; (n < iterations); (n = (n + 1 | 0))) { let d$x = 0, d$y = 0;
{ let i = 0;
for (; (i < sea.drawn); (i = (i + 1 | 0))) { let w = $seen(sea.waves, i).$copy();
let c = ($4 = $f($f(w.k * $f($f(w.dir.x * x0$x) + $f(w.dir.y * x0$y))) - $seen(sea.phase, i)), $f(Math.cos($4)));
$5 = w.dir, $6 = $f($f(w.q * $f(w.a * ((w.tag < 0.5) ? low : 1))) * c), d$x = $f(d$x + $f($5.x * $6)), d$y = $f(d$y + $f($5.y * $6));
}
}
x0$x = $f(xz$x - d$x), x0$y = $f(xz$y - d$y);
}
}
$r[0] = x0$x, $r[1] = x0$y;
return;
}
}
function Breakers_SquareAt(strength) { { return $f(1 + $f($f(3 - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5))));
}
}
function Breakers_Stormier(strength, atStorm) { { return $f(1 + $f($f(atStorm - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5))));
}
}
function Breakers_SurgeAt(strength) { { return $f(0.6000000238418579 * $f(1 + $f($f(0.25 - 1) * Mathf_Clamp01($f($f(strength - 4) / 1.5)))));
}
}
function BreakingWater_SurgeShare(breaking, depth, surge) { { return $f($f(surge * breaking) * $f(Math.exp($f((-((depth > 0) ? depth : 0)) / 0.4000000059604645))));
}
}
function CavesHere_Over(places, n, height, velocity) { let $1, $2, $3, $4; { if ((CavesHere_here == null)) { return;
}{ let i = 0;
for (; (i < n); (i = (i + 1 | 0))) { let level, flow; if (($3 = CavesHere_Water($at(places, i).$copy(), ($1 = { v: null }), ($2 = { v: null })), (level = $1.v), (flow = $2.v), $3)) { ($4 = [level, flow.$copy()], $put(height, i, $4[0]), $put(velocity, i, $4[1]));
}}
}
}
}
function CavesHere_Water(at, level, flow) { return CavesHere_Water$(at.x, at.y, at.z, level, flow); }
function CavesHere_Water$(at$x, at$y, at$z, level, flow) { let $1, $2, $3; { (level.v = 0);
(flow.v = new Vector3(0, 0, 0));
return (((CavesHere_here != null) && CavesHere_here.Holds$(at$x, at$y, at$z)) && ($3 = CavesHere_here.Water(new Vector3(at$x, at$y, at$z), ($1 = { v: null }), ($2 = { v: null })), (level.v = $1.v), (flow.v = $2.v), $3));
}
}
function CitySwitches_Add(given, words, typed, left) { { let adds = false;
for (let w of words) { { if (($code(w, 0) === 45)) { (adds = ((typed.indexOf(w) < 0) && !left.includes(w)));
}if (adds) { given.push(w);
}}
}
}
}
function CitySwitches_Given(typed) { { let at = typed.findIndex((v) => ((w) => { { return CitySwitches_All.some((v) => ((c) => { { return (c[0] === w);
}
})(v));
}
})(v));
if ((at < 0)) { return typed;
}let words = $copy($find(CitySwitches_All, ((c) => { { return (c[0] === $at(typed, at));
}
}), () => [null, null]))[1];
let left = AllNew_LeftOut(typed);
let given = [];
{ let i = 0;
for (; (i < typed.length); (i = (i + 1 | 0))) { if ((i === at)) { CitySwitches_Add(given, words, typed, left);
} else { if (!CitySwitches_All.some((v) => ((c) => { { return (c[0] === $at(typed, i));
}
})(v))) { given.push($at(typed, i));
}}}
}
return given.slice();
}
}
function CommandLine_get_Given() { { return (CommandLine_given ?? (CommandLine_given = AllNew_Started(CitySwitches_Given(['boat']), false)));
}
}
function CommandLine_Has(name) { { return (CommandLine_get_Given().indexOf(name) >= 0);
}
}
function CoreBoat_DryCentre(d) { CoreBoat_DryCentre$(d); return new Vector3($r[0], $r[1], $r[2]); }
function CoreBoat_DryCentre$(d) { { $r[0] = 0, $r[1] = $f((-d.depth) + d.centreOfMassHeight), $r[2] = 0;
return;
}
}
function CoreBoat_DryInertia(d) { CoreBoat_DryInertia$(d); return new Vector3($r[0], $r[1], $r[2]); }
function CoreBoat_DryInertia$(d) { let $1, $2, $3, $4, $5, $6, $7; { let cv, ct; ($1 = HullPlan_Shell_BoatDesign_Int32_Int32(d, 8, 3), (cv = $1[0]), (ct = $1[1]));
$7 = CoreBody_InertiaOf(cv.slice().map($copy), ct.slice(), d.mass, (CoreBoat_DryCentre$(d), $2 = $r[0], $3 = $r[1], $4 = $r[2], new Vector3($2, $3, $4)), ($5 = { v: null }), ($6 = { v: null })), $r[0] = $7.x, $r[1] = $7.y, $r[2] = $7.z;
return;
}
}
function CoreBoat_WaterOf(d) { let $1, $2, $3, $4; { let verts, tris; ($1 = HullPlan_Shell_BoatDesign(d), (verts = $1[0]), (tris = $1[1]));
let min = 3.4028234663852886E+38;
let max = (-3.4028234663852886E+38);
for (let v of verts) { { (min = ($2 = v.z, ((min < $2) ? min : $2)));
(max = ($3 = v.z, ((max > $3) ? max : $3)));
}
}
let w = ($4 = new HullWater(), ($4.waterlineLength = ((d.waterline > 0) ? d.waterline : $f(d.length * ((d.endSharpness > 0) ? 0.8999999761581421 : 1)))), ($4.dragMass = d.mass), ($4.planingDrag = d.planingDrag), ($4.speedWall = d.speedWall), ($4.slips = d.slips), ($4.slipsAcross = d.slipsAcross), $4);
w.Load(verts.slice().map($copy), tris.slice(), $f(max - min));
return w;
}
}
function CoreBody_InertiaOf(verts, tris, mass, about, volume, products) { CoreBody_InertiaOf$(verts, tris, mass, about.x, about.y, about.z, volume, products); return new Vector3($r[0], $r[1], $r[2]); }
function CoreBody_InertiaOf$(verts, tris, mass, about$x, about$y, about$z, volume, products) { let $1, $2, $3; { let v = 0;
let xx = 0;
let yy = 0;
let zz = 0;
let xy = 0;
let yz = 0;
let zx = 0;
{ let i = 0;
for (; (i < tris.length); (i = (i + 3 | 0))) { $1 = $at(verts, $at(tris, i));
let a$x = $f($1.x - about$x), a$y = $f($1.y - about$y), a$z = $f($1.z - about$z);
$2 = $at(verts, $at(tris, (i + 1 | 0)));
let b$x = $f($2.x - about$x), b$y = $f($2.y - about$y), b$z = $f($2.z - about$z);
$3 = $at(verts, $at(tris, (i + 2 | 0)));
let c$x = $f($3.x - about$x), c$y = $f($3.y - about$y), c$z = $f($3.z - about$z);
let d = $f($f($f(a$x * $f($f(b$y * c$z) - $f(b$z * c$y))) + $f(a$y * $f($f(b$z * c$x) - $f(b$x * c$z)))) + $f(a$z * $f($f(b$x * c$y) - $f(b$y * c$x))));
(v = (v + (d / 6)));
(xx = (xx + (d * (((((((a$x * a$x) + (b$x * b$x)) + (c$x * c$x)) + (a$x * b$x)) + (b$x * c$x)) + (c$x * a$x)) / 60))));
(yy = (yy + (d * (((((((a$y * a$y) + (b$y * b$y)) + (c$y * c$y)) + (a$y * b$y)) + (b$y * c$y)) + (c$y * a$y)) / 60))));
(zz = (zz + (d * (((((((a$z * a$z) + (b$z * b$z)) + (c$z * c$z)) + (a$z * b$z)) + (b$z * c$z)) + (c$z * a$z)) / 60))));
(xy = (xy + (d * ((((((((2 * (((a$x * a$y) + (b$x * b$y)) + (c$x * c$y))) + (a$x * b$y)) + (a$y * b$x)) + (a$x * c$y)) + (a$y * c$x)) + (b$x * c$y)) + (b$y * c$x)) / 120))));
(yz = (yz + (d * ((((((((2 * (((a$y * a$z) + (b$y * b$z)) + (c$y * c$z))) + (a$y * b$z)) + (a$z * b$y)) + (a$y * c$z)) + (a$z * c$y)) + (b$y * c$z)) + (b$z * c$y)) / 120))));
(zx = (zx + (d * ((((((((2 * (((a$z * a$x) + (b$z * b$x)) + (c$z * c$x))) + (a$z * b$x)) + (a$x * b$z)) + (a$z * c$x)) + (a$x * c$z)) + (b$z * c$x)) + (b$x * c$z)) / 120))));
}
}
let density = (mass / v);
(volume.v = $f(v));
(products.v = new Vector3($f(((-density) * yz)), $f(((-density) * zx)), $f(((-density) * xy))));
$r[0] = $f((density * (yy + zz))), $r[1] = $f((density * (xx + zz))), $r[2] = $f((density * (xx + yy)));
return;
}
}
function CoreBody_Inverse(q) { CoreBody_Inverse$(q.w, q.x, q.y, q.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function CoreBody_Inverse$(q$w, q$x, q$y, q$z) { { $r[0] = q$w, $r[1] = (-q$x), $r[2] = (-q$y), $r[3] = (-q$z);
return;
}
}
function CoreBody_Mixed(a1, b1, c1, a2, b2, c2) { { return ((((((((2 * (((a1 * a2) + (b1 * b2)) + (c1 * c2))) + (a1 * b2)) + (a2 * b1)) + (a1 * c2)) + (a2 * c1)) + (b1 * c2)) + (b2 * c1)) / 120);
}
}
function CoreBody_Second(a, b, c) { { return (((((((a * a) + (b * b)) + (c * c)) + (a * b)) + (b * c)) + (c * a)) / 60);
}
}
function CoreBody_Turned(q, by) { CoreBody_Turned$(q.w, q.x, q.y, q.z, by.x, by.y, by.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function CoreBody_Turned$(q$w, q$x, q$y, q$z, by$x, by$y, by$z) { let $1, $2, $3, $4; { let angle = $f(Math.sqrt($f($f($f(by$x * by$x) + $f(by$y * by$y)) + $f(by$z * by$z))));
if ((angle < 9.999999717180685E-10)) { $r[0] = q$w, $r[1] = q$x, $r[2] = q$y, $r[3] = q$z;
return;
}let axis$x = $f(by$x / angle), axis$y = $f(by$y / angle), axis$z = $f(by$z / angle);
let s = $f(Math.sin($f(angle * 0.5)));
$1 = $f(Math.cos($f(angle * 0.5))), $2 = $f(axis$x * s), $3 = $f(axis$y * s), $4 = $f(axis$z * s);
let r$w = $f($f($f($f($1 * q$w) - $f($2 * q$x)) - $f($3 * q$y)) - $f($4 * q$z)), r$x = $f($f($f($f($1 * q$x) + $f($2 * q$w)) + $f($3 * q$z)) - $f($4 * q$y)), r$y = $f($f($f($f($1 * q$y) + $f($3 * q$w)) + $f($4 * q$x)) - $f($2 * q$z)), r$z = $f($f($f($f($1 * q$z) + $f($4 * q$w)) + $f($2 * q$y)) - $f($3 * q$x));
let n = $f(Math.sqrt($f($f($f($f(r$x * r$x) + $f(r$y * r$y)) + $f(r$z * r$z)) + $f(r$w * r$w))));
$r[0] = $f(r$w / n), $r[1] = $f(r$x / n), $r[2] = $f(r$y / n), $r[3] = $f(r$z / n);
return;
}
}
function Fin_AspectOf(span, chord) { { return $f($f(2 * span) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513));
}
}
function Fin_DragOf(cl, aspect, alpha) { { let induced = ((aspect > 0) ? $f($f(cl * cl) / $f($f(3.1415927410125732 * aspect) * 0.800000011920929)) : 0);
let sin = $f(Math.sin(alpha));
return $f(induced + ((Math.abs(alpha) > 0.3141592741012573) ? $f($f(1.2000000476837158 * sin) * sin) : 0));
}
}
function Fin_LateralPlane(d, waterline, strips) { let $1, $2; { let under = [];
let step = $f(d.length / $f(strips));
let area = 0;
let deepest = 0;
{ let i = 0;
for (; (i < strips); (i = (i + 1 | 0))) { let z = $f($f((-d.length) * 0.5) + $f(step * $f($f(i) + 0.5)));
let span = Fin_UnderAt(d, waterline, z);
if ((span <= 0)) { continue;
}under.push([z, span]);
(area = $f(area + $f(span * step)));
(deepest = ((deepest > span) ? deepest : span));
}
}
let chord = $f(area / ((deepest > 0.0010000000474974513) ? deepest : 0.0010000000474974513));
let slope = ($1 = $f($f(2 * deepest) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513)), $f($f(6.2831854820251465 * $1) / $f(2 + $f(Math.sqrt($f($f($1 * $1) + 4))))));
let aspect = $f($f(2 * deepest) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513));
let fins = [];
for (let $it of under) { let z, span; $2 = $it; (z = $2[0]); (span = $2[1]); { fins.push(new Fin().$new_Single_Single_Single_Single_Single_Single(z, $f(waterline - $f(span * 0.5)), $f(span * step), slope, aspect, span));
}}
return fins.slice();
}
}
function Fin_LiftOf(slope, alpha) { { let stall = 0.3141592741012573;
let a = Math.abs(alpha);
if ((a <= stall)) { return $f(slope * alpha);
}let plate = $f($f(slope * stall) / $f(Math.sin($f(2 * stall))));
return $f($f(((alpha >= 0) ? 1 : (-1)) * plate) * $f(Math.sin($f(2 * ((a < 1.5707963705062866) ? a : 1.5707963705062866)))));
}
}
function Fin_SlopeOf(span, chord) { { let a = $f($f(2 * span) / ((chord > 0.0010000000474974513) ? chord : 0.0010000000474974513));
return $f($f(6.2831854820251465 * a) / $f(2 + $f(Math.sqrt($f($f(a * a) + 4)))));
}
}
function Fin_UnderAt(d, waterline, z) { let $1; { let hull = ($1 = $f(waterline - HullPlan_BottomAt(d, z)), ((0 > $1) ? 0 : $1));
let keel = (Math.abs(z) <= $f($f(d.length * 0.5) * d.keelLength));
return (((hull > 0) && keel) ? $f(hull + d.keelDepth) : hull);
}
}
function FirstSquall_Beats(since) { { let t = $f(since);
return (((t < (-20)) || (t > (-6))) ? 0 : Mathf_Clamp01($f($f(Math.sin($f($f(t + 20) * 1.5))) * 1.600000023841858)));
}
}
function FirstSquall_Comes(far, pace) { let $1; { return ($1 = $f(far - $f(22 * Mathf_Clamp_Single_Single_Single(pace, 1, 3))), ($1 < 120));
}
}
function FirstSquall_Far(since) { { return Mathf_Clamp01($f($f(((-since) - 4)) / 26));
}
}
function FirstSquall_Shown(since) { let $1, $2, $3; { return (((since < (-30)) || (since > 0)) ? 0 : ($1 = $f($f((since + 30)) / 5), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function HerWord_Of(she) { let $1, $2, $3, $4, $5, $6, $7, $8; { let w = $made(26, () => 0);
let body = she.boat.body;
let step = she.boat.step;
$1 = body.rotation;
let q$w = $1.w, q$x = $1.x, q$y = $1.y, q$z = $1.z;
let sign = ((q$w < 0) ? (-10000) : 10000);
$put(w, 0, $i($round((she.boat.time * 1000))));
($2 = body.position, HerWord_Three$(w, 1, $2.x, $2.y, $2.z, 1000));
HerWord_Three$(w, 4, q$x, q$y, q$z, sign);
($3 = body.velocity, HerWord_Three$(w, 7, $3.x, $3.y, $3.z, 1000));
($4 = body.angularVelocity, HerWord_Three$(w, 10, $4.x, $4.y, $4.z, 1000));
$put(w, 13, $i($round($f(step.Rudder.set * 10))));
$put(w, 14, $i($round($f(step.Rudder.angle * 10))));
$put(w, 15, $i($round($f(step.Sail.sheet * 10))));
$put(w, 16, $i($round($f(step.Sail.Boom * 10))));
$put(w, 19, (((((step.Sail.SheetParted ? 0 : 1) + (step.tied ? 2 : 0) | 0) + ((step.tied && (step.painterCleat.z < 0)) ? 4 : 0) | 0) + (step.MastBroken ? 8 : 0) | 0) + (she.furled ? 16 : 0) | 0));
$put(w, 20, she.leg);
$put(w, 21, ((she.turnsFrom < 0) ? (-1) : $i($round((she.turnsFrom * 1000)))));
$put(w, 22, $i($round($f(step.post.x * 1000))));
$put(w, 23, $i($round($f(step.post.z * 1000))));
$put(w, 24, $i($round($f(step.tieLength * 1000))));
$put(w, 25, $i($round($f($f(body.position.y - ($5 = body.position.x, $6 = body.position.z, $7 = $f(she.share * ((she.bedAt != null) ? she.Shelter$($5, $6) : 1)), $8 = $f(she.share * she.shoal), she.waves.Sample(new Vector2($5, $6), 4, $f($7 / $8))[0])) * 1000))));
return w;
}
}
function HerWord_Place(w) { HerWord_Place$(w); return new Vector3($r[0], $r[1], $r[2]); }
function HerWord_Place$(w) { let $1, $2, $3; { $1 = $f($f($at(w, 1)) * 0.0010000000474974513), $2 = $f($f($at(w, 2)) * 0.0010000000474974513), $3 = $f($f($at(w, 3)) * 0.0010000000474974513), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function HerWord_Sound(w) { { if ((((w == null) || (w.length !== 26)) || ($at(w, 0) < 0))) { return false;
}{ let i = 0;
for (; (i < 3); (i = (i + 1 | 0))) { if ((Math.abs($at(w, (1 + i | 0))) > ((i === 1) ? 60000 : 20000000))) { return false;
}if ((((Math.abs($at(w, (4 + i | 0))) > 10000) || (Math.abs($at(w, (7 + i | 0))) > 20000)) || (Math.abs($at(w, (10 + i | 0))) > 20000))) { return false;
}}
}
if ((((((Math.abs($at(w, 13)) > 350) || (Math.abs($at(w, 14)) > 350)) || ($at(w, 15) < 0)) || ($at(w, 15) > 900)) || (Math.abs($at(w, 16)) > 900))) { return false;
}if ((((((((Math.abs($at(w, 17)) > 100) || (Math.abs($at(w, 18)) > 100)) || ($at(w, 19) < 0)) || ($at(w, 19) > 31)) || ($at(w, 20) < 0)) || ($at(w, 20) >= 5)) || ($at(w, 21) < (-1)))) { return false;
}return (((((Math.abs($at(w, 22)) <= 20000000) && (Math.abs($at(w, 23)) <= 20000000)) && ($at(w, 24) >= 0)) && ($at(w, 24) <= 20000)) && (Math.abs($at(w, 25)) <= 20000));
}
}
function HerWord_Speed(w) { HerWord_Speed$(w); return new Vector3($r[0], $r[1], $r[2]); }
function HerWord_Speed$(w) { let $1, $2, $3; { $1 = $f($f($at(w, 7)) * 0.0010000000474974513), $2 = $f($f($at(w, 8)) * 0.0010000000474974513), $3 = $f($f($at(w, 9)) * 0.0010000000474974513), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function HerWord_Spin(w) { HerWord_Spin$(w); return new Vector3($r[0], $r[1], $r[2]); }
function HerWord_Spin$(w) { let $1, $2, $3; { $1 = $f($f($at(w, 10)) * 0.0010000000474974513), $2 = $f($f($at(w, 11)) * 0.0010000000474974513), $3 = $f($f($at(w, 12)) * 0.0010000000474974513), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function HerWord_Three(w, at, v, grain) { return HerWord_Three$(w, at, v.x, v.y, v.z, grain); }
function HerWord_Three$(w, at, v$x, v$y, v$z, grain) { { $put(w, at, $i($round($f(v$x * grain))));
$put(w, (at + 1 | 0), $i($round($f(v$y * grain))));
$put(w, (at + 2 | 0), $i($round($f(v$z * grain))));
}
}
function HerWord_Turned(w) { HerWord_Turned$(w); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function HerWord_Turned$(w) { let $1; { let x = $f($f($at(w, 4)) * 9.999999747378752E-05);
let y = $f($f($at(w, 5)) * 9.999999747378752E-05);
let z = $f($f($at(w, 6)) * 9.999999747378752E-05);
$r[0] = $f(Math.sqrt(($1 = $f($f($f(1 - $f(x * x)) - $f(y * y)) - $f(z * z)), ((0 > $1) ? 0 : $1)))), $r[1] = x, $r[2] = y, $r[3] = z;
return;
}
}
function HerWord_Whole(v, grain) { { return $i($round($f(v * grain)));
}
}
function HullPlan_BottomAt(d, z) { { let u = Mathf_Clamp_Single_Single_Single($f(z / $f(d.length * 0.5)), (-1), 1);
return $f($f($f(d.sheer * u) * u) - HullPlan_Draft(d, u));
}
}
function HullPlan_Cap(verts, tris, start, ring, facingForward) { let $1, $2; { let centre$x = 0, centre$y = 0, centre$z = 0;
{ let j = 0;
for (; (j < ring); (j = (j + 1 | 0))) { $1 = $at(verts, (start + j | 0)), centre$x = $f(centre$x + $1.x), centre$y = $f(centre$y + $1.y), centre$z = $f(centre$z + $1.z);
}}
$2 = $f(ring), centre$x = $f(centre$x / $2), centre$y = $f(centre$y / $2), centre$z = $f(centre$z / $2);
let c = verts.length;
verts.push(new Vector3(centre$x, centre$y, centre$z));
{ let j = 0;
for (; (j < ring); (j = (j + 1 | 0))) { let a = (start + j | 0);
let b = (start + $rem((j + 1 | 0), ring) | 0);
if (facingForward) { tris.push(c);
tris.push(b);
tris.push(a);
}
 else { tris.push(c);
tris.push(a);
tris.push(b);
}
}
}
}
}
function HullPlan_Cut(d, u) { { return ((u < 0) ? $f(u * $f(1 - d.transom)) : u);
}
}
function HullPlan_Draft(d, u) { { return $f(d.depth * $f(1 - $f($f(((d.endSharpness > 0) ? 0.3499999940395355 : 0) * u) * u)));
}
}
function HullPlan_Facing(verts, tris, inside, a, b, c, e) { return HullPlan_Facing$(verts, tris, inside.x, inside.y, inside.z, a, b, c, e); }
function HullPlan_Facing$(verts, tris, inside$x, inside$y, inside$z, a, b, c, e) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { $1 = $at(verts, b), $2 = $at(verts, a), $3 = $f($1.x - $2.x), $4 = $f($1.y - $2.y), $5 = $f($1.z - $2.z), $6 = $at(verts, c), $7 = $at(verts, a), $8 = $f($6.x - $7.x), $9 = $f($6.y - $7.y), $10 = $f($6.z - $7.z);
let n$x = $f($f($4 * $10) - $f($5 * $9)), n$y = $f($f($5 * $8) - $f($3 * $10)), n$z = $f($f($3 * $9) - $f($4 * $8));
$11 = $at(verts, a), $12 = $at(verts, b), $13 = $at(verts, c), $14 = $at(verts, e);
let centre$x = $f($f($f($f($11.x + $12.x) + $13.x) + $14.x) * 0.25), centre$y = $f($f($f($f($11.y + $12.y) + $13.y) + $14.y) * 0.25), centre$z = $f($f($f($f($11.z + $12.z) + $13.z) + $14.z) * 0.25);
if (($f($f($f(n$x * $f(centre$x - inside$x)) + $f(n$y * $f(centre$y - inside$y))) + $f(n$z * $f(centre$z - inside$z))) > 0)) { HullPlan_Quad(tris, a, e, c, b);
} else { HullPlan_Quad(tris, a, b, c, e);
}}
}
function HullPlan_Gunwale() { { let ring = 13;
let port = $made(19, () => 0);
let starboard = $made(19, () => 0);
{ let s = 0;
for (; (s <= 18); (s = (s + 1 | 0))) { $put(port, s, Math.imul(s, ring));
$put(starboard, s, ((Math.imul(s, ring) + ring | 0) - 1 | 0));
}
}
return [port, starboard];
}
}
function HullPlan_HalfWidth(d, z) { { return $f($f(d.beam * 0.5) * HullPlan_Width(HullPlan_Cut(d, Mathf_Clamp_Single_Single_Single($f(z / $f(d.length * 0.5)), (-1), 1)), d.endSharpness));
}
}
function HullPlan_HalfWidthAt(d, z, y) { let $1; { let u = Mathf_Clamp_Single_Single_Single($f(z / $f(d.length * 0.5)), (-1), 1);
let top = $f($f(d.sheer * u) * u);
let draft = HullPlan_Draft(d, u);
let width = HullPlan_HalfWidth(d, z);
if ((y >= top)) { return width;
}if (((y <= $f(top - draft)) || (draft <= 0))) { return 0;
}let e = $f(2 / d.sectionSquareness);
let sn = $f(Math.pow($f($f(top - y) / draft), $f(1 / e)));
let c = $f(Math.sqrt(($1 = $f(1 - $f(sn * sn)), ((0 > $1) ? 0 : $1))));
return $f($f(Math.pow(c, e)) * width);
}
}
function HullPlan_Keel(verts, tris, d, segments) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let half = $f($f(d.length * 0.5) * d.keelLength);
let w = ($1 = $f(d.beam * 0.02500000037252903), ((0.03999999910593033 > $1) ? 0.03999999910593033 : $1));
let top = $f((-d.depth) * 0.8999999761581421);
let bottom = $f((-d.depth) - d.keelDepth);
let o = verts.length;
let middles = $made((segments + 1 | 0), () => new Vector3());
{ let i = 0;
for (; (i <= segments); (i = (i + 1 | 0))) { let u = $f($f($f($f(i) / $f(segments)) * 2) - 1);
let rake = ($2 = Mathf_Clamp01($f($f(1 - Math.abs(u)) / 0.30000001192092896)), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4))));
let low = ($5 = $f(top - 0.019999999552965164), $f($5 + $f($f(bottom - $5) * Mathf_Clamp01(rake))));
let z = $f(u * half);
verts.push(new Vector3((-w), top, z));
verts.push(new Vector3(w, top, z));
verts.push(new Vector3(w, low, z));
verts.push(new Vector3((-w), low, z));
$6 = $at(middles, i), $6.x = 0, $6.y = $f($f(top + low) * 0.5), $6.z = z;
}
}
{ let i = 0;
for (; (i < segments); (i = (i + 1 | 0))) { let a = (o + Math.imul(i, 4) | 0);
let b = (a + 4 | 0);
$7 = $at(middles, i), $8 = $at(middles, (i + 1 | 0));
let inside$x = $f($f($7.x + $8.x) * 0.5), inside$y = $f($f($7.y + $8.y) * 0.5), inside$z = $f($f($7.z + $8.z) * 0.5);
HullPlan_Facing$(verts, tris, inside$x, inside$y, inside$z, a, (a + 1 | 0), (b + 1 | 0), b);
HullPlan_Facing$(verts, tris, inside$x, inside$y, inside$z, (a + 1 | 0), (a + 2 | 0), (b + 2 | 0), (b + 1 | 0));
HullPlan_Facing$(verts, tris, inside$x, inside$y, inside$z, (a + 2 | 0), (a + 3 | 0), (b + 3 | 0), (b + 2 | 0));
HullPlan_Facing$(verts, tris, inside$x, inside$y, inside$z, (a + 3 | 0), a, b, (b + 3 | 0));
}
}
$9 = $at(middles, 0), $10 = $at(middles, 1);
let sternInside$x = $f($f($9.x + $10.x) * 0.5), sternInside$y = $f($f($9.y + $10.y) * 0.5), sternInside$z = $f($f($9.z + $10.z) * 0.5);
$11 = $at(middles, segments), $12 = $at(middles, (segments - 1 | 0));
let bowInside$x = $f($f($11.x + $12.x) * 0.5), bowInside$y = $f($f($11.y + $12.y) * 0.5), bowInside$z = $f($f($11.z + $12.z) * 0.5);
HullPlan_Facing$(verts, tris, sternInside$x, sternInside$y, sternInside$z, o, (o + 1 | 0), (o + 2 | 0), (o + 3 | 0));
let e = (o + Math.imul(segments, 4) | 0);
HullPlan_Facing$(verts, tris, bowInside$x, bowInside$y, bowInside$z, e, (e + 1 | 0), (e + 2 | 0), (e + 3 | 0));
}
}
function HullPlan_Quad(tris, a, b, c, d) { { tris.push(a);
tris.push(b);
tris.push(c);
tris.push(a);
tris.push(c);
tris.push(d);
}
}
function HullPlan_Shell_BoatDesign(d) { { return HullPlan_Shell_BoatDesign_Int32_Int32(d, 18, 6);
}
}
function HullPlan_Shell_BoatDesign_Int32_Int32(d, stations, halfSection) { let $1; { let verts = [];
let tris = [];
let ring = (Math.imul(halfSection, 2) + 1 | 0);
{ let s = 0;
for (; (s <= stations); (s = (s + 1 | 0))) { let u = $f($f($f($f(s) / $f(stations)) * 2) - 1);
let z = $f($f(u * d.length) * 0.5);
let width = $f($f(d.beam * 0.5) * HullPlan_Width(HullPlan_Cut(d, u), d.endSharpness));
let draft = HullPlan_Draft(d, u);
let top = $f($f(d.sheer * u) * u);
{ let j = 0;
for (; (j < ring); (j = (j + 1 | 0))) { let theta = $f($f($f(j) / $f((ring - 1 | 0))) * 3.1415927410125732);
let c = $f(Math.cos(theta));
let sn = $f(Math.sin(theta));
let e = $f(2 / d.sectionSquareness);
let x = $f($f((-((c >= 0) ? 1 : (-1))) * $f(Math.pow(Math.abs(c), e))) * ((width > 0.009999999776482582) ? width : 0.009999999776482582));
let y = $f(top - $f($f(Math.pow(Math.abs(sn), e)) * draft));
verts.push(new Vector3(x, y, z));
}
}
}
}
{ let s = 0;
for (; (s < stations); (s = (s + 1 | 0))) { { let j = 0;
for (; ((j + 1 | 0) < ring); (j = (j + 1 | 0))) { let a = (Math.imul(s, ring) + j | 0);
let b = (a + 1 | 0);
let c = (a + ring | 0);
let e = (c + 1 | 0);
HullPlan_Quad(tris, a, c, e, b);
}
}
}}
{ let s = 0;
for (; (s < stations); (s = (s + 1 | 0))) { let port = Math.imul(s, ring);
let star = ((Math.imul(s, ring) + ring | 0) - 1 | 0);
HullPlan_Quad(tris, port, star, (star + ring | 0), (port + ring | 0));
}
}
HullPlan_Cap(verts, tris, 0, ring, false);
HullPlan_Cap(verts, tris, Math.imul(stations, ring), ring, true);
if ((d.keelDepth > 0.009999999776482582)) { HullPlan_Keel(verts, tris, d, stations);
}{ let i = 0;
for (; (i < tris.length); (i = (i + 3 | 0))) { ($1 = [$at(tris, (i + 2 | 0)), $at(tris, (i + 1 | 0))], $put(tris, (i + 1 | 0), $1[0]), $put(tris, (i + 2 | 0), $1[1]));
}}
return [verts, tris];
}
}
function HullPlan_Width(u, sharpness) { { if ((sharpness <= 0)) { return 1;
}let a = $f(1 - $f(Math.pow(Math.abs(u), 2.200000047683716)));
return $f(Math.pow(((a > 0) ? a : 0), $f(sharpness * 0.6000000238418579)));
}
}
function HullWaterParameters_get_Default() { let $1; { return ($1 = new HullWaterParameters(), ($1.slips = 1), ($1.slipsAcross = (-1)), ($1.pressureLinear = 100), ($1.pressureQuadratic = 520), ($1.pressureFalloff = 2), ($1.suctionLinear = 100), ($1.suctionQuadratic = 200), ($1.suctionFalloff = 2), ($1.eddy = 0.5), ($1.slamAt = 160), ($1.slamPower = 2), ($1.slamMost = 8), ($1.waterlineLength = 5), ($1.waveDragAtHullSpeed = 0.029999999329447746), ($1.referenceSpeed = 1), $1);
}
}
function HullWaterParameters_Finite(x) { { return (!Number.isNaN(x) && !(Math.abs(x) === Infinity));
}
}
function HullWaterParameters_NotANumber(name, x) { { return ((!Number.isNaN(x) && !(Math.abs(x) === Infinity)) ? null : ('' + (name ?? '') + " is " + $said(x) + ", not a number"));
}
}
function HullWaterParameters_NotAtLeastNothing(name, x) { { return (((!Number.isNaN(x) && !(Math.abs(x) === Infinity)) && (x >= 0)) ? null : ('' + (name ?? '') + " is " + $said(x) + ": it must be 0 or more"));
}
}
function HullWaterParameters_NotOverNothing(name, x) { { return (((!Number.isNaN(x) && !(Math.abs(x) === Infinity)) && (x > 0)) ? null : ('' + (name ?? '') + " is " + $said(x) + ": it must be more than 0"));
}
}
function Lull_Begins(lain, aboard, far) { { return ((far < 75) && (lain > (aboard ? 30 : 12)));
}
}
function Lull_Share(since) { let $1, $2, $3, $4, $5, $6; { let t = $f(since);
if (((t <= 0) || (t >= 27))) { return 1;
}if ((t < 9)) { return $f(1 + $f($f(0.03999999910593033 - 1) * Mathf_Clamp01(($1 = $f(t / 9), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))))));
}if ((t < 12)) { return 0.03999999910593033;
}return $f(0.03999999910593033 + $f($f(1 - 0.03999999910593033) * Mathf_Clamp01(($4 = $f($f($f(t - 9) - 3) / 15), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))));
}
}
function Lull_Turned(since) { { return (since >= 10.5);
}
}
function Oars_FloorStrength(wind) { { let speeds = SeaWeather_Speeds;
let rising = Mathf_Clamp01($f($f(wind - $at(speeds, 1)) / $f($at(speeds, 2) - $at(speeds, 1))));
let fading = $f(1 - Mathf_Clamp01($f($f(wind - $at(speeds, 3)) / $f($at(speeds, 4) - $at(speeds, 3)))));
return $f(rising * fading);
}
}
function Oars_SwiftIn(wind) { { let speeds = SeaWeather_Speeds;
return $f(1 - Mathf_Clamp01($f($f(wind - $at(speeds, 3)) / $f($at(speeds, 4) - $at(speeds, 3)))));
}
}
function Oars_WheelShare(speed) { { return $f(1 - Mathf_Clamp01($f($f(speed * speed) / 4)));
}
}
function OarsInHand_Toward(off, spin, hard) { OarsInHand_Toward$(off, spin, hard); return new Vector2($r[0], $r[1]); }
function OarsInHand_Toward$(off, spin, hard) { let $1, $2; { (hard = Mathf_Clamp01(hard));
if ((hard < 0.11999999731779099)) { $r[0] = 0, $r[1] = 0;
return;
}(off = Mathf_DeltaAngle(0, off));
let back = (Math.abs(off) > 150);
if (back) { (off = Mathf_DeltaAngle(180, off));
}let turn = Mathf_Clamp_Single_Single_Single($f($f(off * 0.02199999988079071) - $f(spin * 0.029999999329447746)), (-0.8999999761581421), 0.8999999761581421);
let ahead = (back ? (-1) : Mathf_Clamp01($f(1 - $f(Math.abs(off) / 70))));
let most = ($1 = $f(Math.abs(ahead) + Math.abs(turn)), ((1 > $1) ? 1 : $1));
$2 = $f(hard / most), $r[0] = $f($f(ahead + turn) * $2), $r[1] = $f($f(ahead - turn) * $2);
return;
}
}
function SailShape_Arched(arch, out_, v) { { return $f($f($f(arch * $f(1 - v)) * $f(1 - v)) * $f(1 - $f($f($f(out_ * out_) * out_) * out_)));
}
}
function SailShape_Braced(boom, square, heldOff) { { if (!square) { return boom;
}let most = $f(90 - heldOff);
return ((Math.abs(boom) >= most) ? boom : ((boom < 0) ? (-most) : most));
}
}
function SailShape_Eased(was, want, dt, over) { { return $f(was + $f($f(want - was) * Mathf_Clamp01(((dt <= 0) ? 1 : $f(1 - $f(Math.exp($f((-dt) / over))))))));
}
}
function SailShape_LooseFoot(square) { { return (square ? 1 : 0.07999999821186066);
}
}
function SailShape_get_Points() { { return 475;
}
}
function SailShape_Shape_Vector3s_Boolean_Single_Single_Single_Single_Hang_Boolean_Single(points, square, fill, shiver, wind, time, hang, aback, panel) { let $1, $2, $3, $4, $5, $6, $7; { let spots = (square ? SailShape_squareSpots : SailShape_foreAndAftSpots);
let full = Math.abs(fill);
let side = ((fill >= 0) ? 1 : (-1));
let slack = $f(1 - full);
let looseFoot = (square ? 1 : 0.07999999821186066);
let wide = hang.Widest;
let tall = $f($at(hang.y, 18) - $at(hang.y, 0));
{ let j = 0;
let k = 0;
for (; (j <= 18); (j = (j + 1 | 0))) { let rowWide = $at(hang.wide, j);
let clear = $at(hang.clear, j);
let ahead = ((clear < 0) ? (-1) : 1);
let v = $f($f(j) / 18);
let sways = $f(0.8999999761581421 * $f(Math.sin($f($f(time * 0.8999999761581421) + $f(v * 2)))));
{ let i = 0;
for (; (i <= 24); (i = (i + 1 | 0)), (k = (k + 1 | 0))) { let u = $f($f(i) / 24);
let hold = $at(spots.hold, k);
let up = $at(spots.up, k);
let free = $at(spots.free, k);
let along = $at(spots.along, k);
let x = $f($f($f($f($f(side * full) * rowWide) * 0.2199999988079071) * hold) * (square ? up : $f(0.3499999940395355 + $f(0.6499999761581421 * up))));
(x = $f(x + $f($f($f($f(slack * 0.03500000014901161) * wide) * free) * $f(Math.sin($f($f($f(u * 9) + $f(v * 1.2999999523162842)) + sways))))));
if ((shiver !== 0)) { (x = $f(x + $f($f($f($f($f(shiver * wide) * 0.07000000029802322) * $f(0.30000001192092896 + $f(0.699999988079071 * wind))) * free) * $f($f(Math.sin($f($f($f(u * 11) - $f(time * 17)) + $f(v * 2.5)))) + $f(0.5 * $f(Math.sin($f($f($f(u * 19) - $f(time * 29)) - $f(v * 4)))))))));
}let edge = (square ? $f($f(1 - v) * $f(1 - v)) : $f($f(u * u) * $f(1 - $f(Math.abs($f($f(2 * v) - 1)) * 0.5))));
if ((full !== 0)) { (x = $f(x + $f($f($f($f($f(full * wind) * wide) * 0.012000000104308128) * edge) * $f(Math.sin($f($f($f((square ? u : v) * 14) - $f(time * 21)) + $f((square ? v : u) * 5)))))));
}if (((panel > 0) && (full !== 0))) { let across = (square ? $f(u * rowWide) : $f(v * tall));
let inPanel = $f($f(across / panel) - $f(Math.floor($f(across / panel))));
(x = $f(x + $f($f($f($f($f(side * full) * 0.012000000104308128) * ((panel < 1) ? panel : 1)) * $f(Math.sin($f(3.1415927410125732 * inPanel)))) * (square ? $f(hold * up) : free))));
}
let drawn = $f($f(1 - $f($f($f(0.03500000014901161 * full) * Math.abs(along)) * (square ? 2 : 1))) - $f($f(0.019999999552965164 * slack) * Math.abs(along)));
let lift = (square ? $f($f($f($f($f(full * 0.05000000074505806) * tall) * $f(1 - v)) * hold) + ($1 = $f($f(2 * u) - 1), $f($f($f(hang.arch * $f(1 - v)) * $f(1 - v)) * $f(1 - $f($f($f($1 * $1) * $1) * $1))))) : 0);
let droop = (square ? 0 : $f($f($f($f($f($f(slack * looseFoot) * 0.11999999731779099) * tall) * u) * $f(1 - v)) * $f(1 - v)));
if (aback) { let off = Math.abs($f($f(2 * u) - 1));
(x = $f(x * $f(Mathf_Clamp01($f(off * 2.4000000953674316)) * $f(0.6000000238418579 + $f(0.4000000059604645 * off)))));
}
if ((square && (clear !== 0))) { (x = $f(ahead * ($2 = $f(ahead * x), $3 = (-hang.back), (($2 > $3) ? $2 : $3))));
}if ((square && (hang.tuck > 0))) { let off = $f($f(2 * u) - 1);
let tucked = $f($f($f(1 - $f(off * off)) * $f(1 - v)) * $f(Math.sqrt($f(1 - v))));
(lift = $f(lift + $f(hang.tuck * tucked)));
(x = $f(x + $f($f($f($f(ahead * 0.04500000178813934) * hang.tuck) * tucked) * $f(1 + $f(Math.sin($f($f($f(u * 24) * 3.1415927410125732) * 0.5)))))));
}
$4 = $f(x + clear), $5 = $f($f($at(hang.y, j) - droop) + lift), $6 = $f((-hang.luff) - $f($f(rowWide * along) * drawn)), $7 = $at(points, k), $7.x = $4, $7.y = $5, $7.z = $6;
}
}
}
}
}
}
function SailShape_Wanted(across, area, set, still) { let $1, $2; { let pressure = $f(across / ($1 = $f(area * set), (($1 > 0.10000000149011612) ? $1 : 0.10000000149011612)));
return (still ? 0 : $f(((pressure >= 0) ? 1 : (-1)) * ($2 = Mathf_Clamp01($f(Math.abs(pressure) / 22)), $f(Math.sqrt($2)))));
}
}
function SailorSums_Oar(forward, turn) { { return Mathf_Clamp_Single_Single_Single($f(forward + turn), (-1), 1);
}
}
function SailorSums_ThrownByGust(gustStrength, sinceStrike, holding) { { return (((!holding && (gustStrength >= 4)) && (sinceStrike >= 0)) && (sinceStrike < 0.5));
}
}
function SeaAnchor_StemOf(d) { SeaAnchor_StemOf$(d); return new Vector3($r[0], $r[1], $r[2]); }
function SeaAnchor_StemOf$(d) { let $1, $2, $3; { $2 = ($1 = $f(BoatStep_WaterlineOf(d) + 0.25), ((0 < $1) ? 0 : $1)), $3 = $f(((d.waterline > 0) ? d.waterline : $f(d.length * ((d.endSharpness > 0) ? 0.8999999761581421 : 1))) * 0.5), $r[0] = 0, $r[1] = $2, $r[2] = $3;
return;
}
}
function SeaAnchor_WetAt(p, seaHeightAt) { return SeaAnchor_WetAt$(p.x, p.y, p.z, seaHeightAt); }
function SeaAnchor_WetAt$(p$x, p$y, p$z, seaHeightAt) { { return Mathf_Clamp01($f($f(seaHeightAt(new Vector3(p$x, p$y, p$z)) - p$y) / 2));
}
}
function SeaCurrents_ShareOff(fromMiddle) { let $1, $2, $3; { return $f(1 - ($1 = $f($f(fromMiddle - 1500) / 1000), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
}
}
function SeaWaves_AroundTheWorld(length, angle) { { return Swells_AroundTheWorld(length, angle);
}
}
function SeaWaves_Band(i) { { return ((i < 208) ? (i / 16 | 0) : (13 + ((i - 208 | 0) / 32 | 0) | 0));
}
}
function SeaWaves_BandLength(b) { { return ((b < 12.5) ? $f(1.600000023841858 * $f(Math.pow(1.5499999523162842, b))) : $f(80 * $f(Math.pow(1.1299999952316284, $f(b - 13)))));
}
}
function SeaWaves_BandStart(b) { { return ((b < 13) ? Math.imul(b, 16) : (208 + Math.imul((b - 13 | 0), 32) | 0));
}
}
function SeaWaves_BandWays(b) { { return ((b < 13) ? 16 : 32);
}
}
function SeaWaves_Bent(tag) { { return ((tag > 1.5) && (tag < 7.5));
}
}
function SeaWaves_Chop(hs) { let $1; { if ((hs <= $at(SeaWaves_SeaHs, 0))) { return $at(SeaWaves_SeaChop, 0);
}{ let i = 1;
for (; (i < SeaWaves_SeaHs.length); (i = (i + 1 | 0))) { if ((hs <= $at(SeaWaves_SeaHs, i))) { return ($1 = $at(SeaWaves_SeaChop, (i - 1 | 0)), $f($1 + $f($f($at(SeaWaves_SeaChop, i) - $1) * Mathf_Clamp01($f($f(hs - $at(SeaWaves_SeaHs, (i - 1 | 0))) / $f($at(SeaWaves_SeaHs, i) - $at(SeaWaves_SeaHs, (i - 1 | 0))))))));
}}}
return $at(SeaWaves_SeaChop, (SeaWaves_SeaHs.length - 1 | 0));
}
}
function SeaWaves_CrestSharpness(strength) { let $1; { return ($1 = Mathf_Clamp01($f(strength - 4)), $f(1 + $f($f(0.949999988079071 - 1) * Mathf_Clamp01($1))));
}
}
function SeaWaves_Edge(a, cut) { { return ((cut <= 0) ? 1 : Mathf_Clamp01($f($f(a - cut) / cut)));
}
}
function SeaWaves_Faded(a, b, t) { let $1, $2, $3, $4, $5, $6; { return [($1 = a[0], $f($1 + $f($f(b[0] - $1) * t))), ($2 = a[1], $3 = $2.x, $4 = $2.y, $5 = $2.z, $6 = b[1], new Vector3($f($3 + $f($f($6.x - $3) * t)), $f($4 + $f($f($6.y - $4) * t)), $f($5 + $f($f($6.z - $5) * t))))];
}
}
function SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2(here, phase, xz) { SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phase, xz.x, xz.y); return new Vector2($r[0], $r[1]); }
function SeaWaves_FlowBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phase, xz$x, xz$y) { { let x = 0;
let z = 0;
{ let i = 0;
for (; ((i < here.length) && (i < phase.length)); (i = (i + 1 | 0))) { let w = $seen(here, i);
let s = $f($sin($f($f(w.k * $f($f(w.dirX * xz$x) + $f(w.dirZ * xz$y))) - $seen(phase, i))) + $f($f(0.5 * w.up) * w.k));
(x = $f(x + $f(w.flowX * s)));
(z = $f(z + $f(w.flowZ * s)));
}
}
$r[0] = x, $r[1] = z;
return;
}
}
function SeaWaves_ForStrength(strength) { { return [SeaWeather_Table(SeaWaves_SeaHs, strength), SeaWeather_Table(SeaWaves_SeaLength, strength)];
}
}
function SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2(here, phase, x0) { return SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phase, x0.x, x0.y); }
function SeaWaves_HeightBy_ReadOnlySpanOfFlatWave_ReadOnlySpanOfSingle_Vector2$(here, phase, x0$x, x0$y) { let $1; { let height = 0;
let v$x = 0, v$y = 0, v$z = 0;
{ let i = 0;
for (; ((i < here.length) && (i < phase.length)); (i = (i + 1 | 0))) { let s, c; let w = $seen(here, i);
($1 = $sinCos($f($f(w.k * $f($f(w.dirX * x0$x) + $f(w.dirZ * x0$y))) - $seen(phase, i))), (s = $1[0]), (c = $1[1]));
(height = $f(height + $f(w.up * s)));
(v$x = $f(v$x + $f(w.flowX * s)));
(v$z = $f(v$z + $f(w.flowZ * s)));
(v$y = $f(v$y - $f(w.flowDown * c)));
}
}
return [height, new Vector3(v$x, v$y, v$z)];
}
}
function SeaWaves_PhaseAt(w, time, originX, originZ) { { let p = (((w.omega * time) + w.phase0) - (w.k * ((w.dir.x * originX) + (w.dir.y * originZ))));
(p = (p - (Math.floor((p / 6.283185307179586)) * 6.283185307179586)));
return $f(p);
}
}
function SeaWaves_SetsGather(x) { let $1, $2, $3; { return ($1 = $f($f(x - 0.30000001192092896) / 0.11999999731779099), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))));
}
}
function SeaWaves_SetsShare(strength) { { return Mathf_Clamp01($f(strength - 4));
}
}
function SeaWaves_SetsSpike(x) { let $1; { return $f(Math.exp($f((-0.5) * ($1 = $f($f(Math.log(x)) / 0.07999999821186066), $f($1 * $1)))));
}
}
function SeaWaves_SideBy(here, phase, x0) { SeaWaves_SideBy$(here, phase, x0.x, x0.y); return new Vector2($r[0], $r[1]); }
function SeaWaves_SideBy$(here, phase, x0$x, x0$y) { { let x = 0;
let z = 0;
{ let i = 0;
for (; ((i < here.length) && (i < phase.length)); (i = (i + 1 | 0))) { let w = $seen(here, i);
let c = $cos($f($f(w.k * $f($f(w.dirX * x0$x) + $f(w.dirZ * x0$y))) - $seen(phase, i)));
(x = $f(x + $f(w.sideX * c)));
(z = $f(z + $f(w.sideZ * c)));
}
}
$r[0] = x, $r[1] = z;
return;
}
}
function SeaWaves_Sq(v) { { return $f(v * v);
}
}
function SeaWaves_WaysNarrowing(strength) { let $1; { return $f(($1 = Mathf_Clamp01($f(strength - 4)), $f(1 + $f($f(7 - 1) * Mathf_Clamp01($1)))) + $f(2 * Mathf_Clamp01($f(strength - 5))));
}
}
function SeaWeather_Table(table, strength) { let $1, $2, $3; { let s = Mathf_Clamp_Single_Single_Single(strength, 0, $f((table.length - 1 | 0)));
let lo = ($1 = $i(Math.floor(s)), $2 = (table.length - 2 | 0), (($1 < $2) ? $1 : $2));
return ($3 = $at(table, lo), $f($3 + $f($f($at(table, (lo + 1 | 0)) - $3) * Mathf_Clamp01($f(s - $f(lo))))));
}
}
function Seeded_Finish(h) { { { (h = ((h ^ (h >>> 15)) >>> 0));
(h = (Math.imul(h, 739982445) >>> 0));
(h = ((h ^ (h >>> 12)) >>> 0));
(h = (Math.imul(h, 695872825) >>> 0));
(h = ((h ^ (h >>> 15)) >>> 0));
return Seeded_Fraction(h);
}
}
}
function Seeded_Fraction(h) { { return $f($f((((h & 16777215) >>> 0) | 0)) / 16777216);
}
}
function Seeded_HalfFinish(h) { { { (h = ((h ^ (h >>> 15)) >>> 0));
(h = (Math.imul(h, 739982445) >>> 0));
(h = ((h ^ (h >>> 12)) >>> 0));
return Seeded_Fraction(h);
}
}
}
function Seeded_Short(seed, i) { { { return Seeded_HalfFinish((((Math.imul((seed >>> 0), 2654435761) >>> 0) ^ (Math.imul(((i + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0));
}
}
}
function Seeded_Side(seed, positive) { { { return Seeded_HalfFinish((((Math.imul((seed >>> 0), 2654435761) >>> 0) ^ (positive ? 2246822519 : 3266489917)) >>> 0));
}
}
}
function Seeded_Unit_Int32_Int32(seed, i) { { { return Seeded_Finish((((Math.imul((seed >>> 0), 2654435761) >>> 0) ^ (Math.imul(((i + 1 | 0) >>> 0), 2246822519) >>> 0)) >>> 0));
}
}
}
function ShipPlan_Bed(side) { ShipPlan_Bed$(side); return new ShipPlan_Box($r[0], $r[1], $r[2], $r[3]); }
function ShipPlan_Bed$(side) { let $1, $2, $3, $4; { let wall = $f(HullPlan_HalfWidthAt(ShipPlan_Lines, 11.300000190734863, (-0.15000003576278687)) - 0.15000000596046448);
let near = $f(wall - 0.800000011920929);
((side < 0) ? ($1 = (-near), $2 = (-wall), $3 = 11.300000190734863, $4 = 9.40000057220459) : ($1 = wall, $2 = near, $3 = 11.300000190734863, $4 = 9.40000057220459)), $r[0] = $1, $r[1] = $2, $r[2] = $3, $r[3] = $4;
return;
}
}
function ShipPlan_Flat(v) { ShipPlan_Flat$(v.x, v.y, v.z); return new Vector3($r[0], $r[1], $r[2]); }
function ShipPlan_Flat$(v$x, v$y, v$z) { { $r[0] = v$x, $r[1] = 0, $r[2] = v$z;
return;
}
}
function ShipPlan_get_HatchFore() { { return $f(ShipPlan_Hatch.foot.z + 0.4000000059604645);
}
}
function ShipPlan_Inside(z, y) { { return $f(HullPlan_HalfWidthAt(ShipPlan_Lines, z, y) - 0.15000000596046448);
}
}
function ShipPlan_get_MainMast() { { return $at(ShipPlan_Masts, 0);
}
}
function ShipPlan_MakeLadders() { let $1, $2, $3, $4, $5, $6, $7, $8, $9; { let list = [];
for (let m of ShipPlan_Masts) { { for (let side of [(-1), 1]) { { let z = $f(m.z + m.shrouds);
let half = HullPlan_HalfWidth(ShipPlan_Lines, z);
let foot$x = $f(side * half), foot$y = 0.3999999761581421, foot$z = z;
((m === ShipPlan_get_MainMast()) ? (ShipPlan_NestHead$(side, z), $4 = $r[0], $5 = $r[1], $6 = $r[2], $1 = $4, $2 = $5, $3 = $6) : (ShipPlan_MastHead$(m, foot$x, foot$y, foot$z), $7 = $r[0], $8 = $r[1], $9 = $r[2], $1 = $7, $2 = $8, $3 = $9));
let head$x = $1, head$y = $2, head$z = $3;
let standZ = (((z < (-5)) && (z > (-8.5))) ? (-4.5) : z);
list.push(new ShipPlan_Ladder().$new(m, side, new Vector3(foot$x, foot$y, foot$z), new Vector3(head$x, head$y, head$z), new Vector3($f(side * $f($f(HullPlan_HalfWidthAt(ShipPlan_Lines, standZ, (-0.6000000238418579)) - 0.15000000596046448) - 0.5)), (-0.6000000238418579), standZ)));
}
}
}}
return list.slice().map($copy);
}
}
function ShipPlan_MakePortholes() { let $1; { let list = [];
for (let z of [9.600000381469727, 10.800000190734863]) { { for (let side of [(-1), 1]) { { list.push(new ShipPlan_Opening().$new("porthole", ($1 = $f(side * HullPlan_HalfWidthAt(ShipPlan_Lines, z, 0.8500000238418579)), new Vector3($1, 0.8500000238418579, z)), 0.3499999940395355, 0.3499999940395355, true));
}}
}}
return list.slice().map($copy);
}
}
function ShipPlan_MakeStairs() { let $1; { let list = ($1 = [], $1.push(ShipPlan_Hatch), $1);
for (let side of [(-1), 1]) { { let name = ((side < 0) ? "port" : "starboard");
list.push(new ShipPlan_Stair().$new(('' + "the " + (name ?? '') + " stair to the wheel deck"), ShipPlan_MainDeckRoom, ShipPlan_WheelDeckRoom, new Vector3($f(side * 1.850000023841858), (-0.6000000238418579), (-5)), new Vector3($f(side * 1.850000023841858), 2.1999998092651367, (-8.5)), 15, 0.8999999761581421));
list.push(new ShipPlan_Stair().$new(('' + "the " + (name ?? '') + " stair to the fore deck"), ShipPlan_MainDeckRoom, ShipPlan_ForeDeckRoom, new Vector3($f(side * 1.850000023841858), (-0.6000000238418579), 5.649999618530273), new Vector3($f(side * 1.850000023841858), 1.600000023841858, 8.399999618530273), 12, 0.8999999761581421));
}
}
return list.slice().map($copy);
}
}
function ShipPlan_MastHead(m, foot) { ShipPlan_MastHead$(m, foot.x, foot.y, foot.z); return new Vector3($r[0], $r[1], $r[2]); }
function ShipPlan_MastHead$(m, foot$x, foot$y, foot$z) { let $1, $2, $3, $4, $5; { new Vector2(foot$x, $f(foot$z - m.z)).normalized$(), $1 = $r[0], $2 = $r[1];
let way$x = $1, way$y = $2;
let r = $f($f(m.diameter * 0.5) + 0.03999999910593033);
$3 = $f(way$x * r), $4 = $f($at(m.yards, 0)[0] - 0.4000000059604645), $5 = $f(m.z + $f(way$y * r)), $r[0] = $3, $r[1] = $4, $r[2] = $5;
return;
}
}
function ShipPlan_get_NestFloor() { { return 17.69999885559082;
}
}
function ShipPlan_NestHead(side, footZ) { ShipPlan_NestHead$(side, footZ); return new Vector3($r[0], $r[1], $r[2]); }
function ShipPlan_NestHead$(side, footZ) { let $1, $2; { let m = ShipPlan_get_MainMast();
new Vector2($f(side * 1), $f($f(footZ - m.z) * 0.6000000238418579)).normalized$(), $1 = $r[0], $2 = $r[1];
let way$x = $1, way$y = $2;
let r = 1.25;
$r[0] = $f(way$x * r), $r[1] = $f(17.69999885559082 - 0.11999999731779099), $r[2] = $f(m.z + $f(way$y * r));
return;
}
}
function SkyFaces_FillPlan(plan) { { (SkyFaces_plan = (plan ?? $throw("ArgumentNullException")));
}
}
function SkyFaces_get_Plan() { { return (SkyFaces_plan ?? $throw("InvalidOperationException"));
}
}
function SkyFaces_get_PlanFilled() { { return (SkyFaces_plan != null);
}
}
function SquallSigns_Breath(time, t) { return SquallSigns_Breath$(time, t.gust, t.strength, t.strikes); }
function SquallSigns_Breath$(time, t$gust, t$strength, t$strikes) { let $1, $2, $3; { let size = Mathf_Clamp01($f($f(t$strength - 2) / 3));
let since = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes)));
if ((since > (-6))) { return $f(1 + $f($f($f(1 + $f($f(0.30000001192092896 - 1) * Mathf_Clamp01((((-6) !== (-4)) ? Mathf_Clamp01($f($f(((since < 0) ? since : 0) - (-6)) / $f((-4) - (-6)))) : 0)))) - 1) * Mathf_Clamp01(size)));
}return $f(1 + $f($f(($1 = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust))), ((($1 <= 0) || ($1 >= 3)) ? 1 : $f(1 + $f($f(1.7000000476837158 - 1) * Mathf_Clamp01(($2 = $f($1 / 0.5), $3 = $f($f(3 - $1) / 0.5), (($2 < $3) ? $2 : $3))))))) - 1) * Mathf_Clamp01(size)));
}
}
function SquallSigns_GustComes(fromTheDock) { { return (fromTheDock < 240);
}
}
function SquallSigns_GustSeen(time, t) { return SquallSigns_GustSeen$(time, t.gust, t.strength, t.strikes); }
function SquallSigns_GustSeen$(time, t$gust, t$strength, t$strikes) { { let before = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust)));
return (((before > (-5)) && (before < 15)) && ((Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes))) < (-8)));
}
}
function SquallSigns_Hangs(since) { { return $f(1 + $f($f(0.30000001192092896 - 1) * Mathf_Clamp01((((-6) !== (-4)) ? Mathf_Clamp01($f($f(since - (-6)) / $f((-4) - (-6)))) : 0))));
}
}
function SquallSigns_Heard(time, t) { return SquallSigns_Heard$(time, t.gust, t.strength, t.strikes); }
function SquallSigns_Heard$(time, t$gust, t$strength, t$strikes) { { let since = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes)));
let before = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust)));
let coming = 0;
if (((since > (-7)) && (since < 4))) { (coming = ((since < 0) ? $f($f(since + 7) / 7) : 1));
} else { if (((before > (-7)) && (before < 3))) { (coming = $f(0.6000000238418579 * ((before < 0) ? $f($f(before + 7) / 7) : $f(1 - $f(before / 3)))));
}}return $f($f(coming * coming) * Mathf_Clamp01($f($f(t$strength - 2) / 3)));
}
}
function SquallSigns_Light(time, t) { return SquallSigns_Light$(time, t.gust, t.strength, t.strikes); }
function SquallSigns_Light$(time, t$gust, t$strength, t$strikes) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let since = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes)));
let before = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust)));
let dims = 0;
if (((since > (-8)) && (since < 20))) { (dims = $f($f(0.6000000238418579 * ($1 = Mathf_Clamp01($f($f(since + 8) / 5)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))))) * $f(1 - ($4 = Mathf_Clamp01($f($f(since - 6) / 14)), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))));
} else { if (((before > (-1.5)) && (before < 3.5))) { (dims = $f($f(0.3199999928474426 * ($7 = Mathf_Clamp01($f($f(before + 1.5) / 1.5)), $8 = Mathf_Clamp01($7), $9 = $f($f($f($f((-2) * $8) * $8) * $8) + $f($f(3 * $8) * $8)), $f($f(1 * $9) + $f(0 * $f(1 - $9))))) * $f(1 - ($10 = Mathf_Clamp01($f($f(before - 2) / 1.5)), $11 = Mathf_Clamp01($10), $12 = $f($f($f($f((-2) * $11) * $11) * $11) + $f($f(3 * $11) * $11)), $f($f(1 * $12) + $f(0 * $f(1 - $12)))))));
}}return $f(1 - $f(dims * Mathf_Clamp01($f($f(t$strength - 2) / 3))));
}
}
function SquallSigns_RibbonBack(time, t) { return SquallSigns_RibbonBack$(time, t.gust, t.strength, t.strikes); }
function SquallSigns_RibbonBack$(time, t$gust, t$strength, t$strikes) { let $1, $2, $3, $4, $5, $6; { let since = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes)));
return (((since < (-5)) || (since > 0.5)) ? 0 : $f($f(($1 = Mathf_Clamp01($f($f(since + 5) / 2.5)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))) * $f(1 - ($4 = Mathf_Clamp01($f(since / 0.5)), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))) * Mathf_Clamp01($f($f(t$strength - 2) / 3))));
}
}
function SquallSigns_RibbonPulled(time, t, wind) { return SquallSigns_RibbonPulled$(time, t.gust, t.strength, t.strikes, wind); }
function SquallSigns_RibbonPulled$(time, t$gust, t$strength, t$strikes, wind) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12; { let since = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes)));
let before = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust)));
let pulled = ((0.5 !== 9) ? Mathf_Clamp01($f($f(wind - 0.5) / $f(9 - 0.5))) : 0);
if (((since > (-6)) && (since <= 0))) { (pulled = $f(pulled + $f($f($f(0.05000000074505806 + $f($f(0.75 - 0.05000000074505806) * Mathf_Clamp01(($1 = (Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes))), ((($1 < (-5)) || ($1 > 0.5)) ? 0 : $f($f(($2 = Mathf_Clamp01($f($f($1 + 5) / 2.5)), $3 = Mathf_Clamp01($2), $4 = $f($f($f($f((-2) * $3) * $3) * $3) + $f($f(3 * $3) * $3)), $f($f(1 * $4) + $f(0 * $f(1 - $4)))) * $f(1 - ($5 = Mathf_Clamp01($f($1 / 0.5)), $6 = Mathf_Clamp01($5), $7 = $f($f($f($f((-2) * $6) * $6) * $6) + $f($f(3 * $6) * $6)), $f($f(1 * $7) + $f(0 * $f(1 - $7)))))) * Mathf_Clamp01($f($f(t$strength - 2) / 3)))))))) - pulled) * Mathf_Clamp01($f(Mathf_Clamp01($f($f(t$strength - 2) / 3)) * ($8 = Mathf_Clamp01($f($f(since + 6) / 0.800000011920929)), $9 = Mathf_Clamp01($8), $10 = $f($f($f($f((-2) * $9) * $9) * $9) + $f($f(3 * $9) * $9)), $f($f(1 * $10) + $f(0 * $f(1 - $10)))))))));
} else { if (((before > 0) && (before < 3))) { (pulled = $f(pulled + $f($f(1 - pulled) * Mathf_Clamp01($f($f(Mathf_Clamp01($f($f(t$strength - 2) / 3)) * $f((((before <= 0) || (before >= 3)) ? 1 : $f(1 + $f($f(1.7000000476837158 - 1) * Mathf_Clamp01(($11 = $f(before / 0.5), $12 = $f($f(3 - before) / 0.5), (($11 < $12) ? $11 : $12)))))) - 1)) / 0.7000000476837158)))));
}}return pulled;
}
}
function SquallSigns_Shoves(since) { let $1, $2; { return (((since <= 0) || (since >= 3)) ? 1 : $f(1 + $f($f(1.7000000476837158 - 1) * Mathf_Clamp01(($1 = $f(since / 0.5), $2 = $f($f(3 - since) / 0.5), (($1 < $2) ? $1 : $2))))));
}
}
function SquallSigns_Since(time, moment) { { return (Number.isNaN(moment) ? (-Infinity) : $f((time - moment)));
}
}
function SquallSigns_Size(strength) { { return Mathf_Clamp01($f($f(strength - 2) / 3));
}
}
function SquallSigns_SmallGust(time, t, place, toward) { return SquallSigns_SmallGust$(time, t.gust, t.strength, t.strikes, place.x, place.y, toward.x, toward.y); }
function SquallSigns_SmallGust$(time, t$gust, t$strength, t$strikes, place$x, place$y, toward$x, toward$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10; { if (!($1 = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust))), ((($1 > (-5)) && ($1 < 15)) && ((Number.isNaN(t$strikes) ? (-Infinity) : $f((time - t$strikes))) < (-8))))) { return new WeatherHereNow_Squall();
}let before = (Number.isNaN(t$gust) ? (-Infinity) : $f((time - t$gust)));
let shown = $f((((-5) !== (-4)) ? Mathf_Clamp01($f($f(before - (-5)) / $f((-4) - (-5)))) : 0) * ((15 !== 11) ? Mathf_Clamp01($f($f(before - 15) / $f(11 - 15))) : 0));
(($f($f(toward$x * toward$x) + $f(toward$y * toward$y)) > 0.009999999776482582) ? (new Vector2(toward$x, toward$y).normalized$(), $4 = $r[0], $5 = $r[1], $2 = $4, $3 = $5) : ($2 = 0, $3 = 1));
let way$x = $2, way$y = $3;
return ($6 = new WeatherHereNow_Squall(), ($7 = $f($f(shown * 1.350000023841858) * Mathf_Clamp01($f($f(t$strength - 2) / 3))), $8 = $f((-before) * 14), $9 = $6.at, $9.w = $7, $9.x = place$x, $9.y = place$y, $9.z = $8, $9), ($10 = $6.way, $10.w = 34, $10.x = way$x, $10.y = way$y, $10.z = 42, $10), $6);
}
}
function SquallSigns_Soft(v) { let $1, $2, $3; { return ($1 = Mathf_Clamp01(v), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3))));
}
}
function SquallSigns_Told_get_None() { SquallSigns_Told_get_None$(); return new SquallSigns_Told($r[0], $r[1], $r[2]); }
function SquallSigns_Told_get_None$() { let $1, $2; { $2 = ($1 = new SquallSigns_Told(), ($1.strikes = NaN), ($1.gust = NaN), $1), $r[0] = $2.gust, $r[1] = $2.strength, $r[2] = $2.strikes;
return;
}
}
function StartingWind_Comes(fromTheDock) { { return (fromTheDock < 120);
}
}
function StartingWind_Strength(time, strikes, breeze, gust, leaves, felt) { { if ((Number.isNaN(strikes) || (time < strikes))) { return breeze;
}let after = $f((time - strikes));
let calmer = $f(breeze * leaves);
if (!felt) { return ((after < 4.5) ? breeze : calmer);
}if ((after < 0.5)) { return $f(breeze + $f($f(gust - breeze) * Mathf_Clamp01($f(after / 0.5))));
}if ((after < 4)) { return gust;
}return $f(gust + $f($f(calmer - gust) * Mathf_Clamp01($f($f(after - 4) / 0.5))));
}
}
function StormSwell_IsStormWave(tag) { { return (tag > 7.5);
}
}
function StormSwell_Length(period) { { return $f($f($f(9.8100004196167 * period) * period) / 6.2831854820251465);
}
}
function StormSwell_Phase(key, band) { { return $f(Seeded_Short(key, band) * 6.2831854820251465);
}
}
function StormSwell_Tag(swell, band) { { return $f(((8 + Math.imul(swell, 2) | 0) + band | 0));
}
}
function StrainSign_Clamp01(v) { { return ((v < 0) ? 0 : ((v > 1) ? 1 : v));
}
}
function StrainSign_MastCreak(strain) { let $1; { return ($1 = $f($f(strain - 0.550000011920929) / 0.3999999761581421), (($1 < 0) ? 0 : (($1 > 1) ? 1 : $1)));
}
}
function StreetWind_Along(toward, street) { return StreetWind_Along$(toward.x, toward.y, street.x, street.y); }
function StreetWind_Along$(toward$x, toward$y, street$x, street$y) { { let t = Mathf_Clamp01($f($f(Math.abs($f($f(toward$x * street$x) + $f(toward$y * street$y))) - 0.20000000298023224) / 0.42000001668930054));
return $f($f(t * t) * $f(3 - $f(2 * t)));
}
}
function StreetWind_Between(open, street, wide) { StreetWind_Between$(open.x, open.y, street.x, street.y, wide); return new Vector2($r[0], $r[1]); }
function StreetWind_Between$(open$x, open$y, street$x, street$y, wide) { let $1, $2, $3, $4, $5, $6, $7, $8; { let strong = $f(Math.sqrt($f($f(open$x * open$x) + $f(open$y * open$y))));
if ((strong < 9.999999974752427E-07)) { $r[0] = 0, $r[1] = 0;
return;
}let toward$x = $f(open$x / strong), toward$y = $f(open$y / strong);
$1 = $f(open$x * 0.10000000149011612), $2 = $f(open$y * 0.10000000149011612), (($f($f(toward$x * street$x) + $f(toward$y * street$y)) < 0) ? ($3 = (-street$x), $4 = (-street$y)) : ($3 = street$x, $4 = street$y)), $5 = $f(strong * Mathf_Clamp_Single_Single_Single($f(Math.sqrt($f(34 / ((wide > 1) ? wide : 1)))), 1.1200000047683716, 1.5499999523162842)), $7 = ($6 = Mathf_Clamp01($f($f(Math.abs($f($f(toward$x * street$x) + $f(toward$y * street$y))) - 0.20000000298023224) / 0.42000001668930054)), $f($f($6 * $6) * $f(3 - $f(2 * $6)))), $8 = Mathf_Clamp01($7), $r[0] = $f($1 + $f($f($f($3 * $5) - $1) * $8)), $r[1] = $f($2 + $f($f($f($4 * $5) - $2) * $8));
return;
}
}
function StreetWind_Squeezed(wide) { { return Mathf_Clamp_Single_Single_Single($f(Math.sqrt($f(34 / ((wide > 1) ? wide : 1)))), 1.1200000047683716, 1.5499999523162842);
}
}
function StreetWind_Way(toward, street) { StreetWind_Way$(toward.x, toward.y, street.x, street.y); return new Vector2($r[0], $r[1]); }
function StreetWind_Way$(toward$x, toward$y, street$x, street$y) { let $1, $2; { (($f($f(toward$x * street$x) + $f(toward$y * street$y)) < 0) ? ($1 = (-street$x), $2 = (-street$y)) : ($1 = street$x, $2 = street$y)), $r[0] = $1, $r[1] = $2;
return;
}
}
function Surf_WashCount(time, period) { { let whole = Math.floor((time / period));
return (whole - (Math.floor((whole / 4096)) * 4096));
}
}
function SwellBend_Bent_Island_Vector2_Vector2_Single(island, toward, xz, side) { return SwellBend_Bent_Island_Vector2_Vector2_Single$(island, toward.x, toward.y, xz.x, xz.y, side); }
function SwellBend_Bent_Island_Vector2_Vector2_Single$(island, toward$x, toward$y, xz$x, xz$y, side) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13; { $1 = island.centre;
let d$x = $f(xz$x - $1.x), d$y = $f(xz$y - $1.y);
let r2 = $f($f(d$x * d$x) + $f(d$y * d$y));
if ((r2 >= $f(island.reach * island.reach))) { return 0;
}let along = $f($f(d$x * toward$x) + $f(d$y * toward$y));
let across = $f(side * $f($f(toward$x * d$y) - $f(toward$y * d$x)));
let r = $f(Math.sqrt(r2));
let w = island.width;
let angle = $f($f(Math.atan2(across, along)) * 57.295780181884766);
let round = $f($f((((-30) !== 10) ? Mathf_Clamp01($f($f(angle - (-30)) / $f(10 - (-30)))) : 0) * 0.30000001192092896) + $f(((10 !== 40) ? Mathf_Clamp01($f($f(angle - 10) / $f(40 - 10))) : 0) * 0.699999988079071));
(round = $f(round * $f(1 - ((110 !== 150) ? Mathf_Clamp01($f($f(angle - 110) / $f(150 - 110))) : 0))));
let reach = ($2 = $f(0.6000000238418579 * island.lee), $3 = island.reach, $4 = Mathf_Clamp01($f(along / ((r > 1) ? r : 1))), $f($2 + $f($f($3 - $2) * Mathf_Clamp01($4))));
let off = ($6 = ($5 = $f(0.5 * w), (($5 !== w) ? Mathf_Clamp01($f($f(r - $5) / $f(w - $5))) : 0)), $7 = Mathf_Clamp01($6), $8 = $f($f($f($f((-2) * $7) * $7) * $7) + $f($f(3 * $7) * $7)), $f($f(1 * $8) + $f(0 * $f(1 - $8))));
let fall = $f(1 / $f(1 + $f(($9 = $f(r - w), (($9 > 0) ? $9 : 0)) / $f(4 * w))));
let fade = $f(1 - ($11 = ($10 = $f(0.5 * reach), (($10 !== reach) ? Mathf_Clamp01($f($f(r - $10) / $f(reach - $10))) : 0)), $12 = Mathf_Clamp01($11), $13 = $f($f($f($f((-2) * $12) * $12) * $12) + $f($f(3 * $12) * $12)), $f($f(1 * $13) + $f(0 * $f(1 - $13)))));
return $f($f($f($f(0.5 * round) * off) * fall) * fade);
}
}
function SwellBend_BentPhase(island, side) { { return $f(Seeded_Side(island.seed, (side > 0)) * 6.2831854820251465);
}
}
function SwellBend_BentToward(toward, side) { SwellBend_BentToward$(toward.x, toward.y, side); return new Vector2($r[0], $r[1]); }
function SwellBend_BentToward$(toward$x, toward$y, side) { let $1; { let t = 0.5235987901687622;
let c = $f(Math.cos(t));
let s = $f(Math.sin(t));
let across$x = (-toward$y), across$y = toward$x;
$1 = $f(side * s), $r[0] = $f($f(toward$x * c) - $f(across$x * $1)), $r[1] = $f($f(toward$y * c) - $f(across$y * $1));
return;
}
}
function SwellBend_BentWave(island, side) { { return $f($f(2 + $f(2 * $f(island))) + ((side > 0) ? 0 : 1));
}
}
function SwellBend_Lee_Island_Vector2_Vector2(island, toward, xz) { return SwellBend_Lee_Island_Vector2_Vector2$(island, toward.x, toward.y, xz.x, xz.y); }
function SwellBend_Lee_Island_Vector2_Vector2$(island, toward$x, toward$y, xz$x, xz$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { $1 = island.centre;
let d$x = $f(xz$x - $1.x), d$y = $f(xz$y - $1.y);
if (($f($f(d$x * d$x) + $f(d$y * d$y)) >= $f(island.reach * island.reach))) { return 1;
}let along = $f($f(d$x * toward$x) + $f(d$y * toward$y));
let across = Math.abs($f($f(toward$x * d$y) - $f(toward$y * d$x)));
let w = island.width;
let u = Mathf_Clamp01($f(along / island.lee));
let behind = ($4 = ($2 = $f((-0.5) * w), $3 = $f(0.5 * w), (($2 !== $3) ? Mathf_Clamp01($f($f(along - $2) / $f($3 - $2))) : 0)), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6))));
let shadow = $f(w * $f(1 - $f(0.5 * u)));
let edge = $f($f(0.4000000059604645 * w) + $f(0.15000000596046448 * ((along > 0) ? along : 0)));
let inside = $f(1 - ($9 = ($7 = $f(shadow - edge), $8 = $f(shadow + edge), (($7 !== $8) ? Mathf_Clamp01($f($f(across - $7) / $f($8 - $7))) : 0)), $10 = Mathf_Clamp01($9), $11 = $f($f($f($f((-2) * $10) * $10) * $10) + $f($f(3 * $10) * $10)), $f($f(1 * $11) + $f(0 * $f(1 - $11)))));
return $f(1 - $f($f($f(0.8500000238418579 * $f(1 - $f(u * u))) * behind) * inside));
}
}
function Swells_AroundTheWorld(length, angle) { { let k = (6.283185307179586 / length);
let r = ((angle * 3.141592653589793) / 180);
let cycle = 2.617993877991494E-05;
let kx = ($round(((k * Math.cos(r)) / cycle)) * cycle);
let kz = (k * Math.sin(r));
let whole = Math.sqrt(((kx * kx) + (kz * kz)));
return [new Vector2($f((kx / whole)), $f((kz / whole))), $f(whole)];
}
}
function Trial_All_Singles_Single(told, seconds) { { return Trial_All_Singles_Single_Boolean_Int32_Single(told, seconds, false, 2, 1);
}
}
function Trial_All_Singles_Single_Boolean_Int32_Single(told, seconds, shoals, every, longer) { let $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40; { let she = Afloat_Told_Singles(told);
(she.boat.sea.every = every);
if (shoals) { let from = new Vector2(she.boat.body.position.x, she.boat.body.position.z);
(she.bedAt = ((at) => { let $1, $2; { return $f($f((-0.25) - $f(0.029999999329447746 * ($1 = $f(at.x - from.x), $2 = $f(at.y - from.y), $f(Math.sqrt($f($f($1 * $1) + $f($2 * $2))))))) + $f(0.5 * $f(Math.sin($f(at.x * 0.10999999940395355)))));
}
}));
{ let k = 0;
for (; (k < 12); (k = (k + 1 | 0))) { she.posts.push(new Vector3($f($f(from.x - 9) - $f(k)), $f($f(from.y - 14) + $f(k)), 0.20000000298023224));
}}
}
let hand = she.Aboard$(0, 0, (-1.399999976158142));
(hand.HasTiller = true);
she.Aboard$(0.6000000238418579, 0, 0.4000000059604645);
(she.boat.step.Sail.SheetParted = false);
let all = [];
let step = $f(0.02500000037252903 * longer);
let steps = $i($round($f(seconds / step)));
let told_ = $i($round($f(0.10000000149011612 / step)));
{ let i = 0;
for (; (i < steps); (i = (i + 1 | 0))) { let t = $f($f(i) * step);
let body = she.boat.body;
let way = ($3 = she.boat, $f($f(Math.atan2(($4 = $3.body.rotation, $5 = $4.w, $6 = $4.x, $7 = $4.y, $8 = $4.z, $9 = $f($6 * 2), $10 = $f($7 * 2), $11 = $f($8 * 2), $12 = $f($6 * $9), $13 = $f($7 * $10), $14 = $f($8 * $11), $15 = $f($6 * $10), $16 = $f($6 * $11), $17 = $f($7 * $11), $18 = $f($5 * $9), $19 = $f($5 * $10), $20 = $f($5 * $11), $f($f($f($f(1 - $f($13 + $14)) * 0) + $f($f($15 - $20) * 0)) + $f($f($16 + $19) * 1))), ($21 = $3.body.rotation, $22 = $21.w, $23 = $21.x, $24 = $21.y, $25 = $21.z, $26 = $f($23 * 2), $27 = $f($24 * 2), $28 = $f($25 * 2), $29 = $f($23 * $26), $30 = $f($24 * $27), $31 = $f($25 * $28), $32 = $f($23 * $27), $33 = $f($23 * $28), $34 = $f($24 * $28), $35 = $f($22 * $26), $36 = $f($22 * $27), $37 = $f($22 * $28), $f($f($f($f($33 - $36) * 0) + $f($f($34 + $35) * 0)) + $f($f(1 - $f($29 + $30)) * 1))))) * 57.295780181884766));
let mark = $f($f($f($f(Math.atan2(she.weather.windToward.x, she.weather.windToward.y)) * 57.295780181884766) + $f(65 * $f(Math.sin($f(t * 0.020999999716877937))))) + $f(25 * $f(Math.sin($f(t * 0.12999999523162842)))));
let wants = Mathf_Clamp_Single_Single_Single($f($f(Mathf_DeltaAngle(way, mark) * 0.8999999761581421) - $f(body.angularVelocity.y * 40)), (-30), 30);
(hand.Steer = Mathf_Clamp_Single_Single_Single($f($f(wants - she.boat.step.Rudder.set) / 6), (-1), 1));
she.Sheeted(Mathf_Clamp_Single_Single_Single($f($f($f(60 + $f(25 * $f(Math.sin($f(t * 0.05000000074505806))))) - she.boat.step.Sail.sheet) / 5), (-1), 1), step);
she.Tick(step);
if (($rem(i, told_) !== (told_ - 1 | 0))) { continue;
}($38 = body.position, Trial_Put$(all, $38.x, $38.y, $38.z));
all.push(body.rotation.x);
all.push(body.rotation.y);
all.push(body.rotation.z);
all.push(body.rotation.w);
($39 = body.velocity, Trial_Put$(all, $39.x, $39.y, $39.z));
($40 = body.angularVelocity, Trial_Put$(all, $40.x, $40.y, $40.z));
all.push(she.boat.step.Sail.Boom);
all.push(she.boat.step.Rudder.angle);
all.push(she.gust);
}
}
return all;
}
}
function Trial_Ashore(told, seconds) { { return Trial_All_Singles_Single_Boolean_Int32_Single(told, seconds, true, 2, 1);
}
}
function Trial_Asked(told, seconds, every) { { return Trial_All_Singles_Single_Boolean_Int32_Single(told, seconds, false, (every % 10 | 0), ((every > 10) ? 1 : 0.5));
}
}
function Trial_Put(all, v) { return Trial_Put$(all, v.x, v.y, v.z); }
function Trial_Put$(all, v$x, v$y, v$z) { { all.push(v$x);
all.push(v$y);
all.push(v$z);
}
}
function Mathf_Abs_Single(f) { { return Math.abs(f);
}
}
function Mathf_Abs_Int32(value) { { return Math.abs(value);
}
}
function Mathf_Acos(f) { { return $f(Math.acos(f));
}
}
function Mathf_Asin(f) { { return $f(Math.asin(f));
}
}
function Mathf_Atan(f) { { return $f(Math.atan(f));
}
}
function Mathf_Atan2(y, x) { { return $f(Math.atan2(y, x));
}
}
function Mathf_Clamp_Single_Single_Single(value, min, max) { { if ((value < min)) { (value = min);
} else { if ((value > max)) { (value = max);
}}return value;
}
}
function Mathf_Clamp_Int32_Int32_Int32(value, min, max) { { if ((value < min)) { (value = min);
} else { if ((value > max)) { (value = max);
}}return value;
}
}
function Mathf_Clamp01(value) { { if ((value < 0)) { return 0;
}if ((value > 1)) { return 1;
}return value;
}
}
function Mathf_Cos(f) { { return $f(Math.cos(f));
}
}
function Mathf_DeltaAngle(current, target) { let $1; { let delta = ($1 = $f(target - current), Mathf_Clamp_Single_Single_Single($f($1 - $f($f(Math.floor($f($1 / 360))) * 360)), 0, 360));
if ((delta > 180)) { (delta = $f(delta - 360));
}return delta;
}
}
function Mathf_Exp(power) { { return $f(Math.exp(power));
}
}
function Mathf_Floor(f) { { return $f(Math.floor(f));
}
}
function Mathf_FloorToInt(f) { { return $i(Math.floor(f));
}
}
function Mathf_InverseLerp(a, b, value) { { return ((a !== b) ? Mathf_Clamp01($f($f(value - a) / $f(b - a))) : 0);
}
}
function Mathf_Lerp(a, b, t) { { return $f(a + $f($f(b - a) * Mathf_Clamp01(t)));
}
}
function Mathf_LerpUnclamped(a, b, t) { { return $f(a + $f($f(b - a) * t));
}
}
function Mathf_Log_Single(f) { { return $f(Math.log(f));
}
}
function Mathf_Log10(f) { { return $f(Math.log10(f));
}
}
function Mathf_Max_Single_Single(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Max_Int32_Int32(a, b) { { return ((a > b) ? a : b);
}
}
function Mathf_Min_Single_Single(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_Min_Int32_Int32(a, b) { { return ((a < b) ? a : b);
}
}
function Mathf_MoveTowards(current, target, maxDelta) { { return ((Math.abs($f(target - current)) <= maxDelta) ? target : $f(current + $f((($f(target - current) >= 0) ? 1 : (-1)) * maxDelta)));
}
}
function Mathf_Pow(f, p) { { return $f(Math.pow(f, p));
}
}
function Mathf_Repeat(t, length) { { return Mathf_Clamp_Single_Single_Single($f(t - $f($f(Math.floor($f(t / length))) * length)), 0, length);
}
}
function Mathf_RoundToInt(f) { { return $i($round(f));
}
}
function Mathf_Sign(f) { { return ((f >= 0) ? 1 : (-1));
}
}
function Mathf_Sin(f) { { return $f(Math.sin(f));
}
}
function Mathf_SmoothStep(from, to, t) { { (t = Mathf_Clamp01(t));
(t = $f($f($f($f((-2) * t) * t) * t) + $f($f(3 * t) * t)));
return $f($f(to * t) + $f(from * $f(1 - t)));
}
}
function Mathf_Sqrt(f) { { return $f(Math.sqrt(f));
}
}
function Matrix4x4_TRS(position, rotation, scale) { return Matrix4x4_TRS$(position.x, position.y, position.z, rotation.w, rotation.x, rotation.y, rotation.z, scale.x, scale.y, scale.z); }
function Matrix4x4_TRS$(position$x, position$y, position$z, rotation$w, rotation$x, rotation$y, rotation$z, scale$x, scale$y, scale$z) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22, $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37; { $1 = $f(rotation$x * 2), $2 = $f(rotation$y * 2), $3 = $f(rotation$z * 2), $4 = $f(rotation$x * $1), $5 = $f(rotation$y * $2), $6 = $f(rotation$z * $3), $7 = $f(rotation$x * $2), $8 = $f(rotation$x * $3), $9 = $f(rotation$y * $3), $10 = $f(rotation$w * $1), $11 = $f(rotation$w * $2), $12 = $f(rotation$w * $3);
let x$x = $f($f($f($f(1 - $f($5 + $6)) * scale$x) + $f($f($7 - $12) * 0)) + $f($f($8 + $11) * 0)), x$y = $f($f($f($f($7 + $12) * scale$x) + $f($f(1 - $f($4 + $6)) * 0)) + $f($f($9 - $10) * 0)), x$z = $f($f($f($f($8 - $11) * scale$x) + $f($f($9 + $10) * 0)) + $f($f(1 - $f($4 + $5)) * 0));
$13 = $f(rotation$x * 2), $14 = $f(rotation$y * 2), $15 = $f(rotation$z * 2), $16 = $f(rotation$x * $13), $17 = $f(rotation$y * $14), $18 = $f(rotation$z * $15), $19 = $f(rotation$x * $14), $20 = $f(rotation$x * $15), $21 = $f(rotation$y * $15), $22 = $f(rotation$w * $13), $23 = $f(rotation$w * $14), $24 = $f(rotation$w * $15);
let y$x = $f($f($f($f(1 - $f($17 + $18)) * 0) + $f($f($19 - $24) * scale$y)) + $f($f($20 + $23) * 0)), y$y = $f($f($f($f($19 + $24) * 0) + $f($f(1 - $f($16 + $18)) * scale$y)) + $f($f($21 - $22) * 0)), y$z = $f($f($f($f($20 - $23) * 0) + $f($f($21 + $22) * scale$y)) + $f($f(1 - $f($16 + $17)) * 0));
$25 = $f(rotation$x * 2), $26 = $f(rotation$y * 2), $27 = $f(rotation$z * 2), $28 = $f(rotation$x * $25), $29 = $f(rotation$y * $26), $30 = $f(rotation$z * $27), $31 = $f(rotation$x * $26), $32 = $f(rotation$x * $27), $33 = $f(rotation$y * $27), $34 = $f(rotation$w * $25), $35 = $f(rotation$w * $26), $36 = $f(rotation$w * $27);
let z$x = $f($f($f($f(1 - $f($29 + $30)) * 0) + $f($f($31 - $36) * 0)) + $f($f($32 + $35) * scale$z)), z$y = $f($f($f($f($31 + $36) * 0) + $f($f(1 - $f($28 + $30)) * 0)) + $f($f($33 - $34) * scale$z)), z$z = $f($f($f($f($32 - $35) * 0) + $f($f($33 + $34) * 0)) + $f($f(1 - $f($28 + $29)) * scale$z));
return ($37 = new Matrix4x4(), ($37.m00 = x$x), ($37.m10 = x$y), ($37.m20 = x$z), ($37.m01 = y$x), ($37.m11 = y$y), ($37.m21 = y$z), ($37.m02 = z$x), ($37.m12 = z$y), ($37.m22 = z$z), ($37.m03 = position$x), ($37.m13 = position$y), ($37.m23 = position$z), ($37.m33 = 1), $37);
}
}
function Quaternion_AngleAxis(angle, axis) { Quaternion_AngleAxis$(angle, axis.x, axis.y, axis.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_AngleAxis$(angle, axis$x, axis$y, axis$z) { let $1, $2, $3, $4; { $1 = $f(Math.sqrt($f($f($f(axis$x * axis$x) + $f(axis$y * axis$y)) + $f(axis$z * axis$z)))), (($1 > 9.999999747378752E-06) ? ($2 = $f(axis$x / $1), $3 = $f(axis$y / $1), $4 = $f(axis$z / $1)) : ($2 = 0, $3 = 0, $4 = 0));
let n$x = $2, n$y = $3, n$z = $4;
let h = $f($f(angle * 0.01745329238474369) * 0.5);
let s = $f(Math.sin(h));
$r[0] = $f(Math.cos(h)), $r[1] = $f(n$x * s), $r[2] = $f(n$y * s), $r[3] = $f(n$z * s);
return;
}
}
function Quaternion_Euler_Single_Single_Single(x, y, z) { Quaternion_Euler_Single_Single_Single$(x, y, z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_Euler_Single_Single_Single$(x, y, z) { { let hx = $f($f(x * 0.01745329238474369) * 0.5);
let hy = $f($f(y * 0.01745329238474369) * 0.5);
let hz = $f($f(z * 0.01745329238474369) * 0.5);
let sx = $f(Math.sin(hx));
let cx = $f(Math.cos(hx));
let sy = $f(Math.sin(hy));
let cy = $f(Math.cos(hy));
let sz = $f(Math.sin(hz));
let cz = $f(Math.cos(hz));
$r[0] = $f($f($f(cy * cx) * cz) + $f($f(sy * sx) * sz)), $r[1] = $f($f($f(cy * sx) * cz) + $f($f(sy * cx) * sz)), $r[2] = $f($f($f(sy * cx) * cz) - $f($f(cy * sx) * sz)), $r[3] = $f($f($f(cy * cx) * sz) - $f($f(sy * sx) * cz));
return;
}
}
function Quaternion_Inverse(q) { Quaternion_Inverse$(q.w, q.x, q.y, q.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_Inverse$(q$w, q$x, q$y, q$z) { { $r[0] = q$w, $r[1] = (-q$x), $r[2] = (-q$y), $r[3] = (-q$z);
return;
}
}
function Quaternion_Normalize(q) { Quaternion_Normalize$(q.w, q.x, q.y, q.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_Normalize$(q$w, q$x, q$y, q$z) { { let n = $f(Math.sqrt($f($f($f($f(q$x * q$x) + $f(q$y * q$y)) + $f(q$z * q$z)) + $f(q$w * q$w))));
$r[0] = $f(q$w / n), $r[1] = $f(q$x / n), $r[2] = $f(q$y / n), $r[3] = $f(q$z / n);
return;
}
}
function Quaternion_Slerp(a, b, t) { Quaternion_Slerp$(a.w, a.x, a.y, a.z, b.w, b.x, b.y, b.z, t); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_Slerp$(a$w, a$x, a$y, a$z, b$w, b$x, b$y, b$z, t) { let $1, $2, $3, $4, $5; { (t = Mathf_Clamp01(t));
let dot = $f($f($f($f(a$x * b$x) + $f(a$y * b$y)) + $f(a$z * b$z)) + $f(a$w * b$w));
let side = ((dot < 0) ? (-1) : 1);
let from = $f(1 - t);
let to = t;
(dot = $f(dot * side));
if ((dot < 0.9994999766349792)) { let angle = $f(Math.acos(dot));
let sin = $f(Math.sin(angle));
(from = $f($f(Math.sin($f(from * angle))) / sin));
(to = $f($f(Math.sin($f(to * angle))) / sin));
}
(to = $f(to * side));
$1 = $f($f(a$w * from) + $f(b$w * to)), $2 = $f($f(a$x * from) + $f(b$x * to)), $3 = $f($f(a$y * from) + $f(b$y * to)), $4 = $f($f(a$z * from) + $f(b$z * to)), $5 = $f(Math.sqrt($f($f($f($f($2 * $2) + $f($3 * $3)) + $f($4 * $4)) + $f($1 * $1)))), $r[0] = $f($1 / $5), $r[1] = $f($2 / $5), $r[2] = $f($3 / $5), $r[3] = $f($4 / $5);
return;
}
}
function Quaternion_get_identity() { Quaternion_get_identity$(); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_get_identity$() { { $r[0] = 1, $r[1] = 0, $r[2] = 0, $r[3] = 0;
return;
}
}
function Quaternion_op_Multiply_Quaternion_Quaternion(lhs, rhs) { Quaternion_op_Multiply_Quaternion_Quaternion$(lhs.w, lhs.x, lhs.y, lhs.z, rhs.w, rhs.x, rhs.y, rhs.z); return new Quaternion($r[0], $r[1], $r[2], $r[3]); }
function Quaternion_op_Multiply_Quaternion_Quaternion$(lhs$w, lhs$x, lhs$y, lhs$z, rhs$w, rhs$x, rhs$y, rhs$z) { { $r[0] = $f($f($f($f(lhs$w * rhs$w) - $f(lhs$x * rhs$x)) - $f(lhs$y * rhs$y)) - $f(lhs$z * rhs$z)), $r[1] = $f($f($f($f(lhs$w * rhs$x) + $f(lhs$x * rhs$w)) + $f(lhs$y * rhs$z)) - $f(lhs$z * rhs$y)), $r[2] = $f($f($f($f(lhs$w * rhs$y) + $f(lhs$y * rhs$w)) + $f(lhs$z * rhs$x)) - $f(lhs$x * rhs$z)), $r[3] = $f($f($f($f(lhs$w * rhs$z) + $f(lhs$z * rhs$w)) + $f(lhs$x * rhs$y)) - $f(lhs$y * rhs$x));
return;
}
}
function Quaternion_op_Multiply_Quaternion_Vector3(rotation, point) { Quaternion_op_Multiply_Quaternion_Vector3$(rotation.w, rotation.x, rotation.y, rotation.z, point.x, point.y, point.z); return new Vector3($r[0], $r[1], $r[2]); }
function Quaternion_op_Multiply_Quaternion_Vector3$(rotation$w, rotation$x, rotation$y, rotation$z, point$x, point$y, point$z) { { let x = $f(rotation$x * 2);
let y = $f(rotation$y * 2);
let z = $f(rotation$z * 2);
let xx = $f(rotation$x * x);
let yy = $f(rotation$y * y);
let zz = $f(rotation$z * z);
let xy = $f(rotation$x * y);
let xz = $f(rotation$x * z);
let yz = $f(rotation$y * z);
let wx = $f(rotation$w * x);
let wy = $f(rotation$w * y);
let wz = $f(rotation$w * z);
$r[0] = $f($f($f($f(1 - $f(yy + zz)) * point$x) + $f($f(xy - wz) * point$y)) + $f($f(xz + wy) * point$z)), $r[1] = $f($f($f($f(xy + wz) * point$x) + $f($f(1 - $f(xx + zz)) * point$y)) + $f($f(yz - wx) * point$z)), $r[2] = $f($f($f($f(xz - wy) * point$x) + $f($f(yz + wx) * point$y)) + $f($f(1 - $f(xx + yy)) * point$z));
return;
}
}
function Vector2_Angle(from, to) { return Vector2_Angle$(from.x, from.y, to.x, to.y); }
function Vector2_Angle$(from$x, from$y, to$x, to$y) { { let denominator = $f(Math.sqrt($f($f($f(from$x * from$x) + $f(from$y * from$y)) * $f($f(to$x * to$x) + $f(to$y * to$y)))));
if ((denominator < 1.0000000036274937E-15)) { return 0;
}let dot = Mathf_Clamp_Single_Single_Single($f($f($f(from$x * to$x) + $f(from$y * to$y)) / denominator), (-1), 1);
return $f($f(Math.acos(dot)) * 57.295780181884766);
}
}
function Vector2_Dot(lhs, rhs) { return Vector2_Dot$(lhs.x, lhs.y, rhs.x, rhs.y); }
function Vector2_Dot$(lhs$x, lhs$y, rhs$x, rhs$y) { { return $f($f(lhs$x * rhs$x) + $f(lhs$y * rhs$y));
}
}
function Vector2_Lerp(a, b, t) { Vector2_Lerp$(a.x, a.y, b.x, b.y, t); return new Vector2($r[0], $r[1]); }
function Vector2_Lerp$(a$x, a$y, b$x, b$y, t) { { (t = Mathf_Clamp01(t));
$r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t));
return;
}
}
function Vector2_LerpUnclamped(a, b, t) { Vector2_LerpUnclamped$(a.x, a.y, b.x, b.y, t); return new Vector2($r[0], $r[1]); }
function Vector2_LerpUnclamped$(a$x, a$y, b$x, b$y, t) { { $r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t));
return;
}
}
function Vector2_SignedAngle(from, to) { return Vector2_SignedAngle$(from.x, from.y, to.x, to.y); }
function Vector2_SignedAngle$(from$x, from$y, to$x, to$y) { { let unsignedAngle = Vector2_Angle$(from$x, from$y, to$x, to$y);
let sign = (($f($f(from$x * to$y) - $f(from$y * to$x)) >= 0) ? 1 : (-1));
return $f(unsignedAngle * sign);
}
}
function Vector2_op_Multiply_Vector2_Single(a, d) { Vector2_op_Multiply_Vector2_Single$(a.x, a.y, d); return new Vector2($r[0], $r[1]); }
function Vector2_op_Multiply_Vector2_Single$(a$x, a$y, d) { { $r[0] = $f(a$x * d), $r[1] = $f(a$y * d);
return;
}
}
function Vector2_op_Addition(a, b) { Vector2_op_Addition$(a.x, a.y, b.x, b.y); return new Vector2($r[0], $r[1]); }
function Vector2_op_Addition$(a$x, a$y, b$x, b$y) { { $r[0] = $f(a$x + b$x), $r[1] = $f(a$y + b$y);
return;
}
}
function Vector2_op_UnaryNegation(a) { Vector2_op_UnaryNegation$(a.x, a.y); return new Vector2($r[0], $r[1]); }
function Vector2_op_UnaryNegation$(a$x, a$y) { { $r[0] = (-a$x), $r[1] = (-a$y);
return;
}
}
function Vector2_op_Subtraction(a, b) { Vector2_op_Subtraction$(a.x, a.y, b.x, b.y); return new Vector2($r[0], $r[1]); }
function Vector2_op_Subtraction$(a$x, a$y, b$x, b$y) { { $r[0] = $f(a$x - b$x), $r[1] = $f(a$y - b$y);
return;
}
}
function Vector2_op_Division_Vector2_Single(a, d) { Vector2_op_Division_Vector2_Single$(a.x, a.y, d); return new Vector2($r[0], $r[1]); }
function Vector2_op_Division_Vector2_Single$(a$x, a$y, d) { { $r[0] = $f(a$x / d), $r[1] = $f(a$y / d);
return;
}
}
function Vector2_get_right() { Vector2_get_right$(); return new Vector2($r[0], $r[1]); }
function Vector2_get_right$() { { $r[0] = 1, $r[1] = 0;
return;
}
}
function Vector2_get_up() { Vector2_get_up$(); return new Vector2($r[0], $r[1]); }
function Vector2_get_up$() { { $r[0] = 0, $r[1] = 1;
return;
}
}
function Vector2_get_zero() { Vector2_get_zero$(); return new Vector2($r[0], $r[1]); }
function Vector2_get_zero$() { { $r[0] = 0, $r[1] = 0;
return;
}
}
function Vector3_Cross(lhs, rhs) { Vector3_Cross$(lhs.x, lhs.y, lhs.z, rhs.x, rhs.y, rhs.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_Cross$(lhs$x, lhs$y, lhs$z, rhs$x, rhs$y, rhs$z) { { $r[0] = $f($f(lhs$y * rhs$z) - $f(lhs$z * rhs$y)), $r[1] = $f($f(lhs$z * rhs$x) - $f(lhs$x * rhs$z)), $r[2] = $f($f(lhs$x * rhs$y) - $f(lhs$y * rhs$x));
return;
}
}
function Vector3_Distance(a, b) { return Vector3_Distance$(a.x, a.y, a.z, b.x, b.y, b.z); }
function Vector3_Distance$(a$x, a$y, a$z, b$x, b$y, b$z) { { let dx = $f(a$x - b$x);
let dy = $f(a$y - b$y);
let dz = $f(a$z - b$z);
return $f(Math.sqrt($f($f($f(dx * dx) + $f(dy * dy)) + $f(dz * dz))));
}
}
function Vector3_Dot(lhs, rhs) { return Vector3_Dot$(lhs.x, lhs.y, lhs.z, rhs.x, rhs.y, rhs.z); }
function Vector3_Dot$(lhs$x, lhs$y, lhs$z, rhs$x, rhs$y, rhs$z) { { return $f($f($f(lhs$x * rhs$x) + $f(lhs$y * rhs$y)) + $f(lhs$z * rhs$z));
}
}
function Vector3_Lerp(a, b, t) { Vector3_Lerp$(a.x, a.y, a.z, b.x, b.y, b.z, t); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_Lerp$(a$x, a$y, a$z, b$x, b$y, b$z, t) { { (t = Mathf_Clamp01(t));
$r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t)), $r[2] = $f(a$z + $f($f(b$z - a$z) * t));
return;
}
}
function Vector3_LerpUnclamped(a, b, t) { Vector3_LerpUnclamped$(a.x, a.y, a.z, b.x, b.y, b.z, t); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_LerpUnclamped$(a$x, a$y, a$z, b$x, b$y, b$z, t) { { $r[0] = $f(a$x + $f($f(b$x - a$x) * t)), $r[1] = $f(a$y + $f($f(b$y - a$y) * t)), $r[2] = $f(a$z + $f($f(b$z - a$z) * t));
return;
}
}
function Vector3_Magnitude(vector) { return Vector3_Magnitude$(vector.x, vector.y, vector.z); }
function Vector3_Magnitude$(vector$x, vector$y, vector$z) { { return $f(Math.sqrt($f($f($f(vector$x * vector$x) + $f(vector$y * vector$y)) + $f(vector$z * vector$z))));
}
}
function Vector3_Normalize_Vector3(value) { Vector3_Normalize_Vector3$(value.x, value.y, value.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_Normalize_Vector3$(value$x, value$y, value$z) { let $1, $2, $3; { let mag = $f(Math.sqrt($f($f($f(value$x * value$x) + $f(value$y * value$y)) + $f(value$z * value$z))));
((mag > 9.999999747378752E-06) ? ($1 = $f(value$x / mag), $2 = $f(value$y / mag), $3 = $f(value$z / mag)) : ($1 = 0, $2 = 0, $3 = 0)), $r[0] = $1, $r[1] = $2, $r[2] = $3;
return;
}
}
function Vector3_ProjectOnPlane(vector, planeNormal) { Vector3_ProjectOnPlane$(vector.x, vector.y, vector.z, planeNormal.x, planeNormal.y, planeNormal.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_ProjectOnPlane$(vector$x, vector$y, vector$z, planeNormal$x, planeNormal$y, planeNormal$z) { { let sqrMag = $f($f($f(planeNormal$x * planeNormal$x) + $f(planeNormal$y * planeNormal$y)) + $f(planeNormal$z * planeNormal$z));
if ((sqrMag < Mathf_Epsilon)) { $r[0] = vector$x, $r[1] = vector$y, $r[2] = vector$z;
return;
}let dot = $f($f($f(vector$x * planeNormal$x) + $f(vector$y * planeNormal$y)) + $f(vector$z * planeNormal$z));
$r[0] = $f(vector$x - $f($f(planeNormal$x * dot) / sqrMag)), $r[1] = $f(vector$y - $f($f(planeNormal$y * dot) / sqrMag)), $r[2] = $f(vector$z - $f($f(planeNormal$z * dot) / sqrMag));
return;
}
}
function Vector3_get_forward() { Vector3_get_forward$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_forward$() { { $r[0] = 0, $r[1] = 0, $r[2] = 1;
return;
}
}
function Vector3_op_Multiply_Vector3_Single(a, d) { Vector3_op_Multiply_Vector3_Single$(a.x, a.y, a.z, d); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Multiply_Vector3_Single$(a$x, a$y, a$z, d) { { $r[0] = $f(a$x * d), $r[1] = $f(a$y * d), $r[2] = $f(a$z * d);
return;
}
}
function Vector3_op_Multiply_Single_Vector3(d, a) { Vector3_op_Multiply_Single_Vector3$(d, a.x, a.y, a.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Multiply_Single_Vector3$(d, a$x, a$y, a$z) { { $r[0] = $f(a$x * d), $r[1] = $f(a$y * d), $r[2] = $f(a$z * d);
return;
}
}
function Vector3_op_Addition(a, b) { Vector3_op_Addition$(a.x, a.y, a.z, b.x, b.y, b.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Addition$(a$x, a$y, a$z, b$x, b$y, b$z) { { $r[0] = $f(a$x + b$x), $r[1] = $f(a$y + b$y), $r[2] = $f(a$z + b$z);
return;
}
}
function Vector3_op_UnaryNegation(a) { Vector3_op_UnaryNegation$(a.x, a.y, a.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_UnaryNegation$(a$x, a$y, a$z) { { $r[0] = (-a$x), $r[1] = (-a$y), $r[2] = (-a$z);
return;
}
}
function Vector3_op_Subtraction(a, b) { Vector3_op_Subtraction$(a.x, a.y, a.z, b.x, b.y, b.z); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Subtraction$(a$x, a$y, a$z, b$x, b$y, b$z) { { $r[0] = $f(a$x - b$x), $r[1] = $f(a$y - b$y), $r[2] = $f(a$z - b$z);
return;
}
}
function Vector3_op_Division(a, d) { Vector3_op_Division$(a.x, a.y, a.z, d); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_op_Division$(a$x, a$y, a$z, d) { { $r[0] = $f(a$x / d), $r[1] = $f(a$y / d), $r[2] = $f(a$z / d);
return;
}
}
function Vector3_get_right() { Vector3_get_right$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_right$() { { $r[0] = 1, $r[1] = 0, $r[2] = 0;
return;
}
}
function Vector3_get_up() { Vector3_get_up$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_up$() { { $r[0] = 0, $r[1] = 1, $r[2] = 0;
return;
}
}
function Vector3_get_zero() { Vector3_get_zero$(); return new Vector3($r[0], $r[1], $r[2]); }
function Vector3_get_zero$() { { $r[0] = 0, $r[1] = 0, $r[2] = 0;
return;
}
}
function Vector4_get_zero() { Vector4_get_zero$(); return new Vector4($r[0], $r[1], $r[2], $r[3]); }
function Vector4_get_zero$() { { $r[0] = 0, $r[1] = 0, $r[2] = 0, $r[3] = 0;
return;
}
}
function WaveBank_Unmade() { { return new WaveBank().$new();
}
}
function WeatherCells_Steering(seed) { WeatherCells_Steering$(seed); return new Vector2($r[0], $r[1]); }
function WeatherCells_Steering$(seed) { let $1, $2; { SkyFaces_get_Plan().Steering$(seed), $1 = $r[0], $2 = $r[1], $r[0] = $1, $r[1] = $2;
return;
}
}
function WeatherHere_BreezeNow(time, b, felt) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11; { return ((!b.warns || !felt) ? StartingWind_Strength(time, b.gustStrikes, b.strength, b.gustStrength, b.gustLeaves, felt) : ((Number.isNaN(b.gustStrikes) || (time < b.gustStrikes)) ? $f(b.strength * (b.Told$(), $1 = $r[0], $2 = $r[1], $3 = $r[2], SquallSigns_Breath$(time, $1, $2, $3))) : StartingWind_Strength(time, b.gustStrikes, $f(b.strength * ($4 = b.gustStrikes, b.Told$(), $5 = $r[0], $6 = $r[1], $7 = $r[2], SquallSigns_Breath$($4, $5, $6, $7))), b.gustStrength, $f(b.gustLeaves / ($8 = b.gustStrikes, b.Told$(), $9 = $r[0], $10 = $r[1], $11 = $r[2], SquallSigns_Breath$($8, $9, $10, $11))), true)));
}
}
function WeatherHereNow_SquallOf(world, b, place) { return WeatherHereNow_SquallOf$(world, b, place.x, place.y); }
function WeatherHereNow_SquallOf$(world, b, place$x, place$y) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14, $15, $16, $17, $18, $19, $20; { let t = (Number.isNaN(b.gustStrikes) ? (-Infinity) : (world - b.gustStrikes));
let shown = ((Math.abs(t) === Infinity) ? 0 : $f(($1 = (((-8) !== (-6)) ? Mathf_Clamp01($f($f($f(t) - (-8)) / $f((-6) - (-8)))) : 0), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))) * $f(1 - ($4 = ((4 !== 24) ? Mathf_Clamp01($f($f($f(t) - 4) / $f(24 - 4))) : 0), $5 = Mathf_Clamp01($4), $6 = $f($f($f($f((-2) * $5) * $5) * $5) + $f($f(3 * $5) * $5)), $f($f(1 * $6) + $f(0 * $f(1 - $6)))))));
((($7 = b.toward, $8 = $7.x, $9 = $7.y, $f($f($8 * $8) + $f($9 * $9))) > 0.009999999776482582) ? (b.toward.normalized$(), $12 = $r[0], $13 = $r[1], $10 = $12, $11 = $13) : ($10 = 0, $11 = 1));
let way$x = $10, way$y = $11;
return ($14 = new WeatherHereNow_Squall(), (((shown > 0) ? ($15 = shown, $16 = place$x, $17 = place$y, $18 = $f(((-t) * 14))) : ($15 = 0, $16 = 0, $17 = 0, $18 = 0)), $19 = $14.at, $19.w = $15, $19.x = $16, $19.y = $17, $19.z = $18, $19), ($20 = $14.way, $20.w = 56, $20.x = way$x, $20.y = way$y, $20.z = 70, $20), $14);
}
}
function WheelOrders_Backed(steer) { let $1; { let turn = ((Math.abs(steer) < 0.15000000596046448) ? 0 : Mathf_Clamp_Single_Single_Single(steer, (-1), 1));
return [$f((-1) + $f(2 * ((0 > turn) ? 0 : turn))), $f((-1) + $f(2 * ($1 = (-turn), ((0 > $1) ? 0 : $1))))];
}
}
function WheelOrders_BandOf(wanted) { { return ((wanted >= 0.75) ? 2 : ((wanted >= 0.25) ? 1 : 0));
}
}
function WheelOrders_MostSet(sails) { let $1; { let most = 0;
for (let s of sails) { { (most = ($1 = s.set, ((most > $1) ? most : $1)));
}}
return most;
}
}
function WheelOrders_OrdersTheOars(d) { { return (WheelOrders_SailsFrom(d) && d.crewedOars);
}
}
function WheelOrders_SailsFrom(d) { { return ((d.sailArea > 0) && (d.motorPush <= 0));
}
}
function Whirlpool_Pull(r) { let $1, $2, $3; { if ((r >= 260)) { return 0;
}let inner = ((r < 28) ? $f(r / 28) : $f(Math.sqrt($f(28 / r))));
let edge = $f(1 - ($1 = Mathf_Clamp01($f($f(r - 143) / 117)), $2 = Mathf_Clamp01($1), $3 = $f($f($f($f((-2) * $2) * $2) * $2) + $f($f(3 * $2) * $2)), $f($f(1 * $3) + $f(0 * $f(1 - $3)))));
return $f(inner * edge);
}
}
function WindGusts_Capped(gusts) { { return ((gusts < 0.2857142686843872) ? gusts : 0.2857142686843872);
}
}
function WindGusts_Drift(seed) { WindGusts_Drift$(seed); return new Vector2($r[0], $r[1]); }
function WindGusts_Drift$(seed) { let $1, $2; { SkyFaces_get_Plan().Steering$(seed), $1 = $r[0], $2 = $r[1], $r[0] = $f($1 * 11), $r[1] = $f($2 * 11);
return;
}
}
function WindGusts_Unit(seed, i) { { return Seeded_Unit_Int32_Int32(seed, (i + 7918 | 0));
}
}
function WindRound_Behind(p, xz, toward, now, open, beside, gust, turn) { return WindRound_Behind$(p, xz.x, xz.y, toward.x, toward.y, now, open, beside, gust, turn); }
function WindRound_Behind$(p, xz$x, xz$y, toward$x, toward$y, now, open, beside, gust, turn) { let $1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, $12, $13, $14; { $1 = p.at;
let d$x = $f(xz$x - $1.x), d$y = $f(xz$y - $1.y);
let along = $f($f(d$x * toward$x) + $f(d$y * toward$y));
let across = $f($f(toward$x * d$y) - $f(toward$y * d$x));
let off = Math.abs(across);
let thick = $f(2 * p.round);
(beside.v = $f(beside.v + $f($f($f($f(0.18000000715255737 * ($2 = $f((-1.5) * p.round), $3 = Mathf_Clamp01($f($f(along - $2) / $f(0 - $2))), $f($f($3 * $3) * $f(3 - $f(2 * $3))))) * ($4 = $f(2.5 * p.round), $5 = Mathf_Clamp01($f($f(along - $4) / $f(0 - $4))), $f($f($5 * $5) * $f(3 - $f(2 * $5))))) * ($6 = $f(2.200000047683716 * p.round), $7 = Mathf_Clamp01($f($f(off - $6) / $f($f(1.2000000476837158 * p.round) - $6))), $f($f($7 * $7) * $f(3 - $f(2 * $7))))) * ($8 = $f(0.8999999761581421 * p.round), $9 = Mathf_Clamp01($f($f(off - $8) / $f($f(1.100000023841858 * p.round) - $8))), $f($f($9 * $9) * $f(3 - $f(2 * $9)))))));
if (((along <= 0) || (along >= $f(10 * thick)))) { return;
}let turns = (($f(1.600000023841858 / thick) * now) - $f(along / $f(3.5 * thick)));
let whirls = $f(Math.sin($f((((turns - Math.floor(turns)) * 2) * 3.141592653589793))));
let edge = $f($f(0.11999999731779099 * p.round) + $f(0.07999999821186066 * along));
let swung = $f(across - $f($f(0.5 * edge) * whirls));
let behind = $f(($10 = Mathf_Clamp01($f($f(along - 0) / $f($f(0.800000011920929 * p.round) - 0))), $f($f($10 * $10) * $f(3 - $f(2 * $10)))) * ($11 = $f(10 * thick), $12 = Mathf_Clamp01($f($f(along - $11) / $f($f(4 * thick) - $11))), $f($f($12 * $12) * $f(3 - $f(2 * $12)))));
let inside = ($13 = $f(p.round + edge), $14 = Mathf_Clamp01($f($f(Math.abs(swung) - $13) / $f($f(p.round - edge) - $13))), $f($f($14 * $14) * $f(3 - $f(2 * $14))));
let border = $f($f($f(4 * inside) * $f(1 - inside)) * behind);
(open.v = $f(open.v * $f(1 - $f($f(0.7200000286102295 * behind) * inside))));
(gust.v = $f(gust.v - $f($f(border * whirls) * ((across >= 0) ? 1 : (-1)))));
(turn.v = $f(turn.v + $f($f(border * 26) * whirls)));
}
}
function WindRound_S(a, b, x) { { let t = Mathf_Clamp01($f($f(x - a) / $f(b - a)));
return $f($f(t * t) * $f(3 - $f(2 * t)));
}
}
function WindRound_Through(g, xz, toward, blown, turn) { return WindRound_Through$(g, xz.x, xz.y, toward.x, toward.y, blown, turn); }
function WindRound_Through$(g, xz$x, xz$y, toward$x, toward$y, blown, turn) { let $1, $2, $3, $4, $5, $6, $7; { let held = $f(WindRound_Within$(g, xz$x, xz$y) * WindRound_Walled(g));
if ((held <= 0)) { return;
}$1 = g.along, StreetWind_Between$(toward$x, toward$y, $1.x, $1.y, g.wide), $2 = $r[0], $3 = $r[1];
let between$x = $2, between$y = $3;
(blown.v = ($4 = blown.v, $f($4 + $f($f($f(Math.sqrt($f($f(between$x * between$x) + $f(between$y * between$y)))) - $4) * Mathf_Clamp01(held)))));
(turn.v = ($5 = turn.v, $f($5 + $f($f(($6 = Vector2_Angle$(toward$x, toward$y, between$x, between$y), $7 = (($f($f(toward$x * between$y) - $f(toward$y * between$x)) >= 0) ? 1 : (-1)), $f($6 * $7)) - $5) * Mathf_Clamp01(held)))));
}
}
function WindRound_Walled(g) { { return Mathf_Clamp01($f($f($f(2 * g.half) / g.wide) / 1.600000023841858));
}
}
function WindRound_Within(g, xz) { return WindRound_Within$(g, xz.x, xz.y); }
function WindRound_Within$(g, xz$x, xz$y) { let $1, $2, $3, $4, $5, $6; { $1 = g.middle;
let d$x = $f(xz$x - $1.x), d$y = $f(xz$y - $1.y);
let along = Math.abs(($2 = g.along, $f($f(d$x * $2.x) + $f(d$y * $2.y))));
let off = Math.abs($f($f(g.along.x * d$y) - $f(g.along.y * d$x)));
return $f(($3 = $f($f(g.half * 1.600000023841858) + $f(0.5 * g.wide)), $4 = Mathf_Clamp01($f($f(along - $3) / $f($f(0.800000011920929 * g.half) - $3))), $f($f($4 * $4) * $f(3 - $f(2 * $4)))) * ($5 = $f($f(0.5 * g.wide) * 1.2000000476837158), $6 = Mathf_Clamp01($f($f(off - $5) / $f($f($f(0.5 * g.wide) * 0.800000011920929) - $5))), $f($f($6 * $6) * $f(3 - $f(2 * $6)))));
}
}
function WindShadow_S(a, b, x) { { let t = Mathf_Clamp01($f($f(x - a) / $f(b - a)));
return $f($f(t * t) * $f(3 - $f(2 * t)));
}
}
function World_Of_Vector2(scene) { World_Of_Vector2$(scene.x, scene.y); return new Vector2($r[0], $r[1]); }
function World_Of_Vector2$(scene$x, scene$y) { { $r[0] = $f(scene$x + World_By.x), $r[1] = $f(scene$y + World_By.y);
return;
}
}
function World_Offset(from, to) { World_Offset$(from.x, from.y, to.x, to.y); return new Vector2($r[0], $r[1]); }
function World_Offset$(from$x, from$y, to$x, to$y) { let $1; { $r[0] = ($1 = $f(to$x - from$x), ((($1 >= (-120000)) && ($1 < 120000)) ? $1 : $f($1 - $f(240000 * $f(Math.floor($f($f($1 + 120000) / 240000))))))), $r[1] = $f(to$y - from$y);
return;
}
}
function World_Toward(from, to) { { let d = $f(to - from);
return (((d >= (-120000)) && (d < 120000)) ? d : $f(d - $f(240000 * $f(Math.floor($f($f(d + 120000) / 240000))))));
}
}
let AllNew_Parts = [new NewPart().$new("trodden-ground", ""), new NewPart().$new("wind-shadow", ""), new NewPart().$new("village-weather", "")];
let AllNew_VillageWeatherTurnsOn = ["people-make-way", "towns-in-the-rain", "town-sound", "trodden-ground"];
let Breakers_BreaksUnder = [0.15000000596046448, 0.5, 0.6000000238418579, 0.550000011920929, 0.5550000071525574, 0.6499999761581421, 0.625];
let CavesHere_here = null;
let CitySwitches_All = [];
let CommandLine_given = null;
let SailShape_squareSpots = new SailShape_Spots().$new(true);
let SailShape_foreAndAftSpots = new SailShape_Spots().$new(false);
let SeaWaves_DriftsByDefault = CommandLine_Has("-sea-drift");
let SeaWaves_SeaHs = [0.07999999821186066, 0.3499999940395355, 0.8999999761581421, 1.899999976158142, 3.5999999046325684, 7.5, 13];
let SeaWaves_SeaLength = [6, 13, 26, 48, 80, 140, 220];
let SeaWaves_SeaChop = [0.25, 0.4000000059604645, 0.550000011920929, 0.6800000071525574, 0.7799999713897705, 0.8399999737739563, 0.8799999952316284];
let SeaWeather_Speeds = [1, 4, 8, 13, 20, 28, 37];
let $1; let ShipPlan_Lines = ($1 = new BoatDesign(), ($1.name = "Ship\u0027s lines"), ($1.length = 28), ($1.beam = 7), ($1.depth = 4.599999904632568), ($1.sectionSquareness = 3.4000000953674316), ($1.endSharpness = 1.2000000476837158), ($1.sheer = 0.4000000059604645), ($1.transom = 0.25), ($1.keelDepth = 0.5), ($1.keelLength = 0.800000011920929), ($1.deckBelow = 0.6000000238418579), $1);
let $2; let ShipPlan_LowerDeckRoom = ($2 = new ShipPlan_Room(), ($2.name = "lower deck"), ($2.deck = 0), ($2.floor = (-2.799999952316284)), ($2.ceiling = (-0.800000011920929)), ($2.aft = (-8.5)), ($2.fore = 8.399999618530273), $2);
let $3; let ShipPlan_MainDeckRoom = ($3 = new ShipPlan_Room(), ($3.name = "main deck"), ($3.deck = 1), ($3.floor = (-0.6000000238418579)), ($3.ceiling = Infinity), ($3.aft = (-8.5)), ($3.fore = 8.399999618530273), $3);
let $4; let ShipPlan_SternRoom = ($4 = new ShipPlan_Room(), ($4.name = "stern room"), ($4.deck = 1), ($4.floor = (-0.6000000238418579)), ($4.ceiling = 1.999999761581421), ($4.aft = (-13.850000381469727)), ($4.fore = (-8.5)), $4);
let $5; let ShipPlan_Cabin = ($5 = new ShipPlan_Room(), ($5.name = "cabin"), ($5.deck = 1), ($5.floor = (-0.6000000238418579)), ($5.ceiling = 1.399999976158142), ($5.aft = 8.399999618530273), ($5.fore = 12.5), $5);
let $6; let ShipPlan_WheelDeckRoom = ($6 = new ShipPlan_Room(), ($6.name = "wheel deck"), ($6.deck = 2), ($6.floor = 2.1999998092651367), ($6.ceiling = Infinity), ($6.aft = (-13.850000381469727)), ($6.fore = (-8.5)), $6);
let $7; let ShipPlan_ForeDeckRoom = ($7 = new ShipPlan_Room(), ($7.name = "fore deck"), ($7.deck = 3), ($7.floor = 1.600000023841858), ($7.ceiling = Infinity), ($7.aft = 8.399999618530273), ($7.fore = 13.199999809265137), $7);
let $8, $9, $10; let ShipPlan_Masts = [($8 = new ShipPlan_Mast(), ($8.name = "main mast"), ($8.index = 0), ($8.z = 0.75), ($8.diameter = 0.6499999761581421), ($8.shrouds = (-2.200000047683716)), ($8.bracedShort = 37), ($8.truck = 20.399999618530273), ($8.yards = [[9.399999618530273, 13], [16.899999618530273, 9.5]]), $8), ($9 = new ShipPlan_Mast(), ($9.name = "fore mast"), ($9.index = 1), ($9.z = 6.75), ($9.diameter = 0.6000000238418579), ($9.shrouds = (-2)), ($9.bracedShort = 37), ($9.truck = 17.899999618530273), ($9.yards = [[8.199999809265137, 11.600000381469727], [14.799999237060547, 8.600000381469727]]), $9), ($10 = new ShipPlan_Mast(), ($10.name = "mizzen mast"), ($10.index = 2), ($10.z = (-5.25)), ($10.diameter = 0.550000011920929), ($10.shrouds = (-1.2999999523162842)), ($10.bracedShort = 28), ($10.truck = 15.399999618530273), ($10.yards = [[7.200000286102295, 10.199999809265137], [13, 7.599999904632568]]), $10)];
let ShipPlan_RowingPlaces = [new Vector3(0, (-2.799999952316284), 2.4000000953674316), new Vector3(0, (-2.799999952316284), 4.900000095367432), new Vector3(0, (-2.799999952316284), (-7.400000095367432))];
let ShipPlan_Helm = new Vector3(0, 2.1999998092651367, (-11.649999618530273));
let ShipPlan_ChartTable = new Vector3($f(ShipPlan_Helm.x + 1.2999999523162842), $f(ShipPlan_Helm.y + 0), $f(ShipPlan_Helm.z + (-0.6000000238418579)));
let ShipPlan_Navigator = new Vector3($f(ShipPlan_ChartTable.x + 0), $f(ShipPlan_ChartTable.y + 0), $f(ShipPlan_ChartTable.z + 1.100000023841858));
let ShipPlan_BowspritHeel = new Vector3(0, 1.9000000953674316, 12.199999809265137);
let ShipPlan_Hatch = new ShipPlan_Stair().$new("the hatch down", ShipPlan_LowerDeckRoom, ShipPlan_MainDeckRoom, new Vector3(0, (-2.799999952316284), (-1.4800000190734863)), new Vector3(0, (-0.6000000238418579), (-3.9000000953674316)), 12, 0.8999999761581421);
let ShipPlan_Stairs = ShipPlan_MakeStairs();
let ShipPlan_Doors = [new ShipPlan_Door().$new("the stern room\u0027s door", ShipPlan_MainDeckRoom, ShipPlan_SternRoom, 0, (-8.5), 0.8999999761581421, 2), new ShipPlan_Door().$new("the cabin\u0027s door", ShipPlan_MainDeckRoom, ShipPlan_Cabin, 0, 8.399999618530273, 0.8999999761581421, 2)];
let ShipPlan_Ladders = ShipPlan_MakeLadders();
let ShipPlan_Portholes = ShipPlan_MakePortholes();
let $11, $12, $13, $14, $15, $16, $17, $18, $19, $20, $21, $22; let ShipPlan_Beds = [($11 = $f(HullPlan_HalfWidthAt(ShipPlan_Lines, 11.300000190734863, (-0.15000003576278687)) - 0.15000000596046448), $12 = $f($11 - 0.800000011920929), (((-1) < 0) ? ($13 = (-$12), $14 = (-$11), $15 = 11.300000190734863, $16 = 9.40000057220459) : ($13 = $11, $14 = $12, $15 = 11.300000190734863, $16 = 9.40000057220459)), new ShipPlan_Box($13, $14, $15, $16)), ($17 = $f(HullPlan_HalfWidthAt(ShipPlan_Lines, 11.300000190734863, (-0.15000003576278687)) - 0.15000000596046448), $18 = $f($17 - 0.800000011920929), ((1 < 0) ? ($19 = (-$18), $20 = (-$17), $21 = 11.300000190734863, $22 = 9.40000057220459) : ($19 = $17, $20 = $18, $21 = 11.300000190734863, $22 = 9.40000057220459)), new ShipPlan_Box($19, $20, $21, $22))];
{ let $23, $24, $25, $26, $27, $28, $29, $30, $31, $32, $33, $34, $35, $36, $37, $38, $39, $40, $41, $42, $43, $44, $45, $46, $47, $48, $49, $50, $51, $52, $53, $54, $55, $56, $57, $58, $59, $60, $61, $62, $63, $64, $65, $66, $67, $68, $69, $70, $71, $72, $73, $74, $75, $76, $77, $78, $79, $80, $81, $82, $83, $84, $85, $86, $87, $88, $89, $90; { for (let m of ShipPlan_Masts) { { ShipPlan_LowerDeckRoom.rounds.push(new Vector3(0, $f(m.diameter * 0.5), m.z));
ShipPlan_MainDeckRoom.rounds.push(new Vector3(0, $f(m.diameter * 0.5), m.z));
}
}
for (let s of ShipPlan_Stairs) { { let f = ($39 = $f(s.width * 0.5), $40 = $f(($23 = s.head, $24 = s.foot, $25 = $f($23.x - $24.x), $26 = $f($23.z - $24.z), $27 = $f(Math.sqrt($f($f($f($25 * $25) + $f(0 * 0)) + $f($26 * $26)))), (($27 > 9.999999747378752E-06) ? ($28 = $f($25 / $27), $29 = $f(0 / $27), $30 = $f($26 / $27)) : ($28 = 0, $29 = 0, $30 = 0)), $30) * $39), $41 = $f(0 * $39), $42 = $f((-($31 = s.head, $32 = s.foot, $33 = $f($31.x - $32.x), $34 = $f($31.z - $32.z), $35 = $f(Math.sqrt($f($f($f($33 * $33) + $f(0 * 0)) + $f($34 * $34)))), (($35 > 9.999999747378752E-06) ? ($36 = $f($33 / $35), $37 = $f(0 / $35), $38 = $f($34 / $35)) : ($36 = 0, $37 = 0, $38 = 0)), $36)) * $39), $43 = s.foot, $44 = $f($43.x + $40), $45 = $f($43.y + $41), $46 = $f($43.z + $42), $47 = s.foot, $48 = $f($47.x - $40), $49 = $f($47.y - $41), $50 = $f($47.z - $42), $51 = s.head, $52 = $f($51.x + $40), $53 = $f($51.y + $41), $54 = $f($51.z + $42), $55 = s.head, $56 = $f($55.x - $40), $57 = $f($55.y - $41), $58 = $f($55.z - $42), new ShipPlan_Box(($63 = (($44 > $48) ? $44 : $48), $64 = (($52 > $56) ? $52 : $56), (($63 > $64) ? $63 : $64)), ($59 = (($44 < $48) ? $44 : $48), $60 = (($52 < $56) ? $52 : $56), (($59 < $60) ? $59 : $60)), ($65 = (($46 > $50) ? $46 : $50), $66 = (($54 > $58) ? $54 : $58), (($65 > $66) ? $65 : $66)), ($61 = (($46 < $50) ? $46 : $50), $62 = (($54 < $58) ? $54 : $58), (($61 < $62) ? $61 : $62))));
if ((s.below === ShipPlan_LowerDeckRoom)) { ShipPlan_LowerDeckRoom.blocks.push(f.$copy());
} else { s.below.blocks.push(f.$copy());
}s.below.places.push([((s.name ?? '') + ", its foot"), ($67 = s.foot, $68 = s.head, $69 = s.foot, $70 = $f($68.x - $69.x), $71 = $f($68.z - $69.z), $72 = $f(Math.sqrt($f($f($f($70 * $70) + $f(0 * 0)) + $f($71 * $71)))), (($72 > 9.999999747378752E-06) ? ($73 = $f($70 / $72), $74 = $f(0 / $72), $75 = $f($71 / $72)) : ($73 = 0, $74 = 0, $75 = 0)), new Vector3($f($67.x - $f($73 * 0.5)), $f($67.y - $f($74 * 0.5)), $f($67.z - $f($75 * 0.5))))]);
s.above.places.push([((s.name ?? '') + ", its head"), ($76 = s.head, $77 = s.head, $78 = s.foot, $79 = $f($77.x - $78.x), $80 = $f($77.z - $78.z), $81 = $f(Math.sqrt($f($f($f($79 * $79) + $f(0 * 0)) + $f($80 * $80)))), (($81 > 9.999999747378752E-06) ? ($82 = $f($79 / $81), $83 = $f(0 / $81), $84 = $f($80 / $81)) : ($82 = 0, $83 = 0, $84 = 0)), new Vector3($f($76.x + $f($82 * 0.5)), $f($76.y + $f($83 * 0.5)), $f($76.z + $f($84 * 0.5))))]);
}
}
ShipPlan_MainDeckRoom.blocks.push(new ShipPlan_Box(0.6000000238418579, (-0.6000000238418579), $f(ShipPlan_Hatch.foot.z + 0.4000000059604645), (-3.9000000953674316)));
for (let d of ShipPlan_Doors) { { d.one.places.push([d.name, (d.Side$(d.one), $85 = $r[0], $86 = $r[1], $87 = $r[2], new Vector3($85, $86, $87))]);
d.other.places.push([d.name, (d.Side$(d.other), $88 = $r[0], $89 = $r[1], $90 = $r[2], new Vector3($88, $89, $90))]);
}
}
for (let p of ShipPlan_RowingPlaces) { { ShipPlan_LowerDeckRoom.blocks.push(new ShipPlan_Box(0.800000011920929, (-0.800000011920929), $f(p.z + 0.44999998807907104), $f(p.z - 0.44999998807907104)));
ShipPlan_LowerDeckRoom.places.push(["a rowing place\u0027s side", new Vector3(1.2999999523162842, (-2.799999952316284), p.z)]);
}
}
ShipPlan_WheelDeckRoom.blocks.push(new ShipPlan_Box(0.30000001192092896, (-0.30000001192092896), (-10.649999618530273), (-11.149999618530273)));
ShipPlan_WheelDeckRoom.places.push(["the wheel", ShipPlan_Helm.$copy()]);
ShipPlan_WheelDeckRoom.places.push(["the navigator\u0027s place", ShipPlan_Navigator.$copy()]);
for (let l of ShipPlan_Ladders) { { ShipPlan_MainDeckRoom.places.push([('' + "the " + (l.mast.name ?? '') + "\u0027s rope ladder"), l.stand.$copy()]);
}}
for (let b of ShipPlan_Beds) { { ShipPlan_Cabin.blocks.push(b.$copy());
ShipPlan_Cabin.places.push(["a bed", new Vector3((($f($f(b.xMin + b.xMax) * 0.5) > 0) ? $f(b.xMin - 0.5) : $f(b.xMax + 0.5)), (-0.6000000238418579), $f($f(b.zMin + b.zMax) * 0.5))]);
}
}
ShipPlan_ForeDeckRoom.blocks.push(new ShipPlan_Box(0.25, (-0.25), 13.199999809265137, $f(ShipPlan_BowspritHeel.z - 0.30000001192092896)));
ShipPlan_ForeDeckRoom.places.push(["the pole over the bow", new Vector3(0, 1.600000023841858, $f(ShipPlan_BowspritHeel.z - 0.800000011920929))]);
ShipPlan_SternRoom.places.push(["the stern windows", new Vector3(0, (-0.6000000238418579), (-13))]);
for (let p of ShipPlan_Portholes) { { ShipPlan_Cabin.places.push(["under a porthole", new Vector3(0, (-0.6000000238418579), p.middle.z)]);
}}
}
}
let SkyFaces_plan = null;
let StormSwell_BandPeriod = [16, 12];
let Mathf_Epsilon = 1.401298464324817E-45;
let WindGusts_Length = [310, 190, 125, 80, 52];
let WindGusts_Share = [0.30000001192092896, 0.25, 0.20000000298023224, 0.14000000059604645, 0.10999999940395355];
let World_By = new Vector2();
export const Aboard$ = { Told: 32, MostBehind: 24, Most: 4, make: (...a) => new Aboard().$new(...a), fresh: () => new Aboard() };
export const Afloat$ = { Step: 0.02500000037252903, SheetRate: 30, Gathered: 0.14000000059604645, Lowers: 0.550000011920929, Hoists: 0.3499999940395355, ShoalFrom: 0.20000000298023224, ShoalTo: 3.200000047683716, LeastSea: 0.15000000596046448, Asks: 2, ToHome: 0, Out: 1, HomeFromFurther: 2, MostFurther: 2, OutAnew: 4, Legs: 5, Clear: 40, Points: 240, Draws: 1.5, DrawsNear: 5, LongestLine: 25, make: (...a) => new Afloat().$new(...a), Told_Singles: Afloat_Told_Singles, IsOut: Afloat_IsOut, fresh: () => new Afloat() };
export const Trial$ = { All_Singles_Single: Trial_All_Singles_Single, Ashore: Trial_Ashore, Asked: Trial_Asked };
export const FirstSquall$ = { Told: 18, SeenFrom: 30, BeatsFrom: 20, BeatsTo: 6, FarWide: 260, FarLong: 900, make: (...a) => new FirstSquall().$new(...a), Shown: FirstSquall_Shown, Far: FirstSquall_Far, Beats: FirstSquall_Beats, Comes: FirstSquall_Comes, fresh: () => new FirstSquall() };
export const Afloat_Sailor$ = { fresh: () => new Afloat_Sailor() };
export const Afloat_SkyTold$ = { fresh: () => new Afloat_SkyTold() };
export const Alike$ = { Kept: 320, Leak: 0.004000000189989805, Hurries: 0.800000011920929, MostHurry: 0.11999999731779099, MostAshore: 0.5, FarBehind: 0.4000000059604645, MostFarBehind: 1, FarAhead: 0.8999999761581421, MostFarAhead: 0.699999988079071, Slow: 0.4000000059604645, SlowFor: 1.600000023841858, Eases: 2.5999999046325684, TooFar: 8, Pushes: 0.1599999964237213, Bobs: 0.07000000029802322, Yaws: 0.800000011920929, Leaps: 6, Between: Alike_Between, fresh: () => new Alike() };
export const Alike_Was$ = { fresh: () => new Alike_Was() };
export const Anchor$ = { Grip: Anchor_Grip, fresh: () => new Anchor() };
export const Bilge$ = { HullHolds: 1.2000000476837158, FoughtShare: 0.75, DeckedShare: 0.25, BattenedShare: 0.029999999329447746, Bucket: 0.00800000037997961, Sloshes: 0.800000011920929, DeckWaterMost: 0.75, make: (...a) => new Bilge().$new(...a), Facing: Bilge_Facing, Below: Bilge_Below, get HatchTakesMost() { return Bilge_get_HatchTakesMost(); }, get HatchRim() { return Bilge_get_HatchRim(); }, fresh: () => new Bilge() };
export const BoatDesign$ = { AnchorPostShare: 0.3799999952316284, AnchorPostShareAwash: 0.44999998807907104, TurnDamping: 0.004999999888241291, MostSpin: 7, Damping: 0.009999999776482582, DampedUpTo: 14000, WovenSailShare: 1.5, WovenMastHoldsWind: 36, RudderAspect: 2, get Raft() { return BoatDesign_get_Raft(); }, Finned: BoatDesign_Finned, fresh: () => new BoatDesign() };
export const BoatStep$ = { CrewBailsPast: 0.009999999776482582, AirDensity: 1.225000023841858, PortsNear: 0, PortsClear: 0.10000000149011612, PortsOpenAfter: 6, PortFlow: 0.6000000238418579, make: (...a) => new BoatStep().$new(...a), MastOffset: BoatStep_MastOffset, DampedInTheWater: BoatStep_DampedInTheWater, WaterlineOf: BoatStep_WaterlineOf, fresh: () => new BoatStep() };
export const BoatStep_Hands$ = { fresh: () => new BoatStep_Hands() };
export const BoatWeight$ = { CrewMass: 75, CrewHigh: 0.550000011920929, HullMass: BoatWeight_HullMass, CrewAt_Vector3_Single: BoatWeight_CrewAt_Vector3_Single, OnDeck: BoatWeight_OnDeck, fresh: () => new BoatWeight() };
export const BoatWeight_Part$ = { fresh: () => new BoatWeight_Part() };
export const CoreBoat$ = { BeamSettle: 2, make: (...a) => new CoreBoat().$new(...a), fresh: () => new CoreBoat() };
export const CoreBoat_LashedHull$ = { fresh: () => new CoreBoat_LashedHull() };
export const CoreBody$ = { PhysicsStep: 0.012500000186264515, InertiaOf: CoreBody_InertiaOf, Inverse: CoreBody_Inverse, fresh: () => new CoreBody() };
export const Fin$ = { StallAt: 18, StalledDrag: 1.2000000476837158, SpanEfficiency: 0.800000011920929, SlopeOf: Fin_SlopeOf, AspectOf: Fin_AspectOf, LateralPlane: Fin_LateralPlane, LiftOf: Fin_LiftOf, DragOf: Fin_DragOf, UnderAt: Fin_UnderAt, make_Single_Single_Single_Single_Single_Single: (...a) => new Fin().$new_Single_Single_Single_Single_Single_Single(...a), make: (...a) => new Fin().$new(...a), fresh: () => new Fin() };
export const FinsAtOnce$ = { make: (...a) => new FinsAtOnce().$new(...a), fresh: () => new FinsAtOnce() };
export const HullWater$ = { WaterDensity: 1025, Gravity: 9.8100004196167, Viscosity: 9.999999974752427E-07, WallSteepness: 24, Swiftness: 2, fresh: () => new HullWater() };
export const HullWater_Moment$ = { fresh: () => new HullWater_Moment() };
export const HullWater_Piece$ = { fresh: () => new HullWater_Piece() };
export const HullWaterParameters$ = { SlipsAcrossAsAlong: (-1), get Default() { return HullWaterParameters_get_Default(); }, fresh: () => new HullWaterParameters() };
export const Motor$ = { make: (...a) => new Motor().$new(...a), fresh: () => new Motor() };
export const NewPart$ = { make: (...a) => new NewPart().$new(...a), fresh: () => new NewPart() };
export const Oars$ = { PoleReach: 1.600000023841858, PoleBy: 3, PoleSpeed: 1.2000000476837158, Pulls: 2.799999952316284, Powers: 5.599999904632568, Knots: 1.9438400268554688, FloorMost: 1, WayTime: 1, DigTime: 2, BladeDrag: 1.2000000476837158, Drive: 0.5, WaterDensity: 1025, RudderGrips: 2, make: (...a) => new Oars().$new(...a), SwiftIn: Oars_SwiftIn, FloorStrength: Oars_FloorStrength, WheelShare: Oars_WheelShare, fresh: () => new Oars() };
export const OpenSea$ = { make: (...a) => new OpenSea().$new(...a), fresh: () => new OpenSea() };
export const RollWatch$ = { Minute: 60, Each: 1, ComingAboard: 0.009999999776482582, fresh: () => new RollWatch() };
export const Rudder$ = { Most: 35, TillerRate: 40, WheelRate: 14, Profile: 0.009999999776482582, make: (...a) => new Rudder().$new(...a), fresh: () => new Rudder() };
export const Sail$ = { TackBy: 12, Drives: 4, MastFeels: 1.5, FlapDrag: 0.10000000149011612, make: (...a) => new Sail().$new(...a), fresh: () => new Sail() };
export const SailSeen$ = { Mast: 0.07999999821186066, Yard: 0.05999999865889549, Foot: 0.4000000059604645, Bolt: 0.6000000238418579, make: (...a) => new SailSeen().$new(...a), fresh: () => new SailSeen() };
export const SailShape_Hang$ = { fresh: () => new SailShape_Hang() };
export const SailShape_Spots$ = { make: (...a) => new SailShape_Spots().$new(...a), fresh: () => new SailShape_Spots() };
export const SeaAnchor$ = { Hang: 2, Drag: 1.2999999523162842, WaterDensity: 1025, Stretches: 0.05000000074505806, StretchedAt: 2, ShortestSpring: 1, StemOver: 0.25, make: (...a) => new SeaAnchor().$new(...a), StemOf: SeaAnchor_StemOf, fresh: () => new SeaAnchor() };
export const SeaCurrentWaters$ = { Gather: 6000, MoveBy: 1500, Places: 4, make: (...a) => new SeaCurrentWaters().$new(...a), fresh: () => new SeaCurrentWaters() };
export const SeaCurrents$ = { StreamSpeed: 0.8999999761581421, StreamHalf: 1500, StreamFade: 1000, ChannelSpeed: 1.2000000476837158, ChannelGap: 4000, ChannelNarrow: 1500, LeastRadius: 150, fresh: () => new SeaCurrents() };
export const SeaCurrents_Channel$ = { fresh: () => new SeaCurrents_Channel() };
export const SeaWaves$ = { Bands: 24, Ways: 16, BankSize: 560, OpenBands: 13, SetBands: 11, SetWays: 32, OpenWaves: 208, MaxDrawn: 64, MaxWaves: 64, SetFirstLength: 80, SetRatio: 1.1299999952316284, SetsFrom: 0.30000001192092896, SetsTaper: 0.11999999731779099, SetsWidth: 0.07999999821186066, DriftFlag: "-sea-drift", StormNarrowing: 7, HurricaneNarrowing: 9, StormSharpness: 0.949999988079071, MostGrown: 10, StokesShare: 0.5, get DriftsByDefault() { return SeaWaves_DriftsByDefault; }, WaysNarrowing: SeaWaves_WaysNarrowing, SetsShare: SeaWaves_SetsShare, Band: SeaWaves_Band, CrestSharpness: SeaWaves_CrestSharpness, BandWays: SeaWaves_BandWays, BandStart: SeaWaves_BandStart, BandLength: SeaWaves_BandLength, AroundTheWorld: SeaWaves_AroundTheWorld, SetsGather: SeaWaves_SetsGather, SetsSpike: SeaWaves_SetsSpike, fresh: () => new SeaWaves() };
export const SeaWaves_FlatWave$ = { fresh: () => new SeaWaves_FlatWave() };
export const SeaWaves_Wave$ = { fresh: () => new SeaWaves_Wave() };
export const SeaWeather$ = { MaxStrength: 6, get Speeds() { return SeaWeather_Speeds; }, Table: SeaWeather_Table, fresh: () => new SeaWeather() };
export const ShipPlan_Box$ = { make: (...a) => new ShipPlan_Box().$new(...a), fresh: () => new ShipPlan_Box() };
export const ShipPlan_Door$ = { make: (...a) => new ShipPlan_Door().$new(...a), fresh: () => new ShipPlan_Door() };
export const ShipPlan_Ladder$ = { make: (...a) => new ShipPlan_Ladder().$new(...a), fresh: () => new ShipPlan_Ladder() };
export const ShipPlan_Mast$ = { fresh: () => new ShipPlan_Mast() };
export const ShipPlan_Opening$ = { make: (...a) => new ShipPlan_Opening().$new(...a), fresh: () => new ShipPlan_Opening() };
export const ShipPlan_Room$ = { fresh: () => new ShipPlan_Room() };
export const ShipPlan_Stair$ = { make: (...a) => new ShipPlan_Stair().$new(...a), fresh: () => new ShipPlan_Stair() };
export const SquallSigns_Told$ = { get None() { return SquallSigns_Told_get_None(); }, fresh: () => new SquallSigns_Told() };
export const StormSwell$ = { MostSwells: 3, Bands: 2, FirstTag: 8, NumbersPerSwell: 24, Gravity: 9.8100004196167, RaisedBefore: 7200, RisesOver: 600, DiesAfter: 300, Builds: 300, LightHeight: 0.699999988079071, GreatHeight: 1.5, NearAt: 5200, FadesFrom: 55000, GoneAt: 70000, Behind: 0.15000000596046448, Under: 0.30000001192092896, Lag: 900, Felt: 0.15000000596046448, MostDrift: 6, Refresh: 300, Moves: 5000, TurnsAside: 10000, Margin: 0.5, AheadBy: 60, AheadMoves: 1000, get BandPeriod() { return StormSwell_BandPeriod; }, IsStormWave: StormSwell_IsStormWave, Tag: StormSwell_Tag, make: (...a) => new StormSwell().$new(...a), Length: StormSwell_Length, Phase: StormSwell_Phase, fresh: () => new StormSwell() };
export const StormSwell_BandAt$ = { fresh: () => new StormSwell_BandAt() };
export const StormSwell_Swell$ = { fresh: () => new StormSwell_Swell() };
export const SwellBend$ = { MostIslands: 3, NumbersPerIsland: 2, LeeDepth: 0.8500000238418579, LeePerWidth: 16, ShortestLee: 400, LongestLee: 6000, BentShare: 0.5, BentTurn: 30, BentInLee: 0.30000001192092896, BentAside: 0.6000000238418579, BentFalls: 4, ReachPerLee: 1.2999999523162842, LookFurther: 1000, OrdinaryWave: 0, FarSwellWave: 1, BentToward: SwellBend_BentToward, BentPhase: SwellBend_BentPhase, BentWave: SwellBend_BentWave, Bent_Island_Vector2_Vector2_Single: SwellBend_Bent_Island_Vector2_Vector2_Single, Lee_Island_Vector2_Vector2: SwellBend_Lee_Island_Vector2_Vector2, fresh: () => new SwellBend() };
export const SwellBend_Island$ = { fresh: () => new SwellBend_Island() };
export const Matrix4x4$ = { TRS: Matrix4x4_TRS, fresh: () => new Matrix4x4() };
export const Quaternion$ = { make: (...a) => new Quaternion().$new(...a), Euler_Single_Single_Single: Quaternion_Euler_Single_Single_Single, Slerp: Quaternion_Slerp, Inverse: Quaternion_Inverse, AngleAxis: Quaternion_AngleAxis, get identity() { return Quaternion_get_identity(); }, fresh: () => new Quaternion() };
export const Vector2$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make: (...a) => new Vector2().$new(...a), LerpUnclamped: Vector2_LerpUnclamped, get up() { return Vector2_get_up(); }, get zero() { return Vector2_get_zero(); }, get right() { return Vector2_get_right(); }, Dot: Vector2_Dot, SignedAngle: Vector2_SignedAngle, Lerp: Vector2_Lerp, Angle: Vector2_Angle, fresh: () => new Vector2() };
export const Vector3$ = { kEpsilon: 9.999999747378752E-06, kEpsilonNormalSqrt: 1.0000000036274937E-15, make_Single_Single_Single: (...a) => new Vector3().$new_Single_Single_Single(...a), Dot: Vector3_Dot, LerpUnclamped: Vector3_LerpUnclamped, get up() { return Vector3_get_up(); }, get zero() { return Vector3_get_zero(); }, Cross: Vector3_Cross, Normalize_Vector3: Vector3_Normalize_Vector3, get right() { return Vector3_get_right(); }, ProjectOnPlane: Vector3_ProjectOnPlane, get forward() { return Vector3_get_forward(); }, Magnitude: Vector3_Magnitude, Lerp: Vector3_Lerp, Distance: Vector3_Distance, fresh: () => new Vector3() };
export const Vector4$ = { make: (...a) => new Vector4().$new(...a), get zero() { return Vector4_get_zero(); }, fresh: () => new Vector4() };
export const WaveBank$ = { make_Int32: (...a) => new WaveBank().$new_Int32(...a), Unmade: WaveBank_Unmade, fresh: () => new WaveBank() };
export const WeatherHere_FirstBreeze$ = { fresh: () => new WeatherHere_FirstBreeze() };
export const WeatherHereNow$ = { GustRuns: 14, GustWide: 70, FogTold: 1.7308000326156616, FogShapeOfLook: 1.5, SkyDepthInFog: 3, SunLowest: 0.05000000074505806, NearestReach: 60000, SquallOf: WeatherHereNow_SquallOf, fresh: () => new WeatherHereNow() };
export const WeatherHereNow_Squall$ = { fresh: () => new WeatherHereNow_Squall() };
export const WheelOrders$ = { Dead: 0.15000000596046448, SetRate: 0.5, HaulRate: 0.3499999940395355, TrimRate: 40, HalfFrom: 0.25, FullFrom: 0.75, BackAfter: 0.6000000238418579, SailsFrom: WheelOrders_SailsFrom, OrdersTheOars: WheelOrders_OrdersTheOars, Backed: WheelOrders_Backed, MostSet: WheelOrders_MostSet, BandOf: WheelOrders_BandOf, fresh: () => new WheelOrders() };
export const Whirlpool$ = { Reach: 260, Core: 28, Swirl: 6.5, Inflow: 0.800000011920929, Sink: 0.11999999731779099, DipMost: 0.5, Period: 1800, Least: 0.11999999731779099, FoamLead: 240, FoamLeast: 0.25, HeardBeyond: 500, DrawnArmsAt: 56, Pull: Whirlpool_Pull, fresh: () => new Whirlpool() };
export const WhirlpoolWaters$ = { Gather: 4000, MoveBy: 1000, Places: 4, make: (...a) => new WhirlpoolWaters().$new(...a), fresh: () => new WhirlpoolWaters() };
export const WindBands$ = { TradeFrom: 70, ReturnFrom: 250, TradeWindFrom: 45, IceWindFrom: 0, WidthKm: 19, WidthEitherWay: 3000, Wave: 3000, Slack: 1500, TradeFromKm: 74, TradeFullKm: 94, IceFullKm: 3, IceGoneKm: 18, fresh: () => new WindBands() };
export const WindBelts$ = { TradeFrom: 70, ReturnFrom: 250, SlackLevel: 0.6000000238418579, Still: 0.25, WidthEitherWay: 3000, Wave: 3000, Slack: 1500, TradeWindFrom: 45, TradeStronger: 1.149999976158142, TradeFromKm: 74, TradeFullKm: 94, IceWindFrom: 0, IceDawn: 3.200000047683716, IceDay: 1.399999976158142, IceGoneKm: 18, MeanHour: 9.5, fresh: () => new WindBelts() };
export const WindGusts$ = { Count: 5, MostOfTheWind: 1.399999976158142, Highest: 1.399999976158142, Swing: 2.4000000953674316, DriftSpeed: 11, Drift: WindGusts_Drift, Capped: WindGusts_Capped, fresh: () => new WindGusts() };
export const WindRound$ = { Depth: 0.7200000286102295, StillFor: 4, BackBy: 10, EdgeAtRock: 0.11999999731779099, EdgeWidens: 0.07999999821186066, EdgeGusts: 0.5, EdgeTurns: 26, ShedsAt: 1.600000023841858, Whirl: 3.5, Flank: 0.18000000715255737, FlankTo: 2.200000047683716, WideMost: 110, PastTheEnds: 0.6000000238418579, WholeStreet: 1.600000023841858, SoftWall: 0.20000000298023224, LowestHz: 46, HighestHz: 165, HzAt: 400, SingsFrom: 4, SingsWhole: 15, HeardTo: 260, fresh: () => new WindRound() };
export const WindRound_Gap$ = { fresh: () => new WindRound_Gap() };
export const WindRound_Post$ = { fresh: () => new WindRound_Post() };
export const WindShadow$ = { Flag: "-wind-shadow", MostShown: 6, MostHills: 24, NumbersPerHill: 3, Depth: 0.699999988079071, Least: 0.25, DeepFrom: 0.5, DeepBy: 4.5, BackFrom: 10, BackBy: 26, NearlyBack: 26.5, LowestHill: 8, WholeHill: 20, HighShare: 0.5, MostHighToWide: 1.2000000476837158, WidestLee: 300, EdgeAtHill: 0.15000000596046448, EdgeWidens: 0.09000000357627869, EdgeGusts: 0.44999998807907104, EdgeTurns: 24, EdgeDrawsIn: 10, Squeeze: 0.30000001192092896, SqueezeMost: 0.6000000238418579, SqueezeIn: 1.2000000476837158, SqueezeAt: 2, SqueezeOut: 1.5, SqueezeOn: 2, PatchLong: 420, PatchFine: 270, PatchWide: 30, PatchBends: 170, PatchDrift: 7, FallsEvery: 50, FallsRuns: 36, FallsPace: 11, FallsStrength: 1.2000000476837158, FallsFrom: 2.4000000953674316, FallsWhole: 3.4000000953674316, SteepFrom: 0.30000001192092896, SteepWhole: 0.5, CliffFrom: 60, CliffWhole: 120, FanHalf: 22, FanWidens: 0.30000001192092896, FanLong: 60, FanLengthens: 0.3499999940395355, WavesLeft: 0.3499999940395355, Furthest: 10500, GatherPast: 1500, fresh: () => new WindShadow() };
export const WindShadow_Hill$ = { fresh: () => new WindShadow_Hill() };
export const $classes = { Aboard, Afloat, Afloat_Sailor, Afloat_SkyTold, Alike, Alike_Was, Anchor, Bilge, BoatDesign, BoatStep, BoatStep_Hands, BoatWeight, BoatWeight_Part, CoreBoat, CoreBoat_LashedHull, CoreBody, Fin, FinsAtOnce, FirstSquall, HullWater, HullWater_Moment, HullWater_Piece, HullWaterParameters, Motor, NewPart, Oars, OpenSea, RollWatch, Rudder, Sail, SailSeen, SailShape_Hang, SailShape_Spots, SeaAnchor, SeaCurrentWaters, SeaCurrents, SeaCurrents_Channel, SeaWaves, SeaWaves_FlatWave, SeaWaves_Wave, SeaWeather, ShipPlan_Box, ShipPlan_Door, ShipPlan_Ladder, ShipPlan_Mast, ShipPlan_Opening, ShipPlan_Room, ShipPlan_Stair, SquallSigns_Told, StormSwell, StormSwell_BandAt, StormSwell_Swell, SwellBend, SwellBend_Island, Matrix4x4, Quaternion, Vector2, Vector3, Vector4, WaveBank, WeatherHere_FirstBreeze, WeatherHereNow, WeatherHereNow_Squall, WheelOrders, Whirlpool, WhirlpoolWaters, WindBands, WindBelts, WindGusts, WindRound, WindRound_Gap, WindRound_Post, WindShadow, WindShadow_Hill };
