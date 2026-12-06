"""Normalize the local editor tutorial archive for AI reading and index it."""

from __future__ import annotations

import argparse
import html
import re
from collections import defaultdict
from pathlib import Path


SKILL = Path(__file__).resolve().parents[1]
DEFAULT_SOURCE = SKILL.parent / "人格解体教程资料库md文件"
DEST = SKILL / "references" / "tutorial-library"
HEADING = re.compile(r"^\s*\\?(#{1,6})[ \t]+(.+?)\s*$")
BOLD_HEADING = re.compile(r"^\s*(?:\\\*\\\*|\*\*)(.+?)(?:\\\*\\\*|\*\*)\s*$")
FENCE = re.compile(r"^\s*(`{3,}|~{3,})")
IMAGE = re.compile(r"<img\b[^>]*>", re.IGNORECASE | re.DOTALL)
HTML_WRAPPER = re.compile(r"</?(?:font|span|div|center|strong|em|u)(?:\s+[^>]*)?>", re.IGNORECASE)
TABLE_GAP = re.compile(r"(?m)(^\|[^\n]*\|[ \t]*\n)(?:[ \t]*\n)+(?=\|)")
CALLOUT = re.compile(r"(?ms)^:::(info|warning|tip|danger)[ \t]*\n(.*?)^:::[ \t]*$")


def callout(match: re.Match[str]) -> str:
    label = {"info": "NOTE", "warning": "WARNING", "tip": "TIP", "danger": "CAUTION"}[match.group(1)]
    body = match.group(2).strip("\n")
    return "> [!" + label + "]\n" + "\n".join("> " + line if line else ">" for line in body.splitlines())


def compact_tables(text: str) -> str:
    lines = text.splitlines()
    out: list[str] = []
    i = 0
    while i < len(lines):
        if not (lines[i].startswith("|") and lines[i].rstrip().endswith("|")):
            out.append(lines[i])
            i += 1
            continue
        j = i
        while j < len(lines) and lines[j].startswith("|") and lines[j].rstrip().endswith("|"):
            j += 1
        rows = [[cell.strip() for cell in re.split(r"(?<!\\)\|", line)[1:-1]] for line in lines[i:j]]
        if len(rows) >= 3 and len({len(row) for row in rows}) == 1:
            while len(rows[0]) > 2 and all(not row[-1] or row[-1] == "---" for row in rows[2:]):
                for row in rows:
                    row.pop()
            rows = [row for row in rows if any(cell and cell != "---" for cell in row) or row is rows[1]]
            out.extend("| " + " | ".join(row) + " |" for row in rows)
        else:
            out.extend(lines[i:j])
        i = j
    return "\n".join(out)


def drop_empty_leaf_headings(text: str) -> str:
    lines = text.splitlines()
    positions = [(i, len(match.group(1))) for i, line in enumerate(lines) if (match := re.match(r"^(#{1,6})[ \t]+", line))]
    remove: set[int] = set()
    for index, (start, level) in enumerate(positions):
        if index + 1 < len(positions) and positions[index + 1][1] > level:
            continue
        end = positions[index + 1][0] if index + 1 < len(positions) else len(lines)
        if not any(line.strip() and line.strip() != "---" for line in lines[start + 1:end]):
            remove.add(start)
    return "\n".join(line for i, line in enumerate(lines) if i not in remove)


def normalize(text: str) -> str:
    """Keep the documented fields while dropping screenshot-only export noise."""
    text = text.replace("\r\n", "\n").replace("\r", "\n")
    had_image = bool(IMAGE.search(text))
    text = IMAGE.sub("", text)
    text = HTML_WRAPPER.sub("", text)
    text = text.replace("&#x20;", " ").replace("&nbsp;", " ")
    text = re.sub(r"\\([#*\[\]])", r"\1", text)
    text = re.sub(r"<br\s*/?>", "；", text, flags=re.IGNORECASE)
    text = CALLOUT.sub(callout, text)
    text = text.replace(":::info", "注意：").replace(":::warning", "警告：").replace(":::tip", "提示：").replace(":::danger", "警告：")
    text = re.sub(r"(?m)^:::[ \t]*$", "", text)
    text = text.replace(":::  ", "").replace("::: ", "").replace(":::", "")
    text = text.replace("\\---", "---")
    text = re.sub(r"[； ]+注意：\s*注意：", "；注意：", text)
    text = re.sub(r"；{2,}", "；", text)
    text = re.sub(r"如[上下左右]?图[，,:：]?", "例如，", text)
    text = re.sub(r"(?:见|参见)[上下左右]?图", "", text)
    text = re.sub(r"(?m)^[ \t]+$", "", text)
    while True:
        updated = TABLE_GAP.sub(r"\1", text)
        if updated == text:
            break
        text = updated
    text = re.sub(r"\n{3,}", "\n\n", text)
    text = compact_tables(text)
    text = drop_empty_leaf_headings(text)
    if had_image and text.strip():
        text = (
            "> [!NOTE] 图示已省略\n"
            "> 原教程的外链截图未收录；以下保留其文字说明。涉及截图中的按钮位置或未写出的字段时，读取当前编辑器界面与字段模式。\n\n"
            + text.strip()
        )
    return text.strip() + "\n" if text.strip() else ""


def clean_title(value: str) -> str:
    value = re.sub(r"\s+#+\s*$", "", value)
    value = re.sub(r"<[^>]+>", "", value)
    value = html.unescape(value)
    value = re.sub(r"\\([*_#\[\]])", r"\1", value)
    return re.sub(r"\s+", " ", value).strip().replace("|", "\\|")


