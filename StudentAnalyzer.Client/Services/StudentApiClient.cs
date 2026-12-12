using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using StudentAnalyzer.Client.Models;

namespace StudentAnalyzer.Client.Services;

public class ApiException(string message) : Exception(message);

/// HttpClient service wrapper (rubric requirement #5).
public class StudentApiClient(HttpClient http, AuthState auth)
{
    // ---------- core ----------
    private async Task<HttpResponseMessage> Send(HttpMethod method, string url, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        if (!string.IsNullOrEmpty(auth.Token))
            req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth.Token);
        if (body != null) req.Content = JsonContent.Create(body);

        HttpResponseMessage res;
        try { res = await http.SendAsync(req); }
        catch (HttpRequestException)
        { throw new ApiException("Cannot reach the API. Make sure it is running on http://localhost:5257."); }

        if (res.StatusCode == System.Net.HttpStatusCode.Unauthorized && auth.IsLoggedIn)
        {
            await auth.LogoutAsync();
            throw new ApiException("Your session expired. Please log in again.");
        }
        if (!res.IsSuccessStatusCode) throw new ApiException(await ReadError(res));
        return res;
    }

    private static async Task<string> ReadError(HttpResponseMessage res)
    {
        var raw = await res.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            if (root.TryGetProperty("errors", out var errs) && errs.ValueKind == JsonValueKind.Object)
            {
                var sb = new StringBuilder();
                foreach (var p in errs.EnumerateObject())
                    foreach (var m in p.Value.EnumerateArray()) sb.Append(m.GetString()).Append(' ');
                if (sb.Length > 0) return sb.ToString().Trim();
            }
            if (root.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String) return d.GetString()!;
            if (root.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String) return t.GetString()!;
        }
        catch (JsonException) { }
        return res.StatusCode == System.Net.HttpStatusCode.Forbidden
            ? "You do not have permission to do that."
            : $"Request failed ({(int)res.StatusCode}).";
    }

    private async Task<T> Get<T>(string url) where T : new()
    {
        var res = await Send(HttpMethod.Get, url);
        return await res.Content.ReadFromJsonAsync<T>() ?? new T();
    }
    private async Task<T?> Post<T>(string url, object body)
    {
        var res = await Send(HttpMethod.Post, url, body);
        return await res.Content.ReadFromJsonAsync<T>();
    }
    private Task PostNoBody(string url, object? body = null) => Send(HttpMethod.Post, url, body);
    private Task Put(string url, object? body = null) => Send(HttpMethod.Put, url, body);
    private Task Delete(string url) => Send(HttpMethod.Delete, url);

    // ---------- auth ----------
    public async Task<AuthResponse> LoginAsync(LoginModel m) => (await Post<AuthResponse>("api/auth/login", m))!;

    // ---------- students ----------
    public Task<List<StudentDto>> GetStudentsAsync() => Get<List<StudentDto>>("api/students");
    public Task<StudentDto> GetStudentAsync(int id) => Get<StudentDto>($"api/students/{id}");
    public Task CreateStudentAsync(StudentForm f) => PostNoBody("api/students", f);
    public Task UpdateStudentAsync(int id, StudentForm f) => Put($"api/students/{id}", f);
    public Task DeleteStudentAsync(int id) => Delete($"api/students/{id}");

    // ---------- subjects / enrollments ----------
    public Task<List<SubjectDto>> GetSubjectsAsync() => Get<List<SubjectDto>>("api/subjects");
    public Task CreateSubjectAsync(SubjectForm f) => PostNoBody("api/subjects", f);
    public Task UpdateSubjectAsync(int id, SubjectForm f) => Put($"api/subjects/{id}", f);
    public Task DeleteSubjectAsync(int id) => Delete($"api/subjects/{id}");
    public Task<List<EnrollmentDto>> GetEnrollmentsAsync(int studentId) => Get<List<EnrollmentDto>>($"api/enrollments/by-student/{studentId}");
    public Task EnrollAsync(int studentId, List<int> subjectIds) => PostNoBody("api/enrollments", new { studentId, subjectIds });
    public Task UnenrollAsync(int enrollmentId) => Delete($"api/enrollments/{enrollmentId}");

    // ---------- records ----------
    public Task<List<GradeDto>> GetGradesAsync(int enrollmentId) => Get<List<GradeDto>>($"api/records/grades/{enrollmentId}");
    public Task AddGradeAsync(GradeForm f) => PostNoBody("api/records/grades", f);
    public Task DeleteGradeAsync(int id) => Delete($"api/records/grades/{id}");
    public Task AddAttendanceAsync(AttendanceForm f) => PostNoBody("api/records/attendance", f);
    public Task AddParticipationAsync(ParticipationForm f) => PostNoBody("api/records/participation", f);

    // ---------- analysis / AI ----------
    public Task<List<AnalysisDto>> GetOverviewAsync() => Get<List<AnalysisDto>>("api/analysis/overview");
    public Task<List<AnalysisDto>> GetStudentAnalysisAsync(int studentId) => Get<List<AnalysisDto>>($"api/analysis/student/{studentId}");
    public Task<List<AiReportDto>> GetReportsAsync(int studentId) => Get<List<AiReportDto>>($"api/analysis/reports/{studentId}");
    public async Task<AiReportDto> GenerateReportAsync(int enrollmentId) => (await Post<AiReportDto>($"api/analysis/report/{enrollmentId}", new { }))!;
    public Task<ProgressDto> GetMyProgressAsync() => Get<ProgressDto>("api/me/progress");

    // ---------- users (admin) ----------
    public Task<List<UserDto>> GetUsersAsync(string? role = null) =>
        Get<List<UserDto>>(role == null ? "api/users" : $"api/users?role={role}");
    public Task CreateUserAsync(UserForm f) => PostNoBody("api/users", f);
    public Task ChangeRoleAsync(int id, string role) => Put($"api/users/{id}/role", new { role });
    public Task ToggleUserAsync(int id) => Put($"api/users/{id}/toggle");
}
