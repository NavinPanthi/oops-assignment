

class Program
{
    static void Main(string[] args)
    {

        CourseWork cw = new CourseWork();

        cw.inputCourseWork();

        Console.WriteLine("\n--- CourseWork Details ---");

        // Console.WriteLine($"Assignment's name: {cw.name} ");

        Console.WriteLine(
            $"Assignment's name: {cw.Name}; " +
            $"release date is {cw.ReleaseDate:dd/MM/yyyy}; " +
            $"submission deadline is {cw.SubmissionDeadline:dd/MM/yyyy}; " +
            $"contribution: {cw.ContributionToOverallGrade:0.000}; " +
            $"submission type: {cw.SubmissionType}"
        );
    }
}
