// Joins the world under the water to a place that has one: the water itself (under.js) and what lives in it (reef.js), as the place's facts ask for them. The page's drawing asks for it here, and nowhere else.
import { Under } from './under.js';
import { Reef, Shoals, Slow } from './reef.js';

export function dived(drawn, town) {
  const said = town.facts.under, under = new Under(drawn, town);
  under.swaps();
  if (said.reef) under.reef = new Reef(drawn, town);
  if (said.shoals?.length) under.shoals = new Shoals(drawn, town, under);
  if (said.turtle || said.large) under.slow = new Slow(drawn, town, under);
  under.more = [under.reef, under.shoals, under.slow].filter(Boolean);
  return under;
}
