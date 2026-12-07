# Student & Skill Management System
## System Specification: Current State, MVP Scope & Future Roadmap

> **Last Updated**: December 6, 2026  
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
    M4["4. Middleware & Polish<br/>(Error Mapping, Bug Fixes, CORS)"]
    M5["5. Frontend Client SPA<br/>(React / Angular / Vite)"]
    M6["6. End-to-End MVP Release<br/>(Testing & Integration)"]

    style M1 fill:#22c55e,stroke:#15803d,color:#fff
    style M2 fill:#22c55e,stroke:#15803d,color:#fff
    style M3 fill:#22c55e,stroke:#15803d,color:#fff
    style M4 fill:#f59e0b,stroke:#d97706,color:#fff
    style M5 fill:#ef4444,stroke:#b91c1c,color:#fff
    style M6 fill:#64748b,stroke:#475569,color:#fff

    M1 --> M2 --> M3 --> M4 --> M5 --> M6
```

### Executive Status Summary
- **Backend MVP Scope**: **~96% Completed**
  - Core domain entities (`Student`, `Skill`, `StudentSkill`, `RefreshToken`), repositories, CQRS commands/queries, MediatR pipeline behaviors (`LoggingBehavior`, `ValidationBehavior`), `GlobalExceptionMiddleware`, Identity + JWT + Cookie-based Refresh Token rotation, `RoleSeeder`, transactional registration (`ITransactionManager`), `[Authorize(Roles = RoleNames.Admin)]` management endpoints, and `[Authorize(Roles = RoleNames.Student)]` self-service endpoints (`/api/me`) are all implemented.
  - Remaining polish: fix the `userId` vs `student.Id` bug in `GetMyProfileQueryHandler`, map domain/handler exceptions (`KeyNotFoundException`, `InvalidOperationException`, `ArgumentException`) to HTTP `404`/`400` in `GlobalExceptionMiddleware`, align CORS origin & cookie settings for an external SPA, seed an initial Admin user, and expand FluentValidation coverage.
- **Frontend MVP Scope**: **0% (Ready to Begin)**
  - Full Admin + Student self-service API contracts and cookie credential requirements are documented in [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md); client SPA is ready for setup.
- **Overall MVP Progress**: **~50%** (Feature-complete backend API ready for final middleware polish and frontend integration).

---

## 2. Current Situation (As-Is State - Verified December 6, 2026)

### 2.1 Backend State

| Area | Status | Verified Implementation Details |
|---|---|---|
| **Architecture** | ✅ **Complete** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Presentation`) targeting `net10.0`. CQRS with MediatR, pipeline behaviors, repository pattern with EF Core, [`TransactionManager`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Persistence/Transactions/TransactionManager.cs), and [`ICurrentUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/CurrentUser/ICurrentUser.cs) / [`CurrentUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Services/CurrentUser.cs). |
| **Students Module (Admin)** | ✅ **100% Done** | - [`Student`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/Student/Student.cs) domain entity with validation and optional `UserId` link (`LinkToUser(userId)`).<br>- [`IStudentRepository`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Abstractions/Persistence/IStudentRepository.cs) includes `GetByUserIdAsync(userId)` alongside CRUD & search/filter.<br>- Query responses return [`StudentDetailsDto`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetStudentById/StudentDetailsDto.cs) **with assigned skills** and proficiency labels.<br>- `GetAll` includes search filtering (`searchTerm` on `FirstName`, `LastName`, `Email`) and status filtering (`isActive`).<br>- All [`StudentsController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/StudentsController.cs) endpoints require `[Authorize]` and `[Authorize(Roles = RoleNames.Admin)]` (`UpdateSkillProficiency` method name cleaned up). |
| **Student Self-Service (`/api/me`)** | 🟡 **Implemented (1 Bug)** | - [`MyProfileController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/MyProfileController.cs) (`[Route("api/me")]`, `[Authorize(Roles = RoleNames.Student)]`) exposes:<br>  - `GET /api/me` ([`GetMyProfileQueryHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetMyProfile/GetMyProfileQueryHandler.cs))<br>  - `PUT /api/me` ([`UpdateMyStudentProfileCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Commands/UpdateMyStudentProfile/UpdateMyStudentProfileCommandHandler.cs))<br>  - `GET /api/me/skills` ([`GetMySkillsQueryHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Queries/GetMySkills/GetMySkillsQueryHandler.cs))<br>- Uses `ICurrentUser.UserId` + `GetByUserIdAsync(userId)` to resolve the authenticated student.<br>- Bug: `GetMyProfileQueryHandler` passes `userId` instead of `student.Id` when querying skills. |
| **Skills Module** | ✅ **100% Done** | - [`Skill`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/Skill/Skill.cs) domain entity (`SetName(name)` verified).<br>- [`SkillRepository`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Repositories/SkillRepository.cs) implemented.<br>- Full CQRS: Create, Update, Toggle Status, GetById, GetAll.<br>- [`SkillsController`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/SkillsController.cs): `GET` endpoints are public; `POST`, `PUT`, and `PATCH` require `[Authorize(Roles = RoleNames.Admin)]`. |
| **Student-Skills Module** | ✅ **100% Done** | - [`StudentSkill`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/StudentSkill.cs) entity and [`ProficiencyLevel`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/ProficiencyLevel.cs) enum (`Beginner = 1`, `Intermediate = 2`, `Advanced = 3`, `Expert = 4`).<br>- CQRS commands: Assign skill, update proficiency level, remove skill.<br>- CQRS queries: Get all skills for a student (Admin) and Get my skills (Student). |
| **Authentication, Identity & RBAC** | ✅ **Complete (Transactional + Roles)** | - ASP.NET Core Identity with [`ApplicationUser`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/ApplicationUser.cs) and [`RoleSeeder`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/RoleSeeder.cs) seeding `"Admin"` and `"Student"` on startup.<br>- [`RegisterCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Register/RegisterCommandHandler.cs) accepts `FirstName`, `LastName`, `Email`, `Password`, wraps Identity user creation + `Student` creation/linking + `RefreshToken` creation in `ITransactionManager`, and commits atomically.<br>- JWT Bearer authentication (60-minute access token, `ClockSkew = TimeSpan.Zero`) with `ClaimTypes.Role` claims.<br>- Refresh token rotation (7-day validity), SHA-256 hashing, token family revocation on reuse, and concurrency `RowVersion`.<br>- [`RefreshCommandHandler`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Refresh/RefreshCommandHandler.cs) returns `newRefreshToken.ExpiresAtUtc`.<br>- [`AuthController.Logout`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/AuthController.cs#L85-L114) reads `refreshToken` from cookies, revokes the token family, and deletes the cookie. |
| **MediatR Pipeline Behaviors** | ✅ **Complete** | - [`LoggingBehavior<,>`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/LoggingBehavior.cs) logs incoming and handled requests.<br>- [`ValidationBehavior<,>`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/ValidationBehavior.cs) executes FluentValidation validators before handlers. |
| **Validation Pipeline** | 🟡 **Partial** | - Presentation DTOs (e.g. [`CreateStudentRequest`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/Students/CreateStudentRequest.cs), [`UpdateMyStudentProfileRequest`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/Students/UpdateMyStudentProfileRequest.cs)) use Data Annotations (`[Required]`, `[MaxLength]`, `[EmailAddress]`).<br>- FluentValidation currently has [`CreateStudentCommandValidator`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/CreateStudentCommandValidator.cs) only; other commands do not yet have FluentValidation validators. |
| **Global Exception Handling** | 🟡 **Partial** | - [`GlobalExceptionMiddleware`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Middleware/GlobalExceptionMiddleware.cs) is implemented and registered in [`Program.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Program.cs#L108).<br>- Maps `FluentValidation.ValidationException` to `400 Bad Request` and generic `Exception` to `500 Internal Server Error`.<br>- Domain/handler exceptions (`KeyNotFoundException`, `InvalidOperationException`, `ArgumentException`) are not yet mapped to `404`/`400`. |
| **CORS Policy** | 🟡 **Configured (Localhost)** | - Policy `"FrontendPolicy"` registered in `Program.cs` with `.WithOrigins("http://localhost:5118")`, `.AllowAnyHeader()`, `.AllowAnyMethod()`, `.AllowCredentials()`. Needs external SPA dev origin(s) added when frontend starts. |
| **Logging Configuration** | ✅ **Configured** | - `appsettings.json` sets `"Default": "Information"`, `"Microsoft.AspNetCore": "Warning"`; `appsettings.Development.json` elevates `"Microsoft.AspNetCore": "Information"`. |

---

### 2.2 Identified Backend Issues & Technical Debt

1. **`GetMyProfileQueryHandler.cs` Wrong ID Passed for Skills (Bug)**:
   - [`GetMyProfileQueryHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Students/Queries/GetMyProfile/GetMyProfileQueryHandler.cs#L44) calls `_studentSkillRepository.GetAllStudentSkills(userId, cancellationToken)` instead of `_studentSkillRepository.GetAllStudentSkills(student.Id, cancellationToken)`. Because `StudentSkills.StudentId` references `Student.Id` (not `AspNetUsers.Id`), `GET /api/me` always returns an empty `skills` list (unlike `GET /api/me/skills` in `GetMySkillsQueryHandler`, which correctly passes `student.Id`).
2. **`MyProfileController.GetMyProfile` Unused Route/Query Parameter**:
   - [`MyProfileController.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Controllers/MyProfileController.cs#L27) declares `GetMyProfile(Guid id, CancellationToken cancellationToken = default)`, which exposes an unused `id` query parameter in OpenAPI/Swagger even though `GetMyProfileQuery()` takes no arguments.
3. **`GlobalExceptionMiddleware.cs` Domain Exception Mapping**:
   - Currently catches only `ValidationException` (`400`) and `Exception` (`500`).
   - Handlers throw `KeyNotFoundException` (missing student/skill), `InvalidOperationException` (duplicate skill, inactive student/skill, duplicate assignment), and `ArgumentException` / `ArgumentOutOfRangeException` (domain invariants). These currently fall through to `500 Internal Server Error` and should be mapped to `404 Not Found` and `400 Bad Request` / `409 Conflict` (`ProblemDetails`).
4. **CORS Origin & Cookie Settings for External SPA**:
   - `Program.cs` only allows `http://localhost:5118`. Add the SPA dev origin (e.g., `http://localhost:5173`) to `.WithOrigins(...)`.
   - [`RefreshTokenCookieSettings.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/Authentication/RefreshTokenCookieSettings.cs) sets `Path = "/api/Auth"`, `Secure = false`, `SameSite = SameSiteMode.Lax`. Using `Path = "/"` avoids case-sensitive path mismatches (`/api/auth` vs `/api/Auth`), and cross-origin HTTPS deployments will need `SameSite = SameSiteMode.None` and `Secure = true`.
5. **Admin Bootstrapping**:
   - `RoleSeeder` seeds `Admin` and `Student` roles, and public `/api/auth/register` assigns `Student`, but there is currently no seeded default Admin user (via configuration/UserSecrets) to exercise Admin-protected endpoints out of the box.
6. **Validation & Minor Code Consistency Items**:
   - [`CreateStudentCommandValidator.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Common/Validators/CreateStudentCommandValidator.cs) caps `FirstName`/`LastName` at `50`, while `CreateStudentRequest` and EF `ApplicationDbContext` allow `100`. Other commands (such as `RegisterCommand`, `UpdateStudentProfileCommand`, `UpdateMyStudentProfileCommand`, `CreateSkillCommand`, `UpdateSkillCommand`) do not yet have FluentValidation validators.
   - [`RegisterCommandHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/Authentication/Commands/Register/RegisterCommandHandler.cs#L58) returns generic `["error"]` if `LinkToUser` throws, and `Student.Create` / `SaveChangesAsync` exceptions are not caught into `RegisterResultDto` (though the transaction rolls back automatically on disposal).
   - [`AssignSkillToStudentCommandHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Commands/AssignSkillToStudent/AssignSkillToStudentCommandHandler.cs#L45) error message typo when `!skill.IsActive`: `"Cannot assign students to an inactive student."` (should reference inactive skill).
   - [`DeleteStudentSkillCommandHandler.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Application/Features/StudentSkills/Commands/DeleteStudentSkill/DeleteStudentSkillCommandHandler.cs#L24) throws `InvalidOperationException` instead of `KeyNotFoundException` when the skill assignment does not exist.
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
| **B-1.3** | Global Exception Handling Middleware (`ValidationException` -> 400, unhandled -> 500) | 🟡 Partial | `StudentManagement.Presentation/Middleware/GlobalExceptionMiddleware.cs` |
| **B-1.3b** | Map `KeyNotFoundException` / `InvalidOperationException` / `ArgumentException` to 404/400 | ⏳ Pending | `GlobalExceptionMiddleware.cs` |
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
| **B-5.2** | `GET /api/me` (Get own student profile — Student) | 🟡 Bug | `MyProfileController.cs`, `GetMyProfileQueryHandler.cs` (`userId` vs `student.Id`) |
| **B-5.3** | `PUT /api/me` (Update own first/last name — Student) | ✅ Done | `MyProfileController.cs`, `UpdateMyStudentProfileCommandHandler.cs` |
| **B-5.4** | `GET /api/me/skills` (Get own assigned skills — Student) | ✅ Done | `MyProfileController.cs`, `GetMySkillsQueryHandler.cs` |
| **B-Sec.1** | Transactional Registration (`POST /api/auth/register`) with linked `Student` & `Student` role | ✅ Done | `AuthController.cs`, `RegisterCommandHandler.cs` |
| **B-Sec.2** | User Login (`POST /api/auth/login`) with Role claims & Cookie | ✅ Done | `AuthController.cs`, `LoginCommandHandler.cs` |
| **B-Sec.3** | Cookie-based Refresh Token Rotation (`POST /api/auth/refresh`, fixed expiration) | ✅ Done | `AuthController.cs`, `RefreshCommandHandler.cs` |
| **B-Sec.4** | Logout / Revoke Token & Delete Cookie (`POST /api/auth/logout`) | ✅ Done | `AuthController.cs`, `RevokeRefreshTokenCommandHandler.cs` |
| **B-Sec.5** | Role Seeding (`Admin`, `Student`) & Role Authorization (`Admin` + `Student`) | ✅ Done | `RoleSeeder.cs`, `StudentsController.cs`, `SkillsController.cs`, `MyProfileController.cs` |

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
  - Display First Name, Last Name, Email, and Active status.
- [ ] **Edit My Profile Form** (`PUT /api/me`):
  - Update First Name and Last Name.
- [ ] **My Skills Matrix** (`GET /api/me/skills`):
  - Read-only view of assigned skills and proficiency levels.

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
| **GET** | `/api/me` | 🔒 Bearer (`Student`) | Get authenticated student's own profile | 🟡 Bug (`skills` empty) |
| **PUT** | `/api/me` | 🔒 Bearer (`Student`) | Update authenticated student's first & last name | ✅ Live |
| **GET** | `/api/me/skills` | 🔒 Bearer (`Student`) | Get authenticated student's assigned skills | ✅ Live |

---

## 5. Post-MVP Roadmap (Future Phases)

```
MVP (Phase 1) ─────────────────► Phase 2 (UX & Scale) ─────────────► Phase 3 (Intelligence & Enterprise)
• Students & Skills CRUD (Done)  • Dashboard & Analytics           • Skill Matcher / Talent Search
• Skill Assignment (Done)        • Pagination & Server Sorting     • Fine-Grained RBAC Policies
• Auth, Cookies & RBAC (Done)    • Skill Categories (Tracks)       • Skill Endorsement Requests
• Student Self-Service (/api/me) • Audit Logs (CreatedAt/By)       • Export to PDF / Excel CV
• Exception Mapping & Bug Fixes  • Batch Operations                • Notification Webhooks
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
   - Seed initial Admin user, add `Instructor` role, and support skill endorsement workflows for `Student`-role users.
3. **Resume & CV Export**:
   - Export student skill profiles directly to PDF/Word.

---

## 6. Immediate Next Steps / Action Items

1. **Backend Polishing (Remaining ~4%)**:
   - **Fix `GetMyProfileQueryHandler.cs`**: Pass `student.Id` instead of `userId` to `_studentSkillRepository.GetAllStudentSkills(...)`, and remove the unused `Guid id` parameter from `MyProfileController.GetMyProfile`.
   - **Expand `GlobalExceptionMiddleware`**: Map `KeyNotFoundException` -> `404 Not Found`, `InvalidOperationException` / `ArgumentException` -> `400 Bad Request` (or `409 Conflict`) using `ProblemDetails`.
   - **Update CORS & Cookie Path**: Add the frontend dev server origin to `Program.cs` (`FrontendPolicy`) and change `RefreshTokenCookieSettings` / `Logout` cookie `Path` from `"/api/Auth"` to `"/"`.
   - **Validation Hardening & Admin Seeding**: Add FluentValidation validators for `RegisterCommand` and remaining commands, align `CreateStudentCommandValidator` max length (`50` vs `100`), and seed a default Admin account (via configuration/UserSecrets in Development).
2. **Frontend Initialization (Immediate Priority)**:
   - Initialize the SPA project in a `client/` or `frontend/` directory (Vite + React / Angular).
   - Configure Axios/Fetch instance with `withCredentials: true` to handle `HttpOnly` refresh token cookies.
   - Implement Auth screens, Admin screens (Student Directory, Student Profile, Skill Catalog), and Student Self-Service screen (`/me`).
3. **End-to-End Verification**:
   - Verify complete user flows: Register (`Student` role + linked `Student`) -> Access `/api/me` & `/api/me/skills` -> Login as `Admin` -> Manage `/api/students` and `/api/skills` -> Expire Access Token -> Auto-refresh via Cookie -> Logout (Cookie cleared).
