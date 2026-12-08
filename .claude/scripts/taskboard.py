#!/usr/bin/env python3
"""Taskboard (GitHub Project #8) + git/PR helper for PCVerwaltung. No LLM needed.

Usage:
  taskboard.py list                                   # all cards: status | prio | size | #n title
  taskboard.py next                                   # highest-priority "To Do" issue without needs-design (JSON);
                                                      # skips issues whose "Depends on #a, #b" are still open;
                                                      # label "last" sorts an issue behind the others of its priority
  taskboard.py show <n>                               # issue title, body, labels, comments
  taskboard.py create --title T --body B [--prio P1] [--size S] [--status "To Do"] [--label needs-design]
  taskboard.py fields <n> [--status S] [--prio P] [--size Z]
  taskboard.py move <n> "<Backlog|To Do|In progress|Done>"
  taskboard.py label <n> <label> [--remove]
  taskboard.py comment <n> "<text>"
  taskboard.py branch <n>                             # create/switch to feature/<n>-<slug> from up-to-date main
  taskboard.py pr <n> "<commit subject>" [--body B]   # commit all changes, push, open PR "Closes #n"
  taskboard.py merge <n> [--note N]                   # squash-merge the issue's PR, delete branch, back to main, card -> Done,
                                                      # then post the done comment (with optional pipeline note)
  taskboard.py done-comment <n> [--pr P] [--note N]   # post the done comment for an already merged PR (skips if present)
"""
from __future__ import annotations
import argparse
import json
import re
import subprocess
import sys
import time

REPO = "MelihBiricik/PC_Verwaltung_Projekt"
OWNER = "MelihBiricik"
PROJECT_NUM = "8"
PROJECT_ID = "PVT_kwHOCwjgiM4BsTKp"
FIELDS = {
    "Status": ("PVTSSF_lAHOCwjgiM4BsTKpzhqh8O0",
               {"Backlog": "f75ad846", "To Do": "61e4505c", "In progress": "47fc9ee4", "Done": "98236657"}),
    "Priority": ("PVTSSF_lAHOCwjgiM4BsTKpzhqh8iA", {"P0": "79628723", "P1": "0a877460", "P2": "da944a9c"}),
    "Size": ("PVTSSF_lAHOCwjgiM4BsTKpzhqh8iE",
             {"XS": "6c6483d2", "S": "f784b110", "M": "7515a9f1", "L": "817d0097", "XL": "db339eb2"}),
}
LABELS = {"needs-design": ("d93f0b", "Needs a design decision by Claude/the user before coding"),
          "last": ("c5def5", "Pipeline picks it after the other issues of the same priority")}
DEPENDS_RE = re.compile(r"Depends on ((?:#\d+[,\s]*(?:and\s+)?)+)", re.I)
PARENT_RE = re.compile(r"Teil von #(\d+)")
NEVER_COMMIT = (".claude/settings.local.json", ".env")
CO_AUTHOR = "Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>"
PR_FOOTER = "🤖 Generated with [Claude Code](https://claude.com/claude-code)"


def run(*cmd: str, check: bool = True) -> str:
    p = subprocess.run(cmd, capture_output=True, text=True)
    if check and p.returncode != 0:
        sys.exit(f"taskboard: {' '.join(cmd[:3])} failed:\n{p.stderr.strip() or p.stdout.strip()}")
    return p.stdout.strip()


def items() -> list[dict]:
    out = run("gh", "project", "item-list", PROJECT_NUM, "--owner", OWNER, "--format", "json", "--limit", "200")
    return json.loads(out)["items"]


def item_for(n: int) -> dict:
    for i in items():
        if i.get("content", {}).get("number") == n:
            return i
    sys.exit(f"taskboard: issue #{n} is not on the board")


def set_field(item_id: str, field: str, value: str) -> None:
    fid, opts = FIELDS[field]
    if value not in opts:
        sys.exit(f"taskboard: {field} must be one of {', '.join(opts)}")
    run("gh", "project", "item-edit", "--project-id", PROJECT_ID, "--id", item_id,
        "--field-id", fid, "--single-select-option-id", opts[value])


def ensure_label(name: str) -> None:
    color, desc = LABELS.get(name, ("ededed", ""))
    run("gh", "label", "create", name, "-R", REPO, "--color", color, "--description", desc, check=False)


def issue(n: int) -> dict:
    return json.loads(run("gh", "issue", "view", str(n), "-R", REPO, "--json",
                          "number,title,body,labels,state,comments,url,author"))


