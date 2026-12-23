export default {
  title: 'A crag',
  says: 'Walk up the stair about it and jump off among the birds. Turn its seed for another.',
  place: ({ rules }) => rules.Places.Crag,
  from: 10,
  build: ({ rules }) => rules.Crag.Make(rules.Places.Crag),
  ground: ({ rules, built, at }) => rules.Crag.Height(built, at),
  draw: ({ rules, built, see }) => see.shape(built.shape, rules.Places.Crag),
};
