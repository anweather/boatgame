// A row of the game's menu found by its name with the d-pad (#1806): down until it is chosen, three times round the page at most, for a held press repeats and a slow frame can step over a row. A press that moves nothing was lost, and is made again, five times at most. A page without the row ends the check with what it wanted, where it stands and the rows it met, so no other row is ever pressed in its stead. pressTaken makes a press that must change the menu, again when nothing changed, and says each one lost. twoFrames is the game's own code for one press, let go inside the game after two frames: let go from outside it was held as long as the Editor took to answer.
export const twoFrames = (button) => `System.Collections.IEnumerator Pressed() { UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), new UnityEngine.InputSystem.LowLevel.GamepadState().WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.${button})); yield return null; yield return null; UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), new UnityEngine.InputSystem.LowLevel.GamepadState()); }
UnityEngine.Object.FindFirstObjectByType<FrameMeter>().StartCoroutine(Pressed()); return 1;`;

export async function rowChosen(label, { state, down, starts = false, rounds = 3, lost = 5 }) {
  const first = await state(), met = [first.chosen];
  let now = first;
  for (let round = 0, still = 0; round < rounds && still <= lost;) {
    if (starts ? now.chosen.startsWith(label) : now.chosen === label) return now;
    await down();
    const before = now.chosen;
    now = await state();
    met.push(now.chosen);
    still = now.chosen === before ? still + 1 : 0;
    if (still === 0 && now.chosen === first.chosen) round++;
  }
  throw new Error(`the menu's page ${now.page} has no row "${label}": it stands on "${now.chosen}", and nothing was pressed; it met ${met.slice(0, 40).join(' > ')}`);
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
