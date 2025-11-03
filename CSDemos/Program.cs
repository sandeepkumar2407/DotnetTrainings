// See https://aka.ms/new-console-template for more information
using System.Collections;
using System.Diagnostics;
using System.Linq.Expressions;

class First
{
    public static void Main()
    {

        /*
        Console.WriteLine("Hello, KPMG!");
        Console.Write("Hello"); //writes in the same line.
        Console.WriteLine("Hello Buddy!");
        */

        /*
        string name = "Sandeep";

        Console.WriteLine(name);
        Console.WriteLine("Your name is "+name);
        Console.WriteLine("Your name is {0}",name); //recommended
        //Console.WriteLine("Your name is {1}",name); // this gives an error(unhandled exception) because there is no string at 1
        Console.WriteLine($"Your name is {name}"); //new
        */

        /*
        //string name;
        Console.Write("Enter your name: ");
        String? name = Console.ReadLine();
        Console.WriteLine($"Your name is {name}");
        */


        /*
        Console.Write("Enter age: ");
        //int age = Convert.ToInt32(Console.ReadLine()); //if we enter string it gives exception error not recommended
        //int age = int.Parse(Console.ReadLine()); //it also gives unhandled exception not recommended
        int age; // writing age in int also is not recommended becoz it takes 4 bytes which is not needed for age becoz no one lives
        //int.TryParse(Console.ReadLine(), out age); //if we enter string we get '0' this is bool value which is false
        //Console.WriteLine(age);
        bool res = int.TryParse(Console.ReadLine(), out age);
        Console.WriteLine($"{age} {res}");
        */

        /*
        Console.WriteLine("Enter you age: ");
        byte age; //range of byte is 0 to 255 
        bool res = byte.TryParse(Console.ReadLine(), out age);
        Console.WriteLine($"{age} {res}");
        */

        /*
        Console.Write("Enter your age: ");
        byte age;
        byte.TryParse(Console.ReadLine(), out age);
        if (age >= 18)
        {
            Console.WriteLine("You are eligible for Voting");
        }
        else
        {
            Console.WriteLine("You are ineligible for voting");
        }
        */

        /*
        Console.Write("Enter Day Number: ");
        byte day;
        byte.TryParse(Console.ReadLine(), out day);
        switch (day)
        {
            case 1:
                Console.WriteLine("Sunday");
                break;

            case 2:
                Console.WriteLine("Monday");
                break;
            case 3:
                Console.WriteLine("Tuesday");
                break;
            case 4:
                Console.WriteLine("Wednesday");
                break;
            case 5:
                Console.WriteLine("Thursday");
                break;
            case 6:
                Console.WriteLine("Friday");
                break;
            case 7:
                Console.WriteLine("Saturday");
                break;
            default:
                Console.WriteLine("Enter Number between 1 and 7");
                break;
        }
        */

        /*
        Console.Write("Enter String : ");
        string? str;
        str = Console.ReadLine();
        str = str.ToLower();
        int count = 0;
        foreach (char ch in str)
        {
            switch (ch)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    count++;
                    break;
            }
        }
        Console.WriteLine(count);
        */
        
    }
}