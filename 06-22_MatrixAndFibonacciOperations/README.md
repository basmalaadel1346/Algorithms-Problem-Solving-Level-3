# 2D Arrays and Fibonacci in C#

A C# console application that practices two-dimensional array operations, matrix algorithms, searching, and Fibonacci sequence generation.

The project includes two implementations of the matrix intersection problem (Brute Force and HashSet), with a comparison of their time and space complexity.

## Requirements

- .NET SDK with support for C# 7.0 or later.
- Visual Studio, Visual Studio Code, or any compatible C# IDE.

## How to Run

This repository contains a standalone C# source file (`MatrixAndFibonacciOperations.cs`) without a `.csproj` project file.

To run the application:

1. Create a new C# Console Application:

   ```bash
   dotnet new console
   ```

2. Replace the contents of `Program.cs` with the contents of `MatrixAndFibonacciOperations.cs`.

3. Run the application:

   ```bash
   dotnet run
   ```

Alternatively, open the source file in Visual Studio and run it using **F5**.

## Project Structure

```text
MatrixAndFibonacciOperations/
│
├── MatrixAndFibonacciOperations.cs
├── README.md
```

All methods and demonstration code are intentionally kept in one `Program` class to keep the exercise focused on problem-solving and algorithm implementation rather than project architecture.

## What the Program Does

The `Main()` method runs three demonstration groups:

| Demo | Description |
|---|---|
| `DemoTranspose()` | Demonstrates in-place transposition of a 3×3 matrix and transposition of a rectangular 3×5 matrix. |
| `DemoMatrices()` | Creates two random 3×3 matrices and demonstrates the implemented matrix operations and checks. |
| `DemoFibonacci()` | Generates Fibonacci sequences using iterative and recursive approaches. |

`DemoMatrices()` asks the user to enter two numbers: one to count and another to search for in the first matrix.

`DemoFibonacci()` asks how many Fibonacci numbers to generate for each implementation.

## Example Output

### Matrix Transposition

The following output is deterministic:

```text
Before Transpose
1 2 3
4 5 6
7 8 9

After Transpose
1 4 7
2 5 8
3 6 9

Before Transpose
1 2 3 4 5
6 7 8 9 10
11 12 13 14 15

After Transpose
1 6 11
2 7 12
3 8 13
4 9 14
5 10 15
```

The other demonstrations use randomly generated matrix values, so their output changes between executions.

## Implemented Operations

### 1. Matrix Filling and Printing

| Method | Description |
|---|---|
| `FillMatrixWithOrderedNumbers()` | Fills a matrix with consecutive numbers starting from 1, row by row. |
| `FillArrayWithRandomNumbers()` | Fills a matrix with random integers within an inclusive range. |
| `PrintMatrix()` | Prints the matrix row by row. |

### 2. Matrix Transposition and Multiplication

| Method | Description |
|---|---|
| `TransposeInPlace()` | Transposes a square matrix by swapping elements above and below the main diagonal, without creating another matrix. |
| `Transpose()` | Returns a new transposed matrix and supports both square and rectangular matrices. |
| `MultiplyElementWise()` | Multiplies corresponding elements of two matrices with identical dimensions. This is element-wise multiplication, not standard matrix multiplication. |

### 3. Middle Rows and Columns

| Method | Description |
|---|---|
| `FindMiddle()` | Returns the middle index for odd dimensions or the two middle indices for even dimensions. |
| `PrintMiddleRow()` | Prints the middle row or both middle rows when the number of rows is even. |
| `PrintMiddleColumn()` | Prints the middle column or both middle columns when the number of columns is even. |

All indices are zero-based.

### 4. Matrix Calculations

| Method | Description |
|---|---|
| `SumOfArray()` | Calculates the sum of all matrix elements and returns a `long`. |
| `CountOfNumberInArray()` | Counts how many times a given number occurs in the matrix. |
| `IsFoundInArray()` | Checks whether a given number exists in the matrix. |
| `FindMinAndMax()` | Finds and returns the minimum and maximum values. |

### 5. Matrix Checks

| Method | Returns `true` when... |
|---|---|
| `HaveEqualSums()` | Both matrices have the same sum of elements. |
| `AreIdentical()` | Both matrices have identical dimensions and equal values at every corresponding position. |
| `CheckScalar()` | The matrix is square, all diagonal elements have the same value, and all other elements are zero. |
| `CheckIdentity()` | The matrix is an identity matrix: ones on the main diagonal and zeros elsewhere. |
| `CheckSparse()` | More than half of all matrix elements are zero. |
| `CheckPalindrome()` | Every row reads identically from left to right and right to left. |

## Matrix Intersection: Brute Force vs. HashSet

The project implements two approaches to find the intersection of two matrices:

- `IntersectedNumbersBruteForce()`
- `IntersectedNumbersHashSet()`

Both methods return:

- Only unique intersecting values.
- Values in the order of their first appearance in the first matrix.
- An empty list if no common values exist.

Repeated elements are not added more than once.

### Complexity Analysis

Let:

- \(N_1\) = number of elements in the first matrix.
- \(N_2\) = number of elements in the second matrix.

For two \(n \times n\) matrices:

\[
N_1 = N_2 = n^2
\]

