<<<<<<< HEAD
# AI-Assisted Student Performance Analyzer

CC-APPSDEV22 capstone. Teachers enter grades, attendance and participation. The API computes a risk level and
predicted final grade, and a free LLM (Groq `openai/gpt-oss-20b`) explains the risk and writes a study plan.

**Stack:** ASP.NET Core 8 Web API, EF Core (SQLite, Code-First), AutoMapper, JWT + roles, Blazor WebAssembly, Groq, Docker.

## Prerequisites
- .NET 8 SDK, VS Code with the **C# Dev Kit** extension
- `dotnet tool install --global dotnet-ef`
- A free Groq API key from console.groq.com (optional for everything except the AI button)

## First-time setup
```bash
cd StudentAnalyzer.Api
dotnet user-secrets set "Jwt:Key" "any-long-random-string-at-least-32-characters"
dotnet user-secrets set "Groq:ApiKey" "gsk_xxxxxxxxxxxx"
dotnet user-secrets set "Groq:Model" "openai/gpt-oss-20b"

dotnet ef migrations add InitialCreate     # commit the Migrations folder
dotnet ef database update
```
In VS Code you can also run the tasks **ef-add-migration** and **ef-update-database** (Terminal > Run Task).

If you ran the API before creating a migration, delete `StudentAnalyzer.Api/analyzer.db` first.

## Run
Terminal > Run Task > **run-both** (API on http://localhost:5257, Blazor on http://localhost:5258).
Swagger: http://localhost:5257/swagger. Or press F5 with **Debug API** and run `run-client` as a task.

## Demo accounts (seeded)
| Role | Email | Password |
|---|---|---|
| Admin | admin@school.test | Admin123! |
| Teacher | teacher@school.test | Teacher123! |
| Student | ana@school.test | Student123! |

Other students: ben@, carlo@, dina@school.test (same password). Carlo and Dina are seeded as at-risk.

## How risk works (documented for the PDF)
- Grade average = mean of score/max across assessments
- Attendance % = records not marked Absent
- Predicted final = 60% grade average + 25% attendance + 15% participation (scaled to 100)
- Risk: High if average < 75 or attendance < 80; Medium if average < 85 or attendance < 90; else Low
- The AI receives only these numbers and a student code (no names) and returns an overview, reasons and a study plan.

## Where each rubric item lives
| # | Requirement | Location |
|---|---|---|
| 1 | API, related entities | `Models/Entities.cs` |
| 2 | Code-First + transactions | `Migrations/`, `StudentsController.Create`, `EnrollmentsController.Enroll`, `RecordsController.BulkGrades` |
| 3 | DTOs, AutoMapper, annotations | `Dtos/`, `Mapping/MappingProfile.cs` |
| 4 | JWT + roles | `Program.cs`, `TokenService.cs`, `[Authorize(Roles=...)]` |
| 5 | Blazor + HttpClient service | `Client/Services/StudentApiClient.cs` |
| 6 | CRUD UI, confirm, toasts | `Client/Pages/*`, `ConfirmModal`, `ToastService` |
| 7 | AI + secure key | `Services/AiService.cs`, user-secrets |
| 8 | Docker | `StudentAnalyzer.Api/Dockerfile` |

## Docker (API)
```bash
cd StudentAnalyzer.Api
docker build -t student-analyzer-api .
docker run -p 8080:8080 -v sa-data:/data \
  -e Jwt__Key="long-random-key-32-chars-minimum!!" \
  -e Groq__ApiKey="gsk_xxx" \
  -e Cors__Origins__0="http://localhost:5258" \
  student-analyzer-api
```
If the API runs on port 8080, change the `BaseAddress` in `StudentAnalyzer.Client/Program.cs`.

## Ollama fallback (strict firewalls)
Set `Groq:BaseUrl` to `http://localhost:11434/v1/chat/completions` and `Groq:Model` to a local model such as `llama3.2`.

## Roles
- **Admin:** users, subjects, everything
- **Teacher:** students, records and AI analysis for their own subjects
- **Student:** own progress and study plan only
=======
# CC-APPSDEV22-Final-DOCOY
>>>>>>> 3fadc6eddbf8ef35219aadfadd6a2d8addff3a45
