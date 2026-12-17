namespace Arbeidskrav_1__Modul_1_Algoritmer;

public static class Assignment1
{
    public static int LastComparisonCount { get; private set; }

    private static int CompareToTarget(int value, int target)
    {
        LastComparisonCount++;
        return value.CompareTo(target);
    }


    public static int LinearSearch(int[] array, int target)
    {
        LastComparisonCount = 0;


        if (array == null)
            throw new ArgumentNullException(nameof(array));

        for (int i = 0; i < array.Length; i++)
        {
            if(CompareToTarget(array[i], target) == 0 )
                return i;
            
        }

        return -1;
    }

    public static int BinarySearch(int[] array, int target)
    {
        LastComparisonCount = 0;

        if (array == null)
            throw new ArgumentNullException(nameof(array));

        int lower = 0;
        int upper = array.Length - 1;
        int result = -1;


        while (lower <= upper)
        {
            
            int middle = lower + ( upper -  lower ) / 2;
            int comparison = CompareToTarget(array[middle], target);

            if (comparison == 0)
            {
                result = middle;
                upper = middle - 1;
            }
            
            else if (comparison < 0)
            {
                lower = middle + 1;
            }
            else
            {
                upper = middle - 1;
            }
        }
        
        return result;
    }

    public static void Run()
    {
        Console.WriteLine("============================================");
        Console.WriteLine("Assignment1: Linear Search and Binary Search");
        Console.WriteLine("============================================");

        int[] linearData = { 8, 3, 11, 7, 2, 9, 5 };
        int[] binaryData = { 2, 5, 7, 9, 11, 13, 17 };
        
        Console.WriteLine("\nRequired Linear Search Tests");
        RunLinearTest("Target 7", linearData, 7, 3);
        RunLinearTest("Target 42", linearData, 42, -1);
        
        Console.WriteLine("\nRequired Binary Search Tests");
        RunBinaryTest("Target 13", binaryData, 13, 5);
        RunBinaryTest("Target 4", binaryData, 4, -1);

        Console.WriteLine("\nBianary Search on Unsorted Data");
        int[] unsortedCopy = { 2, 13, 7, 9, 11, 5, 17 };
        int unsortedResult = BinarySearch(unsortedCopy, 13);
        int actualIndex = Array.IndexOf(unsortedCopy, 13);


        Console.WriteLine(
            $"Target 13: BinarySearch returned {unsortedResult}, " +
            $"actual index is {actualIndex}, " +
            $"comparisons = {LastComparisonCount}");
        
        
        Console.WriteLine(
            "The result cannot be trusted BinarySearch needs sorted inputs.");

        Console.WriteLine("\nEdge Cases");


        int[] empty = Array.Empty<int>();
        RunLinearTest("Empty array, linear", empty, 7, -1);
        RunBinaryTest("Empty Array, binary", empty, 7, -1);


        int[] oneElement = { 7 };
        RunLinearTest("One element, found", oneElement, 7, 0);
        RunBinaryTest("One element, found", oneElement, 7, 0);
        RunLinearTest("One element,not found", oneElement, 5, -1);
        RunBinaryTest("One element, not found", oneElement, 100, -1);

        RunBinaryTest("Target below range", binaryData, -10, -1);
        RunBinaryTest("Target above range", binaryData, 100, -1);

        int[] duplicates = { 1, 2, 2, 2, 3, 4 };
        RunLinearTest("Duplicates, linear", duplicates, 2, 1);
        RunBinaryTest("Duplicates, first occurrence", duplicates, 2, 1);
        
        Console.WriteLine();
        
    }

    private static void RunLinearTest(
        string name,
        int[] array,
        int target,
        int expectedIndex)
    {
        
        int result = LinearSearch(array, target);
        
        Console.WriteLine(
            $"{name}: index {result}, " +
            $"comparison = {LastComparisonCount}, " +
            $"expected = {expectedIndex}, " +
            $"{(result == expectedIndex ? "PASS" : "FAIL")}");
    }


    private static void RunBinaryTest(
        string name,
        int[] array,
        int target,
        int expectedIndex)
    {
        
        int result = BinarySearch(array, target);
        
        Console.WriteLine(
          $"{name}: index = {result}, " +
          $"comparisons = {LastComparisonCount}, " +
          $"expected = {expectedIndex}, " +
          $"{(result == expectedIndex ? "PASS" : "FAIL")}");
    }
    
    
}