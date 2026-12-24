// Nobody drowns in the city under the sea (briefs 344 and 361): the hand that comes and swims with one to the nearest air, by the game's own rule (DeepRescue.cs, by rules.js), with its places as the page has them.
import { told, placed } from './solid.js';
import { DeepRescue$ } from './rules.js';

export class Rescue {
  constructor(solid, eye, yaw) {
    solid.hangs();
    this.of = DeepRescue$.make(solid.rules, placed(eye), (yaw * 180) / Math.PI);
  }

  step(dt) {
    this.of.Step(dt);
    return this;
  }

  get eye() {
    return told(this.of.eye);
  }

  get way() {
    return told(this.of.way);
  }

  get from() {
    return told(this.of.from);
  }

  get path() {
    return this.of.path.map(told);
  }

  get time() {
    return this.of.time;
  }

  get long() {
    return this.of.whole;
  }

  get gone() {
    return this.of.gone;
  }

  get holds() {
    return this.of.Holds;
  }

  get near() {
    return this.of.Near;
  }

  get done() {
    return this.of.Done;
  }
}
