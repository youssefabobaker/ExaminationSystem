using Examination_System.Exam_;
using Examination_System.Helper_;

namespace Examination_System.Subject_;

public static class Subjects
{
    public static readonly List<Subject> subjects = new();

    public static void CreateSubject()
    {
        Console.Clear();
        Helper.PrintHeader("CREATE SUBJECT");

        Subject subject = Subject.CreateSubject();
        subjects.Add(subject);

        Console.WriteLine($"Subject '{subject.SubjectName}' was created successfully.");
        Helper.Pause();
    }

    public static void ViewSubjects()
    {
        Console.Clear();
        Helper.PrintHeader("SUBJECTS AND EXAMS");

        if (subjects.Count == 0)
        {
            Console.WriteLine("No subjects have been created yet.");
            Helper.Pause();
            return;
        }

        for (int i = 0; i < subjects.Count; i++)
        {
            Subject subject = subjects[i];
            Console.WriteLine($"{i + 1}. {subject.SubjectName} (ID: {subject.SubjectId})");

            if (subject.Exams.Count == 0)
            {
                Console.WriteLine("   No exams created.");
                continue;
            }

            foreach (Exam exam in subject.Exams)
                Console.WriteLine($"   - {exam.GetType().Name}: {exam.NumberOfQuestions} questions, {exam.ExamTime} minutes");
        }

        Helper.Pause();
    }

    public static Subject SelectSubject()
    {
        if (subjects.Count == 0)
        {
            Console.WriteLine("No subjects are available.");
            Helper.Pause();
            return null!;
        }

        for (int i = 0; i < subjects.Count; i++)
            Console.WriteLine($"{i + 1}. {subjects[i].SubjectName} (ID: {subjects[i].SubjectId})");

        int choice = Helper.ReadInt("Select a subject", 1, subjects.Count);
        Console.WriteLine();
        return subjects[choice - 1];
    }
}
