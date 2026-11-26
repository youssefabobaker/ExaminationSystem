using Examination_System.Helper_;

namespace Examination_System.Question_;

public class TrueFalseQuestion : Question
{
    public TrueFalseQuestion(String body, int mark, int rightAnswerId) : base(body, mark, rightAnswerId)
    {
        Header = "T/F Question";
        AnswerList = new Answer[2];
        AnswerList[0] = new Answer(1, "True");
        AnswerList[1] = new Answer(2, "False");
    }

    public static TrueFalseQuestion CreateTFQuestion()
    {
        Console.Write("Enter question body: ");
        string body = Console.ReadLine()!;
        int mark = Helper.ReadInt("Enter Question mark", 1, 200);
        int rightAnswerId = Helper.ReadInt("Enter Right Answer ID (1 For True, 2 For False)", 1, 2);
        return new TrueFalseQuestion(body, mark, rightAnswerId);
    }
}
