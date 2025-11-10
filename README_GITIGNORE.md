Why .gitignore didn't work and how to fix it

Background
--------
Git only ignores files that are not yet tracked. If a file was committed before you added rules to `.gitignore`, it remains tracked even after adding the ignore rule.

Quick safe check
----------------
From your repo root run:

```bash
# lists tracked files that match .gitignore
git ls-files -i --exclude-from=.gitignore
```

If this lists files (for example `bin/`, `obj/`, `appsettings.Development.json`), the "fixer" will stop tracking them.

Fixer (what it does)
--------------------
The `scripts/fix_gitignore.sh` script does the following:
- `git rm -r --cached .` — removes all files from the index but keeps them on disk.
- `git add .` — re-adds files, but `.gitignore` prevents ignored files from being re-added.
- `git commit` — commits the change (removing ignored files from repo index)
- optionally pushes to `origin main`.

Usage
-----
Run the safe check first:

```bash
./scripts/check_gitignore.sh
```

Then execute the fixer (it prompts you; you can run non‑interactive with `--no-push`):

```bash
# interactive; will commit and ask to push
./scripts/fix_gitignore.sh

# or create commit but don't push
./scripts/fix_gitignore.sh --no-push
```

Important notes
---------------
- `git rm -r --cached .` does NOT delete files from your working directory; it only removes them from Git index.
- Files remain in Git history even after this operation. If sensitive data (secrets, credentials) were committed in the past, you must remove them from your repository history using tools like `bfg` or `git filter-repo` and force push. This is an advanced operation and has consequences for collaborators.

If you want, I can:
- produce a `bfg` or `git filter-repo` recipe to scrub secrets from history,
- preview the exact files that will be untracked before you run the fixer,
- or run the sequence locally (I cannot run git push for you, but I can prepare commands and help interpret results).


