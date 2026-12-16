#!/bin/sh
# The old shell release, now release.mjs under its old name, so it makes the same checks before it publishes (the build of HEAD and the version, a clean tree, main, pushed).
exec node "$(dirname "$0")/release.mjs" "$@"
