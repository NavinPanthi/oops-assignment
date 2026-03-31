public class Assignment
{
    public string Name;
    public DateOnly ReleaseDate;
    public DateOnly SubmissionDeadline;
    public float ContributionToOverallGrade;

    private static readonly DateOnly MinDate = new DateOnly(2025, 1, 1);

    // Constructor with parameters + validation
    public Assignment(string name,
                      DateOnly releaseDate,
                      DateOnly submissionDeadline,
                      float contribution)
    {
        // name check
        if (string.IsNullOrEmpty(name))
            Name = "Assignment";
        else
            Name = name;

        // date checks
        ReleaseDate = releaseDate < MinDate ? MinDate : releaseDate;
        SubmissionDeadline = submissionDeadline < MinDate ? MinDate : submissionDeadline;

        // contribution check
        if (contribution < 0.0f || contribution > 100.0f)
            ContributionToOverallGrade = 100.0f;
        else
            ContributionToOverallGrade = contribution;
    }
}


