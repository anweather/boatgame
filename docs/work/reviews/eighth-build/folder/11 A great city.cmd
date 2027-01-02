@echo off
cd /d "%~dp0"
if not exist "save great city" mkdir "save great city"
start "" "%~dp0Boat.exe" -picture-follows -new-game -start-hour 23 -aboard -sail-in cliff:1 -sail-in-ship -sail-in-bay -land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -plank-walks -steps-of-what-lies -ledges-pass -castle-town -castle-isle -dam-isle -dark-places -city-clothes -chalk-houses -paved-streets -city-on-its-hill -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -save-folder "%~dp0save great city" -logFile "%~dp0save great city\walk.log"
