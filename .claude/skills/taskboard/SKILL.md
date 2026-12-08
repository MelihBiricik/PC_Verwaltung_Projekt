---
name: taskboard
description: Create, list, show and move tasks on the GitHub Project "Taskboard" (#8) for PCVerwaltung, and open/merge the PR for a task. Use when the user wants to see the board, add a task/issue, change a task's status, priority, size or labels, or when another skill (work-task, plan-feature) needs board/git operations.
---

# Taskboard (GitHub Project #8)

All board, issue, branch, commit and PR work goes through one script — no agent, no LLM tokens:

```bash
python3 .claude/scripts/taskboard.py <command>
```

| Command | What it does |
|---|---|
| `list` | All cards: status, priority, size, number, title |
| `next` | JSON of the highest-priority open **To Do** issue without `needs-design` and without open `Depends on #n` (P0 > P1 > P2, label `last` after the rest of its priority, then lowest number); prints `EMPTY: …` if none |
| `show <n>` | Title, body, labels and comments of issue #n |
| `create --title T --body B --prio P1 --size S [--status "To Do"] [--label needs-design]` | New issue, added to the board with fields set; prints URL |
| `move <n> "<Backlog\|To Do\|In progress\|Done>"` | Change status |
| `label <n> <label> [--remove]` | Add/remove a label (creates `needs-design` if missing) |
| `comment <n> "<text>"` | Comment on the issue |
| `branch <n>` | Fresh `feature/<n>-<slug>` from up-to-date `main` (needs a clean tree) |
| `pr <n> "<subject>" [--body B]` | `git add -A` (never `settings.local.json`, `bin/`, `obj/`), commit with Co-Authored-By, push, open PR with `Closes #n` |
| `merge <n> [--note N]` | Squash-merge that PR, delete the branch, back to `main`, card → Done, post the done comment on the issue, close the idea card from `Teil von #p` once none of its issues is open |
| `done-comment <n> [--pr P] [--note N]` | Post the done comment (PR link, commit, description, files) for an already merged PR; skips if one exists |

Repo `MelihBiricik/PC_Verwaltung_Projekt`, project ID and field/option IDs live in the script. If an ID stops working: `gh project field-list 8 --owner MelihBiricik --format json` and update `FIELDS` in the script.

## Writing good tasks
One task = one deliverable that free-coder can finish in one go (e.g. "SSD-Klasse + SsdView anlegen"). Body template:

```
## Ziel
<what and why, 1–3 sentences>

## Dateien
- PCVerwaltung/... (change/new)
- Example to copy: PCVerwaltung/GehaeuseView.axaml(.cs)

## Akzeptanzkriterien
- [ ] ...
- [ ] Build passes, German identifiers/UI texts

## Agent
free-coder   (or: main session — design decision → add label needs-design)
```
Commit messages and PR titles are English; code and UI are German.