| Complexity | Brute Force | HashSet |
|---|---|---|
| Time | \(O(N_1^2 + N_1N_2)\) | \(O(N_1 + N_2)\) average |
| Auxiliary Space (excluding returned list) | \(O(1)\) | \(O(N_1 + N_2)\) |
| Returned List | \(O(\min(N_1,N_2))\) | \(O(\min(N_1,N_2))\) |

For two square matrices:

| Complexity | Brute Force | HashSet |
|---|---|---|
| Time | \(O(n^4)\) | \(O(n^2)\) average |
| Auxiliary Space (excluding returned list) | \(O(1)\) | \(O(n^2)\) |

### Why Are Their Complexities Different?

**Brute Force**

For every element in the first matrix:

1. Checks whether the number has already been added to the result using `List.Contains()`.
2. Checks whether the number exists in the second matrix using `IsFoundInArray()`.
3. Adds it to the result if it exists and has not been added before.

Both checks involve linear searches.

In the worst case:

- `List.Contains()` takes \(O(N_1)\).
- `IsFoundInArray()` takes \(O(N_2)\).
- Both operations may be performed for every element in the first matrix.

Therefore:

\[
O(N_1(N_1+N_2))
\]

Which expands to:

\[
O(N_1^2+N_1N_2)
\]

**HashSet**

The HashSet implementation:

1. Converts the second matrix into a `HashSet<int>` for efficient membership checking.
2. Iterates through the first matrix.
3. Uses `set2.Contains()` to check whether each number exists in the second matrix.
4. Uses `alreadyAdded.Add()` to ensure every intersecting number is added only once.

HashSet insertion and lookup operations take \(O(1)\) on average.

Therefore:

\[
O(N_1+N_2)
\]

The HashSet approach is more efficient in terms of execution time on average, at the cost of additional memory.

The demo also uses `SequenceEqual()` to verify that both implementations return the same ordered result.

## Fibonacci Sequence

The project implements two approaches to generate Fibonacci numbers.

Both return a `long[]` containing the sequence:

```text
1 1 2 3 5 8 13 21 34 ...
```

| Method | Approach | Time Complexity | Auxiliary Space |
|---|---|---|---|
| `Fibonacci()` | Iterative (loop) | \(O(n)\) | \(O(1)\) |
| `FibonacciRecursive()` | Recursive array filling | \(O(n)\) | \(O(n)\) call stack |

**Iterative Implementation**

Uses a loop to calculate each Fibonacci number from the two preceding values.

**Recursive Implementation**

Uses a recursive helper method, `FillFibonacci()`, to fill the array one index at a time.

This is linear recursion rather than the conventional recursive Fibonacci implementation that recursively calculates the two preceding Fibonacci numbers at every step.

Both implementations run in linear time, but the recursive implementation requires additional call-stack memory.

### Fibonacci Limits

The maximum supported count is 92 because the application stores Fibonacci numbers using the C# `long` data type.

`long.MaxValue`:

```text
9,223,372,036,854,775,807
```

The 92nd Fibonacci number:

```text
7,540,113,804,746,346,429
```

The 93rd Fibonacci number:

```text
12,200,160,415,121,876,738
```

The 93rd number exceeds the maximum value of `long`.

Instead of allowing integer overflow, both methods validate the requested count and throw an `ArgumentOutOfRangeException` when it exceeds 92.

For larger Fibonacci sequences, `System.Numerics.BigInteger` can be used instead.

## Input Validation and Edge Cases

The application includes validation for several invalid inputs and unsupported operations.

| Scenario | Behavior |
|---|---|
| Empty matrix passed to `PrintMiddleRow()` or `PrintMiddleColumn()` | Prints an explanatory message. |
| `minValue > maxValue` in `FillArrayWithRandomNumbers()` | Throws `ArgumentException`. |
| `maxValue == int.MaxValue` in `FillArrayWithRandomNumbers()` | Throws `ArgumentOutOfRangeException` to prevent overflow when calculating `maxValue + 1`. |
| Non-square matrix passed to `TransposeInPlace()` | Throws `ArgumentException`. |
| Matrices with different dimensions passed to `MultiplyElementWise()` | Throws `ArgumentException`. |
| Empty matrix passed to `FindMinAndMax()` | Throws `ArgumentException`. |
| Fibonacci count greater than 92 | Throws `ArgumentOutOfRangeException`. |
| Non-positive Fibonacci count | Returns an empty array. |

The matrix methods expect non-null array arguments unless explicitly handling an empty matrix.

## Design Decisions

A few implementation decisions were made to keep the exercise simple while maintaining correctness:

- **`long` for matrix sums:** prevents overflow that could occur when summing multiple `int` elements.
- **In-place transposition:** avoids allocating another matrix when the input is square.
- **Separate transposition method:** supports rectangular matrices, where in-place transposition is not straightforward.
- **HashSet for intersection:** demonstrates the performance benefits of hash-based lookup.
- **Unique intersection values:** prevents duplicate values from appearing in the result.
- **Input validation:** handles invalid dimensions, ranges, and Fibonacci counts.
- **Separate demo methods:** keeps `Main()` short and makes each group of operations easier to follow.

## Adding a New Problem

To extend the project:

1. Implement the required method(s) in `MatrixAndFibonacciOperations.cs`.
2. Add a small `DemoSomething()` method to demonstrate the solution.
3. Call the new demo method from `Main()`.

The goal is to keep practicing C# fundamentals, problem-solving, algorithm analysis, and writing readable code.