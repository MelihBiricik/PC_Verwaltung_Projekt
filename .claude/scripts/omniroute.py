#!/usr/bin/env python3
"""Send a coding task to OmniRoute free models and print the answer.

Usage:
  .claude/scripts/omniroute.py "<task>" [file ...]
  .claude/scripts/omniroute.py --apply "<task>" [file ...]   # write the returned files (PCVerwaltung/, PCVerwaltung.Tests/)
  .claude/scripts/omniroute.py --apply --out <path> "<task>" [file ...]
        # one target file: also accepts an answer without the '=== FILE:' header (single code block)
  .claude/scripts/omniroute.py --region <path>:<start>-<end> "<task>" [context ...]
        # large files: send only lines start-end, the model returns their replacement, the script splices it in
  Context files may be excerpts too: <path>:<start>-<end>.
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
    "You have NO tools and cannot read files: everything you need is in this message, so answer with code "
    "right away. "
)
FORMAT_FILES = (
    "Reply ONLY with complete file contents. For each file output a line "
    "'=== FILE: <relative path> ===' followed by the full file in a fenced code block. "
    "No explanations unless explicitly asked."
)
FORMAT_REGION = (
    "You get an EXCERPT (a line range) of a larger file. Reply with the new SOURCE CODE for exactly that "
    "line range as plain C#/XAML text in ONE fenced code block — not JSON, not a diff, not a tool call, "
    "no '=== FILE:' header, no explanations. Keep the original indentation and every line of the excerpt "
    "that the task does not change. Never use '...' placeholders. Example: excerpt\n"
    "```\n    public int A() => 1;\n}\n```\ntask 'add B()' -> reply\n"
    "```csharp\n    public int A() => 1;\n    public int B() => 2;\n}\n```"
)
WRITE_ROOTS = ("PCVerwaltung", "PCVerwaltung.Tests")
SPEC_RE = re.compile(r"^(.+?):(\d+)-(\d+)$")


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

    apply, out, region = False, None, None
    while args and args[0] in ("--apply", "--out", "--region"):
        flag = args.pop(0)
        if flag == "--apply":
            apply = True
        elif not args:
            die(f"{flag} needs a value")
        elif flag == "--out":
            out = args.pop(0)
        else:
            region = read_spec(args.pop(0))
            if not region[1]:
                die("--region needs <path>:<start>-<end>")
            if not writable(region[0]):
                die(f"--region: {region[0]} is outside {', '.join(r + '/' for r in WRITE_ROOTS)}")
    if not args:
        die("missing task")
    task, files = args[0], args[1:]
    parts = [task]
    if region:
        path, rng, text = region
        parts.append(f"\n=== EXCERPT TO REPLACE: {path} lines {rng[0]}-{rng[1]} ===\n```\n{text}\n```")
    context = [read_spec(f) for f in files]
    for path, rng, text in context:
        label = f"{path} lines {rng[0]}-{rng[1]} (context only)" if rng else path
        parts.append(f"\n=== FILE: {label} ===\n```\n{text}\n```")
    system = SYSTEM + (FORMAT_REGION if region else FORMAT_FILES)
    messages = [
        {"role": "system", "content": system},
        {"role": "user", "content": "\n".join(parts)},
    ]
    size = len(system) + len(messages[1]["content"])
    limit = int(os.environ.get("OMNIROUTE_MAX_PROMPT_CHARS", "6000"))  # cfp/ models reject larger prompts
    if size > limit:
        sizes = ", ".join(f"{p}={len(t)}" for p, _, t in ([region] if region else []) + context)
        die(f"prompt is {size} chars, limit {limit}. Split the task: one output file per call, "
            f"fewer/smaller example files, or --region / <path>:<start>-<end> excerpts "
            f"(sizes: task={len(task)}, {sizes})")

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
            if region:
                body = region_body(content)
            elif apply:
                plan = files_to_write(content, out)
        except (RouteError, KeyError, IndexError, TypeError) as e:
            print(f"omniroute: {model} failed ({e}), trying next…", file=sys.stderr)
            continue
        print(f"omniroute: answered by {model}", file=sys.stderr)
        if region:
            splice_region(region, body)
        elif apply:
            for path, text in plan:
                write_file(path, text)
        else:
            print(content)
        return
    die("all models failed: " + ", ".join(MODELS))


FILE_RE = re.compile(r"^=== FILE: (.+?) ===\s*\n```[\w.+-]*\n(.*?)\n```", re.S | re.M)
BLOCK_RE = re.compile(r"^```[\w.+-]*\n(.*?)\n```", re.S | re.M)
PLACEHOLDER_RE = re.compile(r"^\s*(//|<!--)?\s*\.\.\.\s*(-->)?\s*$", re.M)


def read_spec(spec: str) -> tuple[str, tuple[int, int] | None, str]:
    """'path' -> whole file; 'path:start-end' -> those lines (1-based, inclusive)."""
    m = SPEC_RE.match(spec)
    path, rng = (m.group(1), (int(m.group(2)), int(m.group(3)))) if m and not os.path.exists(spec) else (spec, None)
    try:
        with open(path, encoding="utf-8-sig") as fh:
            lines = fh.read().split("\n")
    except OSError as e:
        die(f"cannot read {path}: {e}")
    if rng:
        if not 1 <= rng[0] <= rng[1] <= len(lines):
            die(f"{spec}: range outside 1-{len(lines)}")
        return path, rng, "\n".join(lines[rng[0] - 1:rng[1]])
    return path, None, "\n".join(lines)


def writable(path: str) -> str | None:
    real = os.path.realpath(path)
    for root in WRITE_ROOTS:
        if real.startswith(os.path.realpath(root) + os.sep):
            return real
    return None


def write_file(path: str, body: str) -> None:
    real = writable(path)
    if not real:
        print(f"omniroute: skipped {path} (outside {', '.join(r + '/' for r in WRITE_ROOTS)})", file=sys.stderr)
        return
    os.makedirs(os.path.dirname(real), exist_ok=True)
    with open(real, "w", encoding="utf-8") as fh:
        fh.write(body.rstrip("\n") + "\n")
    print(f"omniroute: wrote {path} ({body.count(chr(10)) + 1} lines)", file=sys.stderr)


def single_block(content: str) -> str | None:
    """The one code block of a header-less answer (the largest if the model added small extras)."""
    blocks = BLOCK_RE.findall(content)
    return max(blocks, key=len) if blocks else None


def unwrap_json(body: str | None) -> str | None:
    """Some models wrap the code in a JSON 'edit' object; take its text, or fail if it is JSON without one."""
    if body is None or not body.lstrip().startswith("{"):
        return body
    try:
        data = json.loads(body)
    except ValueError:
        return body  # e.g. a C# block that starts with '{'
    stack = [data]
    while stack:
        item = stack.pop()
        if isinstance(item, dict):
            for key in ("new_text", "replacement", "code", "text", "content"):
                if isinstance(item.get(key), str):
                    return item[key]
            stack.extend(item.values())
    raise RouteError("answer is JSON, not code")


def files_to_write(content: str, out: str | None) -> list[tuple[str, str]]:
    """(path, body) pairs from '=== FILE: path ===' blocks; with --out also a header-less single block."""
    blocks = [(p.strip().strip("`"), b) for p, b in FILE_RE.findall(content)]
    if out:
        mine = [b for p, b in blocks if os.path.realpath(p) == os.path.realpath(out)]
        body = mine[0] if mine else (blocks[0][1] if len(blocks) == 1 else unwrap_json(single_block(content)))
        if body is None:
            raise RouteError("no code block in the answer")
        result = [(out, body)]
    elif not blocks:
        raise RouteError("no '=== FILE: <path> ===' + code block in the answer (use --out <path>)")
    else:
        result = blocks
    for path, body in result:
        if writable(path) and PLACEHOLDER_RE.search(body):
            raise RouteError(f"{path} contains '...' placeholder lines")
    return result


def region_body(content: str) -> str:
    body = unwrap_json(single_block(content))
    if body is None:
        raise RouteError("no code block in the answer")
    if PLACEHOLDER_RE.search(body):
        raise RouteError("'...' placeholder lines in the answer")
    return body


def splice_region(region: tuple[str, tuple[int, int], str], body: str) -> None:
    """Replace lines start-end of the file with the model's code."""
    path, (start, end), _ = region
    with open(path, encoding="utf-8-sig") as fh:
        lines = fh.read().split("\n")
    lines[start - 1:end] = body.rstrip("\n").split("\n")
    with open(path, "w", encoding="utf-8") as fh:
        fh.write("\n".join(lines))
    print(f"omniroute: replaced {path} lines {start}-{end} with {body.count(chr(10)) + 1} lines", file=sys.stderr)


if __name__ == "__main__":
    main()
