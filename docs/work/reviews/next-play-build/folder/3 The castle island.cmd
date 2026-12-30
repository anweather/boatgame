@echo off
cd /d "%~dp0"
if not exist "save castle island" mkdir "save castle island"
start "" "%~dp0Boat.exe" -new-game -start-hour 8.5 -castle-start -land-first -life-first -gravel-streams -river-to-follow -worn-valley -old-land -castle-town -castle-isle -dark-places -city-clothes -leading-marks -between-two -find-the-way -asks-that-send -sea-lion -high-clouds -clear-evening -no-stripes -save-folder "%~dp0save castle island" -logFile "%~dp0save castle island\walk.log"
