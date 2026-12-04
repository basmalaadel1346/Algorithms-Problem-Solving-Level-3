using System;
using System.Collections.Generic;
using System.Linq;

namespace MatrixAndFibonacciOperations
{
    internal class Program
    {
        public const int MaxFibonacciCount = 92;

        private static readonly Random random = new Random();

        // Fill / print

        public static void FillMatrixWithOrderedNumbers(int[,] arr)
        {
            int counter = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
                for (int j = 0; j < arr.GetLength(1); j++)
                    arr[i, j] = ++counter;
        }

        public static void FillArrayWithRandomNumbers(int[,] arr, int minValue, int maxValue)
        {
            if (minValue > maxValue)
                throw new ArgumentException("minValue cannot be greater than maxValue.");

            if (maxValue == int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(maxValue), "maxValue must be less than int.MaxValue.");

            for (int i = 0; i < arr.GetLength(0); i++)
                for (int j = 0; j < arr.GetLength(1); j++)
                    arr[i, j] = random.Next(minValue, maxValue + 1);
        }

        public static void PrintMatrix(int[,] arr)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                    Console.Write(arr[i, j] + " ");
                Console.WriteLine();
            }
        }

        //  Transpose / multiply 

        //  for square matrices only
        public static void TransposeInPlace(int[,] arr)
        {
            if (arr.GetLength(0) != arr.GetLength(1))
                throw new ArgumentException("In-place transpose requires a square matrix.");

            for (int i = 0; i < arr.GetLength(0) - 1; i++)
            {
                for (int j = i + 1; j < arr.GetLength(1); j++)
                {
                    int temp = arr[i, j];
                    arr[i, j] = arr[j, i];
                    arr[j, i] = temp;
                }
            }
        }

        // for any matrix
        public static int[,] Transpose(int[,] arr)
        {
            int rows = arr.GetLength(0);
            int cols = arr.GetLength(1);
            int[,] transposed = new int[cols, rows];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    transposed[j, i] = arr[i, j];

            return transposed;
        }

        // Element-by-element multiplication (not matrix multiplication).
        public static int[,] MultiplyElementWise(int[,] arr1, int[,] arr2)
        {
            if (arr1.GetLength(0) != arr2.GetLength(0) || arr1.GetLength(1) != arr2.GetLength(1))
                throw new ArgumentException("Both arrays must have the exact same dimensions.");

            int[,] result = new int[arr1.GetLength(0), arr1.GetLength(1)];
            for (int i = 0; i < result.GetLength(0); i++)
                for (int j = 0; j < result.GetLength(1); j++)
                    result[i, j] = arr1[i, j] * arr2[i, j];

            return result;
        }

        //  Middle row / column 

        // Returns the 0-based middle index (or the two middle indexes when the count is even).
        public static (int, int) FindMiddle(int count)
        {
            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count), "Count must be at least 1.");

            return ((count - 1) / 2, count / 2);
        }

        public static void PrintMiddleRow(int[,] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Matrix is empty, there is no middle row.");
                return;
            }

            var (first, second) = FindMiddle(arr.GetLength(0));
            PrintRow(arr, first);
            if (second != first)
                PrintRow(arr, second);
        }

        private static void PrintRow(int[,] arr, int row)
        {
            Console.WriteLine($"Middle Row({row}):");
            for (int j = 0; j < arr.GetLength(1); j++)
                Console.Write(arr[row, j] + " ");
            Console.WriteLine();
        }

        public static void PrintMiddleColumn(int[,] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("Matrix is empty, there is no middle column.");
                return;
            }

            var (first, second) = FindMiddle(arr.GetLength(1));
            PrintColumn(arr, first);
            if (second != first)
                PrintColumn(arr, second);
        }

        private static void PrintColumn(int[,] arr, int column)
        {
            Console.WriteLine($"Middle Column({column}):");
            for (int i = 0; i < arr.GetLength(0); i++)
                Console.Write(arr[i, column] + " ");
            Console.WriteLine();
        }

        // Calculations 
        public static long SumOfArray(int[,] arr)
        {
            long sum = 0;
            foreach (int num in arr)
                sum += num;
            return sum;
        }

        public static int CountOfNumberInArray(int[,] arr, int number)
        {
            int count = 0;
            foreach (int num in arr)
                if (num == number)
                    count++;
            return count;
        }

        public static bool IsFoundInArray(int[,] arr, int number)
        {
            foreach (int num in arr)
                if (num == number)
                    return true;
            return false;
        }

        public static (int, int) FindMinAndMax(int[,] arr)
        {
            if (arr.Length == 0)
                throw new ArgumentException("Matrix cannot be empty.");

            int min = arr[0, 0];
            int max = arr[0, 0];

            foreach (int num in arr)
            {
                if (num < min) min = num;
                if (num > max) max = num;
            }

            return (min, max);
        }

        //  N1 = number of elements in arr1 and N2 = number of elements in arr2
        // (for two n x n matrices, N1 = N2 = n^2).

        // Brute force (nested loops).
        // Time:  O(N1 * (N1 + N2)) = O(N1 * N2) in the worst case. For two n x n matrices: O(n^4).
        //        For each element of arr1 we scan the result list (up to min(N1, N2) items)
        //        and then scan all of arr2.
        // Space: O(1) extra besides the returned list, which holds up to min(N1, N2) numbers.
        public static List<int> IntersectedNumbersBruteForce(int[,] arr1, int[,] arr2)
        {
            List<int> result = new List<int>();

            foreach (int num in arr1)
            {
                if (!result.Contains(num) && IsFoundInArray(arr2, num))
                    result.Add(num);
            }

            return result;
        }

        // HashSet version.
        // Time:  O(N1 + N2) on average, because Contains and Add on a HashSet are O(1) on average.
        //        For two n x n matrices: O(n^2).
        // Space: O(N1 + N2) extra for the two sets (plus the returned list). For n x n: O(n^2).
        public static List<int> IntersectedNumbersHashSet(int[,] arr1, int[,] arr2)
        {
            HashSet<int> set2 = new HashSet<int>(arr2.Cast<int>());
            HashSet<int> alreadyAdded = new HashSet<int>();
            List<int> result = new List<int>();

            foreach (int num in arr1)
            {
                if (set2.Contains(num) && alreadyAdded.Add(num))
                    result.Add(num);
            }

            return result;
        }

        //  Checks 

        public static bool HaveEqualSums(int[,] arr1, int[,] arr2)
        {
            return SumOfArray(arr1) == SumOfArray(arr2);
        }

        // Same dimensions and the same value in every position.
        public static bool AreIdentical(int[,] arr1, int[,] arr2)
        {
            if (arr1.GetLength(0) != arr2.GetLength(0) || arr1.GetLength(1) != arr2.GetLength(1))
                return false;

            for (int i = 0; i < arr1.GetLength(0); i++)
                for (int j = 0; j < arr1.GetLength(1); j++)
                    if (arr1[i, j] != arr2[i, j])
                        return false;

            return true;
        }

        // Square matrix, same value on the diagonal, zeros everywhere else.
        public static bool CheckScalar(int[,] arr)
        {
            if (arr.GetLength(0) == 0 || arr.GetLength(0) != arr.GetLength(1))
                return false;

            int scalarValue = arr[0, 0];
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    int expected = (i == j) ? scalarValue : 0;
                    if (arr[i, j] != expected)
                        return false;
                }
            }
            return true;
        }

        public static bool CheckIdentity(int[,] arr)
        {
            return CheckScalar(arr) && arr[0, 0] == 1;
        }

        // More than half of the elements are zero.
        public static bool CheckSparse(int[,] arr)
        {
            return CountOfNumberInArray(arr, 0) * 2 > arr.Length;
        }

        // Every row reads the same forwards and backwards.
        public static bool CheckPalindrome(int[,] arr)
        {
            int cols = arr.GetLength(1);
            for (int i = 0; i < arr.GetLength(0); i++)
                for (int j = 0; j < cols / 2; j++)
                    if (arr[i, j] != arr[i, cols - 1 - j])
                        return false;
            return true;
        }

        private static void CheckFibonacciCount(int n)
        {
            if (n > MaxFibonacciCount)
                throw new ArgumentOutOfRangeException(nameof(n),
                    $"n cannot be greater than {MaxFibonacciCount}, because the next Fibonacci number does not fit in a long.");
        }

        public static long[] Fibonacci(int n)
        {
            CheckFibonacciCount(n);
            if (n <= 0)
                return new long[0];

            long[] fib = new long[n];
            fib[0] = 1;
            if (n > 1)
                fib[1] = 1;

            for (int i = 2; i < n; i++)
                fib[i] = fib[i - 1] + fib[i - 2];

            return fib;
        }

        public static long[] FibonacciRecursive(int n)
        {
            CheckFibonacciCount(n);
            if (n <= 0)
                return new long[0];

            long[] fib = new long[n];
            FillFibonacci(fib, 0);
            return fib;
        }

        private static void FillFibonacci(long[] fib, int index)
        {
            if (index >= fib.Length)
                return;

            fib[index] = (index < 2) ? 1 : fib[index - 1] + fib[index - 2];
            FillFibonacci(fib, index + 1);
        }

        // Input

        public static int AskUserForNumber(string message, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(message);

                if (!int.TryParse(Console.ReadLine(), out int number))
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                else if (number < min || number > max)
                    Console.WriteLine($"The number must be between {min} and {max}.");
                else
                    return number;
            }
        }

        
        private static string NotIf(bool condition)
        {
            return condition ? "" : "not ";
        }

        private static void DemoTranspose()
        {
            int[,] square = new int[3, 3];
            FillMatrixWithOrderedNumbers(square);
            Console.WriteLine("Before Transpose");
            PrintMatrix(square);
            TransposeInPlace(square);
            Console.WriteLine("After Transpose");
            PrintMatrix(square);

            int[,] rectangular = new int[3, 5];
            FillMatrixWithOrderedNumbers(rectangular);
            Console.WriteLine("Before Transpose");
            PrintMatrix(rectangular);
            Console.WriteLine("After Transpose");
            PrintMatrix(Transpose(rectangular));
        }

        private static void DemoMatrices()
        {
            int[,] array3 = new int[3, 3];
            int[,] array4 = new int[3, 3];
            FillArrayWithRandomNumbers(array3, 1, 10);
            FillArrayWithRandomNumbers(array4, 1, 10);
            Console.WriteLine("Array3");
            PrintMatrix(array3);
            Console.WriteLine("Array4");
            PrintMatrix(array4);

            DemoProduct(array3, array4);
            DemoMiddle(array3);
            DemoSumsAndEquality(array3, array4);
            DemoShapeChecks(array3);
            DemoCountAndSearch(array3);
            DemoIntersection(array3, array4);
            DemoMinMaxAndPalindrome(array3);
        }

        private static void DemoProduct(int[,] array3, int[,] array4)
        {
            Console.WriteLine("Product");
            PrintMatrix(MultiplyElementWise(array3, array4));
        }

        private static void DemoMiddle(int[,] array3)
        {
            PrintMiddleRow(array3);
            PrintMiddleColumn(array3);
        }

        private static void DemoSumsAndEquality(int[,] array3, int[,] array4)
        {
            Console.WriteLine($"Sum of Array3: {SumOfArray(array3)}");
            Console.WriteLine($"Sum of Array3 and Array4 are {NotIf(HaveEqualSums(array3, array4))}equal");
            Console.WriteLine($"Array3 and Array4 are {NotIf(AreIdentical(array3, array4))}identical");
        }

        private static void DemoShapeChecks(int[,] array3)
        {
            Console.WriteLine($"Array3 is {NotIf(CheckIdentity(array3))}Identity");
            Console.WriteLine($"Array3 is {NotIf(CheckScalar(array3))}Scalar");
            Console.WriteLine($"Array3 is {NotIf(CheckSparse(array3))}Sparse");
        }

        private static void DemoCountAndSearch(int[,] array3)
        {
            int numberToCount = AskUserForNumber("Enter the number to count in Array3: ");
            Console.WriteLine($"Number {numberToCount} count in Array3 is {CountOfNumberInArray(array3, numberToCount)}");

            int numberToFind = AskUserForNumber("Enter the number to find in Array3: ");
            Console.WriteLine($"Number {numberToFind} is {NotIf(IsFoundInArray(array3, numberToFind))}found in Array3");
        }

        private static void DemoIntersection(int[,] array3, int[,] array4)
        {
            List<int> bruteForce = IntersectedNumbersBruteForce(array3, array4);
            List<int> hashSet = IntersectedNumbersHashSet(array3, array4);

            if (bruteForce.Count > 0)
            {
                Console.WriteLine("Intersected Numbers between Array3 and Array4 (brute force): " + string.Join(" ", bruteForce));
                Console.WriteLine("Intersected Numbers between Array3 and Array4 (HashSet):     " + string.Join(" ", hashSet));
            }
            else
            {
                Console.WriteLine("No intersected numbers found between Array3 and Array4.");
            }
            Console.WriteLine($"Both methods returned the same result: {bruteForce.SequenceEqual(hashSet)}");
        }

        private static void DemoMinMaxAndPalindrome(int[,] array3)
        {
            var (min, max) = FindMinAndMax(array3);
            Console.WriteLine($"Minimum value in Array3: {min}");
            Console.WriteLine($"Maximum value in Array3: {max}");
            Console.WriteLine($"Array3 is {NotIf(CheckPalindrome(array3))}Palindrome");
        }

        private static void DemoFibonacci()
        {
            string prompt = $"Enter the number of Fibonacci numbers to generate (0 to {MaxFibonacciCount}): ";

            int count = AskUserForNumber(prompt, 0, MaxFibonacciCount);
            PrintFibonacci($"First {count} Fibonacci numbers:", Fibonacci(count));

            int countRecursive = AskUserForNumber(prompt.Replace("generate", "generate recursively"), 0, MaxFibonacciCount);
            PrintFibonacci($"First {countRecursive} Fibonacci numbers (using recursion):", FibonacciRecursive(countRecursive));
        }

        private static void PrintFibonacci(string title, long[] numbers)
        {
            if (numbers.Length == 0)
            {
                Console.WriteLine("No Fibonacci numbers to generate.");
                return;
            }

            Console.WriteLine(title);
            Console.WriteLine(string.Join(" ", numbers));
        }

        //  Main 

        static void Main(string[] args)
        {
            DemoTranspose();
            DemoMatrices();
            DemoFibonacci();
        }
    }
}