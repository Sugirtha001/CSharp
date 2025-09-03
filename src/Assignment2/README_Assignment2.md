# Assignment 2
 
## Overview:
 
These projects supports the features like:
 
- Shape Hierarchy
- Employee Hierarchy
- Banking System
 
## Architecture Overview
 
### Shape Hierarchy
- Calculates area and print details of the shape type, color and calculated area.

Key Features:

- Abstract class Shape defines common structure.
- Derived classes like Circle and Rectangle override CalculateArea().

- Calculates area and print details of the shape type, color and calculated area.

### Employee Hierarchy

- Calculates bonus and print details of the employee role, salary and thier bonus.

Key Features:

- Abstract class Employee enforces a method for bonus calculation.

- Manager and Developer classes implement role-based bonuses.
- 
### Banking System
- Performs the withdraw and deposit function for the provided account details.
Key Features:

- Abstract class BankAccount defines financial operations.

 
## Folder Structure
 
    ShapeHierarchy
            |___Shape.cs
            |___Rectangle.cs
            |___Circle.cs
            |---Program.cs
    EmployeeHierarchy
            |___Employee.cs
            |___Manager.cs
            |___Developer.cs
            |___Program.cs
    BankingSystem
            |___BankAccount.cs
            |___SavingsAccount.cs
            |___CheckingAccount.cs
            |___Program.cs
 
## Summary
 
The Console Application follows a clean, modular design.