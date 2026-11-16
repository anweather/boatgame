#!/bin/sh
# Puts the cost trailers on every commit made in this clone (the prepare-commit-msg hook, which git does
# not keep in the repository, so each clone runs this once). Each commit then carries what the agent work
# since the last commit cost: Host-Time, Host-Tokens, Host-Context, Host-Tools (commit-cost.mjs, read from
# Claude Code's own logs, so measuring costs nothing). Reports: node tools/telemetry/feature-costs.mjs.
# Usage: sh tools/telemetry/install.sh [a name for this machine, default boat-pc]
here="$(cd "$(dirname "$0")/../.." && pwd)"
name="${1:-boat-pc}"
# Claude Code names a project's transcript folder after the folder the session started in.
project="$(cd "$here" && pwd -W 2>/dev/null || pwd)"
project="$(printf '%s' "$project" | sed 's/[:\\/ .]/-/g')"
hook="$here/.git/hooks/prepare-commit-msg"
cat > "$hook" <<EOF
#!/bin/sh
# The work's cost on this commit (tools/telemetry/install.sh wrote this). A merge or a squash keeps its own.
case "\$2" in merge|squash) exit 0 ;; esac
COMMIT_COST_ROLE=Host COMMIT_COST_NAME=$name COMMIT_COST_PROJECT=$project \\
  node "$here/tools/telemetry/commit-cost.mjs" "\$1" || true
exit 0
EOF
chmod +x "$hook"
echo "installed: $hook (project $project, name $name)"
