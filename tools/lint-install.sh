#!/bin/sh
# Has git refuse a commit that breaks the code's rules (tools/lint.mjs --staged), in this clone and its
# working copies. Git does not keep hooks in the repository, so each clone runs this once.
# A branch from before the rules has no tools/lint.mjs: the hook lets it through.
# Usage: sh tools/lint-install.sh
here="$(cd "$(dirname "$0")/.." && pwd)"
hooks="$(git -C "$here" rev-parse --git-common-dir)/hooks"
case "$hooks" in /*|?:*) ;; *) hooks="$here/$hooks" ;; esac
hook="$hooks/pre-commit"
cat > "$hook" <<'EOF'
#!/bin/sh
# The code's rules on every commit (tools/lint-install.sh wrote this).
top="$(git rev-parse --show-toplevel)"
[ -f "$top/tools/lint.mjs" ] || exit 0
exec node "$top/tools/lint.mjs" --staged >/dev/null
EOF
chmod +x "$hook"
echo "installed: $hook"
