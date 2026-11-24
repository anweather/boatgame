// The weather at one place over time, as a table (D11): run with
//   unity command eval --result-only -- "$(cat ../tools/measure/weather/weather.cs)"
// Every 30 s of clock for 45 minutes at the start (x 0, z 0), seed 1: the fields the sky draws, the
// fronts' distances (km, + still to come), and the wind (from where, m/s, wind level).
// Then how the map's sky divides up over many places and times (share of places and times by what's
// overhead, over 200 places 30 km apart and 40 times), the most storms near one place, and the cost of
// one bake (128 x 128 places round the start, the second of two).
// The work is WeatherTables.AtTheStart (unity/Assets/Boat/Editor), which the .NET build runs too (T08):
//   node tools/measure/weather/weather.mjs script --both
return WeatherTables.AtTheStart();
