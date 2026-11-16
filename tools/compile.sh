#!/bin/sh
# Has the open Editor take in changed files and compile them, and prints any C# errors; with "build",
# it then rebuilds the scene (Boat > Build Sailing Test), which a new component or a changed default
# of a serialized field needs. Stops Play mode first. Ends by printing "compiled" whether or not
# there were errors: read what is above it.
# Usage: tools/compile.sh [build]
cd "$(dirname "$0")/../unity" || exit 1
unity command --no-banner editor.playmode stop >/dev/null 2>&1; sleep 2
unity command --no-banner console clear >/dev/null 2>&1
unity command --no-banner eval --result-only "UnityEditor.AssetDatabase.Refresh(); return 1;" >/dev/null 2>&1; sleep 5
unity status --until-ready >/dev/null 2>&1
unity command --no-banner eval --result-only "UnityEditor.AssetDatabase.Refresh(); return 1;" >/dev/null 2>&1; sleep 3
unity status --until-ready >/dev/null 2>&1
unity command --no-banner console get --level error --result-only 2>&1 | grep -i "error CS" | sort -u | head -8
[ "$1" = build ] && { unity command --no-banner editor invoke_menu --path "Boat/Build Sailing Test" 2>&1 | tail -1 | cut -c1-40; sleep 2; }
# (A new file or a compile can set off a domain reload a few seconds later: wait until the Editor answers.)
n=0; until [ "$(unity command --no-banner eval --result-only 'return 1;' 2>&1 | tail -1)" = 1 ] || [ $n -gt 60 ]; do sleep 2; unity status --until-ready >/dev/null 2>&1; n=$((n+1)); done
echo compiled
