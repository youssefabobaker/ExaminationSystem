namespace Examination_System.Question_;

public class Question
{
    public String Header { get; set; } = default!;
    public String Body { get; set; } = default!;
    public int Mark { get; set; }
    public Answer[] AnswerList { get; set; } = default!;
    public int RightAnswerId { get; set; }

    public Question(string body, int mark, int rightAnswerId)
    {
        Body = body;
        Mark = mark;
        RightAnswerId = rightAnswerId;
    }

    public override String ToString()
    {
        String questionString = $"{Header}\n{Body}\nMark: {Mark}\n";
        foreach (var answer in AnswerList)
        {
            questionString += $"{answer.AnswerId}. {answer.AnswerText}\n";
        }
        questionString += $"Right Answer: {AnswerList[RightAnswerId - 1].AnswerText}\n";
        return questionString;
    }

}
