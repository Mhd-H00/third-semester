AI Questions and Answers

_General
**AI has been used frequently throughout the assignment, which is important to highlight.
Everything from code generation and code comprehension and explanations of topics.
At the same time, I am aware that a developer must understand the code that is produced.
But part of the point of the assignment has been to try to work like professional developers and utilize available tools.**_






Assignment 1 – Search Algorithms
1 - What does error CS0117 mean?

CS0117 is a C# compiler error.

It means I am trying to use something like a method, property or field that does not exist inside that class.

The error normally looks like this:

error CS0117: 'ClassName' does not contain a definition for 'MemberName'

For example, maybe I wrote a method name wrong or I try to call something that is not created in the class.

2 - What does error CS5001 mean?

CS5001 means the compiler cannot find where the program should start.

The error normally says something like:

error CS5001: Program does not contain a static 'Main' method suitable for an entry point

This usually happens when there is no Main method, or the Main method is written wrong.

The Main method is important because this is where the C# program normally starts running.

3 - How to implement BinarySearch in C#

BinarySearch is used to find a value inside a sorted array.

Instead of checking every value one by one, it checks the middle value first.

Then it can remove half of the search area depending on if the target is bigger or smaller than the middle value.

This is why BinarySearch can be faster than LinearSearch.

How it works

First I have two values called lower and upper.

lower is the start of the part I am searching and upper is the end.

Then I calculate the middle position.

If the middle value is the same as the target, I found it and return the index.

If the middle value is smaller than the target, I continue searching on the right side.

If the middle value is bigger than the target, I continue searching on the left side.

I repeat this until I find the target or there is nothing left to search.

Implementation
public static int BinarySearch(int[] array, int target)
{
int lower = 0;
int upper = array.Length - 1;

    while (lower <= upper)
    {
        int middle = lower + (upper - lower) / 2;

        if (array[middle] == target)
        {
            return middle;
        }
        else if (array[middle] < target)
        {
            lower = middle + 1;
        }
        else
        {
            upper = middle - 1;
        }
    }

    return -1;
}

If the method returns -1, it means the target was not found.

Example
int[] numbers = { 2, 6, 13, 19, 27, 34, 48, 60 };

int result = BinarySearch(numbers, 27);

Console.WriteLine(result);

This prints:

4

because the number 27 is at index 4.

One important thing is that BinarySearch only works correctly if the array is sorted.

The time complexity is O(log n) because the search area gets smaller by half every step.

LinearSearch is normally O(n) because sometimes it needs to check every value.

I used:

lower + (upper - lower) / 2

instead of:

(lower + upper) / 2

because the first way is safer with very big numbers and can avoid integer overflow.

This basic BinarySearch can return any matching index if there are duplicate values. It does not always return the first one.

4 - Why did I get error CS7036 when calling LinearSearch?

I got this error:

error CS7036: There is no argument given that corresponds to the required parameter 'array' of 'Assignment1.LinearSearch(int[], int)'

This happened because I called:

Assignment1.LinearSearch()

without giving any values.

But my LinearSearch method needs two things.

It needs an int[] array and an int target.

So I fixed it like this:

int[] testArray = { 8, 3, 11, 7, 2, 9, 5 };

int result = Assignment1.LinearSearch(testArray, 7);

Console.WriteLine($"Result: {result}");

Now the method gets the array and also the number I want to search for, so the error was fixed.

5 - Why did my Console.WriteLine give syntax errors?

I wrote this:

Console.WriteLine($"Result: "{ result });

When I tried to build the program I got errors like CS1026, CS1002 and CS1513.

The problem was that I had an extra quote after "Result: ".

Because of this, the string ended too early and { result } was outside the string.

C# could not understand the syntax.

I changed it to:

Console.WriteLine($"Result: {result}");

Now the text and the variable are inside the same string.

6 - What errors did I have in Assignment1.cs?

I had some compile errors and also some logic errors in Assignment1.cs.

One problem was that I wrote run() instead of Run().

This matters because C# is case sensitive, and Program.cs calls:

