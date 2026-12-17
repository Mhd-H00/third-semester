# Assignment 1 – Linear Search and Binary Search

## Purpose

The purpose of this assignment is to test two search algorithms, Linear Search and Binary Search, and compare how they work.

I also count how many comparisons they use, so I can see which one is more efficient.

## Implementation

LinearSearch starts from the beginning of the array and checks the values one by one.

If it finds the target, it returns the index where the target is. If it does not find it, it returns -1.

BinarySearch works different. The array has to be sorted first. It checks the value in the middle, and then it decides if it should continue on the left side or the right side.

Because it removes half of the values every time, it is normally faster than LinearSearch.

In my BinarySearch code, if it finds the target, it also keeps checking a bit more to the left. I did this because if there are duplicate values, I want to get the first position of the value.

## Comparison counting

I count one comparison every time a value from the array is compared with the target.

This happens inside the CompareToTarget method.

I am not counting the loop conditions or checking indexes.

## Test results

I tested both search methods with different values.

For LinearSearch, I tested with 7 and 42.

For BinarySearch, I tested with 13 and 4.

I also tested some other cases, like empty array, only one value in the array, values outside the range, and duplicate values.

All the tests passed.

For the duplicate test, BinarySearch also returned the first position of the number.

## Unsorted data test

I also tried to use BinarySearch on an array that was not sorted.

The number 13 was in the array at index 1, but BinarySearch returned -1.

This happened because BinarySearch only works good when the array is sorted.

It uses the middle value to decide which side it should remove. If the array is not sorted, it can remove the wrong side and miss the value.

This test shows why it is important to have sorted data when using BinarySearch.

## Time complexity

LinearSearch has best case O(1), if the target is the first value.

The worst case is O(n), because it maybe needs to check every value in the array.

BinarySearch also has best case O(1), if the target is already in the middle.

The worst case is O(log n), because it cuts the search area in half every step.

In my test, LinearSearch used 4 comparisons to find 7.

BinarySearch used 3 comparisons to find 13.

With a small array, the difference is not so big. But if the array has a lot of values, BinarySearch will be much faster.

## When is sorting worth it?

Sorting the array also takes some time.

If I only need to search one time, I think LinearSearch can be easier because I do not need to sort anything first.

But if I need to search the same array many times, it is better to sort it one time and then use BinarySearch.

Then the searches after that can be faster.

# Assignment 2 – Custom Generic Stack

## Purpose

The purpose of this assignment is to make my own generic data structure without using the built-in .NET version.

I chose to make a stack, called CustomStack<T>.

## What is a stack?

A stack works with LIFO, that means Last In, First Out.

The last item I put in is always the first item that comes out again.

I think about it like a stack of plates. If I put a new plate on top, I have to remove that plate first before I can take the ones under it.

A stack is useful for things like undo in a program, browser history, checking expressions, or going back in Depth-First Search.

## Implementation

I made the stack generic, so it can store different types like int or string. This works because of the <T>.

Inside, I store the items in a normal array, T[] items. I did not use the built-in Stack<T>, because the assignment says I have to make my own version.

The API has these operations:

Push(item) – adds an item on top of the stack

Pop() – removes and returns the top item

Peek() – returns the top item without removing it

Count – how many items are in the stack

IsEmpty – true if the stack has no items

## Handling empty stack

If Pop() or Peek() is called when the stack is empty, both throw an InvalidOperationException.

I did this because it does not make sense to remove or look at an item when there is nothing there, and I want the program to fail clearly instead of doing something wrong silently.

## Resizing

The array starts with a small size (4 by default). When Push is called and the array is already full, the array size gets doubled automatically. I made this inside a method called Grow().

This means the stack can keep growing when I push more items, without me having to decide the size before.

## Demonstration and tests

I made a short demonstration that pushes some strings and shows Count, Peek and Pop working together.

I also made systematic tests for normal cases and edge cases. This includes:

a new stack is empty

Push and Peek work correctly

the stack resizes correctly when it becomes full and still works after

Pop removes items in the correct LIFO order

the stack becomes empty again after removing everything

Pop and Peek both throw an exception on an empty stack

the stack also works with strings, not only int

removing the only element in the stack works correctly

an invalid starting capacity (0) throws an exception

All tests passed.

## Time complexity

Push, Pop and Peek are normally O(1), because they only work with the top of the array.

But sometimes Push has to resize the array first. That one Push becomes O(n), because every item has to be copied into the new bigger array. This does not happen every time, only when the array is full.

Because the resizing does not happen on every Push, the average cost over many Push operations is still O(1). This is called amortized O(1).

## Space complexity

The space complexity is O(n), because the array grows with the number of items I store.




# Assignment 3 – Merge Sort

## Purpose

The purpose of this assignment is to implement a recursive sorting algorithm based on divide and conquer.

I chose Merge Sort.

The algorithm sorts an `int[]` in ascending order without using `Array.Sort`, LINQ, or other built-in sorting.

## What is Merge Sort?

Merge Sort works by dividing the array into smaller parts.

It keeps dividing until each part only has one value.

Then the parts are merged back together in sorted order.

