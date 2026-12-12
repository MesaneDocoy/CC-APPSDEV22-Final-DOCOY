using System.ComponentModel.DataAnnotations;

namespace StudentAnalyzer.Client.Models;

public class LoginModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class AuthResponse
{
    public string Token { get; set; } = "";
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string StudentNumber { get; set; } = "";
    public string Section { get; set; } = "";
}

public class StudentForm
{
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    [Required, StringLength(20)] public string StudentNumber { get; set; } = "";
    [Required, StringLength(30)] public string Section { get; set; } = "";
}

public class SubjectDto
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = "";
}

public class SubjectForm
{
    [Required, StringLength(20)] public string Code { get; set; } = "";
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Select a teacher.")] public int TeacherId { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserForm
{
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = "Teacher";
}

public class EnrollmentDto
{
    public int Id { get; set; }
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = "";
    public string SubjectName { get; set; } = "";
}

public class GradeDto
{
    public int Id { get; set; }
    public string Component { get; set; } = "";
    public decimal Score { get; set; }
    public decimal MaxScore { get; set; }
    public DateTime DateRecorded { get; set; }
}

public class GradeForm
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a subject.")] public int EnrollmentId { get; set; }
    [Required, StringLength(50)] public string Component { get; set; } = "";
    [Range(0, 1000)] public decimal Score { get; set; }
    [Range(1, 1000)] public decimal MaxScore { get; set; } = 100;
}

public class AttendanceForm
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a subject.")] public int EnrollmentId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    [Required] public string Status { get; set; } = "Present";
}

public class ParticipationForm
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a subject.")] public int EnrollmentId { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    [Range(1, 5)] public int Score { get; set; } = 3;
}

public class AnalysisDto
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public string SubjectCode { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public decimal GradeAverage { get; set; }
    public decimal AttendancePct { get; set; }
    public decimal ParticipationAvg { get; set; }
    public decimal PredictedGrade { get; set; }
    public string Risk { get; set; } = "";
}

public class AiReportDto
{
    public int Id { get; set; }
    public string SubjectName { get; set; } = "";
    public string Risk { get; set; } = "";
    public decimal PredictedGrade { get; set; }
    public string Overview { get; set; } = "";
    public List<string> RiskReasons { get; set; } = new();
    public List<string> StudyPlan { get; set; } = new();
    public string Model { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class ProgressDto
{
    public List<AnalysisDto> Analyses { get; set; } = new();
    public List<AiReportDto> Reports { get; set; } = new();
}