Assignment1.Run();

so the method needed the same casing.

I also wrote Console.Writeline in some places.

It should be:

Console.WriteLine

with a capital L in Line.

There were also two tests where I used RunLinearTest, but the tests were for BinarySearch.

They should use RunBinaryTest instead.

I also had a problem with the unsorted array.

I used the value 12 instead of 13, then searched for 13, which was not inside the array.

That was not a good test because I wanted to show that BinarySearch can fail when the array is not sorted even when the target exists.

One other test expected -2 when the value was not found.

But my BinarySearch method returns -1, so the expected value also needed to be -1.

Assignment 2 – Custom Generic Stack
1 - What is CustomStack<T> and how does it work?

I asked for an explanation of a generic stack.

A stack works with LIFO, which means Last In, First Out.

The last item added is the first item removed.

The main operations are:

Push() – adds an item

Pop() – removes and returns the top item

Peek() – returns the top item without removing it

Count – shows how many items are inside

IsEmpty – shows if the stack is empty

The <T> means the stack is generic, so it can store different types like int or string.

2 - Did the first CustomStack<T> example fulfill the assignment requirements?

No.

The first example used List<T> inside the class.

The assignment says I should make the data structure myself instead of using the built-in .NET collection.

Using methods like:

items.Add()

and:

items.RemoveAt()

means that List<T> is still doing most of the real work.

The first example was also missing systematic tests and an explanation of time complexity.

3 - How did I change CustomStack<T>?

I changed the internal storage from List<T> to a normal array:

T[] items;

I also made a private method called Grow().

When the array becomes full, Grow() creates a new array with double the size.

Then it copies the old values into the new array using a loop.

This means I control the resizing myself.

4 - Why does the stack need Grow()?

The stack starts with a limited array size.

For example:

4

If I push more than four values, there is no more space in the array.

Instead of stopping, Grow() creates a bigger array.

For example:

4 → 8 → 16 → 32

This means the stack can keep growing when more items are added.

5 - What tests did I make for CustomStack<T>?

I made tests for normal cases and edge cases.

The tests included:

a new stack is empty
Push and Peek work
resizing works
Pop follows LIFO order
the stack becomes empty after removing everything
Pop throws an exception on an empty stack
Peek throws an exception on an empty stack
the stack works with strings
removing the only item works
an invalid starting capacity throws an exception

All tests passed.

6 - What bugs did I have in Assignment2.cs?

I had several bugs while writing my own version.

One problem was a nested class with the same name as the outer class.

C# does not allow that and gave error CS0542.

I also used TExceptions in one place but TException somewhere else.

The names needed to match.

I also had a test that checked:

stack.Count == 0

after one Push().

That was wrong because after one Push the count should be:

stack.Count == 1

Another test message said:

Pop on empty stack

but the test was actually testing Peek().

I also used a double backslash in a string when I wanted a new line.

I fixed the problems one at a time and tested again until everything passed.

7 - Why do Pop() and Peek() throw an exception when the stack is empty?

If the stack is empty, there is no item to remove or look at.

Because of that, Pop() and Peek() throw an InvalidOperationException.

This makes the error clear instead of returning a value that could be misunderstood.

8 - What is the time complexity of CustomStack<T>?

Pop() and Peek() are O(1).

A normal Push() is also O(1).

Sometimes Push has to resize the array.

When that happens, all items have to be copied into a bigger array, so that Push becomes O(n).

Because resizing does not happen every time, Push is still amortized O(1).

9 - What is the space complexity of CustomStack<T>?

The space complexity is O(n).

The array grows depending on how many items are stored in the stack.

There can be some unused space because the array doubles when it becomes full.

Assignment 3 – Merge Sort
1 - Why did I choose Merge Sort?

I chose Merge Sort because it is a recursive divide-and-conquer sorting algorithm.

It also has predictable time complexity of O(n log n).

2 - What is the base case in my Merge Sort?

The base case is:

if (left >= right)
return;

This means the current part of the array contains zero or one value.

