@echo off
cd /d "%~dp0"
if not exist "save whole" mkdir "save whole"
start "" "%~dp0Boat.exe" -land-first -life-first -gravel-streams -river-to-follow -worn-valley -old-land -cliff-feet -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -three-hours -sea-lion -high-clouds -clouds-at-once -clear-evening -no-stripes -woods-at-dusk -first-evening -last-boat -somebody-comes -first-hour -save-folder "%~dp0save whole" -logFile "%~dp0save whole\walk.log"
