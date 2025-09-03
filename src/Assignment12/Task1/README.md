## ASSIGNMENT 12
## MEMORY OPTIMIZATION

## TASK 1:
### Objective
To identify and diagnose memory issues in a C# program  :

![Question](../Images/Code.png)

## Observation
- The loop runs infinitely and does not terminate.
- The object is always referred and is marked as long living object and in passed to Generation 2.
- Since the object maintains persistent references to memory locations, the Garbage Collector is unable to reclaim the memory.
- And the memory keeps on increasing it leads to System.OutOfMemoryException.

![HeapMemory](../Images/HeapMemory.png)
Here the heap memory goes on increasing as the loop do not terminates.

## TASK 2:
## Objective:
To fix the memory issue in the provided code snippet and implement memory management best practices. 
## Implementation:
![Resolve](../Images/ReducedHeapMemory.png)
- The loop stops after running 1000 times.
- The list is created inside the method, so it goes out of scope once the method finishes.
- In the finally block, the list is cleared, which removes references to the allocated objects.
- This allows the Garbage Collector to clean up the memory after the method ends.

## TASK 3
Given Code:
- The loop runs infinitely, the memory goes on increasing, as the list is declared outside and therefore it is always gets referred when object is created , therefore it is marked as long living object , so GC will not collect it and it leads to System.OutOfMemoryException.
After optimization
- The loop stops after running 1000 times.
- The list is created inside the method, so it goes out of scope once the method finishes.
- In the finally block, the list is cleared, which removes references to the allocated objects.
- This allows the Garbage Collector to clean up the memory after the method ends.

## TASK 4
## Reflection
# Memory Management And Optimization Concepts
 
## Value vs. Reference Types
 
- Value types (e.g., structs) are stored directly in memory and passed by copy, meaning changes inside methods don�t affect the original.
- Reference types (e.g., classes) are passed by reference, so modifications inside methods reflect outside.
- This differentiation is crucial for understanding how data behaves during method calls and memory allocation.
 
 
## Stack and Heap Allocation
- Value types are typically stored on the stack, which is fast and automatically managed.
- Reference types are stored on the heap, which is managed by the Garbage Collector (GC).
- Understanding this helps in optimizing performance and memory usage, especially in high-load applications.
 
 
## Garbage Collection (GC)
- GC automatically reclaims memory occupied by unreachable objects.
- However, it doesn't guarantee immediate cleanup.
- Manual triggering using GC.Collect() can force collection but is discouraged in production due to performance costs.
- Profiling tools show how GC affects heap memory and application behavior.
 
 
## IDisposable and Resource Management
- Implementing IDisposable allows deterministic cleanup of unmanaged resources like file handles.
- The using statement ensures that Dispose() is called automatically, preventing resource leaks and improving reliability.
 
 
## Memory Optimization and Exception Handling
- Uncontrolled allocation of large objects can lead to OutOfMemoryException.
- Best practices include limiting allocations, dereferencing unused objects, and using exception handling to maintain application stability.
- Manual cleanup and GC triggering can help in demonstration scenarios.