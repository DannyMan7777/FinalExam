/* 
 * Class: CSCI-1250-002
 * Assignment: FINAL EXAM
 * Programmer's Name: Daniel McKinney
 * Date: Wednesday, December 2, 2026
 */

//Calls
/*
Question1();
System.Console.WriteLine();

Question2();
System.Console.WriteLine();

Question3();
System.Console.WriteLine();

Question4();
System.Console.WriteLine();

Question5();
System.Console.WriteLine();

Question6();
System.Console.WriteLine();

Question7();
System.Console.WriteLine();

Question8();
System.Console.WriteLine();

Question9();
System.Console.WriteLine();

Question10();
System.Console.WriteLine();

Question11();
System.Console.WriteLine();

Question12();
System.Console.WriteLine();

Question13();
System.Console.WriteLine();

Question14();
System.Console.WriteLine();
*/
Question15();
System.Console.WriteLine();

//Methods
/*
static void Question1()
{
    System.Console.WriteLine("Good luck on the final exam!");
    System.Console.WriteLine("Remember: \"Read every question carefully.\"");
    System.Console.WriteLine("Do your best work.");
}

static void Question2()
{
    string movieTitle = "Space Quest";
    int releaseYear = 2024;
    double rating = 4.5;
    bool isAvailable = false;
    System.Console.WriteLine($"Title: {movieTitle}");
    System.Console.WriteLine($"Year: {releaseYear}");
    System.Console.WriteLine($"Rating: {rating}");
    System.Console.WriteLine($"Available: {isAvailable}");
}

static void Question3()
{
    System.Console.Write("What is your name? ");
    string userName = Console.ReadLine();
    System.Console.Write("What is your favorite number? ");
    string numberInput = Console.ReadLine();
    int favoriteNumber = Int32.Parse(numberInput);
    System.Console.WriteLine($"Hello, {userName}! Your favorite number doubled is {favoriteNumber * 2}.");
}

static void Question4()
{
    System.Console.Write("How many batches of cookies are there? ");
    int numberBatches = Int32.Parse(Console.ReadLine());
    System.Console.Write("How many cookies are in each batch? ");
    int cookiesPerBatch = Int32.Parse(Console.ReadLine());
    System.Console.Write("How many students are there? ");
    int numberStudents = Int32.Parse(Console.ReadLine());

    int numberCookies = numberBatches * cookiesPerBatch;
    int cookiesPerStudent = numberCookies / numberStudents;
    int leftoverCookies = numberCookies % numberStudents;

    System.Console.WriteLine($"Number of batches: {numberBatches}");
    System.Console.WriteLine($"Cookies per batch: {cookiesPerBatch}");
    System.Console.WriteLine($"Number of students: {numberStudents}");
    System.Console.WriteLine($"Total cookies: {numberCookies}");
    System.Console.WriteLine($"Each student gets: {cookiesPerStudent}");
    System.Console.WriteLine($"Cookies left over: {leftoverCookies}");
}

static void Question5()
{
    System.Console.Write("What is the length of leg a? ");
    double legA = Int32.Parse(Console.ReadLine());
    System.Console.Write("What is the length of leg b? ");
    double legB = Int32.Parse(Console.ReadLine());
    double hypotenuse = Math.Sqrt(Math.Pow(legA, 2) + Math.Pow(legB, 2));

    System.Console.WriteLine($"Side a: {legA}");
    System.Console.WriteLine($"Side b: {legB}");
    System.Console.WriteLine($"Hypotenuse: {Math.Round(hypotenuse, 2)}");
}

static void Question6()
{
    System.Console.Write("What is the temperature outside? ");
    double temperature = double.Parse(Console.ReadLine());

    System.Console.WriteLine($"Temperature: {temperature}");

    if (temperature >= 85)
    {
        System.Console.WriteLine("It is hot outside.");
    }
    else if (temperature >= 70)
    {
        System.Console.WriteLine("It is warm outside.");
    }
    else if (temperature >= 50)
    {
        System.Console.WriteLine("It is cool outside.");
    }
    else
    {
        System.Console.WriteLine("It is cold outside.");
    }
}

static void Question7()
{
    System.Console.Write("What hour of the day is it (0-23)? ");
    int hour = Int32.Parse(Console.ReadLine());

    System.Console.WriteLine($"Hour of the day (0 to 23): {hour}");

    if (hour >= 9 && hour < 17)
    {
        System.Console.WriteLine("The store is open.");
    }
    else
    {
        System.Console.WriteLine("The store is closed.");
    }
    if (hour < 6 || hour >= 22)
    {
        System.Console.WriteLine("It is a quiet time.");
    }
    else
    {
        System.Console.WriteLine("It is a busy time.");
    }
}

static void Question8()
{
    System.Console.Write("Enter a number: ");
    int total = Int32.Parse(Console.ReadLine());;
    int numbers = 1;
    while(total < 100)
    {
        System.Console.Write("Enter a number: ");
        total += Int32.Parse(Console.ReadLine());
        numbers++;
    }
    System.Console.WriteLine($"You reached {total} after {numbers} numbers.");
}

static void Question9()
{
    System.Console.Write("Enter a whole number: ");
    int number = Int32.Parse(Console.ReadLine());
    int[] multipleFactors = {1, 2, 3, 4, 5};

    System.Console.WriteLine($"Multiples of {number}:");
    for(int i = 0; i < multipleFactors.Length; i++)
    {
        System.Console.WriteLine(number * multipleFactors[i]);
    }
}

static void Question10()
{
    string userInput;
    do
    {
        System.Console.Write("Enter a name: ");
        string name = Console.ReadLine();

        System.Console.WriteLine($"Hello, {name}!");
        System.Console.Write("Another name? (y/n): ");
        userInput = Console.ReadLine();
    } while(userInput == "y");
    System.Console.WriteLine("Done!");
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = Int32.Parse(Console.ReadLine());
    System.Console.Write("How many coulmns? ");
    int columns = Int32.Parse(Console.ReadLine());
    for(int i = 0; i < rows; i++)
    {
        for(int j = 0; j < columns; j++)
        {
            System.Console.Write("#");
        }
        System.Console.WriteLine();
    }
}

static void Question12()
{
    System.Console.Write("Distance in miles: ");
    double miles = double.Parse(Console.ReadLine());
    double kilometers = MilesToKilometers(miles);

    System.Console.WriteLine($"{miles} miles is {kilometers:F1} kilometers.");
}

static double MilesToKilometers(double miles)
{
    double kilometers = miles * 1.609;
    return kilometers;
}

static void Question13()
{
    int[] scores = new int[5];

    for(int i = 0; i < scores.Length; i++)
    {
        System.Console.Write($"Enter score {i + 1}: ");
        scores[i] = Int32.Parse(Console.ReadLine());
    }

    int highestScore = 0;
    for(int i = 0; i < scores.Length; i++)
    {
        if(highestScore < scores[i])
        {
            highestScore = scores[i];
        }
    }

    System.Console.WriteLine($"Highest score: {highestScore}");
}

static void Question14()
{
    System.Console.Write("First name: ");
    string firstName = Console.ReadLine().Trim().ToUpper();
    System.Console.Write("Last name: ");
    string lastName = Console.ReadLine().Trim().ToUpper();

    string initials = firstName.Substring(0, 1) + lastName.Substring(0, 1);
    string fullName = firstName + " " + lastName;
    int nameLength = firstName.Length + lastName.Length;

    System.Console.WriteLine($"Initials: {initials}");
    System.Console.WriteLine($"Full name: {fullName}");
    System.Console.WriteLine($"Letters in name: {nameLength}");
}
*/

string projectFolder = Path.GetFullPath(
Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
Directory.SetCurrentDirectory(projectFolder);
const string SCORES_FILE = "scores.txt";

static void Question15()
{
       
    string[] scores = new string[3];

    for(int i = 0; i < scores.Length; i++)
    {
        System.Console.Write($"Score {i + 1}: ");
        scores[i] = Console.ReadLine();
    }

    File.WriteAllLines(SCORES_FILE, scores);
    System.Console.WriteLine($"Saved to {SCORES_FILE}. Here is what the file contains:");
    
    scores = File.ReadAllLines(SCORES_FILE);
    int total = 0;
    for(int i = 0; i < scores.Length; i++)
    {
        System.Console.WriteLine(scores[i]);
        total += Int32.Parse(scores[i]);
    }
    System.Console.WriteLine($"Total: {total}");
}