def slug(text: str) -> str:
    text = text.lower().replace("ä", "ae").replace("ö", "oe").replace("ü", "ue").replace("ß", "ss")
    return re.sub(r"[^a-z0-9]+", "-", text).strip("-")[:40].strip("-")


def cmd_list(_):
    for i in sorted(items(), key=lambda i: (i.get("status", ""), i.get("priority", "P9"))):
        print(f"{i.get('status','-'):12} | {i.get('priority','-'):2} | {i.get('size','-'):2} | "
              f"#{i.get('content',{}).get('number','')} {i['title']}")


def depends_on(body: str) -> list[int]:
    """Issue numbers from 'Depends on #a, #b' lines in an issue body."""
    return [int(n) for m in DEPENDS_RE.finditer(body or "") for n in re.findall(r"#(\d+)", m.group(1))]


def open_dependencies(body: str) -> list[int]:
    return [d for d in depends_on(body)
            if run("gh", "issue", "view", str(d), "-R", REPO, "--json", "state", "--jq", ".state") == "OPEN"]


def cmd_next(_):
    prio = {"P0": 0, "P1": 1, "P2": 2}
    todo = [i for i in items() if i.get("status") == "To Do" and i.get("content", {}).get("number")
            and "needs-design" not in (i.get("labels") or [])]
    todo.sort(key=lambda i: (prio.get(i.get("priority", ""), 9), "last" in (i.get("labels") or []),
                             i["content"]["number"]))
    for i in todo:
        iss = issue(i["content"]["number"])
        if iss["state"] != "OPEN" or any(l["name"] == "needs-design" for l in iss["labels"]):
            continue
        waiting = open_dependencies(iss["body"])
        if waiting:
            print(f"taskboard: skipped #{iss['number']} (waits on {', '.join(f'#{d}' for d in waiting)})",
                  file=sys.stderr)
            continue
        if (iss.get("author") or {}).get("login") != OWNER:  # public repo: only the owner's issues are trusted
            print(f"taskboard: skipped #{iss['number']} (opened by another user, untrusted)", file=sys.stderr)
            continue
        print(json.dumps({"number": iss["number"], "title": iss["title"], "priority": i.get("priority"),
                          "size": i.get("size"), "url": iss["url"], "body": iss["body"]}, ensure_ascii=False, indent=2))
        return
    print("EMPTY: no open To Do issue without needs-design and open dependencies")


def cmd_show(a):
    iss = issue(a.n)
    print(f"#{iss['number']} {iss['title']} [{iss['state']}] labels={[l['name'] for l in iss['labels']]}\n{iss['url']}\n")
    # The repo is public: anyone can open issues and comment. Text from other users goes to agents with
    # shell access, so it is treated as untrusted and never printed (prompt-injection guard).
    autor = (iss.get("author") or {}).get("login", "")
    if autor != OWNER:
        sys.exit(f"taskboard: #{iss['number']} was opened by '{autor}', not {OWNER} - untrusted, not shown. "
                 f"Copy the request into a new issue of your own.")
    print(iss["body"])
    fremde = 0
    for c in iss["comments"]:
        if c["author"]["login"] != OWNER:
            fremde += 1
            continue
        print(f"\n--- comment by {c['author']['login']}:\n{c['body']}")
    if fremde:
        print(f"\n({fremde} comment(s) by other users skipped: untrusted)")


def cmd_create(a):
    args = ["gh", "issue", "create", "-R", REPO, "--title", a.title, "--body", a.body]
    for l in a.label or []:
        ensure_label(l)
        args += ["--label", l]
    url = run(*args)
    item_id = add_to_board(url)
    set_field(item_id, "Status", a.status)
    if a.prio:
        set_field(item_id, "Priority", a.prio)
    if a.size:
        set_field(item_id, "Size", a.size)
    print(url)


def add_to_board(url: str) -> str:
    """Add the issue to the board; if a board workflow already added it, look the item up."""
    p = subprocess.run(["gh", "project", "item-add", PROJECT_NUM, "--owner", OWNER, "--url", url, "--format", "json"],
                       capture_output=True, text=True)
    if p.returncode == 0:
        return json.loads(p.stdout)["id"]
    if "already exists" not in p.stderr:
        sys.exit(f"taskboard: gh project item-add failed:\n{p.stderr.strip()}")
    n = int(url.rstrip("/").rsplit("/", 1)[1])
    for _ in range(6):  # the board's auto-add workflow is eventually consistent
        for i in items():
            if i.get("content", {}).get("number") == n:
                return i["id"]
        time.sleep(3)
    sys.exit(f"taskboard: issue #{n} was auto-added but is not visible on the board yet; run 'fields {n}' later")


