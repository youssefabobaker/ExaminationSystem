using Examination_System.Question_;
namespace Examination_System.Exam_;

public class Exam : IExam
{
    public int ExamTime { get; set; }
    public int NumberOfQuestions { get; set; }
    public Question[] questions { get; set; } = default!;

    public Exam(int examTime, int numberOfQuestions)
    {
        ExamTime = examTime;
        NumberOfQuestions = numberOfQuestions;
        questions = new Question[numberOfQuestions];
    }

    public void AddQuestion(Question question)
    {
        for (int i = 0; i < questions.Length; i++)
        {
            if (questions[i] == null)
            {
                questions[i] = question;
                break;
            }
        }
    }

    public override String ToString()
    {
        String examString = $"Exam Time: {ExamTime} minutes\nNumber of Questions: {NumberOfQuestions}\n";
        for (int i = 0; i < questions.Length; i++)
        {
            if (questions[i] != null)
            {
                examString += $"Question {i + 1}:\n{questions[i]}\n";
            }
        }
        return examString;
    }

}
