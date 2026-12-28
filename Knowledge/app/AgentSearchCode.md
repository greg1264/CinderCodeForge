# Agent: how to call search_code
tags: search_code, search, regex, slow search, timeout, 30 s, find_files, index, agent tools
about: Plain words search fast through the file index; regex=true only for real patterns. A search that stopped at 30 s is NOT a full answer.
status: lesson (EditorSimpleMaterial agent run, 2026-12-21: a regex=true search for a plain word stopped after 30 s)
---
**Rule:** search for a plain name or word with `regex` left off. The file index then opens only the files that hold it
(the step line shows `[index: 2 of 74,754 files read]`).

- Use `regex=true` only for a real pattern (`\s*`, `\w+`, `(a|b)`, `[...]`). The app also narrows a regex by the words it must contain,
  but a pattern like `a|b` at the top level, or one with no word of 3+ letters, still reads every file.
- Narrow with `folder` (`engine`, `game`, `assets`, `engine-cmake`) and `file_pattern` (`*.h`) when you know where it is.
- If a search says `stopped after 30 s`, its list is NOT complete. Never claim "nothing else uses X" or "no other pane is named X"
  from it: search again with a plain word, a smaller folder or a file pattern, or say you couldn't check everything.
- To check a name is free (a pane name, a class name, a GUID), search the exact text plainly, e.g. `"Material"` with file_pattern `*.cpp`.
