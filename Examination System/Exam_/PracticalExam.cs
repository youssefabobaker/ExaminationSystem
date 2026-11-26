using Examination_System.Helper_;
using Examination_System.Question_;
namespace Examination_System.Exam_;

public class PracticalExam : Exam
{
    public PracticalExam(int examTime, int numberOfQuestions) : base(examTime, numberOfQuestions) { }

    public static PracticalExam CreatePracticalExam()
    {
        int examTime = Helper.ReadInt("Enter Exam Time (in minutes)", 10, 180);
        int numberOfQuestions = Helper.ReadInt("Enter Number of Questions", 1, 100);
        PracticalExam practicalExam = new PracticalExam(examTime, numberOfQuestions);
        for (int i = 0; i < numberOfQuestions; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Enter details for question {i + 1}:");
            MCQQuestion question = MCQQuestion.CreateMCQQuestion();
            practicalExam.AddQuestion(question);
        }
        return practicalExam;
    }
}
