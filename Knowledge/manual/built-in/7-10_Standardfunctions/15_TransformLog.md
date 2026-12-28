# 7.10 Standard functions: Transform, Log
tags: standard, functions, built-in, svfire, manual, cryengine
about: Transform, Log: Node and pins, Multiply, Create, Expand, TransformVector3, Node and pins, **Comment** ['m', 'In: Message, Stream']
status: reference (svfire manual v48)
---
### Transform

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Create** ['m', 'In: Position, Rotation, Scale'] ['m', 'Out: Result'] | Create transform. |
| **Expand** ['m', 'In: Value'] ['m', 'Out: Translation, Rotation, Scale'] | Expand transform. |
| **TransformVector3** ['m', 'In: Transform, Vector'] ['m', 'Out: Result'] | Transform vector. |


### Log

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Comment** ['m', 'In: Message, Stream'] | Send comment to log. |
| **Warning** ['m', 'In: Message, Stream'] | Send warning to log. |
| **Error** ['m', 'In: Message, Stream'] | Send error to log. |
