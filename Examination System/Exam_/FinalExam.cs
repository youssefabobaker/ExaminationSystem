using Examination_System.Helper_;
using Examination_System.Question_;
namespace Examination_System.Exam_;

public class FinalExam : Exam
{    
    public FinalExam(int examTime, int numberOfQuestions) : base(examTime, numberOfQuestions) { }
    public static FinalExam CreateFinalExam()
    {
        int examTime = Helper.ReadInt("Enter Exam Time (in minutes)", 10, 180);
        int numberOfQuestions = Helper.ReadInt("Enter Number of Questions", 1, 100);
        FinalExam finalExam = new FinalExam(examTime, numberOfQuestions);
        for (int i = 0; i < numberOfQuestions; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Enter details for question {i + 1}:");
            int questionType = Helper.ReadInt("Choose Question type (1 for MCQ) (2 for T/F)", 1, 2);
            if (questionType == 1)
            {
                MCQQuestion question = MCQQuestion.CreateMCQQuestion();
                finalExam.AddQuestion(question);
            }
            else if (questionType == 2)
            {
                TrueFalseQuestion question = TrueFalseQuestion.CreateTFQuestion();
                finalExam.AddQuestion(question);
            }
            Console.WriteLine();
        }
        return finalExam;
    }
}
