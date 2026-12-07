# Student & Skill Management System
## System Specification: Current State, MVP Scope & Future Roadmap

> **Last Updated**: December 7, 2026  
> **Backend Architecture**: ASP.NET Core Web API (.NET 10, Clean Architecture + CQRS + MediatR Pipeline + EF Core + ASP.NET Core Identity)  
> **Database**: SQL Server (`Server=.;Database=StudentSkillManagementDb`)  
> **Security Model**: JWT Access Token (Bearer with Role claims) + `HttpOnly` Refresh Token (Cookie) + Role-Based Access Control (`Admin`, `Student`)  

---

## 1. Project Roadmap Progress & Status Overview

```mermaid
flowchart LR
    M1["1. Core Backend CRUD<br/>(Students & Skills)"]
    M2["2. Student-Skill Relations<br/>(Proficiencies & Queries)"]
    M3["3. Security, Auth, RBAC & /api/me<br/>(Identity, JWT, Cookies, Self-Service)"]
    M4["4. Middleware & Polish<br/>(ProblemDetails Mapping, CORS, Validators)"]
    M5["5. Frontend Client SPA<br/>(React / Angular / Vite)"]
    M6["6. End-to-End MVP Release<br/>(Testing & Integration)"]

    style M1 fill:#22c55e,stroke:#15803d,color:#fff
    style M2 fill:#22c55e,stroke:#15803d,color:#fff
    style M3 fill:#22c55e,stroke:#15803d,color:#fff
    style M4 fill:#22c55e,stroke:#15803d,color:#fff
    style M5 fill:#ef4444,stroke:#b91c1c,color:#fff
    style M6 fill:#64748b,stroke:#475569,color:#fff

    M1 --> M2 --> M3 --> M4 --> M5 --> M6
```

### Executive Status Summary
- **Backend MVP Scope**: **~98% Completed**
  - Core domain entities (`Student`, `Skill`, `StudentSkill`, `RefreshToken`), repositories, CQRS commands/queries, MediatR pipeline behaviors (`LoggingBehavior`, `ValidationBehavior`), RFC `ProblemDetails` `GlobalExceptionMiddleware` (`400`/`401`/`404`/`409`/`499`/`500`/`501`), Identity + JWT + Cookie-based Refresh Token rotation, `RoleSeeder` (roles + default Admin), transactional registration (`ITransactionManager`), `[Authorize(Roles = RoleNames.Admin)]` management endpoints, and full `[Authorize(Roles = RoleNames.Student)]` self-service endpoints (`/api/me` + `/api/me/skills` CRUD) are implemented.
  - Remaining pre-frontend polish: move seeded Admin credentials out of hardcoded literals in `RoleSeeder`, align CORS origin & cookie settings for an external SPA, and expand FluentValidation coverage across remaining Admin commands.
- **Frontend MVP Scope**: **0% (Ready to Begin)**
  - Full Admin + Student self-service API contracts and error `ProblemDetails` formats are documented in [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md); client SPA is ready for setup.
- **Overall MVP Progress**: **~50%** (Backend MVP API and exception handling ready for frontend integration).

---

## 2. Current Situation (As-Is State - Verified December 7, 2026)

### 2.1 Backend State