For example:

[4, 2, 7, 1]

becomes:

[4, 2] and [7, 1]

then:

[4] [2] [7] [1]

and finally:

[2, 4] and [1, 7]

which becomes:

[1, 2, 4, 7]

## Base case and recursion

The base case is when the current part has zero or one value.

```csharp
if (left >= right)
    return;
```

A part with one value is already sorted, so the recursion stops there.

The method finds the middle of the array and recursively sorts the left side and the right side.

After that, `Merge()` combines the two sorted parts.

## Merge

The `Merge()` method uses two temporary arrays.

One stores the left side and one stores the right side.

The values are compared, and the smallest value is copied back into the original array.

This continues until both parts have been merged.

## ComparisonCount

`ComparisonCount` counts how many times two values are compared.

For example:

[4] and [2]

The algorithm checks:

4 <= 2

That is one comparison.

For the required test data, the algorithm used 13 comparisons.

## CopyCount

`CopyCount` counts how many times a value is copied.

The values are first copied into the temporary arrays and then copied back into the original array.

For example, with:

[4, 2]

4 and 2 are copied into the temporary arrays, and then copied back in sorted order.

That gives 4 copies in total.

For the required test data, the algorithm used 40 copies.

## Tests

I tested the algorithm with:

the required data

an already sorted array

a reverse sorted array

an array with duplicates

an empty array

an array with one value

All tests passed.

The required data:

[64, 34, 25, 12, 22, 11, 90]

was sorted into:

[11, 12, 22, 25, 34, 64, 90]

## Time complexity

Merge Sort has a time complexity of O(n log n).

Best case: O(n log n)

Average case: O(n log n)

Worst case: O(n log n)

Even if the array is already sorted or reverse sorted, Merge Sort still divides and merges the array in the same way.

## Space complexity

The space complexity is O(n).

This is because I use temporary arrays inside `Merge()`.

The recursion also uses some extra memory, but the main extra memory comes from the temporary arrays.

## Strengths and weaknesses

A strength of Merge Sort is that the performance is predictable.

It stays O(n log n) even if the input is already sorted or reverse sorted.

It also handles duplicate values correctly.

A weakness is that it needs extra memory because of the temporary arrays.

The input data can change the exact number of comparisons, but it does not change the overall time complexity.

## Result

The algorithm sorts all the test arrays correctly.

The recursion stops correctly, the edge cases work, and the counters show how many comparisons and copies the algorithm uses.



# Assignment 4 – Graph and Breadth-First Search

I moved the stations and connections out of Assignment4.cs into a separate file called `TransportRoutes.cs`. Its `BuildGraph()` method creates a new `TransportGraph`,

adds the shared routes and the isolated station, and returns the graph. In `Assignment4.Run()`, I now use `TransportRoutes.BuildGraph()` instead of adding the routes directly in Assignment 4.

The graph data (`adjacencyList`), `AddStation()` and `AddConnection()` are still in the `TransportGraph` partial class in `Assignment4.cs`; `TransportRoutes.cs` only sets up the network.








## Purpose

The purpose of this assignment is to make a small transport network using a graph.

The stations are nodes and the connections between the stations are edges.

I use Breadth-First Search, or BFS, to visit the stations and to find the shortest number of stops between two stations.

## Graph

I store the graph using an adjacency list:

`Dictionary<string, List<string>>`

Each station has a list of the stations it is connected to.

For example, Majorstuen is connected to Nationaltheatret and Blindern.

The graph is undirected, so every connection works both ways.

If I connect Majorstuen and Blindern, Majorstuen has Blindern as a neighbor and Blindern also has Majorstuen as a neighbor.

## AddConnection

The `AddConnection()` method adds two stations to the graph if they do not already exist.

Then it adds the connection in both directions.

I also made an `AddStation()` method so I can add a station without connecting it to anything.

I use this for the isolated station test.

## Breadth-First Search

The `Bfs()` method starts from one station and visits all stations that can be reached from it.

I use a `Queue<string>` because BFS works with FIFO, which means First In, First Out.

The first station added to the queue is also the first one removed.

I also use a `HashSet<string>` to remember which stations have already been visited.

This makes sure a station is not visited more than once.

## BFS order

I run BFS from Majorstuen.

With the order I added the connections, the visit order is:

Majorstuen

Nationaltheatret

Blindern

Stortinget

Forskningsparken

Jernbanetorget

Ullevål stadion

Grønland

Tøyen

The order can change if the neighbors are stored in a different order.

## Shortest number of stops

I made a method called `ShortestStops()`.

It uses BFS and stores the distance from the start station.

The start station has distance 0.

Every new station gets the distance of the previous station plus 1.

For example:

Majorstuen -> Nationaltheatret -> Stortinget -> Jernbanetorget -> Grønland

This gives 4 stops.

The method returns `-1` if there is no route or if one of the stations does not exist.

## Tests

I tested:

BFS from Majorstuen

Majorstuen to Grønland

Ullevål stadion to Tøyen

a route to an isolated station

BFS from an isolated station

a missing start station

a missing target station

