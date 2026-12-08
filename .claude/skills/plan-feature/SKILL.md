---
name: plan-feature
description: Turn a feature request or idea for PCVerwaltung into well-cut Taskboard issues (one deliverable each, with files, acceptance criteria, priority and size) so the work-task pipeline can process them automatically. Use when the user describes something they want built ("I want customers", "add invoices", "plan X"), or asks to fill/plan the board.
---

# plan-feature — feature → Taskboard issues

Planning is Claude's job (main session). Output goes onto the board with `python3 .claude/scripts/taskboard.py create`.

## Steps
1. **Understand**: read the relevant models/views (`PCVerwaltung/Classes/`, `App.axaml.cs`, the `*View` files) and `taskboard.py list` so you don't duplicate open cards.
2. **Decide what you can**: property names (German), enums, which existing pattern to copy (`new-component` skill). Anything the user must decide (business rules, prices, persistence, UX choices) becomes its own issue labelled `needs-design` with the options written out.
3. **Cut**: one issue = one deliverable free-coder can do in one go (≈1 model class + its view, or one bug fix). Order dependencies: model before view, `needs-design` before what depends on it — write "Depends on #a, #b" in the body (the pipeline skips the issue until those are closed — don't add `needs-design` just to hold it), and "Teil von #p" when it belongs to an idea card (closed automatically once all its issues are merged).
4. **Create** each issue with the body template from the `taskboard` skill (Ziel / Dateien / Akzeptanzkriterien / Agent):
   ```bash
   python3 .claude/scripts/taskboard.py create --title "<German or English short title>" \
     --body "<body>" --prio P1 --size S [--label needs-design]
   ```
   Priority: P0 = bug / blocks other work, P1 = next feature step, P2 = later. Size: XS (<20 lines) … L (several files).
5. **Report**: table of created issues (#, title, prio/size, needs-design?) and say that `/work-task` (or `/loop /work-task`) will process them.

Don't write code here.
