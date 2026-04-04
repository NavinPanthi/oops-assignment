public interface IInputCourseWork
{
    void inputCourseWork();
}

public class CourseWork : Assignment, IInputCourseWork
{
    private string submissionType;

    public string SubmissionType
    {
        get { return submissionType; }
        set
        {
            submissionType = string.IsNullOrEmpty(value) ? "Unknown" : value;
        }
    }


    public CourseWork() : base()
    {
        SubmissionType = "Unknown";
    }

    public CourseWork(string name, DateOnly releaseDate,
        DateOnly submissionDeadline, float contribution,
        string submissionType)
        : base(name, releaseDate, submissionDeadline, contribution)
    {
        SubmissionType = submissionType;
    }


    public void inputCourseWork()
    {
        Console.Write("Enter name: ");
        Name = Console.ReadLine();

        // Release Date
        while (true)
        {
            Console.Write("Enter release date (yyyy-mm-dd): ");
            if (DateOnly.TryParse(Console.ReadLine(), out DateOnly rd))
            {
                ReleaseDate = rd;
                break;
            }
            Console.WriteLine("Invalid date. Try again.");
        }


        while (true)
        {
            Console.Write("Enter submission deadline (yyyy-mm-dd): ");
            if (DateOnly.TryParse(Console.ReadLine(), out DateOnly sd))
            {
                SubmissionDeadline = sd;
                break;
            }
            Console.WriteLine("Invalid date. Try again.");
        }


        while (true)
        {
            Console.Write("Enter contribution (0–100): ");
            if (float.TryParse(Console.ReadLine(), out float c))
            {
                ContributionToOverallGrade = c;
                break;
            }
            Console.WriteLine("Invalid number. Try again.");
        }


        Console.Write("Enter submission type: ");
        SubmissionType = Console.ReadLine();
    }
}