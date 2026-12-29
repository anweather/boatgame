// A row of the game's menu found by its name with the d-pad (#1806): down until it is chosen, once round the page however many rows it has. A press that moves nothing was lost, and is made again, five times at most. A page without the row ends the check with what it wanted and where it stands, so no other row is ever pressed in its stead. pressTaken makes a press that must change the menu, again when nothing changed, and says each one lost.
export async function rowChosen(label, { state, down, starts = false, most = 400, lost = 5 }) {
  const first = await state();
  let now = first;
  let still = 0;
  for (let gone = 0; gone < most; gone++) {
    if (starts ? now.chosen.startsWith(label) : now.chosen === label) return now;
    await down();
    const before = now.chosen;
    now = await state();
    still = now.chosen === before ? still + 1 : 0;
    if (still > lost || (still === 0 && now.chosen === first.chosen)) break;
  }
  throw new Error(`the menu's page ${now.page} has no row "${label}": it stands on "${now.chosen}", and nothing was pressed`);
}

export async function pressTaken(button, { state, press, tries = 4, say = console.log }) {
  const told = (s) => `${s.open}|${s.page}|${s.open ? s.chosen : ''}`;
  const was = told(await state());
  for (let gone = 1; gone <= tries; gone++) {
    await press(button);
    const now = await state();
    if (told(now) !== was) return now;
    say(`     a press of ${button} changed nothing (${gone} of ${tries}), the menu ${was}`);
  }
  throw new Error(`${tries} presses of ${button} changed nothing: the menu is ${was}`);
}
