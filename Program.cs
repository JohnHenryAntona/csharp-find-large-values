/*
Find Larger Value Program
Demonstrates the use of Math.Max() to compare two integer values
and determine which one is larger.
*/

// Initialize the first value for comparison
int firstValue = 500;

// Initialize the second value for comparison
int secondValue = 600;

// Variable to store the larger of the two values
int largerValue;

// Use Math.Max() to find and assign the larger value
// Math.Max() returns the larger of two specified numbers
largerValue = Math.Max(firstValue, secondValue);

// Display the larger value to the console
Console.WriteLine(largerValue);