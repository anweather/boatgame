// Where things stand on the quay of the White Salt City, on that town's ground: for the quay itself (salt.js) and for whoever of the game's own people works there (web-game/site/page/hand.js), which must not load the whole of it for a few spots.
export const Block = [241, 71.6], Grips = [[239.25, 71.05], [242.75, 71.05]], Tub = [234.6, 66.4], Basket = [233.4, 67.7], Fire = [247.6, 67.4], Heap = [245.9, 65.4], Frame = [248, 77];
export const standsAt = (end) => [Grips[end - 1][0] + (end === 1 ? -0.55 : 0.55), Grips[end - 1][1] - 0.1];
