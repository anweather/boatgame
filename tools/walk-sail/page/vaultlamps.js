// The lamps in the two glass shops beside the stair of the Smoking Mountain's landing, whose vaults were so dark that one saw rows of bottles in the air and no way out: where each hangs, and its light told to the room it hangs in (the walk's own rooms take such small lights). What is seen of them is drawn by cone.js.
const High = 5.35, Spots = [[-3.4, -2.6], [3.4, -2.6], [-3.4, 1.9], [3.4, 1.9], [0, 2.6]], Amber = [1, 0.62, 0.28], Large = 1.15;

export const Vaults = [[436.734, 328.499, 0.9988083, -0.048805192], [463.266, 328.499, 0.9988083, 0.048805192]].map(([x, z, c, s]) => Spots.map(([a, b]) => [x + a * c - b * s, High, z + a * s + b * c]));

export function lightsVaults(town) {
  Vaults.forEach((lamps) => {
    const [x, , z] = lamps.at(-1), room = town.facts.rooms.find((r) => Math.hypot(r.at[0] - x, r.at[2] - z) < 4);
    if (!room || room.lit) return;
    Object.assign(room, { lit: true, small: [...room.small, ...lamps.map((at) => ({ at: [at[0], at[1] - 0.35, at[2]], size: Large, colour: Amber }))] });
  });
}
