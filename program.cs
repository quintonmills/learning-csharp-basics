
using System.ComponentModel;

Console.WriteLine("Enter a whole number!");

int myNumber = 0;
string userInput = Console.ReadLine();
myNumber = int.Parse(userInput);

Console.WriteLine("enter a number to add by");
string secondNumber = Console.ReadLine();
int parsedNumnber = int.Parse(secondNumber);
int additionCalculation = parsedNumnber + myNumber;
//string concatination
Console.WriteLine("your evaluated total is: " + additionCalculation);
//string interpolation
Console.WriteLine($"the evaluated total is {additionCalculation}");
Console.ReadKey();
