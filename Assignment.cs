public abstract class Assignment
{
    private string name;
    private DateOnly releaseDate;
    private DateOnly submissionDeadline;
    private float contributionToOverallGrade;

    protected static readonly DateOnly MinDate = new DateOnly(2025, 1, 1);

    public string Name
    {
        get { return name; }
        set
        {
            name = string.IsNullOrEmpty(value) ? "Assignment" : value;
        }
    }

    public DateOnly ReleaseDate
    {
        get { return releaseDate; }
        set
        {
            releaseDate = value < MinDate ? MinDate : value;
        }
    }

    public DateOnly SubmissionDeadline
    {
        get { return submissionDeadline; }
        set
        {
            submissionDeadline = value < MinDate ? MinDate : value;
        }
    }

    public float ContributionToOverallGrade
    {
        get { return contributionToOverallGrade; }
        set
        {
            contributionToOverallGrade =
                (value < 0 || value > 100) ? 100.0f : value;
        }
    }

    public Assignment() { }

    public Assignment(string name, DateOnly releaseDate,
        DateOnly submissionDeadline, float contribution)
    {
        Name = name;
        ReleaseDate = releaseDate;
        SubmissionDeadline = submissionDeadline;
        ContributionToOverallGrade = contribution;
    }
}