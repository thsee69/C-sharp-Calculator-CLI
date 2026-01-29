eusing System;
string value;
do
{
        /* TO DO  
         * 
         * Exception Handling
         * Choose operatation BEFORE values entered
         * Colors and better looking
         * 
         */

    Console.WriteLine("My first Calculator in C#");

    Console.WriteLine("Enter the first value you wish to calculate: "); // ask user for first number

    float userValue1 = Convert.ToInt32(Console.ReadLine());   // Read value and convert to float32

    Console.WriteLine("And the second.. :");   // Ask for second number 

    float userValue2 = Convert.ToInt32(Console.ReadLine());   // Read value and convert to float32

    Console.WriteLine("1. Addition 2. Subtraction 3. Multiplication 4. Division 5. Extra ");    // Ask user to make choice in math

    float userChoice = Convert.ToInt32(Console.ReadLine());   // // Read value and convert to float32 && start of switch statement

    switch (userChoice)
    {
        case 1:
            float sum = userValue1 + userValue2;
            Console.WriteLine($"{userValue1} + {userValue2} = " + sum);
            break;
        case 2:
            float difference = userValue1 - userValue2;
            Console.WriteLine($"{userValue1} - {userValue2} = " + difference);
            break;
        case 3:
            float product = userValue1 * userValue2;
            Console.WriteLine($"{userValue1} * {userValue2} = " + product);
            break;
        case 4:
            float quoitent = userValue1 / userValue2;
            Console.WriteLine($"{userValue1} / {userValue2} = " + quoitent);
            break;
        case 5:
            Console.WriteLine("Enter a value for ^2: ");
            float userValue_3 = Convert.ToInt32(Console.ReadLine());
            double userValue3 = Math.Pow(userValue_3, 2);
            Console.WriteLine($"{(float)userValue_3} ^2 = " + userValue3);
            break;
        default:
            Console.WriteLine("Enter a numeric value: ");
            break;
    }
    Console.ReadLine();
    Console.WriteLine("Would you like to continue? y/n: ");
    value = Console.ReadLine() ?? string.Empty;
}
    while (value == "y" || value =="y");   // (y == run || n == exit) 