A part with one value is already sorted, so the recursion can stop.

This also makes sure the recursion does not continue forever.

3 - How does Merge Sort divide the array?

The algorithm calculates the middle position:

int middle = left + (right - left) / 2;

Then it recursively sorts the left side:

MergeSort(array, left, middle);

and the right side:

MergeSort(array, middle + 1, right);

After both sides are sorted, they are combined with Merge().

4 - What does the Merge() method do?

Merge() combines two already sorted parts into one sorted part.

For example:

Left:  [12, 34]
Right: [25, 64]

The algorithm compares values from both sides and always takes the smallest available value.

The result becomes:

[12, 25, 34, 64]
5 - Why do I use temporary arrays?

I use one temporary array for the left side and one for the right side.

The values are copied into these arrays before they are merged.

This makes it possible to compare both sorted parts and safely write the result back into the original array.

The disadvantage is that this uses extra memory.

6 - What does ComparisonCount count?

ComparisonCount counts how many times two values are compared during merging.

For example:

[4] and [2]

The algorithm checks:

4 <= 2

That is one comparison.

For the required data:

[64, 34, 25, 12, 22, 11, 90]

my algorithm used:

13 comparisons
7 - What does CopyCount count?

CopyCount counts how many times a value is copied from one array position to another.

The values are first copied into the temporary arrays.

Then they are copied back into the original array.

For example:

[4, 2]

4 is copied into the left array.

2 is copied into the right array.

Then 2 and 4 are copied back.

That gives:

4 copies
8 - Why did the required data give 40 copies?

My implementation counts both types of copying.

It counts when a value is copied from the original array into a temporary array.

It also counts when a value is copied back into the original array.

Because Merge Sort performs several merge operations during the full recursion, the copies from all these steps are added together.

For the required test data the final result was:

Copies: 40
9 - Why did the sorted array have 7 comparisons but the reverse array only had 5?

The exact number of comparisons depends on how quickly one side of a merge becomes empty.

When one temporary array becomes empty, the remaining values from the other side can be copied directly.

They do not need more value comparisons.

This is why different input orders can give different comparison counts.

10 - What is the time complexity of Merge Sort?

The best case is:

O(n log n)

The average case is:

O(n log n)

The worst case is:

O(n log n)

Merge Sort still divides and merges the array even if the input is already sorted or reverse sorted.

This makes the performance predictable.

11 - Why is Merge Sort O(n log n)?

The array is divided into smaller parts again and again.

This creates about log n levels.

At each level, all n values have to be processed during merging.

So the total becomes:

O(n log n)

12 - What is the space complexity of Merge Sort?

The space complexity is O(n).

This is mainly because my Merge() method creates temporary arrays.

The recursion also uses some extra memory, but the temporary arrays are the main reason for O(n) extra space.

13 - What is one strength of Merge Sort?

One strength is that the time complexity stays O(n log n) in the best, average and worst cases.

This makes its performance predictable.

It also handles duplicate values correctly.

14 - What is one weakness of Merge Sort?

One weakness is that it needs extra memory.

My implementation creates temporary arrays when merging.

This means it uses more memory than some sorting algorithms that can sort directly inside the original array.

15 - What happens if the array is empty?

For an empty array, Sort() calls MergeSort with a right index of -1.

Then:

left >= right

is true, so the method returns immediately.

The result is:

Comparisons: 0
Copies: 0
16 - What happens if the array only has one value?

An array with one value is already sorted.

The base case is reached immediately, so no merging is needed.

For example:

[42]

gives:

Comparisons: 0
Copies: 0
17 - Does Merge Sort work with duplicate values?

Yes.

For example:

[4, 2, 4, 1, 2, 4]

becomes:

[1, 2, 2, 4, 4, 4]

The duplicate values are still kept in the array.

18 - Why did I not use Array.Sort()?

The assignment requires me to implement the sorting algorithm myself.

Using Array.Sort() would sort the array, but then I would not be implementing Merge Sort myself.