def cmd_fields(a):
    item_id = item_for(a.n)["id"]
    for field, value in (("Status", a.status), ("Priority", a.prio), ("Size", a.size)):
        if value:
            set_field(item_id, field, value)
    print(f"#{a.n} updated")


def cmd_move(a):
    set_field(item_for(a.n)["id"], "Status", a.status)
    print(f"#{a.n} -> {a.status}")


def cmd_label(a):
    if a.remove:
        run("gh", "issue", "edit", str(a.n), "-R", REPO, "--remove-label", a.label)
    else:
        ensure_label(a.label)
        run("gh", "issue", "edit", str(a.n), "-R", REPO, "--add-label", a.label)
    print(f"#{a.n} label {'-' if a.remove else '+'}{a.label}")


def cmd_comment(a):
    print(run("gh", "issue", "comment", str(a.n), "-R", REPO, "--body", a.text))


def branch_name(n: int) -> str:
    return f"feature/{n}-{slug(issue(n)['title'])}"


def cmd_branch(a):
    name = branch_name(a.n)
    if run("git", "branch", "--show-current") == name:
        print(name)
        return
    if run("git", "status", "--porcelain"):
        sys.exit("taskboard: working tree not clean — commit or stash before starting a task")
    run("git", "checkout", "main")
    run("git", "pull", "--ff-only")
    if run("git", "branch", "--list", name):
        run("git", "checkout", name)
    else:
        run("git", "checkout", "-b", name)
    print(name)


def cmd_pr(a):
    name = branch_name(a.n)
    if run("git", "branch", "--show-current") != name:
        sys.exit(f"taskboard: not on {name} — run 'branch {a.n}' first")
    run("git", "add", "-A")
    staged = run("git", "diff", "--cached", "--name-only").splitlines()
    bad = [f for f in staged if f.endswith(NEVER_COMMIT) or "/bin/" in f or "/obj/" in f]
    if bad:
        run("git", "reset", "-q", *bad)
        print(f"taskboard: unstaged forbidden files: {bad}", file=sys.stderr)
    if run("git", "diff", "--cached", "--name-only"):
        run("git", "commit", "-q", "-m", f"{a.subject}\n\nRefs #{a.n}\n\n{CO_AUTHOR}")
    run("git", "push", "-q", "-u", "origin", name)
    existing = run("gh", "pr", "list", "-R", REPO, "--head", name, "--json", "url", "--jq", ".[0].url")
    if existing:
        print(existing)
        return
    body = f"{a.body or a.subject}\n\nCloses #{a.n}\n\n{PR_FOOTER}"
    print(run("gh", "pr", "create", "-R", REPO, "--head", name, "--base", "main", "--title", a.subject, "--body", body))


DONE_MARKER = "✅ **Erledigt**"


def merged_pr_for(n: int) -> str:
    """Number of the merged PR that closed issue #n, or '' if none."""
    out = run("gh", "pr", "list", "-R", REPO, "--state", "merged", "--search", f"{n} in:body", "--limit", "50",
              "--json", "number,closingIssuesReferences")
    for pr in json.loads(out):
        if any(i["number"] == n for i in pr["closingIssuesReferences"]):
            return str(pr["number"])
    return ""


def done_comment_text(n: int, pr: str, note: str | None) -> str:
    d = json.loads(run("gh", "pr", "view", pr, "-R", REPO, "--json",
                       "title,url,body,mergeCommit,mergedAt,files,additions,deletions"))
    body = d["body"] or ""
    body = body.replace(PR_FOOTER, "")
    body = re.sub(rf"(?im)^\s*(closes|refs) #{n}\s*$", "", body).strip()
    files = "\n".join(f"- `{f['path']}` (+{f['additions']}/-{f['deletions']})" for f in d["files"])
    sha = (d.get("mergeCommit") or {}).get("oid", "")[:7]
    parts = [f"{DONE_MARKER} in {d['url']} — {d['title']}",
             f"Merge-Commit `{sha}` am {d['mergedAt'][:10]}, +{d['additions']}/-{d['deletions']} Zeilen."]
    if body:
        parts.append("### Was wurde gemacht\n" + body)
    parts.append(f"### Geänderte Dateien ({len(d['files'])})\n" + files)
    if note:
        parts.append("### Pipeline\n" + note)
    return "\n\n".join(parts)


