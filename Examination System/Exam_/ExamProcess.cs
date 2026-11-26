using Examination_System.Helper_;
using Examination_System.Question_;
using Examination_System.Subject_;
using System.Diagnostics;

namespace Examination_System.Exam_;

public static class ExamProcess
{
    public static void AddExam()
    {
        Console.Clear();
        Helper.PrintHeader("ADD EXAM");

        Subject subject = Subjects.SelectSubject()!;
        if (subject is null) return;

        Console.WriteLine("1. Practical Exam (MCQ only)");
        Console.WriteLine("2. Final Exam (MCQ and True/False)");
        int type = Helper.ReadInt("Select exam type", 1, 2);
        Console.WriteLine();

        Exam exam;
        if (type == 1)
            exam = PracticalExam.CreatePracticalExam();
        else
            exam = FinalExam.CreateFinalExam();

        subject.AddExam(exam);
        Console.WriteLine("Exam created and added successfully.");
        Helper.Pause();
    }

    public static void TakeExam(Exam exam)
    {
        Console.Clear();
        Helper.PrintHeader($"{exam.GetType().Name} STARTED");
        Console.WriteLine($"Time allowed: {exam.ExamTime} minutes");
        Console.WriteLine("Press Enter when you are ready.");
        Console.ReadLine();

        Stopwatch stopwatch = Stopwatch.StartNew();
        TimeSpan timeLimit = TimeSpan.FromMinutes(exam.ExamTime);
        int[] studentAnswers = new int[exam.questions.Length];
        int[] questionGrades = new int[exam.questions.Length];
        int score = 0;
        int totalMark = 0;

        for (int i = 0; i < exam.questions.Length; i++)
        {
            if (exam.questions[i] != null)
                totalMark += exam.questions[i].Mark;
        }

        for (int i = 0; i < exam.questions.Length; i++)
        {
            if (stopwatch.Elapsed >= timeLimit)
            {
                Console.WriteLine("\nTime is over.");
                break;
            }

            Question question = exam.questions[i];
            if (question is null) continue;

            Console.Clear();
            TimeSpan remaining = timeLimit - stopwatch.Elapsed;
            if (remaining < TimeSpan.Zero) 
                remaining = TimeSpan.Zero;

            Console.WriteLine($"Question {i + 1} of {exam.questions.Length}");
            Console.WriteLine($"Time remaining: {remaining:mm\\:ss}");
            Console.WriteLine($"Mark: {question.Mark}");
            Console.WriteLine($"\n{question.Header}: {question.Body}");

            foreach (Answer answer in question.AnswerList)
                Console.WriteLine($"{answer.AnswerId}. {answer.AnswerText}");

            int selectedAnswer = Helper.ReadInt("Your answer", 1, question.AnswerList.Length);
            studentAnswers[i] = selectedAnswer;

            if (selectedAnswer == question.RightAnswerId)
            {
                questionGrades[i] = question.Mark;
                score += question.Mark;
            }

            Thread.Sleep(300);
        }

        stopwatch.Stop();
        Console.Clear();
        Helper.PrintHeader("EXAM RESULTS");
        for (int i = 0; i < exam.questions.Length; i++)
        {
            Question question = exam.questions[i];
            if (question is null) continue;

            Console.WriteLine($"Question {i + 1}: {question.Body}");
            Console.WriteLine($"Your answer: {GetAnswerText(question, studentAnswers[i])}");
            Console.WriteLine($"Right answer: {question.AnswerList[question.RightAnswerId - 1].AnswerText}");
            Console.WriteLine($"Question grade: {questionGrades[i]} / {question.Mark}");
            Console.WriteLine();
        }

        Console.WriteLine($"Final grade: {score} / {totalMark}");
        Console.WriteLine($"Time used: {stopwatch.Elapsed:mm\\:ss}");
        Helper.Pause();
    }

    private static string GetAnswerText(Question question, int? answerId)
    {
        if (!answerId.HasValue) return "No answer";

        for (int i = 0; i < question.AnswerList.Length; i++)
        {
            if (question.AnswerList[i].AnswerId == answerId.Value)
                return question.AnswerList[i].AnswerText;
        }

        return "Invalid answer";
    }
}