The purpose of the assignment is to understand recursion, divide and conquer, and how the sorting algorithm works.

19 - How do I know my Merge Sort works?

I tested it with:

the required data
an already sorted array
a reverse sorted array
an array with duplicates
an empty array
an array with one value

All the tests returned:

PASS

and all arrays were sorted correctly.

20 - How does input data affect Merge Sort?

The input can change the exact number of comparisons.

For example, my already sorted array and reverse sorted array did not use the same number of comparisons.

However, the overall time complexity stays O(n log n).

This means input order does not change Merge Sort as much as it can change some other sorting algorithms.



Assignment3

Question: Why did you choose Merge Sort?
Answer: I chose Merge Sort because it is a recursive divide-and-conquer algorithm, and it has predictable time complexity of O(n log n).
Question: What is the base case in your recursion?
Answer: The base case is when left >= right. Then the current part has zero or one value, so it is already sorted and the method returns.
Question: How does Merge Sort divide the array?
Answer: It finds the middle index and recursively sorts the left half and the right half.
Question: What does the Merge() method do?
Answer: Merge() takes two sorted parts of the array and combines them into one sorted part.
Question: Why do you use temporary arrays?
Answer: I use a left temporary array and a right temporary array so I can compare the values and copy them back into the original array in the correct order.
Question: What does ComparisonCount count?
Answer: It counts how many times values from the left and right temporary arrays are compared during merging.
Question: What does CopyCount count?
Answer: It counts when a value is copied into a temporary array or copied back into the original array.
Question: Why is Merge Sort O(n log n)?
Answer: The array is divided into smaller parts over about log n levels, and at every level all n values are processed during merging.
Question: What is the space complexity?
Answer: The space complexity is O(n) because Merge Sort uses temporary arrays while merging.
Question: What happens if the array is already sorted?
Answer: It still divides and merges the array, so the time complexity is still O(n log n), even though the exact number of comparisons can change.
Question: What happens with an empty array or an array with one value?
Answer: The base case stops the recursion immediately, so no comparisons or copies are needed.
Question: What is one advantage and one disadvantage of Merge Sort?
Answer: One advantage is that the worst-case time complexity is still O(n log n). One disadvantage is that it needs extra memory for the temporary arrays.
Question: Why did the reverse-sorted array have fewer comparisons than the sorted array in your test?
Answer: During some merges, one temporary array becomes empty earlier. When that happens, the remaining values are copied without more value comparisons.
Question: Why did you not use Array.Sort()?
Answer: The assignment requires me to implement the sorting algorithm myself, so using Array.Sort() would not demonstrate how Merge Sort works.
Question: How do you know your implementation works?
Answer: I tested it with the required array, a sorted array, a reverse-sorted array, duplicates, an empty array, and an array with one value. All tests passed.









Assignment 4 – Graph and Breadth-First Search
1 - What is a graph?

A graph is a data structure made of nodes and edges.

In this assignment, the stations are nodes and the connections between stations are edges.

For example:

Majorstuen -- Blindern

means Majorstuen and Blindern are connected.

2 - What is an adjacency list?

An adjacency list stores each node together with a list of its neighbors.

In my code I use:

Dictionary<string, List<string>>

The key is the station name and the list contains the stations connected to it.

For example, Majorstuen can have:

Nationaltheatret

and:

Blindern

as neighbors.

3 - Why does AddConnection() add the connection twice?

The graph is undirected.

This means a connection works both ways.

If I connect:

Majorstuen -- Blindern

then Blindern must also be connected back to Majorstuen.

So I add each station to the other station's neighbor list.

4 - Why did I make AddStation()?

AddConnection() always connects two stations.

But I also need to test an isolated station that has no connections.

Because of this, I made AddStation().

This lets me add a station to the graph without giving it any neighbors.

5 - What is BFS?

BFS means Breadth-First Search.

It is a graph traversal algorithm.

It starts at one node and first visits the nodes closest to it.

Then it continues to the next level.

I use BFS to visit all reachable stations and to find the shortest number of stops.

