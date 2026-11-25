#!/usr/bin/env python3
"""Send a coding task to OmniRoute free models and print the answer.

Usage:
  .claude/scripts/omniroute.py "<task>" [file ...]
  .claude/scripts/omniroute.py --apply "<task>" [file ...]   # write the returned files (only under PCVerwaltung/)
  .claude/scripts/omniroute.py --models          # list models available on OmniRoute

Env (set in .claude/settings.json / settings.local.json):
  OMNIROUTE_BASE_URL  default http://localhost:20128/v1
  OMNIROUTE_API_KEY   required (keep it in settings.local.json, never commit)
  OMNIROUTE_MODEL     comma-separated model IDs, tried in order (fallback chain)
"""
from __future__ import annotations
import json
import os
import re
import sys
import urllib.error
import urllib.request

BASE = os.environ.get("OMNIROUTE_BASE_URL", "http://localhost:20128/v1").rstrip("/")
KEY = os.environ.get("OMNIROUTE_API_KEY", "")
MODELS = [m.strip() for m in os.environ.get("OMNIROUTE_MODEL", "").split(",") if m.strip()]

SYSTEM = (
    "You are an expert C# / .NET 8 / Avalonia 11 developer working on 'PCVerwaltung', "
    "a German-language desktop app (Material.Avalonia). Domain names are German "
    "(Hersteller, Modell, Formfaktor, Kunde, Rechnung). "
    "ALL NEW CODE MUST BE GERMAN: class, property, method, variable, event, parameter and x:Name "
    "identifiers, comments and UI texts — e.g. BeimSpeichernKlicken, FelderZuruecksetzen, Gespeichert, "
    "txtHersteller, cmbSockel, 'Bitte Modell angeben.'. Use ae/oe/ue/ss instead of umlauts in identifiers "
    "(umlauts are fine in UI strings). Do not rename existing English members unless the task says so. "
    "Avalonia only: no WPF types (System.Windows.*, MessageBox) — use Dialogs.ShowMessage. "
    "OOP/clean code: model constructors validate all required values and throw ArgumentException "
    "with a German message; properties, no public fields, setters only when needed; no UI code in models; "
    "short methods, no copied code; override ToString(); no new base classes or interfaces unless asked. "
    "Follow the style of the files you are given. "
    "Reply ONLY with complete file contents. For each file output a line "
    "'=== FILE: <relative path> ===' followed by the full file in a fenced code block. "
    "No explanations unless explicitly asked."
)


class RouteError(Exception):
    pass


def die(msg: str) -> None:
    print(f"omniroute: {msg}", file=sys.stderr)
    sys.exit(1)


def request(path: str, body: dict | None = None) -> dict:
    req = urllib.request.Request(
        BASE + path,
        data=json.dumps(body).encode() if body is not None else None,
        headers={"Authorization": f"Bearer {KEY}", "Content-Type": "application/json"},
        method="POST" if body is not None else "GET",
    )
    try:
        with urllib.request.urlopen(req, timeout=300) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        raise RouteError(f"HTTP {e.code}: {e.read().decode(errors='replace')[:300]}")
    except urllib.error.URLError as e:
        raise RouteError(f"cannot reach {BASE} ({e.reason}). Is OmniRoute running?")
    except TimeoutError:
        raise RouteError("timed out")


def main() -> None:
    args = sys.argv[1:]
    if not args or args[0] in ("-h", "--help"):
        print(__doc__)
        return
    if not KEY:
        die("OMNIROUTE_API_KEY is not set (put it in .claude/settings.local.json under env).")
    if args[0] == "--models":
        try:
            for m in request("/models").get("data", []):
                print(m.get("id"))
        except RouteError as e:
            die(str(e))
        return
    if not MODELS:
        die("OMNIROUTE_MODEL is not set. Run with --models to see options.")

    apply = args[0] == "--apply"
    if apply:
        args = args[1:]
    task, files = args[0], args[1:]
    parts = [task]
    for f in files:
        try:
            with open(f, encoding="utf-8-sig") as fh:
                parts.append(f"\n=== FILE: {f} ===\n```\n{fh.read()}\n```")
        except OSError as e:
            die(f"cannot read {f}: {e}")
    messages = [
        {"role": "system", "content": SYSTEM},
        {"role": "user", "content": "\n".join(parts)},
    ]
    size = len(SYSTEM) + len(messages[1]["content"])
    limit = int(os.environ.get("OMNIROUTE_MAX_PROMPT_CHARS", "6000"))  # cfp/ models reject larger prompts
    if size > limit:
        sizes = ", ".join(f"{f}={os.path.getsize(f)}" for f in files)
        die(f"prompt is {size} chars, limit {limit}. Split the task: one output file per call, "
            f"fewer/smaller example files (sizes: task={len(task)}, {sizes})")

    for model in MODELS:
        try:
            # max_tokens: some providers (Cloudflare) default to a tiny limit and truncate whole files
            resp = request("/chat/completions", {"model": model, "temperature": 0.2, "max_tokens": 8192,
                                                 "messages": messages})
            choice = resp["choices"][0]
            content = choice["message"]["content"]
            if isinstance(content, list):  # content parts instead of a plain string
                content = "".join(p.get("text", "") if isinstance(p, dict) else str(p) for p in content)
            if not content or not content.strip() or "[object Object]" in content:
                raise RouteError("empty or malformed answer")
            if choice.get("finish_reason") == "length":
                raise RouteError("answer truncated (finish_reason=length)")
            if content.count("```") % 2:
                raise RouteError("answer truncated (unclosed code block)")
        except (RouteError, KeyError, IndexError, TypeError) as e:
            print(f"omniroute: {model} failed ({e}), trying next…", file=sys.stderr)
            continue
        print(f"omniroute: answered by {model}", file=sys.stderr)
        if apply:
            apply_files(content)
        else:
            print(content)
        return
    die("all models failed: " + ", ".join(MODELS))


FILE_RE = re.compile(r"^=== FILE: (.+?) ===\s*\n```[\w.+-]*\n(.*?)\n```", re.S | re.M)


def apply_files(content: str) -> None:
    """Write each '=== FILE: path ===' block; refuse paths outside PCVerwaltung/."""
    root = os.path.realpath("PCVerwaltung")
    blocks = FILE_RE.findall(content)
    if not blocks:
        print(content)
        die("--apply: no '=== FILE: <path> ===' + code block found in the answer (printed above)")
    for path, body in blocks:
        path = path.strip().strip("`")
        real = os.path.realpath(path)
        if not real.startswith(root + os.sep):
            print(f"omniroute: skipped {path} (outside PCVerwaltung/)", file=sys.stderr)
            continue
        if re.search(r"^\s*(//|<!--)?\s*\.\.\.\s*(-->)?\s*$", body, re.M):
            die(f"--apply: {path} contains '...' placeholder lines — treat as failed")
        os.makedirs(os.path.dirname(real), exist_ok=True)
        with open(real, "w", encoding="utf-8") as fh:
            fh.write(body.rstrip("\n") + "\n")
        print(f"omniroute: wrote {path} ({body.count(chr(10)) + 1} lines)", file=sys.stderr)


if __name__ == "__main__":
    main()
