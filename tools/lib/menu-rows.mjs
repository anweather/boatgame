// A row of the game's menu found by its name with the d-pad (#1806): down until it is chosen, once round the page however many rows it has. A page without it ends the check with what it wanted and where it stands, so no other row is ever pressed in its stead.
export async function rowChosen(label, { state, down, starts = false, most = 400 }) {
  const first = await state();
  let now = first;
  for (let gone = 0; gone < most; gone++) {
    if (starts ? now.chosen.startsWith(label) : now.chosen === label) return now;
    await down();
    now = await state();
    if (now.chosen === first.chosen) break;
  }
  throw new Error(`the menu's page ${now.page} has no row "${label}": it stands on "${now.chosen}", and nothing was pressed`);
}
