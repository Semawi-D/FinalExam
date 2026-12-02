


using System.Globalization;
using System.Runtime.InteropServices.Marshalling;

Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
Question10();
Question11();
Question12();


static void Question1(){
    Console.WriteLine("Welcome to CSCI1250!");
     Console.WriteLine("My motto is \"Practice makes progress.\"");
     Console.WriteLine("Time to write some code.");
     Console.WriteLine("");
}


static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
    Console.WriteLine($"Item: {itemName}");
    Console.WriteLine($"Quantity: {quantity}");
    Console.WriteLine($"Price: {price}");
    Console.WriteLine($"In stock: {inStock}");
    Console.WriteLine("");
}
 


static void Question3()
{
    Console.Write("What is your name? ");
   string name = Console.ReadLine();
   Console.Write("How old are you? ");
   int age = int.Parse(Console.ReadLine());
   Console.WriteLine($"Hello, {name}! Next year you will be {age + 1}.");
   Console.WriteLine("");
}



static void Question4()
{
    Console.Write("First whole number: ");
    int firstNumber = int.Parse(Console.ReadLine());
    Console.Write("Second whole number: ");
    int secondNumber = int.Parse(Console.ReadLine());
    Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
    Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
    Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
    Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
    Console.WriteLine($"{firstNumber} % {secondNumber} = {firstNumber % secondNumber}");
    Console.WriteLine("");
}

static void Question5()
{
    Console.Write("Radius of circle: ");
    int radius = int.Parse(Console.ReadLine());
    double area = Math.PI*Math.Pow(radius,2);
    Console.WriteLine($"Area: {Math.Round(area,2)}");
    Console.WriteLine("");
}

static void Question6()
{
    Console.Write("Enter your score: ");
    int score = int.Parse(Console.ReadLine());
    string grade;
    if (score >= 90)
    {
        grade = "A";
    }
    else if (score >= 80)
    {
        grade = "B";
    }
    else if (score >= 70)
    {
        grade = "C";
    }
    else if (score >= 60)
    {
        grade = "D";
    }
    else
    {
        grade = "F";
    }
    Console.WriteLine($"Your grade is {grade}.");
    Console.WriteLine("");
}
static void Question7()
{
    Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine());
    if (age >= 13 && age <= 19)
    {
        Console.WriteLine("You are a teenager.");
        Console.WriteLine("You pay regular ticket price.");
    }
    else
    {
        Console.WriteLine("You are not a teenager.");
        Console.WriteLine("You get the discount ticket price.");
    }
    Console.WriteLine("");
}

static void Question8()
{
    Console.Write("Enter the magic word: ");
        string word = Console.ReadLine();
        int attempts = 1;

        while (word != "please")
        {
            Console.Write("Try again: ");
            word = Console.ReadLine();
            attempts++;
        }

        Console.WriteLine($"Correct! It took you {attempts} attempts.");
        Console.WriteLine("");
}

static void Question9()
{
    Console.Write("Enter a positive whole number: ");
    int num = int.Parse(Console.ReadLine());
    int sum = 0;
    for (int i = 1; i <=10; ++i)
    {
        sum += i;
    }
    Console.WriteLine($"The sum of the numbers from 1 to {num} is {sum}.");
    Console.WriteLine("");
}

static void Question10()
{
    string ans;
    do{ 
    Console.Write("Enter a number: ");
    double num = double.Parse(Console.ReadLine());
    Console.WriteLine($"{num} doubled is {num*2}.");
    Console.Write("Go again? (y/n): ");
    ans = Console.ReadLine();
    } while (ans == "y");
    Console.WriteLine("Goodbye!");
    Console.WriteLine("");
}

static void Question11()
{
    Console.Write("How many rows? ");
        int rows = int.Parse(Console.ReadLine());

        for (int i = 1; i <= rows; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        Console.WriteLine("");
}
static double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9.0 / 5.0) + 32;
    }
static void Question12()
{
    Console.Write("Temperature in Celsius: ");
        double celsius = double.Parse(Console.ReadLine()!);

        double fahrenheit = CelsiusToFahrenheit(celsius);
        Console.WriteLine($"{celsius} Celsius is {fahrenheit:F1} Fahrenheit.");
}