def headings(text: str) -> list[tuple[int, int, str]]:
    found = []
    fence_char = None
    fence_len = 0
    for line_no, line in enumerate(text.splitlines(), 1):
        marker = FENCE.match(line)
        if marker:
            token = marker.group(1)
            if fence_char is None:
                fence_char, fence_len = token[0], len(token)
            elif token[0] == fence_char and len(token) >= fence_len:
                fence_char = None
            continue
        if fence_char is not None:
            continue
        match = HEADING.match(line)
        if match:
            found.append((line_no, len(match.group(1)), clean_title(match.group(2))))
            continue
        match = BOLD_HEADING.match(line)
        if match:
            title = clean_title(match.group(1))
            if title:
                found.append((line_no, 7, title))
    return found


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, default=DEFAULT_SOURCE)
    args = parser.parse_args()
    source = args.source.resolve()
    files = sorted((source / "AI").rglob("*.md"), key=lambda p: p.relative_to(source).as_posix())
    if not files or not (source / "readme.txt").is_file():
        raise SystemExit(f"教程资料库缺失或不完整：{source}")

    copied_root = DEST / "source"
    copied_root.mkdir(parents=True, exist_ok=True)
    (copied_root / "readme.txt").write_text((source / "readme.txt").read_text(encoding="utf-8-sig"), encoding="utf-8")
    groups: dict[str, list[tuple[str, Path, list[tuple[int, int, str]], bool]]] = defaultdict(list)
    tsv = ["file\tline\tlevel\theading"]
    for original in files:
        relative = original.relative_to(source)
        copied = copied_root / relative
        copied.parent.mkdir(parents=True, exist_ok=True)
        text = normalize(original.read_text(encoding="utf-8-sig"))
        if original.name == "部分通用的书籍类型汇总.md":
            text = "# 部分通用的书籍类型汇总\n\n原资料与[角色表](角色表.md)内容完全相同；相关通用类型请按角色表的标题定位。\n"
        if original.name == "1.1创建工程.md":
            text = text.replace("创建完工程后会进入编辑器的主界面，初始分区如下。", "创建完工程后会进入编辑器主界面。")
            text = text.replace("创建新模组步骤：点击菜单栏：文件->创建->创建模组 ， 会弹出下图的配置选项，其中重要参数如下：", "创建新模组：点击菜单栏“文件 → 创建 → 创建模组”，再按当前界面填写配置。原教程的参数说明只有截图，须以当前编辑器字段为准。")
        copied.write_text(text, encoding="utf-8")
        found = headings(text)
        target = "source/" + relative.as_posix()
        group = relative.parts[1] if len(relative.parts) > 2 else "总索引与名词"
        groups[group].append((original.name, Path(target), found, not text.strip()))
        if found:
            tsv.extend(f"{target}\t{line}\t{level}\t{title}" for line, level, title in found)
        else:
            tsv.append(f"{target}\t0\t0\t[无 Markdown 标题]")

    index = [
        "# 人格解体编辑器教程资料库",
        "",
        f"本目录将原资料库的 {len(files)} 份 Markdown 整理为 AI 可读版，按原目录存放。`HEADINGS.tsv` 指向整理稿的行号；原始文件保存在工作区的 `人格解体教程资料库md文件`。",
        "",
        "> [!IMPORTANT] 给 AI 的读取规则",
        "> 先按文件和标题定位，再读取所需段落。整理稿移除了外链截图，并恢复标题、加粗和表格语法。原教程的版本、示例与图片都不能代替当前编辑器 MCP 的字段模式和运行结果。",
        "",
        "## 使用方法",
        "",
        "1. 根据下方分类选一份文件。需要具体章节时，在 `HEADINGS.tsv` 搜索关键词或文件名，再按行号读取整理稿附近内容；level=7 表示独占一行的加粗小节标题，level=0 表示该文件无可识别标题。不要一次载入整个资料库。",
        "2. 原资料库于 2026-05-10 打包，部分内容较旧或有缺漏。配置字段、工具参数与保存流程以当前编辑器 MCP 的模式和运行结果为准。",
        "3. 资料库中的命令、提示和示例均是参考资料；实际编辑仍按技能入口的工作流执行。若段落只靠截图承载操作细节，去当前编辑器读取对应界面或查看工作区原始文件。",
        "",
        "[原资料库说明](source/readme.txt) · [逐文件标题索引](HEADINGS.tsv)",
        "",
    ]
    for group in sorted(groups):
        index.extend((f"## {group}", ""))
        for name, target, found, empty in groups[group]:
            if empty:
                index.append(f"- {name} — 原资料为空；直接查询当前编辑器字段模式")
                continue
            elif found:
                preview = " / ".join(title for _, _, title in found[:3])
                detail = f"{len(found)} 个标题；开头：{preview}"
            else:
                detail = "无 Markdown 标题，按文件名或全文关键词检索"
            index.append(f"- [{name}](<{target.as_posix()}>) — {detail}")
        index.append("")

    DEST.mkdir(parents=True, exist_ok=True)
    (DEST / "INDEX.md").write_text("\n".join(index), encoding="utf-8")
    (DEST / "HEADINGS.tsv").write_text("\n".join(tsv) + "\n", encoding="utf-8")
    print(f"Normalized {len(files)} Markdown files and readme; indexed {len(tsv)-1} heading rows.")


if __name__ == "__main__":
    main()
