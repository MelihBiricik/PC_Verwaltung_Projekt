---
name: taskboard
description: Create, list and move tasks on the GitHub Project "Taskboard" (#8) for PCVerwaltung. Use when the user wants to plan work, add a task/issue, see the board, or change a task's status, priority or size.
---

# Taskboard (GitHub Project #8)

Repo: `MelihBiricik/PC_Verwaltung_Praesentation` · Owner: `MelihBiricik` · Project ID: `PVT_kwHOCwjgiM4BsTKp`

## Field IDs
| Field | Field ID | Options |
|---|---|---|
| Status | `PVTSSF_lAHOCwjgiM4BsTKpzhqh8O0` | Backlog `f75ad846` · To Do `61e4505c` · In progress `47fc9ee4` · Done `98236657` |
| Priority | `PVTSSF_lAHOCwjgiM4BsTKpzhqh8iA` | P0 `79628723` · P1 `0a877460` · P2 `da944a9c` |
| Size | `PVTSSF_lAHOCwjgiM4BsTKpzhqh8iE` | XS `6c6483d2` · S `f784b110` · M `7515a9f1` · L `817d0097` · XL `db339eb2` |

If an ID stops working, refresh with `gh project field-list 8 --owner MelihBiricik --format json`.

## Create a task
```bash
URL=$(gh issue create -R MelihBiricik/PC_Verwaltung_Praesentation --title "<title>" --body "<what + acceptance criteria>")
ITEM=$(gh project item-add 8 --owner MelihBiricik --url "$URL" --format json | python3 -c "import json,sys;print(json.load(sys.stdin)['id'])")
gh project item-edit --project-id PVT_kwHOCwjgiM4BsTKp --id "$ITEM" \
  --field-id PVTSSF_lAHOCwjgiM4BsTKpzhqh8O0 --single-select-option-id 61e4505c   # To Do
```
Set Priority/Size the same way with their field and option IDs.

## List the board
```bash
gh project item-list 8 --owner MelihBiricik --format json \
  | python3 -c "import json,sys;[print(i.get('status','-'),'|',i['content'].get('number',''),i['title']) for i in json.load(sys.stdin)['items']]"
```

## Move a task
Find the item ID from the list (`--format json`, field `id`), then `gh project item-edit` with the Status option ID. Move to **In progress** when work starts and **Done** when the PR is merged/pushed.

## Writing good tasks
One task = one deliverable a single agent can finish (e.g. "SSD-Klasse + SsdView anlegen"). Body: goal, files involved, acceptance criteria, which agent should do it (`free-coder` for code, main session for design).
