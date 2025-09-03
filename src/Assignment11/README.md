## ASSIGNMENT 11 
## MEMORY MANAGEMENT

### OBJECTIVE
Memory management is a crucial aspect of any programming language, and C# is no exception. This assignment,is to explore the intricacies of memory management in C#, delving into value types and reference types, stack and heap operations, garbage collection, the IDisposable interface and the 'using' statement, and the concept of boxing and unboxing. 

### TASK 1 - Understanding Value type and Reference type
## Objective
To create value type and reference data and pass it a method and modify them and observe the changes.
## Implementation
- **Value type** are stored on the stack and passed by value.
- **Reference types** are stored on the heap and passed by reference.

## Observation
After modifying both types in a method:
- The value type remained unchanged.
- The reference type reflected the changes
Value types create copies when passed, While reference type share the memory so the changes are reflected.
![Value](Images/ValueTypeAndReferenceType.png)

## TASK 2 - Stack and Heap
## Objective
To understand how the stack and the heap work in C#.
- **Stack:** Fast memory for local variables and method calls.
- **Heap:** Used for dynamically allocated memory like arrays and objects.
## Observation
- Method with a large array consumed significant heap memory.
- Method with many local variables showed increased stack usage.
![Stack](Images/StackAndHeap.png)

## TASK 3 - Understanding Garbage Collector
## Objective
Understand how garbage collection works in C#, and how it can impact application performance.
## Implementation
- Created large number of objects using for loop.
- After the loop ended the objects are dereferenced.
- The heap memory has been increased.
- Triggered GC manually , the heap memory decreased noticeably but in process memory there was a reduction in memory but GC trigger was not shown.
## Observation
Heap memory increased during object collection; GC traces and sweeps the unreachable objects, reclaiming their memory to make space for new allocations.

![Gc](Images/GarbageCollectorMemoryDecrease.png)
![Gc](Images/GarbageCollector.png)

## TASK 4 - IDisposable interface
## Objective
To understand the purpose of the IDisposable interface, how the 'using' statement can be used to automatically dispose of objects, and how to release file resources properly. 
## Observation
- When a file is opened for writing inside a class that implements IDisposable, and used within a using block:
- The file is automatically closed and released after the block ends.
- Attempting to open the same file for reading afterward succeeds without errors.
- This confirms that the Dispose() method was called and the file handle was properly released.	

![GC](Images/IDisposable.png)