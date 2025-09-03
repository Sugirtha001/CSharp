# Assignment 10

### 1. What is  .NET platform is and its primary purpose?
- .NET is an open source platform developed by Microsoft to build applications.
- It can run program in multiple language.
- It provides automatic memory management via Garbage Collector.

##### Primary purpose 
Primary purpose of .NET is to build  secure and robust applications across different platforms . It includes 
- Cross-Platform Development -- .NET can run on multiple OS including - Windows,Linux,MacOS
- Security -- Built-in features like code access security

### 2. What are the key components of the .NET platform? 
- Runtime -- executes application code.
- Libraries -- provides utility functionality like JSON parsing.
- Compiler -- compiles C# (and other languages) source code into (runtime) executable code.
- SDK and other tools -- enable building and monitoring apps with modern workflows.
- App stacks -- like ASP.NET Core and Windows Forms, that enable writing apps.

### 3. Differentiate between the Common Language Runtime (CLR) and the Common Type System (CTS) in .NET.
| CLR|CTS|
|-----|---|
|CLR responsible for loading and executing the code written in many languages.|CTS defines how the data type are stored in CLR|
| CLR allows common runtime or execution time for all the languages supported by .NET.|CLR has its own data types which are common to all programming languages.|

###### CLR
- In C#, the C# compiler, converts the source into Intermediate language (that is the byte code) which is platform independent. 
- The CLR then uses Just In Time compiler in it to covert the Intermediate language into machine code.
- CLR manages memory through Garbage Collector.
- As the name suggests the CLR responsible for loading and executing the code written in many languages.
- CLR supports cross language integration through CLS -Cross Language Specification.
- CLS defines a set of rules to allow language integration
- Managed Code : The code that is managed by CLR is called as managed code.
- Unmanaged Code : Languages unsupported by .NET such as C++ are not converted into IL, it is directly converted into machine language by OS without CLR 

###### CTS

- .NET supports many programming language. Each programming language have different data types.
- CLR has its own data types which are common to all programming languages.
- At the time of compilation, all language-specific data types are converted into CLR’s data type.
- This data type system of CLR is common to all .NET Supported Programming languages and this is known as the Common Type System (CTS) in .NET Framework

### 4. What is the role of the Global Assembly Cache (GAC) in .NET? 
Every system which have CLR contains GAC . 
It is used to store the assemblies of several that are intended to be shared by several applications on the machine.
- Shared Location for assemblies
- Strong Naming requirement
- Performance and centralized Servicing.

### 5. Difference between value type and reference type.
| Value Type | Reference Type|
|------------|---------------|
|Allocation is done on stack | Allocation is done on heap|
|Data with predefined memory are called as value type |Data when the memory required is not defined|
|Memory size is known at compile time | Memory size is known at run time|
|A Value type contains the data at thee stack|Reference type contains the address of heap at the stack|
|Example: int, bool , struct|Example:class|

### 6. Describe the concept of garbage collection on .NET and its advantages. 
- Garbage Collection [GC] is an efficient memory management technique used in .NET
- It is responsible for memory managing and free up the memory space the application is not using the particular memory.
- GC periodically scans the application's memory and identifies the memories being used and not. Objects that are no longer  being used are marked for GC.

There are 3 heap generation in GC
##### Gen 0:
- It contains the short lived objects and GC frequently scans here.
- Frequency of garbage collection is higher in Gen 0.

##### Gen 1:
- Objects that are not released in a garbage collection run, then these objects get moved to generation 1. 
- The objects in this generation are a sort of buffer between the short-lived objects in Generation 0 and the long-lived objects in Generation 2.

##### Gen 2:
-  Objects that are not released in Gen 1, are moved to generation 2.
- The objects in generation 2 are long lived as they remain in the heap memory for the whole process duration.

##### Advantages of GC:
- When a class object is created at runtime, a certain memory space is allocated to it in the heap memory. However, after all the actions related to the object are completed in the program, the memory space allocated to it is a waste as it cannot be used. In this case, garbage collection is very useful as it automatically releases the memory space after it is no longer required. 

##### Conditions to trigger GC:
- Low physical memory
- Manually calling GC by methods

### 7. Globalization and Localization feature in .NET
###### Globalization 
The process of making an app support different language.
###### Localization 
The process of customing a global app for specific language.

### 8. Explain the role of Common Intermediate Language (CIL) and Just-In-Time (JIT) compilation in the .NET framework.

<code>Common Intermediate Language (CIL)</code> also called as Microsoft Intermediate Language (MIL) , is a set of instructions generated by compiler from the source code.
The source code of any language is converted into an intermediate language by that specific language compiler.
The CIL further needs to be converted into machine code this operation is done with the help of <code>Just In Time compiler</code>.

