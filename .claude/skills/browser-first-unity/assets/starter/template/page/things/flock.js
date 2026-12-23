export default {
  title: 'A flock',
  says: 'Run at the birds and they are gone before you touch one. Creep (Shift) and they let you nearer: the ring is how near. They come down behind you.',
  place: ({ rules }) => rules.Places.Flock,
  from: 13,
  make: ({ rules }) => rules.Flock.Make(rules.Places.Flock, 7),
  step({ rules, it, world, dt }) {
    const { at, way } = world.walker;
    rules.Flock.Step(it, at, Math.hypot(way.x, way.z), dt);
  },
  draw({ rules, it, see, world }) {
    const { at, way } = world.walker;
    for (const b of it.birds) see.body(b.at, b.turned, { tall: 0.42, wide: 0.14, colour: b.mood === rules.Flock_Mood.Pecks ? '#4a5560' : '#d9734e' });
    see.ring({ x: at.x, y: at.y, z: at.z }, rules.Flock.Startles(Math.hypot(way.x, way.z)), '#d9734e99');
  },
};