6 - Why does BFS use a Queue?

BFS uses a queue because a queue works with FIFO.

FIFO means First In, First Out.

The station that is added first is also removed first.

This makes BFS process the closest stations before stations that are farther away.

7 - Why do I need a visited HashSet?

A graph can contain connections that lead back to stations I already visited.

Without remembering visited stations, the algorithm could visit the same station again and again.

I use:

HashSet<string>

to store the stations that have already been discovered.

This makes sure each station is only visited once.

8 - How does Bfs() work?

First I add the start station to the queue.

I also mark it as visited.

Then I remove one station from the queue and check all its neighbors.

If a neighbor has not been visited, I mark it as visited and add it to the queue.

This continues until the queue is empty.

9 - How does ShortestStops() work?

ShortestStops() also uses BFS.

The start station gets distance 0.

When a new neighbor is found, its distance becomes:

current distance + 1

For example:

Majorstuen = 0

Nationaltheatret = 1

Stortinget = 2

Jernbanetorget = 3

Grønland = 4

So the shortest number of stops from Majorstuen to Grønland is 4.

10 - Why does BFS find the shortest number of stops?

BFS visits the graph level by level.

Stations that are one edge away are processed before stations that are two edges away.

Because of this, the first time the target is reached, BFS has found the smallest number of edges.

This works because the graph is unweighted.

11 - What does -1 mean in ShortestStops()?

My ShortestStops() method returns -1 when there is no route.

It also returns -1 if the start station or target station does not exist.

This gives me one clear value that means the route could not be found.

12 - What happens with an isolated station?

An isolated station has no connections.

If I start BFS from the isolated station, BFS only visits that station.

If I try to find a route from Majorstuen to the isolated station, the method returns -1.

13 - What happens if the start station does not exist?

The BFS method first checks if the station exists in the adjacency list.

If it does not exist, it returns an empty list.

This means the program does not crash.

For ShortestStops(), a missing start or target station returns -1.

14 - Why can the BFS visit order change?

The visit order depends on the order the neighbors are stored.

For example, Majorstuen has Nationaltheatret and Blindern as neighbors.

If Nationaltheatret was added first, it will normally be added to the queue first.

If I changed the connection order, BFS could produce a different valid visit order.

15 - What is the time complexity of BFS?

The time complexity is:

O(V + E)

V means vertices, which are the stations.

E means edges, which are the connections.

Each station is visited at most once and the connections are checked during the search.

16 - What is the space complexity of BFS?

The extra space used by BFS is O(V).

The queue can contain stations waiting to be processed.

The visited set can also contain all visited stations.

17 - Why did my IDE suggest Bfs instead of BFS?

My IDE uses C# naming conventions for methods.

It suggested:

Bfs()

instead of:

BFS()

This is a naming style warning and not a problem with the BFS algorithm.

I changed the name to Bfs() so it follows the naming convention.

18 - Why did my IDE suggest _adjacencyList?

My field was first called:

adjacencyList

The IDE suggested:

_adjacencyList

because private instance fields are often written with an underscore at the beginning.

I changed the name so it follows the project's naming rules.

19 - What errors did I have while writing Assignment4?

I had some small compile errors and spelling mistakes.

I forgot to create the queue and visited variables inside BFS before using them.

I also wrote:

Queue.Count

instead of:

queue.Count

I misspelled _adjacencyList in one place.

I also tried to use AddConnection() with only one station when I wanted to add the isolated station.

I fixed this by using:

AddStation("Isolated station");

I also had some spelling mistakes in station names and an extra = when creating the expected BFS list.

After fixing these problems, the code could compile and the tests could run.

20 - What did I test in Assignment 4?

I tested BFS from Majorstuen.

I tested the shortest distance from Majorstuen to Grønland.

I tested a route between the two branches from Ullevål stadion to Tøyen.

I tested an isolated station.

I also tested start and target stations that do not exist.

These tests help show that the normal cases and the edge cases are handled.





# Assignment 5 – Depth-First Search

## 1 - What is DFS?