The shortest distance from Majorstuen to Grønland is 4.

The shortest distance from Ullevål stadion to Tøyen is 8.

The isolated station cannot be reached from the rest of the graph.

## Time complexity

The time complexity of BFS is:

`O(V + E)`

`V` is the number of vertices, or stations.

`E` is the number of edges, or connections.

Each station is visited at most once and the connections are checked while searching.

## Why BFS finds the shortest route

BFS searches one level at a time.

It first checks stations that are one edge away, then two edges away, then three, and so on.

Because the queue uses FIFO, the closest stations are processed first.

This means BFS finds the shortest number of stops in an unweighted graph.

## Space complexity

The space complexity is O(V).

The queue and the visited set can contain several stations while the search is running.

The graph itself also uses memory to store the stations and their connections.

## Result

The graph stores the transport network correctly.

BFS visits all reachable stations once.

The shortest path method finds the shortest number of stops.

The program also handles isolated stations, missing stations and routes that do not exist.



# Assignment 5 – Depth-First Search


I changed `Assignment5.Run()` to call `TransportRoutes.BuildGraph()` so Assignment 4 and Assignment 5 use the same station and connection definitions from `TransportRoutes.cs`.

I removed the old `BuildGraph()` method from `Assignment5.cs` to avoid storing the same routes twice. Each call creates its own `TransportGraph`, so the assignments do not share a single mutable graph instance.

I kept the DFS methods in the `TransportGraph` partial class in `Assignment5.cs`; the graph storage and connection methods remain in `Assignment4.cs`.






## Purpose

The purpose of this assignment is to reuse the graph from Assignment 4 and explore it with Depth-First Search, or DFS.

I implemented both a recursive version and an iterative version, and I compare both of them with BFS.

## What is DFS?

DFS goes as deep as possible along one path before going back and trying another path.

This is different from BFS, which explores the closest stations first before going further away.

## Recursive DFS

The recursive method marks the current station as visited and adds it to the visit order.

Then it goes through every neighbor of the current station.

If a neighbor has not been visited, the method calls itself again on that neighbor.

Base case: the recursion stops for a branch when there are no unvisited neighbors left. A missing start station is also handled before the recursion starts, so the method just returns an empty list.

Recursive step: the current station is marked visited, added to the visit order, and then the method calls itself for every unvisited neighbor.

## Iterative DFS

The iterative version does the same thing, but without using recursive method calls.

Instead I use a `Stack<string>`.

I push the start station onto the stack. Then, while the stack is not empty, I pop one station, add it to the visit order, and push its unvisited neighbors.

## Why I push neighbors in reverse order

A stack works with LIFO, which means Last In, First Out.

If I pushed the neighbors in their normal order, the last neighbor in the list would end up on top of the stack and get visited first, which is the opposite of what I want.

So I loop through the neighbors backwards when pushing them. This way the first neighbor in the list ends up on top of the stack, and the iterative DFS gets the same order as the recursive DFS.

## HasRoute

I chose `HasRoute` as my extension.

It checks if there is a route between two stations using DFS with a stack.

It returns `true` if the target station is reached, and `false` if the stack becomes empty without finding it, or if the start or target station does not exist.

## Tests

I tested:

recursive DFS from Majorstuen

iterative DFS from Majorstuen

that recursive and iterative DFS give the same order

DFS from the isolated station

HasRoute between stations that are connected

HasRoute to the isolated station, which should be false

HasRoute with a missing start or target station

a small graph with a cycle, A -- B -- C -- A

All tests passed.

## Cycles

For the cycle test I made a small graph with three stations that connect back to each other.

Without a visited set, this could make the program loop forever.

Because I mark every station as visited before I check its neighbors, both DFS versions stop correctly and visit exactly 3 stations.

## Time complexity

DFS has a time complexity of `O(V + E)`.

`V` is the number of stations and `E` is the number of connections.

Every station is visited once, and every connection is checked during the search.

## Recursive DFS and stack overflow

Recursive DFS uses the program's own call stack.

If the graph is very deep, this can cause a stack overflow, because there would be too many nested method calls at the same time.

## Why iterative DFS does not have this problem

Iterative DFS uses its own `Stack<string>` instead of the call stack.

Because of this, it does not add a new method call for every station, so it does not have the same stack overflow risk as the recursive version.

## Space complexity

The extra space used by DFS is O(V).

The visited set can hold up to all the stations, and the stack (or the call stack for the recursive version) can also hold several stations at once.

## BFS compared to DFS

BFS uses a queue and explores level by level, so it finds the closest stations first.

DFS uses a stack or recursion and explores one path fully before going back to try another path.

BFS is the right choice when I need the shortest number of stops, like in Assignment 4.

DFS is useful when I only need to know if a route exists, like with `HasRoute`, or when I want to explore a path deeply.

Both have the same time complexity, O(V + E), but they visit the graph in a different order and are useful for different kinds of problems.

## Result

Both DFS versions visit every reachable station correctly and give the same order.

The isolated station, the missing station case, and the cycle are all handled correctly.

`HasRoute` correctly finds routes when they exist and correctly returns false when they do not.
