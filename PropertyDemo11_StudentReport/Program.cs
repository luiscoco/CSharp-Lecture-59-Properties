StudentReport report1 = new StudentReport
{
    StudentName = "Liam Chen",
    Subject = "Mathematics",
    ExamScore = 8.0,
    ProjectScore = 7.5
};

StudentReport report2 = new StudentReport
{
    StudentName = "Sofia Rivera",
    Subject = "History",
    ExamScore = 4.5,
    ProjectScore = 5.5
};

PrintReport(report1);
PrintReport(report2);

void PrintReport(StudentReport report)
{
    Console.WriteLine("Student Report");
    Console.WriteLine($"Student: {report.StudentName}");
    Console.WriteLine($"Subject: {report.Subject}");
    Console.WriteLine($"Exam Score: {report.ExamScore:F1}");
    Console.WriteLine($"Project Score: {report.ProjectScore:F1}");
    Console.WriteLine($"Final Score: {report.FinalScore:F2}");
    Console.WriteLine($"Result: {report.Result}");
    Console.WriteLine();
}

class StudentReport
{
    // Properties keep the class clean and readable because each value
    // is exposed clearly, while computed values stay easy to understand.
    public string StudentName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public double ExamScore { get; set; }
    public double ProjectScore { get; set; }

    public double FinalScore => (ExamScore * 0.7) + (ProjectScore * 0.3);
    public string Result => FinalScore >= 5 ? "Pass" : "Fail";
}
