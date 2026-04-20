# Technical Documentation

**Course:** CPE 223/L - Software Design  
**Module:** LABORATORY EXERCISE 2 - Data Structures and Recursion  
**Author:** DarylNo0bMaster69  

---

##  Objectives
* Understand recursion and implement it in C#.
* Implement recursive functions for tasks such as factorial and Fibonacci sequences.
* Visualize recursive operations in WinForms.
* Use Git Flow to manage your project.

##  Materials
* Laboratory manual
* 1 Computer Set
* Visual Studio IDE

##  Introduction
This week focuses on two fundamental concepts in programming: data structures and recursion. Recursion is a programming technique where a function calls itself to solve smaller instances of a problem, while data structures help organize and store data efficiently. By combining both concepts, we can tackle complex problems such as calculating the factorial of a number, finding the Fibonacci sequence, or recursively summing elements of an array. In this sprint, you will implement recursive algorithms using C#, visualize the results using a WinForms GUI, and manage your project code using Git Flow.

---

##  Task Summaries

### Task 1. Recursive Factorial Implementation
Successfully implemented the recursive mathematical operation for factorial `n! = n * (n-1)!` with a base case of `0! = 1`. A WinForms GUI was created with a TextBox for input, a Button to trigger the calculation, and a Label to display the result.

### Task 2. Sum of Array Elements Using Recursion
Developed a WinForms interface to accept a comma-separated list of numbers. Created a recursive function that parses the array and sums its elements by adding the current element to the recursive sum of the remaining array.

### Task 3. Student Challenge
1. **Recursive Fibonacci Sequence:** Implemented a function to return the nth Fibonacci number, utilizing proper base cases (0 and 1) to prevent stack overflow errors, and connected it to the WinForms UI.
2. **Recursive Power Calculation:** Created a recursive function `x^n` taking a base and exponent from the user, returning the calculated power through recursive multiplication.

### Task 4. Git Flow Integration
Successfully utilized the Visual Studio Git status bar to create and check out a new feature branch named `features/week2` branching off the `master` branch to isolate this week's code changes.
