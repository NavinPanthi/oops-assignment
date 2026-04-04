public class Exam : Assignment
{
    private string room;
    private DateTime examDateTime;

    public string Room
    {
        get { return room; }
        set
        {
            if (string.IsNullOrEmpty(value))
                room = "Unknown Room";
            else
                room = value;
        }
    }

    public DateTime ExamDateTime
    {
        get { return examDateTime; }
        set
        {
            examDateTime = value;
        }
    }

    public Exam() : base()
    {
        Room = "Unknown Room";
        ExamDateTime = DateTime.Now;
    }

    // Constructor WITH parameters
    public Exam(string name,
                DateOnly releaseDate,
                DateOnly submissionDeadline,
                float contribution,
                string room,
                DateTime examDateTime)
        : base(name, releaseDate, submissionDeadline, contribution)
    {
        Room = room;
        ExamDateTime = examDateTime;
    }
}