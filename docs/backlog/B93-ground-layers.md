# B93. The ground has layers, not one flat green

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-18: the island "sticks out like a prototype asset": a flat green. "We spent a lot of
time on the sky and the water ... I don't want photo realism, but I want the grass and the island to fit
the theme." The look: match the sky and sea (soft, true to life in colour and light, simplified shapes;
not photoreal). Frame rate within the 7% rule.

## Build

1. The land's colour varies with height, slope, wetness and shade: lush deep green in hollows and under
   trees, dry gold-green on ridges and windward slopes, bare earth where it is steep or worn, rock where
   steeper (`Land.shader` already colours rock), with large soft patches (from the seed) that break up
   the green at every distance.

## Done when

- Pictures before and after: the home island from 300 m and 1 km off, a slope ashore, the hilltop.
- Frame rate on the island views (the 7% rule); the check layers the change touches.
