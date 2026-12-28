# 7.10 Standard functions
tags: standard, functions, built-in, svfire, manual, cryengine
about: Schematyc's own math, text, Bool, number, vector, rotation, camera and Log functions.
status: reference (svfire manual v48)
---

# 7.10 Standard functions
Schematyc's own math, text, Bool, number, vector, rotation, camera and Log functions.

> **Quick start**
> 1. In Add Node, these are under the data type they work on: Bool, Int32, Float, String, Vector3 and so on, and Log.
> 2. Each is a function node: In and Out, inputs, and a Result.
> 3. Number types each have the same set: Add, Subtract, Multiply, Divide, Clamp, Random, comparisons and conversions.
> 4. Log writes to the console.
> 5. In C++ use the engine's own types instead: these functions are inside CrySchematyc and not in any header game code includes.


> **Tip**
> Divide and Modulus give 0 when B is 0, instead of crashing.


> **Common Mistake**
> Mixing number types. Int32 and Float are separate groups; convert with the type's To nodes first.


### It works if…

**It works if…**
- Result shows the value you expect in a Log node.
- Log text appears in the console.

*Every setting and node is on the next pages: "7.10 Standard functions: in detail".*

## 7.10 Standard functions: in detail
242 functions in 18 groups, read from CrySchematyc's CoreEnv. The groups follow the source order. Names are as the engine gives them, many without spaces.

### Bool

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Flip** ['m', 'In: Value'] ['m', 'Out: Result'] | Flip boolean value. |
| **Or** ['m', 'In: A, B'] ['m', 'Out: Result'] | Logical OR operation. |
| **And** ['m', 'In: A, B'] ['m', 'Out: Result'] | Logical AND operation. |
| **XOR** ['m', 'In: A, B'] ['m', 'Out: Result'] | Logical XOR operation. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are equal. |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks whether A and B are not equal. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert boolean to int32. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert boolean to uint32. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to boolean. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert boolean to string. |


### Int32

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Modulus** ['m', 'In: A, B'] ['m', 'Out: Result'] | Calculate remainder when A is divided by B. |
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Result'] | Generate random number. |
| **Absolute** ['m', 'In: Value'] ['m', 'Out: Result'] | Returns the absolute value. |
| **Negate** ['m', 'In: Value'] ['m', 'Out: Result'] | Returns the negated value, for example -1 becomes 1, 1 becomes -1. |
| **Sign** ['m', 'In: Value'] ['m', 'Out: Result'] | Gets the sign of the entity, for example 10 returns 1, -10 returns -1. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ToFloat** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int32 to float. |
| **ToDouble** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int32 to double. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int32 to uint32. |
| **ToInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int32 to int64. |
| **ToUInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int32 to uint64. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 32-bit integer. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: String'] | Convert int32 to string. |


### UInt32

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Modulus** ['m', 'In: A, B'] ['m', 'Out: Result'] | Calculate remainder when A is divided by B. |
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Result'] | Generate random number. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |
| **ToFloat** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint32 to float. |
| **ToDouble** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint32 to double. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint32 to int32. |
| **ToInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint32 to int64. |
| **ToUInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint32 to uint64. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 32-bit unsigned integer. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: String'] | Convert uint32 to string. |


### Int64

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Modulus** ['m', 'In: A, B'] ['m', 'Out: Result'] | Calculate remainder when A is divided by B. |
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Result'] | Generate random number. |
| **Absolute** ['m', 'In: Value'] ['m', 'Out: Result'] | Returns the absolute value. |
| **Negate** ['m', 'In: Value'] ['m', 'Out: Result'] | Returns the negated value, for example -1 becomes 1, 1 becomes -1. |
| **Sign** ['m', 'In: Value'] ['m', 'Out: Result'] | Gets the sign of the entity, for example 10 returns 1, -10 returns -1. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ToFloat** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int64 to float. |
| **ToDouble** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int64 to double. |
| **ToUint64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int64 to uint64. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int64 to int32. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert int64 to uint32. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 64-bit integer. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: String'] | Convert int64 to string. |


