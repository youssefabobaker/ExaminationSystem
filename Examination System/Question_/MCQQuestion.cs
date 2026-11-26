using Examination_System.Helper_;

namespace Examination_System.Question_;

public class MCQQuestion : Question
{
    public MCQQuestion(string body, int mark, String answer01, String answer02, String answer03, String answer04, int rightAnswerId) : base(body, mark, rightAnswerId)
    {
        Header = "MCQ Question";
        AnswerList = new Answer[4];
        AnswerList[0] = new Answer(1, answer01);
        AnswerList[1] = new Answer(2, answer02);
        AnswerList[2] = new Answer(3, answer03);
        AnswerList[3] = new Answer(4, answer04);
    }

    public static MCQQuestion CreateMCQQuestion()
    {
        Console.Write("Enter question body: ");
        string body = Console.ReadLine()!;
        int mark = Helper.ReadInt("Enter Question mark", 1, 200);
        Console.Write("Enter answer 1: ");
        string answer1 = Console.ReadLine()!;
        Console.Write("Enter answer 2: ");
        string answer2 = Console.ReadLine()!;
        Console.Write("Enter answer 3: ");
        string answer3 = Console.ReadLine()!;
        Console.Write("Enter answer 4: ");
        string answer4 = Console.ReadLine()!;
        int rightAnswerId = Helper.ReadInt("Enter Right Answer ID", 1, 4);
        return new MCQQuestion(body, mark, answer1, answer2, answer3, answer4, rightAnswerId);
    }

}
