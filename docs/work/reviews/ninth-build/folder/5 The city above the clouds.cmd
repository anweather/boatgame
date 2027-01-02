@echo off
cd /d "%~dp0"
if not exist "save clouds" mkdir "save clouds"
start "" "%~dp0Boat.exe" -picture-follows -aboard -city-above-the-clouds -new-game -start-hour 16.5 -day-minutes 96 -land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -plank-walks -steps-of-what-lies -ledges-pass -castle-town -castle-isle -dam-isle -dark-places -city-clothes -chalk-houses -paved-streets -city-on-its-hill -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -not first-day-waits -save-folder "%~dp0save clouds" -logFile "%~dp0save clouds\walk.log"
