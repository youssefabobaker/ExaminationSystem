using Examination_System.Exam_;
namespace Examination_System.Subject_;

public class Subject : ISubject
{
    public String SubjectId { get; set; } = default!;
    public String SubjectName { get; set; } = default!;
    public List<Exam> Exams { get; } = new(2);

    public Subject(string subjectId, string subjectName)
    {
        SubjectId = subjectId;
        SubjectName = subjectName;
    }

    public static Subject CreateSubject()
    {
        Console.Write("Enter Subject ID: ");
        string subjectId = Console.ReadLine()!;
        Console.Write("Enter Subject Name: ");
        string subjectName = Console.ReadLine()!;
        return new Subject(subjectId, subjectName);
    }

    public void AddExam(Exam exam)
    {   
        Exams.Add(exam);
    }
}
