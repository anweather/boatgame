// How many things may stand on the screen at once: three, besides what the thumbs hold. What matters most now stays, the rest waits unseen until there is room (the class `waits`): first what must be done this moment, then words, what a friend points at, whom one may speak to, what else a hand can do, where friends are, and last the button at the top.
export const Most = 3, Order = ['#rings.warns #ring', '#news', '#hint', '#sits', '#house', '.looks', '#ring', '#meets', '#said', '#heard', '#offer', '#marks > i', '.sign-near', '#people', '#birds', '#rings > i'];
const Talking = new Set(['#marks > i', '.sign-near', '#people', '#birds', '#rings > i', '#ring', '#offer', '#hint', '#house', '.looks', '#meets']), Words = ['#news', '#sits', '#hint', '#house'];

const stands = (e) => {
  if (e.id === 'people') return !e.hidden && e.parentElement.classList.contains('on');
  if (e.parentElement?.id === 'marks') return Number(e.style.opacity) > 0;
  if (e.id === 'sits') return Number(e.style.opacity) > 0.05;
  return e.classList.contains('on');
};

export function chosen(all, { talks = false, most = Most } = {}) {
  const shown = [], waits = [];
  let worded = false;
  for (const { of, item } of all) {
    const words = Words.includes(of), fits = shown.length < most && !(words && worded) && !(talks && Talking.has(of));
    (fits ? shown : waits).push(item);
    if (fits && words) worded = true;
  }
  return { shown, waits };
}

export function clears(doc = document) {
  const found = new Set(), all = Order.flatMap((of) => [...doc.querySelectorAll(of)].filter((e) => !found.has(e) && stands(e) && found.add(e)).map((item) => ({ of, item }))), { shown, waits } = chosen(all, { talks: doc.body.classList.contains('beside') || !!doc.querySelector('#ask.on, #naming.on, #party.on, #panel.on, #own.on') });
  for (const e of shown) e.classList.remove('waits');
  for (const e of waits) e.classList.add('waits');
  return shown;
}
