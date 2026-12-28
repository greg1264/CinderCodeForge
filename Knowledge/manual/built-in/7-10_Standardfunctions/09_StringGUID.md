# 7.10 Standard functions: String, GUID
tags: standard, functions, built-in, svfire, manual, cryengine
about: String, GUID: Node and pins, Append, Tokenize, Equal, NotEqual, Node and pins, Equal
status: reference (svfire manual v48)
---
### String

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Append** ['m', 'In: A, B'] ['m', 'Out: String'] | Combine A and B. |
| **Tokenize** ['m', 'In: Input, Delimeter'] | Tokenizes a string based on delimeter into the provided array. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are equal. |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are not equal. |


### GUID

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are equal. |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are not equal. |
| **CreateEmpty** ['m', 'Out: GUID'] | Creates an empty GUID. |
| **IsEmpty** ['m', 'In: Value'] ['m', 'Out: Result'] | Whether the GUID is empty. |
| **FromString** ['m', 'In: Value'] ['m', 'Out: Result'] | Create GUID from a string. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to String. |
