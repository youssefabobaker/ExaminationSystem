namespace Examination_System.Helper_;

public static class Helper
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(title);
        Console.WriteLine("========================================\n");
    }

    public static int ReadInt(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write($"{message} ({minimum}-{maximum}): ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= minimum && value <= maximum)
                return value;

            Console.WriteLine($"Please enter a number from {minimum} to {maximum}.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    public static bool AskToTryAgain()
    {
        Console.Write("Try again? (y/n): ");
        string answer = Console.ReadLine()!;
        return answer == "y" || answer == "yes";
    }

}
