# Assignment 13
# Collections and Generics

## Objective
- To develop a solid foundation in utilizing C# collections and generics by:
	- Explore various collection types such as arrays, lists, dictionaries, queues, and stacks.
	- Understanding the differences between generic and non-generic collections.

## Task 1 [Working with lists]
### Description
- This C# task demonstrates basic operations on a List to manage a collection of book titles.
- It includes functionality to add, remove, display books in the list.
### Implementation
- **Create List**: Initializes an empty list of book titles.
- **Add Book Title**: Adds book titles using the `Add()` method.
- **Remove Book Title**: Removes a specific book using the `Remove()` method.
- **Check Book Title**: Uses the `Contains()` method to verify if a book exists in the list.
- **Display BookTitles**: Prints all current book titles in the list.

## Task 2 [Using stacks]
### Description
- This C# task demonstrates how to use a stack to reverse a given string.
- It showcases basic stack operations such as `Push` and `Pop` to manipulate character data.
### Implementation
- **Create Stack**: Initializes a stack to hold characters.
- **Push Characters**: Adds each character of the input string to the stack.
- **Pop Characters**: Removes characters from the stack and add them to the reversed string.
- **Display Output**: Prints both the reversed strings.
 
## Task 3 [Working with queues]
### Description
- This program stores the name of people in queue and access them.
- It demonstrates basic queue operations such as `Enqueue` and `Dequeue`, and displays the persons in the queue.
### Implementation
- **Create Queue**: Initializes a queue to hold names of people.
- **Add People**: Adds people to the queue using the `Enqueue()` method.
- **Remove and display Person**: Removes the person at the front of the queue using the `Dequeue()` method and prints the name.
 
## Task 4 [Understanding dictionaries]
### Description
- This C# task shows how to use a dictionary to map student names to their grades.
- It showcases basic dictionary operations such as adding, removing, and displaying student details.
### Implementation
- **Create Dictionary**: Initializes a dictionary with student names as keys and grades as values.
- **Add Students**: Adds students and their corresponding grades using the `Add()` method.
- **Remove Student**: Removes a specific student from the dictionary using the `Remove()` method.
- **Display All**: Iterates through the dictionary and prints all student names with their grades.
 
## Task 5 [Applying Generic Collections]
### Description
This task demonstrates how to use **generic collections** in C# to enhance type safety and code reusability.
It updates previous tasks to use the following generic types:
- `List<T>` for managing a list of book titles
- `Stack<T>` for reversing a string
- `Queue<T>` for managing the queue of persons
- `Dictionary<TKey, TValue>` for managing the student details

### Generic Collections Used
#### Book List with `List<T>`
- **Type**: `List<string>`
- **Purpose**: Store and manage a collection of book titles.
- **Operations**: Add, Remove, Contains, and Display.
 
#### String Reversal with `Stack<T>`
- **Type**: `Stack<char>`
- **Purpose**: Reverse a string by pushing and popping characters.
- **Operations**: Push, Pop, and Display.
 
#### People Queue with `Queue<T>`
- **Type**: `Queue<string>`
- **Purpose**: To stores the name of people in queue and access them.
- **Operations**: Enqueue, Dequeue, and Display.
 
#### Student Grades with `Dictionary<TKey, TValue>`
- **Type**: `Dictionary<string, int>`
- **Purpose**: Map student names to their grades.
- **Operations**: Add, Remove, and Display.
 
## Task 6 [IEnumerable and IReadOnlyDictionary]
#### Task 6.1
- Create a function called SumOfElements.
- This function takes any collection of integers (like a list, array, or queue) and returns the total sum.
 
#### Task 6.2
- Create a function called GenerateDictionary.
  - It builds a regular dictionary with some key-value pair.
  - It returns the dictionary as an IReadOnlyDictionary<string, int>, which means it can't be changed after it's created.
- Create a function called PrintDictionary.
  - It takes an IReadOnlyDictionary and prints all the key-value pairs.
- When we try to modify the dictionary it fails because the IReadOnlyDictionary does not allow changes.
