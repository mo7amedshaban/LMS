#!/usr/bin/env bash
# Safety-first fixer to stop tracking files that match .gitignore
# Usage: ./scripts/fix_gitignore.sh [--no-push]
set -euo pipefail
cd "$(dirname "$0")/.." || exit 1

NO_PUSH=false
if [[ "${1:-}" == "--no-push" ]]; then
  NO_PUSH=true
fi

echo "This script will:"
echo "  - remove all files from git index (without deleting from disk)"
echo "  - re-add files (now .gitignore will be respected)"
echo "  - create a commit 'Apply .gitignore: remove ignored files from repo index'"
echo "  - optionally push to origin/main (force not used)."

git status --porcelain

read -p "Proceed? (y/N): " confirm
if [[ "$confirm" != "y" && "$confirm" != "Y" ]]; then
  echo "Aborted. No changes made."
  exit 0
fi

# Important: remove all files from the index (cache) but keep them on disk
git rm -r --cached .

# Re-add all (now .gitignore will prevent ignored files)
git add .

# Show what changed
git status --porcelain

git commit -m "Apply .gitignore: remove ignored files from repo index"

if [[ "$NO_PUSH" == "false" ]]; then
  read -p "Push commit to origin/main? (y/N): " pushex
  if [[ "$pushex" == "y" || "$pushex" == "Y" ]]; then
    git push origin main
  else
    echo "Skipping push. Commit created locally."
  fi
else
  echo "--no-push provided; skipping push. Commit created locally."
fi

echo "Done. Verify remote state on GitHub." 