DFS means Depth-First Search.

It is a graph traversal algorithm, like BFS, but instead of exploring the closest stations first, it goes as deep as possible along one path before going back.

---

## 2 - How does recursive DFS work?

The recursive method marks the current station as visited and adds it to the visit order.

Then it goes through the neighbors of the station.

If a neighbor has not been visited, the method calls itself again with that neighbor.

The recursion stops for a branch when a station has no unvisited neighbors left.

---

## 3 - How does iterative DFS work?

Instead of calling the method again, the iterative version uses a `Stack<string>`.

I push a station onto the stack. Then I pop one station at a time, add it to the visit order, and push its unvisited neighbors.

---

## 4 - Why do I push the neighbors in reverse order in iterative DFS?

A stack is LIFO, Last In, First Out.

If I push the neighbors in their normal order, the last one pushed ends up on top and gets visited first.

To make the iterative DFS match the recursive DFS order, I loop through the neighbors backwards when pushing them, so the first neighbor in the list ends up on top of the stack.

---

## 5 - Why does TransportGraph need to be a partial class?

I want to reuse the same graph from Assignment 4 instead of building it again.

By making `TransportGraph` a `partial class` in both Assignment4.cs and Assignment5.cs, I can add the DFS methods to the same class without repeating the adjacency list and the BFS methods.

Both files need to say `partial` or it will not compile.

---

## 6 - What errors did I have while writing Assignment5?

I had a few problems.

I had an extra closing parenthesis in the `if` condition inside `HasRoute`:

```csharp
if (!adjacencyList.ContainsKey(startStation)) ||
    !adjacencyList.ContainsKey(targetStation))
```

This closed the condition too early and caused a "; expected" error. I removed the extra `)`.

I also had a bug where I wrote `visited.Add(station)` twice inside the recursive helper method, instead of adding the station to `visitOrder`. Because of this, the method never used `visitOrder` at all, and the recursive DFS always returned an empty list.

The biggest bug was in `HasRoute`. I wrote:

```csharp
if (current == startStation)
    return true;
```

This compares `current` with `startStation` instead of `targetStation`. Since I push `startStation` onto the stack right before the loop, this made `HasRoute` return `true` immediately every time, no matter what the target was. This did not cause a compile error, so the tests still ran, but they were not actually testing anything correctly. I fixed it by comparing `current` with `targetStation` instead.

---

## 7 - What is the time complexity of DFS?

The time complexity is `O(V + E)`, the same as BFS.

`V` is the stations and `E` is the connections. Every station is visited once and every connection is checked.

---

## 8 - What is the stack overflow risk with recursive DFS?

Recursive DFS uses the program's own call stack for every recursive call.

If the graph is very deep, there can be too many nested calls at the same time, which can cause a stack overflow.

---

## 9 - Why does iterative DFS not have this problem?

Iterative DFS uses its own `Stack<string>` instead of the call stack.

Because it does not create a new method call for every station, it avoids the stack overflow risk that recursive DFS has.

---

## 10 - How did I test cycles?

I made a small separate graph with three stations that connect back to each other:

`A -- B`, `B -- C`, `C -- A`.

Without a visited set, DFS could loop between these stations forever.

Because both DFS versions mark a station as visited before checking its neighbors, they stop correctly and visit exactly 3 stations.

---

## 11 - How does DFS compare to BFS?

BFS uses a queue and explores level by level, so it is the right choice for finding the shortest number of stops.

DFS uses a stack or recursion and explores one path deeply before going back to try another.

DFS is useful when I only need to know if a route exists, like with `HasRoute`, not the shortest one.

Both have the same time complexity, O(V + E), but they visit stations in a different order and fit different kinds of problems.

---

## 12 - What did I test in Assignment 5?

I tested recursive and iterative DFS from Majorstuen, and checked they give the same order as each other.

I tested DFS from the isolated station.

I tested `HasRoute` between connected stations, to the isolated station, and with missing start or target stations.

I also tested a small graph with a cycle to make sure both DFS versions terminate correctly.