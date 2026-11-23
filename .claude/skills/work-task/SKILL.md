---
name: work-task
description: Automatic pipeline that pulls the next issue from the PCVerwaltung Taskboard (#8) and takes it all the way to a merged PR — spec by Claude, code by the free OmniRoute models (free-coder), build gate, Claude review, auto-merge, card to Done. Use when the user says "work on the board", "next task", "do issue #n", "process the Taskboard", or runs /work-task (alone or via /loop /work-task). Optional argument: an issue number.
context: fork
agent: issue-runner
background: false
---

# work-task — one Taskboard issue, end to end

Issue to work on: $ARGUMENTS (empty = take the next one from the board).

This runs inside the `issue-runner` agent (Sonnet) in a fresh context, not in the main session. Board/git steps use `python3 .claude/scripts/taskboard.py` (see the `taskboard` skill). Do not ask the user anything during the run — decide, or park the issue with `needs-design`.

## 0. Pick the issue
- Argument given → use that issue number.
- Otherwise `taskboard.py next`. Output `EMPTY: …` → report "Taskboard queue is empty" and stop. (In `/loop` mode: end the loop.)
- Working tree must be clean; if not, stop and report what is uncommitted.

## 1. Start
```bash
python3 .claude/scripts/taskboard.py move <n> "In progress"
python3 .claude/scripts/taskboard.py branch <n>
```

## 2. Spec (Claude)
Read the issue (`taskboard.py show <n>`) and the files it touches. Decide:
- **Clear enough** (files + acceptance criteria known, no open design choice) → write a concrete spec: exact files, German property/method names, types, example files to copy. If the issue body was vague, post the spec with `taskboard.py comment <n> "<spec>"`.
- **Needs a real design decision** (data model, prices, persistence, architecture, anything the user should weigh in on) → `taskboard.py comment <n> "<question + proposed options>"`, `taskboard.py label <n> needs-design`, `taskboard.py move <n> "To Do"`, `git checkout main`, then go to the next issue.
- **Tooling / `.claude/` changes or hard debugging** → do it in the main session instead of free-coder.

## 3. Code (free model)
Spawn the `free-coder` agent with the spec, the list of files to change and the example files. It calls OmniRoute, writes the files and runs `.claude/scripts/build.sh`.
- Build still red after free-coder → fix it yourself if it is small; otherwise go to **Fail**.

## 4. Review (Claude Sonnet)
Run `.claude/scripts/build.sh` once yourself (must be exit 0). Then spawn `code-reviewer` with: "Review the changes for issue #<n>".
- `VERDICT: OK to commit` → step 5.
- `VERDICT: needs fixes` → send the findings to `free-coder` once, rebuild, review again. Still not OK → apply minimal fixes yourself and review a final time. Still not OK → **Fail**.

## 5. Ship (auto-merge)
Only when the build is green **and** the last verdict is OK:
```bash
python3 .claude/scripts/taskboard.py pr <n> "<English imperative subject>" --body "<what changed, which model wrote it, review result>"
python3 .claude/scripts/taskboard.py merge <n>
```
`merge` squash-merges, deletes the branch, returns to an up-to-date `main` and moves the card to **Done**.

## Fail
Push what exists so nothing is lost and park the task:
```bash
python3 .claude/scripts/taskboard.py pr <n> "WIP: <subject>" --body "Blocked: <reason>"
python3 .claude/scripts/taskboard.py comment <n> "Pipeline stopped: <reason, build errors or review findings>"
git checkout main
```
Card stays **In progress**, PR stays open (not merged). Continue with the next issue only in `/loop` mode.

## 6. Report (short)
`#<n> <title> → merged PR <url>` (or "blocked: reason"), model that wrote the code, what Claude fixed by hand, review nits left open.

## Rules
- German code, English commit messages/PR texts.
- One issue per run; `/loop /work-task` handles the queue.
- Never merge with a red build or without an OK verdict. Never force-push. Never touch `.claude/settings.local.json`.
- Skip issues labelled `needs-design` (the `next` command already does).
