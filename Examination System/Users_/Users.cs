using Examination_System.Exam_;
using Examination_System.Helper_;
using Examination_System.Subject_;

namespace Examination_System.Users_;

public static class Users
{
    public static void InstructorLogin()
    {
        while (true)
        {
            Console.Clear();
            Helper.PrintHeader("INSTRUCTOR LOGIN");

            Console.Write("Username: ");
            string username = Console.ReadLine()!;
            Console.Write("Password: ");
            string password = Console.ReadLine()!;

            if (username == "admin" && password == "admin")
            {
                Console.WriteLine("Login successful!");
                Helper.Pause();
                InstructorMenu();
                return;
            }

            Console.WriteLine();
            Console.WriteLine("Invalid username or password.");
            if (!Helper.AskToTryAgain()) return;
        }
    }

    public static void InstructorMenu()
    {
        while (true)
        {
            Console.Clear();
            Helper.PrintHeader("INSTRUCTOR DASHBOARD");
            Console.WriteLine("1. Create Subject");
            Console.WriteLine("2. Add Exam to Subject");
            Console.WriteLine("3. View Subjects and Exams");
            Console.WriteLine("4. Logout");
            Console.WriteLine();

            switch (Helper.ReadInt("Select an option", 1, 4))
            {
                case 1:
                    Subjects.CreateSubject();
                    break;
                case 2:
                    ExamProcess.AddExam();
                    break;
                case 3:
                    Subjects.ViewSubjects();
                    break;
                case 4:
                    return;
            }
        }
    }

    public static void StudentMenu()
    {
        Console.Clear();
        Helper.PrintHeader("STUDENT EXAM DASHBOARD");

        if (Subjects.subjects.Count == 0)
        {
            Console.WriteLine("No subjects are available.");
            Helper.Pause();
            return;
        }

        Subject subject = Subjects.SelectSubject();
        if (subject is null) return;

        if (subject.Exams.Count == 0)
        {
            Console.WriteLine("This subject has no exams.");
            Helper.Pause();
            return;
        }

        Console.Clear();
        Helper.PrintHeader(subject.SubjectName);

        for (int i = 0; i < subject.Exams.Count; i++)
        {
            Exam exam = subject.Exams[i];
            Console.WriteLine($"{i + 1}. {exam.GetType().Name} — {exam.NumberOfQuestions} questions — {exam.ExamTime} minutes");
        }

        int examChoice = Helper.ReadInt("Select an exam", 1, subject.Exams.Count);
        ExamProcess.TakeExam(subject.Exams[examChoice - 1]);
    }
}
