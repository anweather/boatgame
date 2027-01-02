@echo off
cd /d "%~dp0"
if not exist "save dam" mkdir "save dam"
start "" "%~dp0Boat.exe" -new-game -start-hour 12 -dam-start -land-first -life-first -gravel-streams -river-to-follow -torn-falls -great-fall -worn-valley -old-land -no-columns -castle-town -castle-isle -dam-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -save-folder "%~dp0save dam" -logFile "%~dp0save dam\walk.log"
