namespace Arbeidskrav_1__Modul_1_Algoritmer;

public static class Assignment3
{
    public static int ComparisonCount { get; private set; }
    public static int CopyCount { get; private set; }

    public static void Sort(int[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array));

        ComparisonCount = 0;
        CopyCount = 0;

        MergeSort(array, 0, array.Length - 1);
    }

    public static void MergeSort(int[] array, int left, int right)
    {
        if (left >= right)
            return;

        int middle = left + (right - left) / 2;

        MergeSort(array, left, middle);
        MergeSort(array, middle + 1, right);
        Merge(array, left, middle, right);
    }

    public static void Merge(int[] array, int left, int middle, int right)
    {
        int leftSize = middle - left + 1;
        int rightSize = right - middle;

        int[] leftArray = new int[leftSize];
        int[] rightArray = new int[rightSize];

        for (int i = 0; i < leftSize; i++)
        {
            leftArray[i] = array[left + i];
            CopyCount++;
        }

        for (int i = 0; i < rightSize; i++)
        {
            rightArray[i] = array[middle + 1 + i];
            CopyCount++;
        }

        int leftIndex = 0;
        int rightIndex = 0;
        int arrayIndex = left;

        while (leftIndex < leftSize && rightIndex < rightSize)
        {
            ComparisonCount++;

            if (leftArray[leftIndex] <= rightArray[rightIndex])
            {
                array[arrayIndex] = leftArray[leftIndex];
                leftIndex++;
            }
            else
            {
                array[arrayIndex] = rightArray[rightIndex];
                rightIndex++;
            }

            CopyCount++;
            arrayIndex++;
        }

        while (leftIndex < leftSize)
        {
            array[arrayIndex] = leftArray[leftIndex];
            CopyCount++;
            leftIndex++;
            arrayIndex++;
        }

        while (rightIndex < rightSize)
        {
            array[arrayIndex] = rightArray[rightIndex];
            CopyCount++;
            rightIndex++;
            arrayIndex++;
        }
    }

    public static void Run()
    {
        Console.WriteLine("============================");
        Console.WriteLine("Assignment 3: Merge Sort");
        Console.WriteLine("============================");

        RunTest(
            "Required data",
            new int[] { 64, 34, 25, 12, 22, 11, 90 },
            new int[] { 11, 12, 22, 25, 34, 64, 90 });

        RunTest(
            "Already sorted",
            new int[] { 1, 2, 3, 4, 5 },
            new int[] { 1, 2, 3, 4, 5 });

        RunTest(
            "Reverse sorted",
            new int[] { 9, 8, 7, 6, 5 },
            new int[] { 5, 6, 7, 8, 9 });


        RunTest(
            "Duplicates",
            new int[] { 4, 2, 4, 1, 2, 4 },
            new int[] { 1, 2, 2, 4, 4, 4 });

        RunTest(
            "Empty array",
            Array.Empty<int>(),
            Array.Empty<int>());
        
        
        RunTest("One value",
            new int [] {42},
            new int [] {42});
        
        Console.WriteLine();
        
        
    }

    private static void RunTest(string name, int[] array, int[] expected)
    {

        Console.WriteLine($"\n{name}");
        Console.WriteLine($"Before: [{string.Join(", ", array)}]");
        
        Sort(array);
        
        Console.WriteLine($"After: [{string.Join(", ", array)}]");
        Console.WriteLine($"Comparisons: {ComparisonCount}");
        Console.WriteLine($"Copies: {CopyCount}");
        Console.WriteLine($"Result: {(ArraysEqual(array, expected) ? "PASS" : "FAIL")}");
        
        
    }

    private static bool ArraysEqual(int[] first, int[] second)
    {

        if (first.Length != second.Length)
            return false;

        for (int i = 0; i < first.Length; i++)
        {
            
            if (first[i] != second[i])
                return false;
            
        }

        return true;

    }
    
    
    
}