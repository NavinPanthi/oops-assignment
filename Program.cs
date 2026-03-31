// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        Assignment a1 = new Assignment(
           "Assignment of Bed Prakash Panthi",
           new DateOnly(2025, 2, 24),
           new DateOnly(2025, 3, 24),
           50.0f);

        // empty name, too early dates, invalid contribution (<0) -> corrected
        Assignment a2 = new Assignment(
            "",
            new DateOnly(2024, 12, 31),
            new DateOnly(2020, 1, 1),
            -5.0f);

        // null name, valid dates, >100 contribution -> corrected to 100
        Assignment a3 = new Assignment(
            null,
            new DateOnly(2025, 5, 10),
            new DateOnly(2025, 6, 10),
            150.0f);

        // valid name, early release date only
        Assignment a4 = new Assignment(
            "Lab 1",
            new DateOnly(2020, 1, 1),
            new DateOnly(2025, 2, 1),
            50.0f);

        // all valid
        Assignment a5 = new Assignment(
            "Project",
            new DateOnly(2026, 2, 23),
            new DateOnly(2026, 4, 5),
            75.0f);

        // PrintAssignment(a1);
        // PrintAssignment(a2);
        // PrintAssignment(a3);
        // PrintAssignment(a4);
        // PrintAssignment(a5);


        // Two instances in an array, using constructor with parameters
        Assignment[] assignments =
        {
            new Assignment(
                "Assignment 1",
                new DateOnly(2025, 2, 26),   // 26/02/2025
                new DateOnly(2025, 4, 11),   // 11/04/2025
                50.00f),

            new Assignment(
                "Assignment 2",
                new DateOnly(2025, 2, 26),   // 26/02/2025
                new DateOnly(2025, 4, 20),   // 20/04/2025
                50.00f)
        };

        float overallContribution = 0.0f;

        foreach (Assignment a in assignments)
        {
            Console.WriteLine(
                $"Assignment's name: {a.Name}; " +
                $"release date is {a.ReleaseDate:dd/MM/yyyy}; " +
                $"submission deadline is {a.SubmissionDeadline:dd/MM/yyyy}; " +
                $"contribution to the overall grade is {a.ContributionToOverallGrade:0.00}");

            overallContribution += a.ContributionToOverallGrade;
        }

        Console.WriteLine($"Overall contribution is {overallContribution:0.00}");
    }


    private static void PrintAssignment(Assignment a)
    {
        Console.WriteLine(
            $"Assignment's name: {a.Name}; " +
            $"release date is {a.ReleaseDate:dd/MM/yyyy}; " +
            $"submission deadline is {a.SubmissionDeadline:dd/MM/yyyy}; " +
            $"contribution to the overall grade is {a.ContributionToOverallGrade:0.00}");
    }
}
