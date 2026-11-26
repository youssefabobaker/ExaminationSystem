namespace Examination_System.Question_;

public class Answer
{
    public int AnswerId { get; set; }
    public string AnswerText { get; set; } = default!;

    public Answer(int answerId, string answerText)
    {
        AnswerId = answerId;
        AnswerText = answerText;
    }

}