### UInt64

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Modulus** ['m', 'In: A, B'] ['m', 'Out: Result'] | Calculate remainder when A is divided by B. |
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Result'] | Generate random number. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |
| **ToFloat** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint64 to float. |
| **ToDouble** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint64 to double. |
| **Toint64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint64 to int64. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint64 to int32. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert uint64 to uint32. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 64-bit unsigned integer. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: String'] | Convert uint64 to string. |


### Float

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
| **Random** ['m', 'In: Min, Max'] ['m', 'Out: Output'] | Generate random number within range. |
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
| **ToDouble** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Double. |
| **ToInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Int32. |
| **ToUInt32** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to UInt32. |
| **ToInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to Int64. |
| **ToUInt64** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to UInt64. |
| **FromString** ['m', 'In: Input'] ['m', 'Out: Valid, Result'] | Convert string to 32-bit floating point. |
| **ToString** ['m', 'In: Value'] ['m', 'Out: Result'] | Convert to String. |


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


### Vector2

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Create** ['m', 'In: X, Y'] ['m', 'Out: Output'] | Create Vector2. |
| **Expand** ['m', 'In: Input'] ['m', 'Out: X, Y'] | Expand Vector2. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Length** ['m', 'In: Input'] ['m', 'Out: Output'] | Calculate length of vector. |
| **LengthSq** ['m', 'In: Input'] ['m', 'Out: Output'] | Calculate squared length of vector. |
| **Distance** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate distance between two points. |
| **DistanceSq** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate squared distance between two points. |
| **Normalize** ['m', 'In: Input'] ['m', 'Out: Output'] | Normalize vector. |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Output'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Output'] | Subtract B from A. |
| **Clamp** ['m', 'In: Value, Min, Max'] ['m', 'Out: Output'] | Clamp the value between min and max. |
| **Scale** ['m', 'In: Input, Scale'] ['m', 'Out: Output'] | Scale vector. |
| **DotProduct** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate dot product of two vectors. |
| **Angle** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate angle between two vectors. |
| **ToString** ['m', 'In: Input'] ['m', 'Out: Output'] | Convert Vector2 to String. |


### Vector3

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Create** ['m', 'In: X, Y, Z'] ['m', 'Out: Output'] | Create Vector3. |
| **Expand** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Expand Vector3. |
| **Length** ['m', 'In: Input'] ['m', 'Out: Output'] | Calculate length of vector. |
| **LengthSq** ['m', 'In: Input'] ['m', 'Out: Output'] | Calculate squared length of vector. |
| **Distance** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate distance between two points. |
| **DistanceSq** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate squared distance between two points. |
| **Normalize** ['m', 'In: Input'] ['m', 'Out: Output'] | Normalize vector. |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Output'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Output'] | Subtract B from A. |
| **Clamp** ['m', 'In: Value, Min, Max'] ['m', 'Out: Output'] | Clamp the value between min and max. |
| **Scale** ['m', 'In: Input, Scale'] ['m', 'Out: Output'] | Scale vector. |
| **DotProduct** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate dot product of two vectors. |
| **CrossProduct** ['m', 'In: A, B'] ['m', 'Out: Output'] | Calculate cross product of two vectors. |
| **Project** ['m', 'In: Direction, Normal'] ['m', 'Out: Result'] | Projects a vector to a planee. |
| **Reflect** ['m', 'In: Direction, Normal'] ['m', 'Out: Result'] | Reflects the direction along the normal. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **ToString** ['m', 'In: Input'] ['m', 'Out: Output'] | Convert Vector3 to String. |


