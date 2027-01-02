@echo off
cd /d "%~dp0"
if not exist "save castle island" mkdir "save castle island"
start "" "%~dp0Boat.exe" -picture-follows -new-game -start-hour 12 -castle-start -land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -plank-walks -steps-of-what-lies -ledges-pass -castle-town -castle-isle -dam-isle -dark-places -city-clothes -chalk-houses -paved-streets -city-on-its-hill -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -save-folder "%~dp0save castle island" -logFile "%~dp0save castle island\walk.log"
