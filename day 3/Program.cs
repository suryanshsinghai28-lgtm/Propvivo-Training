using Microsoft.VisualBasic;

int a = 78;
//if  (ATTENDANCE >= 75)
//{
//    Console.WriteLine("Eligible for exam");
//}
//else
//{
//    Console.WriteLine("Attendance shortage");
//}

//Ternanry

//string status = (a >= 75) ? "Pass" : "Detained";
//Console.WriteLine("Your are " + status);

//var name = "Tushar Tailor";
//Console.WriteLine($"Hello {name}");

//for(int i=1; i<=3; i++)
//{
//    Console.WriteLine($"Attmept {i}");
//}

//While Loop

//var battery = 10;
//while (battery > 0)
//{
//    Console.WriteLine($"Your battery percentage is {battery}");
//    battery--;
//}


//string[] squads = { "Quantum Compilers", "Stark Stack", "Binary Marvels", "vibranium Core" };
//foreach(var squad in squads)
//{
//    Console.WriteLine(squad);

//}

//Console.Write("Enter Your name");
//string? name = Console.ReadLine();
//Console.Write("Enter your birth Year");

//int.TryParse(Console.ReadLine(), out int birthYear);

//Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old");
//var attempt = 3;

//start:
//Console.WriteLine("Enter your name: ");
//string? name = Console.ReadLine();

//if (string.IsNullOrWhiteSpace(name)) // Extension Methods
//{
//    attempt--;
//    if (attempt == 0)
//    {
//        goto attemptCompleted;
//    }
//    else
//    {
//        Console.WriteLine($"You have {attempt} attempt(s) remaining.");
//        goto start;
//    }
//}

//// Reset attempts for the birth year prompt
//attempt = 3;

//year:
//Console.Write("Enter your birth year (yyyy): ");
//bool isValidYear = int.TryParse(Console.ReadLine(), out int birthYear);

//// Check if input is a valid 4-digit year within a reasonable range
//if (!isValidYear || birthYear < 1900 || birthYear > 2026)
//{
//    attempt--;
//    if (attempt == 0)
//    {
//        goto attemptCompleted;
//    }
//    else
//    {
//        Console.WriteLine($"Invalid year. You have {attempt} attempt(s) remaining.");
//        goto year;
//    }
//}

//// String Interpolation ($"")
//Console.WriteLine($"Hi {name}, you are roughly {2026 - birthYear} years old.");
//return; // Ends the program so it doesn't run the failure message below

//attemptCompleted:
//Console.WriteLine("Maximum attempts reached. Program exiting.");