### Rotation

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **CreateFromAngles3** ['m', 'In: Angles'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAngles** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAnglesInDegrees** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **CreateFromAnglesInRadians** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Create rotation. |
| **ToAngles** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles from rotation. |
| **ToAnglesInRadians** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles in radians from rotation. |
| **ToAnglesInDegrees** ['m', 'In: Input'] ['m', 'Out: X, Y, Z'] | Get angles in degrees from rotation. |
| **ToAngles3** ['m', 'In: Input'] ['m', 'Out: Angles'] | Get angles from rotation. |
| **Look** ['m', 'In: Forward, Up'] ['m', 'Out: Output'] | Create rotation from two direction vectors. |
| **ToVector3** ['m', 'In: Input'] ['m', 'Out: Right, Forward, Up'] | Convert rotation to three direction vectors. |
| **TransformVector3** ['m', 'In: Rotation, Vector'] ['m', 'Out: Output'] | Use rotation to transform vector. |
| **ToString** ['m', 'In: Input'] ['m', 'Out: Output'] | Convert rotation to string. |


### Angle

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **CreateFromDegrees** ['m', 'In: Angle'] ['m', 'Out: Result'] | Creates an angle from a float measured in degrees. |
| **CreateFromRadians** ['m', 'In: Angle'] ['m', 'Out: Result'] | Creates an angle from a float measured in radians. |
| **ToDegrees** ['m', 'In: Angle'] ['m', 'Out: Result'] | Converts an angle to degrees. |
| **ToRadians** ['m', 'In: Angle'] ['m', 'Out: Result'] | Converts an angle to radians. |
| **Sin** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate sine of X (degrees). |
| **ArcSin** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-sine of X (degrees). |
| **Cos** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate cosine of X (degrees). |
| **ArcCos** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-cosine of X (degrees). |
| **Tan** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate tangent of X (degrees). |
| **ArcTan** ['m', 'In: X'] ['m', 'Out: Result'] | Calculate arc-tangent of X (degrees). |
| **Add** ['m', 'In: A, B'] ['m', 'Out: Result'] | Add A to B. |
| **Subtract** ['m', 'In: A, B'] ['m', 'Out: Result'] | Subtract B from A. |
| **Multiply** ['m', 'In: A, B'] ['m', 'Out: Result'] | Multiply A by B. |
| **Divide** ['m', 'In: A, B'] ['m', 'Out: Result'] | Divide A by B. |
| **Equal** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are equal. |


| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **NotEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A and B are not equal. |
| **LessThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than B. |
| **LessThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is less than or equals B. |
| **GreaterThan** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than B. |
| **GreaterThanOrEqual** ['m', 'In: A, B'] ['m', 'Out: Result'] | Checks if A is greater than or equals B. |


### 3D Angle

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **Create** ['m', 'In: x, y, z'] ['m', 'Out: Result'] | Creates an angle from a float measured in degrees. |
| **CreateFromDegrees** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Creates a 3D angle from floats measured in degrees. |
| **CreateFromRadians** ['m', 'In: X, Y, Z'] ['m', 'Out: Result'] | Creates a 3D angle from floats measured in radians. |
| **ToDegrees** ['m', 'In: Angle'] ['m', 'Out: X, Y, Z'] | Converts a 3D angle to degrees. |
| **ToRadians** ['m', 'In: Angle'] ['m', 'Out: X, Y, Z'] | Converts a 3D angle to radians. |
| **Expand** ['m', 'In: Angle'] ['m', 'Out: X, Y, Z'] | Expands a 3D angles structure into three angles. |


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


### Camera

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **GetCurrentCamera** ['m', 'Out: Camera'] | Gets the currently active view camera. |
| **GetRotation** ['m', 'In: Camera'] ['m', 'Out: Rotation'] | Gets the specified camera's view rotation. |
| **GetTransform** ['m', 'In: Camera'] ['m', 'Out: Transform'] | Gets the specified camera's transform. |
| **ScreenToWorld** ['m', 'In: Screen'] ['m', 'Out: World'] | Unprojects screen-space coordinates to world-space. |


### Raycast

| Node and pins | What it does, and the C++ that runs it |
| --- | --- |
| **RayCast** ['m', 'In: Origin, Direction'] ['m', 'Out: Hit, Position, Normal, Entity Id'] | Casts a ray through the world's physical grid. |
| **RayCastFromScreen** ['m', 'In: Screen, Max Distance'] ['m', 'Out: Hit, Position, Normal, Entity Id'] | Casts a ray through the world's physical grid. |