| Area | Status | Verified Implementation Details |
|---|---|---|
| **Architecture** | ✅ **Complete** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Presentation`) targeting `net10.0`. CQRS with MediatR, pipeline behaviors, repository pattern with EF Core, [`TransactionManager`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Persistence/Transactions/TransactionManager.cs), and [`ICurrentUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/CurrentUser/ICurrentUser.cs) / [`CurrentUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Services/CurrentUser.cs). |
| **Students Module (Admin)** | ✅ **100% Done** | - [`Student`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/Student/Student.cs) domain entity with validation and optional `UserId` link (`LinkToUser(userId)`).<br>- [`IStudentRepository`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Abstractions/Persistence/IStudentRepository.cs) includes `GetByUserIdAsync(userId)` alongside CRUD & search/filter.<br>- Query responses return [`StudentDetailsDto`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetStudentById/StudentDetailsDto.cs) **with assigned skills** and proficiency labels.<br>- `GetAll` includes search filtering (`searchTerm` on `FirstName`, `LastName`, `Email`) and status filtering (`isActive`).<br>- All [`StudentsController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/StudentsController.cs) endpoints require `[Authorize]` and `[Authorize(Roles = RoleNames.Admin)]`. |
| **Student Self-Service (`/api/me`)** | ✅ **100% Done** | - [`MyProfileController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/MyProfileController.cs) (`[Route("api/me")]`, `[Authorize(Roles = RoleNames.Student)]`) exposes:<br>  - `GET /api/me` ([`GetMyProfileQueryHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetMyProfile/GetMyProfileQueryHandler.cs) — now queries `student.Id` for skills)<br>  - `PUT /api/me` ([`UpdateMyStudentProfileCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Commands/UpdateMyStudentProfile/UpdateMyStudentProfileCommandHandler.cs))<br>  - `GET /api/me/skills` ([`GetMySkillsQueryHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Queries/GetMySkills/GetMySkillsQueryHandler.cs))<br>  - `POST /api/me/skills` ([`AssignMySkillCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Commands/AssignMySkill/AssignMySkillCommandHandler.cs))<br>  - `PUT /api/me/skills/{skillId}` ([`UpdateMySkillCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Commands/UpdateMySkill/UpdateMySkillCommandHandler.cs))<br>  - `DELETE /api/me/skills/{skillId}` ([`DeleteMySkillCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Commands/DeleteMySkill/DeleteMySkillCommandHandler.cs))<br>- All self-service handlers resolve `ICurrentUser.UserId` (throwing `UnauthorizedAccessException` if missing) and look up the linked `Student` via `GetByUserIdAsync(userId)`. |
| **Skills Module** | ✅ **100% Done** | - [`Skill`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/Skill/Skill.cs) domain entity (`SetName(name)` verified).<br>- [`SkillRepository`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Repositories/SkillRepository.cs) implemented.<br>- Full CQRS: Create, Update, Toggle Status, GetById, GetAll.<br>- [`SkillsController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/SkillsController.cs): `GET` endpoints are public; `POST`, `PUT`, and `PATCH` require `[Authorize(Roles = RoleNames.Admin)]`. |
| **Student-Skills Module** | ✅ **100% Done** | - [`StudentSkill`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/StudentSkill.cs) entity and [`ProficiencyLevel`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/ProficiencyLevel.cs) enum (`Beginner = 1`, `Intermediate = 2`, `Advanced = 3`, `Expert = 4`).<br>- Admin CQRS commands: Assign skill, update proficiency level, remove skill (with aligned `KeyNotFoundException` and `InvalidOperationException` messages).<br>- Student self-service CQRS commands & query (`AssignMySkill`, `UpdateMySkill`, `DeleteMySkill`, `GetMySkills`). |
| **Authentication, Identity & RBAC** | ✅ **Complete (Transactional + Seeded)** | - ASP.NET Core Identity with [`ApplicationUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/ApplicationUser.cs) and [`RoleSeeder`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/RoleSeeder.cs) seeding `"Admin"` and `"Student"` roles plus a default Admin account on startup.<br>- [`RegisterCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Register/RegisterCommandHandler.cs) accepts `FirstName`, `LastName`, `Email`, `Password`, wraps Identity user creation + `Student` creation/linking + `RefreshToken` creation in `ITransactionManager`, and commits atomically.<br>- JWT Bearer authentication (60-minute access token, `ClockSkew = TimeSpan.Zero`) with `ClaimTypes.Role` claims.<br>- Refresh token rotation (7-day validity), SHA-256 hashing, token family revocation on reuse, and concurrency `RowVersion`.<br>- [`RefreshCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Refresh/RefreshCommandHandler.cs) returns `newRefreshToken.ExpiresAtUtc`.<br>- [`AuthController.Logout`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/AuthController.cs#L85-L114) reads `refreshToken` from cookies, revokes the token family, and deletes the cookie. |
| **MediatR Pipeline Behaviors** | ✅ **Complete** | - [`LoggingBehavior<,>`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/LoggingBehavior.cs) logs incoming and handled requests.<br>- [`ValidationBehavior<,>`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/ValidationBehavior.cs) executes FluentValidation validators before handlers. |
| **Validation Pipeline** | 🟡 **Partial** | - Presentation DTOs use Data Annotations (`[Required]`, `[MaxLength]`, `[EmailAddress]`).<br>- FluentValidation validators cover [`CreateStudentCommandValidator`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/CreateStudentCommandValidator.cs), [`AssignMySkillCommandValidator`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/AssignMySkillCommandValidator.cs), [`UpdateMySkillCommandValidator`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/UpdateMySkillCommandValidator.cs), and [`DeleteMySkillCommandValidator`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/DeleteMySkillCommandValidator.cs). |
| **Global Exception Handling** | ✅ **Complete (RFC ProblemDetails)** | - [`GlobalExceptionMiddleware`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Middleware/GlobalExceptionMiddleware.cs) registered in [`Program.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Program.cs#L108) writes `application/problem+json` responses with `traceId` and `instance`:<br>  - `ValidationException` -> `400 Bad Request` (`ValidationProblemDetails`)<br>  - `ArgumentException` / `ArgumentOutOfRangeException` / `BadHttpRequestException` -> `400 Bad Request`<br>  - `UnauthorizedAccessException` -> `401 Unauthorized`<br>  - `KeyNotFoundException` -> `404 Not Found`<br>  - `InvalidOperationException` -> `409 Conflict`<br>  - `OperationCanceledException` (client abort) -> `499`<br>  - `NotImplementedException` -> `501`, unhandled `Exception` -> `500` (environment-aware `detail`). |
| **CORS Policy** | 🟡 **Configured (Localhost)** | - Policy `"FrontendPolicy"` registered in `Program.cs` with `.WithOrigins("http://localhost:5118")`, `.AllowAnyHeader()`, `.AllowAnyMethod()`, `.AllowCredentials()`. Needs external SPA dev origin(s) added when frontend starts. |
| **Logging Configuration** | ✅ **Configured** | - `appsettings.json` sets `"Default": "Information"`, `"Microsoft.AspNetCore": "Warning"`; `appsettings.Development.json` elevates `"Microsoft.AspNetCore": "Information"`. |

---

### 2.2 Remaining Backend Polish & Technical Debt

1. **`RoleSeeder.cs` Admin Credentials & Ordering**:
   - [`RoleSeeder.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/RoleSeeder.cs#L23-L44) currently checks/creates the hardcoded Admin user *before* creating the `Admin` and `Student` roles (if the database is fresh and the admin user doesn't exist yet, `AddToRoleAsync(adminUser, RoleNames.Admin)` could fail unless roles are seeded first!). Also, move default Admin credentials from source code into `IConfiguration` / UserSecrets (Development-only).
2. **CORS Origin & Cookie Settings for External SPA**:
   - `Program.cs` only allows `http://localhost:5118`. Add the SPA dev origin (e.g., `http://localhost:5173`) to `.WithOrigins(...)`.
   - [`RefreshTokenCookieSettings.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/Authentication/RefreshTokenCookieSettings.cs) sets `Path = "/api/Auth"`, `Secure = false`, `SameSite = SameSiteMode.Lax`. Using `Path = "/"` avoids case-sensitive path mismatches (`/api/auth` vs `/api/Auth`), and cross-origin HTTPS deployments will need `SameSite = SameSiteMode.None` and `Secure = true`.
3. **Validation & Contract Consistency**:
   - [`CreateStudentCommandValidator.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/CreateStudentCommandValidator.cs) caps `FirstName`/`LastName` at `50`, while `CreateStudentRequest` and EF `ApplicationDbContext` allow `100`. Remaining commands (`RegisterCommand`, `UpdateStudentProfileCommand`, `UpdateMyStudentProfileCommand`, `CreateSkillCommand`, `UpdateSkillCommand`, `AssignSkillToStudentCommand`, `UpdateProficiencyLevelCommand`) do not yet have FluentValidation validators.
   - [`UpdateMySkillRequest.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/StudentSkills/UpdateMySkillRequest.cs) uses `ProficiencyLevel` while [`AssignMySkillRequest.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/StudentSkills/AssignMySkillRequest.cs) and Admin endpoints use `Proficiency`. Unused [`DeleteMySkillRequest.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/StudentSkills/DeleteMySkillRequest.cs) is not referenced by `MyProfileController.DeleteSkill`.
4. **Self-Service `/api/me/skills` Status Codes**:
   - `AssignMySkillCommandHandler`, `UpdateMySkillCommandHandler`, and `DeleteMySkillCommandHandler` currently return `false` (mapped to `404 Not Found` in `MyProfileController`) for both missing records AND business conflicts (e.g., inactive student/skill or duplicate assignment). Consider throwing `KeyNotFoundException` / `InvalidOperationException` if finer `404` vs `409` distinction is desired on `/api/me/skills`.
5. **Minor Code Quality Items**:
   - [`RegisterCommandHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Register/RegisterCommandHandler.cs#L58) returns generic `["error"]` if `LinkToUser` throws.
   - [`Skill.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/Skill/Skill.cs#L52) `UpdateSkill` assigns `Description = description` directly without trimming whitespace like the `Skill` constructor does.
   - [`GetAllStudentsQueryHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetAllStudents/GetAllStudentsQueryHandler.cs#L28-L38) loads each student's skills in a loop (N+1 query pattern; consider eager loading or batching in `StudentRepository` during optimization).
   - [`StudentsController.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/StudentsController.cs#L2-L3) has a duplicate `using MediatR;`, and [`TaskManagement.Presentation.http`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/TaskManagement.Presentation.http) is a leftover template file.

---

### 2.3 Frontend State

| Area | Status | Details |
|---|---|---|
| **Client Application** | ⏳ **0% (Ready to Begin)** | No frontend directory initialized yet. Full API contract and integration guide documented in [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md). Requires `credentials: 'include'` / `withCredentials: true` for cookie handling. |

---

## 3. Detailed MVP Feature Checklist

### 3.1 Backend Features

| ID | Feature Description | Status | Reference Files |
|---|---|---|---|
| **B-1.1** | Fix bug in `Skill.cs` (`SetName(name)`) | ✅ Done | `StudentManagement.Domain/Entities/Skill/Skill.cs` |
| **B-1.2** | Enable CORS in `Program.cs` with `.AllowCredentials()` | ✅ Done | `StudentManagement.Presentation/Program.cs` |
| **B-1.3** | Global Exception Handling Middleware (`ValidationException` -> 400, unhandled -> 500) | ✅ Done | `StudentManagement.Presentation/Middleware/GlobalExceptionMiddleware.cs` |
| **B-1.3b** | Map `KeyNotFoundException` (404), `UnauthorizedAccessException` (401), `InvalidOperationException` (409), `ArgumentException` (400) to `ProblemDetails` | ✅ Done | `GlobalExceptionMiddleware.cs` |
| **B-1.4** | MediatR `LoggingBehavior` & `ValidationBehavior` | ✅ Done | `Application/Common/Behaviors/` |
| **B-2.1** | `GET /api/skills` (List catalog skills — Public) | ✅ Done | `SkillsController.cs`, `GetAllSkillsQueryHandler.cs` |
| **B-2.2** | `GET /api/skills/{id}` (Single skill details — Public) | ✅ Done | `SkillsController.cs`, `GetSkillByIdQueryHandler.cs` |
| **B-2.3** | `POST /api/skills` (Create skill — Admin) | ✅ Done | `SkillsController.cs`, `CreateSkillCommandHandler.cs` |
| **B-2.4** | `PUT /api/skills/{id}` (Update skill — Admin) | ✅ Done | `SkillsController.cs`, `UpdateSkillCommandHandler.cs` |
| **B-2.5** | `PATCH /api/skills/{id}/status` (Toggle active/inactive — Admin) | ✅ Done | `SkillsController.cs`, `ChangeSkillStatusCommandHandler.cs` |
| **B-3.1** | `GET /api/students/{id}/skills` (List student's skills — Admin) | ✅ Done | `StudentsController.cs`, `GetAllStudentSkillsQueryHandler.cs` |
| **B-3.2** | `POST /api/students/{id}/skills` (Assign skill + proficiency — Admin) | ✅ Done | `StudentsController.cs`, `AssignSkillToStudentCommandHandler.cs` |
| **B-3.3** | `PUT /api/students/{id}/skills/{skillId}` (Update proficiency — Admin) | ✅ Done | `StudentsController.cs`, `UpdateProficiencyLevelCommandHandler.cs` |
| **B-3.4** | `DELETE /api/students/{id}/skills/{skillId}` (Remove skill — Admin) | ✅ Done | `StudentsController.cs`, `DeleteStudentSkillCommandHandler.cs` |
| **B-4.1** | Include assigned skills in `GET /api/students/{id}` response | ✅ Done | `GetStudentByIdQueryHandler.cs` |
| **B-4.2** | Add `searchTerm` & `isActive` filters in `GET /api/students` | ✅ Done | `GetAllStudentsQueryHandler.cs`, `StudentRepository.cs` |
| **B-5.1** | `ICurrentUser` / `CurrentUser` & `IStudentRepository.GetByUserIdAsync` | ✅ Done | `CurrentUser.cs`, `StudentRepository.cs` |
| **B-5.2** | `GET /api/me` (Get own student profile & skills — Student) | ✅ Done | `MyProfileController.cs`, `GetMyProfileQueryHandler.cs` |
| **B-5.3** | `PUT /api/me` (Update own first/last name — Student) | ✅ Done | `MyProfileController.cs`, `UpdateMyStudentProfileCommandHandler.cs` |
| **B-5.4** | `GET /api/me/skills` (Get own assigned skills — Student) | ✅ Done | `MyProfileController.cs`, `GetMySkillsQueryHandler.cs` |
| **B-5.5** | `POST / PUT / DELETE /api/me/skills` (Self-manage own skills — Student) | ✅ Done | `MyProfileController.cs`, `AssignMySkill/`, `UpdateMySkill/`, `DeleteMySkill/` |
| **B-Sec.1** | Transactional Registration (`POST /api/auth/register`) with linked `Student` & `Student` role | ✅ Done | `AuthController.cs`, `RegisterCommandHandler.cs` |
| **B-Sec.2** | User Login (`POST /api/auth/login`) with Role claims & Cookie | ✅ Done | `AuthController.cs`, `LoginCommandHandler.cs` |
| **B-Sec.3** | Cookie-based Refresh Token Rotation (`POST /api/auth/refresh`, fixed expiration) | ✅ Done | `AuthController.cs`, `RefreshCommandHandler.cs` |
| **B-Sec.4** | Logout / Revoke Token & Delete Cookie (`POST /api/auth/logout`) | ✅ Done | `AuthController.cs`, `RevokeRefreshTokenCommandHandler.cs` |
| **B-Sec.5** | Role Seeding (`Admin`, `Student`), Admin Seeding & Role Authorization (`Admin` + `Student`) | ✅ Done | `RoleSeeder.cs`, `StudentsController.cs`, `SkillsController.cs`, `MyProfileController.cs` |

---

### 3.2 Frontend MVP Features (Immediate Next Phase)

The frontend client will consume the backend API according to [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md):

#### F-0: Frontend Project Infrastructure
- [ ] Initialize SPA (Vite + React / Angular with TypeScript).
- [ ] Add SPA dev origin (e.g., `http://localhost:5173`) to `FrontendPolicy` CORS origins in `Program.cs`.
- [ ] Setup UI component library / Tailwind CSS.
- [ ] Configure HTTP client (Axios / Fetch) with `baseURL` and `withCredentials: true` / `credentials: 'include'`.
- [ ] Configure JWT Bearer request interceptor (`Authorization: Bearer <accessToken>`).
- [ ] Configure Axios response interceptor for automatic `/api/auth/refresh` (cookie-based) on `401 Unauthorized` and role-aware handling for `403 Forbidden`.
- [ ] Setup auth state / context (stores user profile, role claims, access token in memory).

#### F-1: Authentication Screens (`/login`, `/register`)
- [ ] **Login Screen**: Email & password inputs, error alerts, role-based redirect (`/students` for `Admin`, `/me` for `Student`).
- [ ] **Register Screen**: First Name, Last Name, Email & Password inputs with validation matching Identity policy.

#### F-2: Student Directory Screen (`/students` — Admin)
- [ ] **Student Table / Grid**:
  - Full Name, Email, Status Badge (Active/Inactive), Skills Count pill, Actions.
  - Search bar (filtering by name or email via `searchTerm`).
  - Status Filter tabs (All, Active, Inactive via `isActive`).
- [ ] **Add Student Modal / Dialog**:
  - First Name, Last Name, Email.
  - Form validation with error feedback.
- [ ] **Status Toggle**:
  - One-click Activate / Deactivate button with confirmation.
- [ ] **Row Click**:
  - Navigates to `/students/:id`.

#### F-3: Student Details & Skill Profile Screen (`/students/:id` — Admin)
- [ ] **Student Profile Header**:
  - Name, Email, Status badge, Edit Profile modal.
- [ ] **Skills Matrix**:
  - Cards or badges showing each assigned skill:
    - 🟢 Beginner (1)
    - 🔵 Intermediate (2)
    - 🟣 Advanced (3)
    - 🟡 Expert (4)
- [ ] **Assign Skill Modal**:
  - Select active skill from catalog (`GET /api/skills`).
  - Proficiency level selector.
- [ ] **Change Proficiency Inline / Modal**:
  - Update proficiency level 1–4.
- [ ] **Remove Skill Button**:
  - With confirmation prompt.

#### F-4: Skill Catalog Screen (`/skills` — Public Read / Admin Write)
- [ ] **Catalog Table**:
  - Skill Name, Description, Status, Actions (Admin-only write controls).
- [ ] **Create Skill Modal**:
  - Name (required), Description (optional).
- [ ] **Edit Skill Modal**:
  - Update Name & Description.
- [ ] **Toggle Skill Status**:
  - Activate / Deactivate.

#### F-5: Student Self-Service Portal (`/me` — Student)
- [ ] **My Profile Card** (`GET /api/me`):
  - Display First Name, Last Name, Email, Active status, and Skills.
- [ ] **Edit My Profile Form** (`PUT /api/me`):
  - Update First Name and Last Name.
- [ ] **Manage My Skills** (`GET / POST / PUT / DELETE /api/me/skills`):
  - View assigned skills, assign new catalog skills with proficiency, update proficiency, or remove skills.

---

## 4. MVP API Contract Overview

| Method | Endpoint | Auth | Transport / Payload | Status |
|---|---|---|---|---|
| **POST** | `/api/auth/register` | ❌ Public | Body: `{ firstName, lastName, email, password }`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` | ✅ Live |
| **POST** | `/api/auth/login` | ❌ Public | Body: `{ email, password }`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` | ✅ Live |
| **POST** | `/api/auth/refresh` | ❌ Public | Cookie: `refreshToken`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` (rotated) | ✅ Live |
| **POST** | `/api/auth/logout` | ❌ Public | Cookie: `refreshToken` (empty body)<br>Revokes token family & deletes cookie | ✅ Live |
| **GET** | `/api/skills` | ❌ Public | Query catalog skills | ✅ Live |
| **GET** | `/api/skills/{id}` | ❌ Public | Get skill by ID | ✅ Live |
| **POST** | `/api/skills` | 🔒 Bearer (`Admin`) | Create skill | ✅ Live |
| **PUT** | `/api/skills/{id}` | 🔒 Bearer (`Admin`) | Update skill | ✅ Live |
| **PATCH** | `/api/skills/{id}/status` | 🔒 Bearer (`Admin`) | Toggle active/inactive skill | ✅ Live |
| **GET** | `/api/students?searchTerm=&isActive=` | 🔒 Bearer (`Admin`) | List students with skills + search/filter | ✅ Live |
| **GET** | `/api/students/{id}` | 🔒 Bearer (`Admin`) | Get student profile with assigned skills | ✅ Live |
| **POST** | `/api/students` | 🔒 Bearer (`Admin`) | Create new student | ✅ Live |
| **PUT** | `/api/students/{id}` | 🔒 Bearer (`Admin`) | Update student profile | ✅ Live |
| **PATCH** | `/api/students/{id}/status` | 🔒 Bearer (`Admin`) | Toggle active/inactive student | ✅ Live |
| **GET** | `/api/students/{id}/skills` | 🔒 Bearer (`Admin`) | Get skills of a student | ✅ Live |
| **POST** | `/api/students/{id}/skills` | 🔒 Bearer (`Admin`) | Assign skill to student (proficiency 1–4) | ✅ Live |
| **PUT** | `/api/students/{id}/skills/{skillId}` | 🔒 Bearer (`Admin`) | Update skill proficiency | ✅ Live |
| **DELETE** | `/api/students/{id}/skills/{skillId}` | 🔒 Bearer (`Admin`) | Remove skill from student | ✅ Live |
| **GET** | `/api/me` | 🔒 Bearer (`Student`) | Get authenticated student's own profile & skills | ✅ Live |
| **PUT** | `/api/me` | 🔒 Bearer (`Student`) | Update authenticated student's first & last name | ✅ Live |
| **GET** | `/api/me/skills` | 🔒 Bearer (`Student`) | Get authenticated student's assigned skills | ✅ Live |
| **POST** | `/api/me/skills` | 🔒 Bearer (`Student`) | Assign skill to authenticated student | ✅ Live |
| **PUT** | `/api/me/skills/{skillId}` | 🔒 Bearer (`Student`) | Update authenticated student's skill proficiency | ✅ Live |
| **DELETE** | `/api/me/skills/{skillId}` | 🔒 Bearer (`Student`) | Remove skill from authenticated student | ✅ Live |

---

## 5. Post-MVP Roadmap (Future Phases)

```
MVP (Phase 1) ─────────────────► Phase 2 (UX & Scale) ─────────────► Phase 3 (Intelligence & Enterprise)
• Students & Skills CRUD (Done)  • Dashboard & Analytics           • Skill Matcher / Talent Search
• Skill Assignment (Done)        • Pagination & Server Sorting     • Fine-Grained RBAC Policies
• Auth, Cookies & RBAC (Done)    • Skill Categories (Tracks)       • Skill Endorsement Requests
• Student Self-Service (Done)    • Audit Logs (CreatedAt/By)       • Export to PDF / Excel CV
• Global Exception Mapping (Done)• Batch Operations                • Notification Webhooks
• Frontend Client SPA (Next)
```

### Phase 2: User Experience & Scale
1. **Dashboard & Analytics Screen (`/dashboard`)**:
   - Metrics: Total students, active percentage, top skills distribution chart.
2. **Server-Side Pagination & Sorting**:
   - Replace unbounded lists with `PagedResult<T>` (`pageIndex`, `pageSize`, `totalPages`, `totalCount`).
   - Add column sorting (`sortBy`, `sortOrder`) and optimize student-skills eager loading.
3. **Skill Categories / Specialization Tracks**:
   - Group skills by category (e.g., Frontend, Backend, Cloud, DevOps, Database).
4. **Audit Logging**:
   - Add `CreatedAtUtc`, `ModifiedAtUtc`, and auditing user references across entities.

### Phase 3: Strategic & Enterprise Capabilities
1. **Talent Matcher / Skill Search (`/talent-matcher`)**:
   - Search students matching combinations of skills & minimum proficiency thresholds (e.g., `C# >= Advanced` AND `SQL Server >= Intermediate`).
2. **Expanded Role-Based Access Control (RBAC)**:
   - Add `Instructor` role and skill endorsement/verification workflows.
3. **Resume & CV Export**:
   - Export student skill profiles directly to PDF/Word.

---

## 6. Immediate Next Steps / Action Items

1. **Final Backend Polish (~2%)**:
   - **Reorder & Externalize `RoleSeeder`**: Seed `Admin` and `Student` roles *before* creating the default Admin user, and read Admin credentials from `IConfiguration` / UserSecrets.
   - **Update CORS & Cookie Path**: Add the frontend dev server origin to `Program.cs` (`FrontendPolicy`) and change `RefreshTokenCookieSettings` / `Logout` cookie `Path` from `"/api/Auth"` to `"/"`.
   - **Validation Hardening**: Add FluentValidation validators for `RegisterCommand` and remaining Admin commands, and align `CreateStudentCommandValidator` max length (`50` vs `100`).
2. **Frontend Initialization (Immediate Priority)**:
   - Initialize the SPA project in a `client/` or `frontend/` directory (Vite + React / Angular).
   - Configure Axios/Fetch instance with `withCredentials: true` to handle `HttpOnly` refresh token cookies and parse RFC `ProblemDetails` responses.
   - Implement Auth screens, Admin screens (Student Directory, Student Profile, Skill Catalog), and Student Self-Service screens (`/me`).
3. **End-to-End Verification**:
   - Verify complete user flows: Register (`Student` role + linked `Student`) -> Access & manage `/api/me` and `/api/me/skills` -> Login as `Admin` -> Manage `/api/students` and `/api/skills` -> Verify `400`/`404`/`409` `ProblemDetails` error handling -> Expire Access Token -> Auto-refresh via Cookie -> Logout (Cookie cleared).