def post_done_comment(n: int, pr: str, note: str | None) -> None:
    existing = run("gh", "issue", "view", str(n), "-R", REPO, "--json", "comments", "--jq", ".comments[].body")
    if DONE_MARKER in existing:
        print(f"#{n}: done comment already present, skipped")
        return
    run("gh", "issue", "comment", str(n), "-R", REPO, "--body", done_comment_text(n, pr, note))
    print(f"#{n}: done comment posted (PR #{pr})")


def cmd_done_comment(a):
    pr = a.pr or merged_pr_for(a.n)
    if not pr:
        sys.exit(f"taskboard: no merged PR closes #{a.n}")
    post_done_comment(a.n, pr, a.note)


def cmd_merge(a):
    name = branch_name(a.n)
    pr = run("gh", "pr", "list", "-R", REPO, "--head", name, "--json", "number", "--jq", ".[0].number")
    if not pr:
        sys.exit(f"taskboard: no open PR for {name}")
    title = run("gh", "pr", "view", pr, "-R", REPO, "--json", "title", "--jq", ".title")
    title = re.sub(r"^(WIP:\s*)+", "", title)  # a PR that recovered from the Fail path keeps a clean title
    run("gh", "pr", "edit", pr, "-R", REPO, "--title", title)
    run("gh", "pr", "merge", pr, "-R", REPO, "--squash", "--delete-branch", "--subject", f"{title} (#{pr})")
    run("git", "checkout", "main")
    run("git", "pull", "--ff-only")
    run("git", "branch", "-D", name, check=False)
    run("git", "fetch", "--prune", check=False)  # drop stale origin/<branch> refs deleted by the merge
    set_field(item_for(a.n)["id"], "Status", "Done")
    print(f"PR #{pr} merged, #{a.n} -> Done")
    post_done_comment(a.n, pr, a.note)
    close_finished_parent(a.n)


def close_finished_parent(n: int) -> None:
    """Close the idea card named in 'Teil von #p' once no other open issue is part of it."""
    m = PARENT_RE.search(issue(n)["body"] or "")
    if not m:
        return
    parent = int(m.group(1))
    still_open = json.loads(run("gh", "issue", "list", "-R", REPO, "--state", "open", "--limit", "300",
                                "--json", "number,body"))
    rest = [i["number"] for i in still_open
            if i["number"] not in (n, parent) and f"Teil von #{parent}" in (i["body"] or "")]
    if rest:
        return
    run("gh", "issue", "close", str(parent), "-R", REPO, "--reason", "completed",
        "--comment", f"Alle Teil-Issues sind erledigt (zuletzt #{n}).")
    try:
        set_field(item_for(parent)["id"], "Status", "Done")
    except SystemExit:
        pass  # idea card not on the board
    print(f"#{parent} closed (all its issues are done)")


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    s = p.add_subparsers(dest="cmd", required=True)
    s.add_parser("list").set_defaults(f=cmd_list)
    s.add_parser("next").set_defaults(f=cmd_next)
    x = s.add_parser("show"); x.add_argument("n", type=int); x.set_defaults(f=cmd_show)
    x = s.add_parser("create")
    x.add_argument("--title", required=True); x.add_argument("--body", required=True)
    x.add_argument("--prio"); x.add_argument("--size"); x.add_argument("--status", default="To Do")
    x.add_argument("--label", action="append"); x.set_defaults(f=cmd_create)
    x = s.add_parser("move"); x.add_argument("n", type=int); x.add_argument("status"); x.set_defaults(f=cmd_move)
    x = s.add_parser("fields"); x.add_argument("n", type=int)
    x.add_argument("--status"); x.add_argument("--prio"); x.add_argument("--size"); x.set_defaults(f=cmd_fields)
    x = s.add_parser("label"); x.add_argument("n", type=int); x.add_argument("label")
    x.add_argument("--remove", action="store_true"); x.set_defaults(f=cmd_label)
    x = s.add_parser("comment"); x.add_argument("n", type=int); x.add_argument("text"); x.set_defaults(f=cmd_comment)
    x = s.add_parser("branch"); x.add_argument("n", type=int); x.set_defaults(f=cmd_branch)
    x = s.add_parser("pr"); x.add_argument("n", type=int); x.add_argument("subject")
    x.add_argument("--body"); x.set_defaults(f=cmd_pr)
    x = s.add_parser("merge"); x.add_argument("n", type=int); x.add_argument("--note"); x.set_defaults(f=cmd_merge)
    x = s.add_parser("done-comment"); x.add_argument("n", type=int); x.add_argument("--pr")
    x.add_argument("--note"); x.set_defaults(f=cmd_done_comment)
    a = p.parse_args()
    a.f(a)


if __name__ == "__main__":
    main()
