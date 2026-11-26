using Examination_System.Users_;
using Examination_System.Helper_;
namespace Examination_System;

internal class Program
{
    private static void Main()
    {
        while (true)
        {
            Console.Clear();
            Helper.PrintHeader("WELCOME TO THE EXAMINATION SYSTEM");
            Console.WriteLine("1. Login as Instructor");
            Console.WriteLine("2. Login as Student");
            Console.WriteLine("3. Exit");
            Console.WriteLine();

            switch (Helper.ReadInt("Select an option", 1, 3))
            {
                case 1:
                    Users.InstructorLogin();
                    break;
                case 2:
                    Users.StudentMenu();
                    break;
                case 3:
                    Console.WriteLine("Thank you for using the Examination System.");
                    return;
            }
        }
    }
}
