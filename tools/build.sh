#!/bin/sh
# Compiles and builds the Windows player from the open Editor (Boat > Build Windows), and prints the result.
cd "$(dirname "$0")/../unity" || exit 1
timeout 120 unity command --no-banner eval --result-only -- "UnityEditor.AssetDatabase.Refresh(); return 1;" >/dev/null
sleep 12; timeout 300 unity status --until-ready >/dev/null
timeout 60 unity command --no-banner console get --level error --result-only 2>&1 | grep -E '"message"' | cut -c1-300 | sort | uniq -c | head -5
timeout 900 unity command --no-banner --timeout 900 editor invoke_menu --path "Boat/Build Windows" >/dev/null 2>&1
timeout 600 unity status --until-ready >/dev/null
timeout 60 unity command --no-banner console get --result-only 2>&1 | grep -E 'Windows build' | cut -c1-200 | tail -1
