#!/usr/bin/env bash
# List files that are tracked by git but match .gitignore patterns
# Usage: ./scripts/check_gitignore.sh
set -euo pipefail
cd "$(dirname "$0")/.." || exit 1

echo "[1/3] Git status summary:" 
git status --porcelain

echo
echo "[2/3] Files that are tracked but match .gitignore (these will be removed from the index by the fixer):"
# This lists tracked files that match .gitignore
git ls-files -i --exclude-from=.gitignore || true

echo
echo "If the list above contains files you want to keep tracked, edit .gitignore first or remove those paths from the list before running the fixer."

