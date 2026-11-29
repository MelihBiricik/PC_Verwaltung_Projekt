---
name: free-model
description: When and how to hand work to free OmniRoute models instead of Claude in PCVerwaltung. Use before writing boilerplate or routine code, or when the user asks to use the free/OmniRoute models.
---

# Free models via OmniRoute

OmniRoute runs locally (`http://localhost:20128/v1`, OpenAI-compatible). Claude Code itself stays on the Claude subscription; free models are only called through `.claude/scripts/omniroute.py`.

## Routing rule
| Claude (main session / sonnet) | Free model (via `free-coder` agent) |
|---|---|
| Planning, splitting features into tasks | New model classes, properties, constructors |
| Architecture & data-model decisions | New views modeled on existing ones |
| Code review (`code-reviewer`, sonnet) | Boilerplate, renames, small bug fixes |
| Specs for Taskboard issues (`work-task`, `plan-feature`) | Sample data, ToString(), simple validation |
| Debugging hard build/runtime errors | First draft of docs/comments |

GitHub/board work needs no model at all — it runs through `.claude/scripts/taskboard.py`.

Why agents still show `model: haiku/sonnet`: a Claude Code subagent must run on a Claude model. `free-coder` uses haiku only as a thin wrapper that calls OmniRoute; the code itself comes from the free models.

All generated code is German (identifiers, comments, UI); the OmniRoute system prompt enforces it.

Rule of thumb: if you can describe the change exactly in 3–5 sentences and point to an example file, give it to `free-coder`.

## Calling it directly
```bash
python3 .claude/scripts/omniroute.py --models                       # what's available
python3 .claude/scripts/omniroute.py "<task>" file1.cs file2.axaml  # get code back
python3 .claude/scripts/omniroute.py --apply --out Foo.cs "<task>" ex.cs      # write one file (header optional)
python3 .claude/scripts/omniroute.py --region Big.cs:120-160 "<task>" Other.cs:1-30  # edit part of a large file
```
Output is `=== FILE: <path> ===` blocks. Always apply through an agent that reads, writes and builds — never trust it unchecked.

## Safety
- Free providers may log prompts: never send keys, `.env`, `settings.local.json`, customer data.
- Free models are weaker: always run `code-reviewer` before committing their code.
- If OmniRoute is down or the key is missing, the script exits with a clear error — fall back to Claude (haiku) and tell the user.

## Config
- `OMNIROUTE_MODEL` in `.claude/settings.json` (model/combo ID)
- `OMNIROUTE_API_KEY` in `.claude/settings.local.json` (gitignored)
