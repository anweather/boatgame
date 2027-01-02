@echo off
cd /d "%~dp0"
if not exist "save two" mkdir "save two"
start "" "%~dp0Boat.exe" -picture-follows -aboard -new-game -start-hour 17.5 -not first-day-waits -land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -plank-walks -steps-of-what-lies -ledges-pass -castle-town -castle-isle -dam-isle -dark-places -city-clothes -chalk-houses -paved-streets -city-on-its-hill -leading-marks -between-two -find-the-way -three-hours -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -last-boat -somebody-comes -our-shelf -first-hour -save-folder "%~dp0save two" -logFile "%~dp0save two\walk.log"
