# 7.10 Standard functions: Double
tags: standard, functions, built-in, svfire, manual, cryengine
about: Double: Node and pins, Add, Subtract, Multiply, Divide, Clamp, Modulus
status: reference (svfire manual v48)
---
### Double

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Clamp** ['m', 'In: Value, Min, Max'] ['m', 'Out: Result'] | Clamp the value between min and max. |
| **Modulus** ['m', 'In: A, B'] ['m', 'Out: Result'] | Calculate remainder when A is divided by B. |
| **Sin** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate sine of X. |
| **ArcSin** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-sine of X. |
| **Cos** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate cosine of X. |
| **ArcCos** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-cosine of X. |
| **Tan** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate tangent of X. |
| **ArcTan** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-tangent of X. |
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Result'] | Generate random number within range. |
| **Abs** ['m', 'In: Value'] ['m', 'Out: Result'] | Calculate absolute (non-negative) value. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |
| **Negate** ['m', 'In: Value'] ['m', 'Out: Result'] | Returns the negated value, for example -1 becomes 1, 1 becomes -1. |
| **Sign** ['m', 'In: Value'] ['m', 'Out: Result'] | Gets the sign of the entity, for example 10 returns 1, -10 returns -1. |
| **ToFloat** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Int32. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Int32. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to UInt32. |
| **ToInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Int64. |
| **ToUInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to UInt64. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 64-bit floating point. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to String. |
