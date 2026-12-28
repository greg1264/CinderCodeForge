# CinderCode Forge - Knowledge base

Small files the agent reads before it writes code. Separate from the Code Library (whole tested examples).

## One file = one topic

- Keep a file under about 3000 characters. Two topics = two files.
- Folders are the topics. `_folder.txt` in a folder is one line that says what is in it.
- The agent sees the index first (folders, then one line per file) and opens only the file it needs.
- `synonyms.txt`: words for the same thing, so "lift" also finds "elevator".
- `index.md` files are only for reading by hand. AI > Knowledge > Rebuild the index.md files writes them again.

## A file

```
# Title
tags: word, two words, class name
about: one line: what this file tells you (this is its line in the index)
status: where it comes from
---
the text, with short code and a "What goes wrong" list
```

## What the agent can ask

- `knowledge("moving platform")` - searches: the best file whole, the other matches as index lines
- `knowledge("index")`, `knowledge("index cryengine/physics")` - the index
- `knowledge("cryengine/physics/LineOfSight")` - that one file

Changes are picked up while the app runs.
