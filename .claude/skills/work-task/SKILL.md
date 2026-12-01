---
name: work-task
description: Automatic pipeline that pulls the next issue from the PCVerwaltung Taskboard (#8) and takes it all the way to a merged PR — spec by Claude Sonnet and code by the free OmniRoute models (issue-runner), build gate, Claude Sonnet review (code-reviewer), auto-merge, card to Done. Use when the user says "work on the board", "next task", "do issue #n", "process the Taskboard", or runs /work-task (alone or via /loop /work-task). Optional argument: an issue number.
---

# work-task — one Taskboard issue, end to end

The main session only coordinates and keeps its own context small: it runs a few script commands and starts two agents, **one level deep** (agents must not start agents; their reports would not reach the caller). Board/git steps use `python3 .claude/scripts/taskboard.py`. Don't ask the user anything during the run.

Agents run in the background: after starting one, **wait for its report (Yield)** before the next step. A missing report is not a failure; wait for it.

## 0. Pick
- Argument given → that issue. Otherwise `taskboard.py next`. `EMPTY: …` → report "queue empty", stop (in `/loop`, end the loop).
- `git status --short` must be empty and the branch must be `main`; otherwise stop and report.
- `taskboard.py move <n> "In progress"`

## 1. Implement (issue-runner, Sonnet + free models)
Start the `issue-runner` agent with: `First read .claude/agents/issue-runner.md and follow it (it may be newer than your loaded definition). Implement issue #<n>`. Use the same prefix for `Fix review findings …`. This way rule changes apply without restarting Claude Code. Wait for its report.
- `parked` → next issue (in `/loop`), done.
- `blocked` → go to **Fail**.
- `pr <url>` → step 2.

## 2. Review (code-reviewer, Sonnet)
The issue branch is checked out. Start `code-reviewer`: `Review the changes for issue #<n> (branch vs main: git diff main...HEAD)`. Wait for its report.
- `VERDICT: OK to commit` → step 3.
- `VERDICT: needs fixes` → start `issue-runner`: `Fix review findings for issue #<n>: <findings>`, wait, review again **once**. Still not OK → **Fail**.

## 3. Merge
Run `.claude/scripts/build.sh` once yourself (it must report `0 Error(s)`), then `taskboard.py merge <n> --note "<pipeline note>"`. That squash-merges, deletes the branch, returns to `main`, moves the card to **Done** and posts the **done comment** on the issue (PR link, merge commit, PR description, changed files + your note). The note is one or two lines: code by <model(s)>, hand fixes, test result from build.sh (e.g. `build OK, 42 tests green`), review verdict and any open nits. If the merge printed no `done comment posted`, run `taskboard.py done-comment <n> --note "…"`.

## Fail
`taskboard.py comment <n> "Pipeline stopped: <reason, build errors or review findings>"`, then `git checkout main`. The card stays **In progress** and the PR stays open for a human. In `/loop`, continue with the next issue.

## Report (one short block)
`#<n> <title> → merged <PR url>` / `blocked: …` / `parked`, plus code by <model>, hand fixes, open nits.

## Rules
- Never merge with a red build or without an OK verdict. Never force-push. Never touch `.claude/settings.local.json`.
- Don't edit tooling (`.claude/`, CLAUDE.md) while an issue branch is checked out: `taskboard.py pr` commits everything in the tree. Make tooling changes on `main` between issues.
- One issue per `/work-task` run; `/loop /work-task` works through the queue.
