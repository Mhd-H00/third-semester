namespace Arbeidskrav_1__Modul_1_Algoritmer;

public class CustomStack<T>
{
    private T[] items;

    public int Count { get; private set; }

    public bool IsEmpty => Count == 0;

    public CustomStack(int initialCapacity = 4)
    {
        if (initialCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity));

        items = new T[initialCapacity];
    }

    public void Push(T item)
    {
        if (Count == items.Length)
            Grow();

        items[Count] = item;
        Count++;
    }

    private void Grow()
    {
        T[] newItems = new T[items.Length * 2];

        for (int i = 0; i < items.Length; i++)
            newItems[i] = items[i];

        items = newItems;
    }

    public T Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("The stack is empty.");

        Count--;
        T item = items[Count];
        items[Count] = default!;

        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("The stack is empty.");

        return items[Count - 1];
    }
}

public static class Assignment2
{
    public static void Run()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("Assignment 2: Custom Generic Stack");
        Console.WriteLine("========================================");

        RunDemonstration();
        RunTests();

        Console.WriteLine();
    }

    private static void RunDemonstration()
    {
        Console.WriteLine("\nDemonstration");

        CustomStack<string> stack = new CustomStack<string>();

        stack.Push("First");
        stack.Push("Second");
        stack.Push("Third");

        Console.WriteLine($"Count: {stack.Count}");
        Console.WriteLine($"Top element: {stack.Peek()}");
        Console.WriteLine($"Removed: {stack.Pop()}");
        Console.WriteLine($"New top element: {stack.Peek()}");
        Console.WriteLine($"Count after Pop: {stack.Count}");
    }

    private static void RunTests()
    {
        Console.WriteLine("\nTests");

        CustomStack<int> stack = new CustomStack<int>(2);

        Test("New stack is empty", stack.IsEmpty);
        Test("New stack has count 0", stack.Count == 0);

        stack.Push(10);

        Test("Count is 1 after Push", stack.Count == 1);
        Test("Stack is not empty after Push", !stack.IsEmpty);
        Test("Peek returns 10", stack.Peek() == 10);
        Test("Peek does not remove the element", stack.Count == 1);

        stack.Push(20);
        stack.Push(30);

        Test("Count is 3 after three Push operations", stack.Count == 3);
        Test("Stack resized and still returns correct top", stack.Peek() == 30);

        int firstPop = stack.Pop();

        Test("Pop returns the last added element", firstPop == 30);
        Test("Count decreases after Pop", stack.Count == 2);
        Test("Peek returns 20 after removing 30", stack.Peek() == 20);

        int secondPop = stack.Pop();
        int thirdPop = stack.Pop();

        Test("Second Pop returns 20", secondPop == 20);
        Test("Third Pop returns 10", thirdPop == 10);
        Test("Stack is empty after removing all elements", stack.IsEmpty);
        Test("Count is 0 after removing all elements", stack.Count == 0);

        TestException<InvalidOperationException>(
            "Pop on empty stack throws InvalidOperationException",
            () => stack.Pop());

        TestException<InvalidOperationException>(
            "Peek on empty stack throws InvalidOperationException",
            () => stack.Peek());

        CustomStack<string> stringStack = new CustomStack<string>();

        stringStack.Push("A");
        stringStack.Push("B");

        Test("Generic stack works with strings", stringStack.Pop() == "B");
        Test("String stack follows LIFO order", stringStack.Pop() == "A");

        CustomStack<int> singleElementStack = new CustomStack<int>();

        singleElementStack.Push(42);
        int removed = singleElementStack.Pop();

        Test("Removing the only element returns 42", removed == 42);
        Test("Stack is empty after removing its last element", singleElementStack.IsEmpty);

        TestException<ArgumentOutOfRangeException>(
            "Invalid initial capacity throws ArgumentOutOfRangeException",
            () => new CustomStack<int>(0));
    }

    private static void Test(string name, bool condition)
    {
        Console.WriteLine($"{name}: {(condition ? "PASS" : "FAIL")}");
    }

    private static void TestException<TException>(string name, Action action)
        where TException : Exception
    {
        try
        {
            action();
            Console.WriteLine($"{name}: FAIL");
        }
        catch (TException)
        {
            Console.WriteLine($"{name}: PASS");
        }
        catch
        {
            Console.WriteLine($"{name}: FAIL");
        }
    }
}