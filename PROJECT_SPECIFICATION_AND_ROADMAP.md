# Student & Skill Management System
## System Specification: Current State, MVP Scope & Future Roadmap

> **Last Updated**: November 21, 2026  
> **Backend Architecture**: ASP.NET Core Web API (Clean Architecture + CQRS + MediatR Pipeline + EF Core + ASP.NET Core Identity)  
> **Database**: SQL Server / LocalDB (`StudentSkillManagementDb`)  
> **Security Model**: JWT Access Token (Bearer) + `HttpOnly` Secure Refresh Token (Cookie)  

---

## 1. Project Roadmap Progress & Status Overview

```mermaid
flowchart LR
    M1["1. Core Backend CRUD<br/>(Students & Skills)"]
    M2["2. Student-Skill Relations<br/>(Proficiencies & Queries)"]
    M3["3. Security & Auth<br/>(Identity, JWT, HttpOnly Cookie)"]
    M4["4. Global Error Handling<br/>(Exception Middleware)"]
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
  - Core domain entities, repositories, CQRS commands/queries, API endpoints, MediatR pipeline behaviors (`LoggingBehavior`, `ValidationBehavior`), and full Identity + JWT + Cookie-based Refresh Token rotation are implemented.
  - Remaining items: Global Exception Middleware (`ProblemDetails` mapping) and minor handler bug fix on refresh expiration date.
- **Frontend MVP Scope**: **0% (Ready to Begin)**
  - API documentation and cookie credential requirements are documented; client SPA is ready for setup.
- **Overall MVP Progress**: **~50%** (Robust backend foundation ready for frontend connection).

---

## 2. Current Situation (As-Is State - Verified November 2026)

### 2.1 Backend State

| Area | Status | Verified Implementation Details |
|---|---|---|
| **Architecture** | ✅ **Complete** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Presentation`). CQRS with MediatR, pipeline behaviors, and repository pattern with EF Core. |
| **Students Module** | ✅ **100% Done** | - [`Student`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Domain/Entities/Student/Student.cs) domain entity with full validation.<br>- Full CRUD commands and queries implemented.<br>- Query responses return full student details **with assigned skills** and proficiency labels.<br>- `GetAll` includes search filtering (`searchTerm` on Name & Email) and status filtering (`isActive`).<br>- Secured via `[Authorize]` JWT Bearer attribute. |
| **Skills Module** | ✅ **100% Done** | - [`Skill`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Domain/Entities/Skill/Skill.cs) domain entity (`SetName(name)` verified).<br>- [`SkillRepository`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Infrastructure/Repositories/SkillRepository.cs) implemented.<br>- Full CQRS: Create, Update, Toggle Status, GetById, GetAll.<br>- [`SkillsController`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Presentation/Controllers/SkillsController.cs) public endpoints active. |
| **Student-Skills Module** | ✅ **100% Done** | - [`StudentSkill`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/StudentSkill.cs) entity and [`ProficiencyLevel`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Domain/Entities/StudentSkill/ProficiencyLevel.cs) enum (Beginner = 1, Intermediate = 2, Advanced = 3, Expert = 4).<br>- CQRS commands: Assign skill, update proficiency level, remove skill.<br>- CQRS query: Get all skills for a student.<br>- Endpoints live under `/api/students/{studentId}/skills`. |
| **Authentication & Security** | ✅ **Complete (Cookie-Based)** | - ASP.NET Core Identity with `ApplicationUser`.<br>- JWT Bearer authentication (60-minute access token) with configurable issuer/audience.<br>- Refresh token rotation (7-day validity), SHA-256 hashing, token family invalidation for reuse detection, and concurrency row versioning.<br>- **Cookie Transmission**: Refresh token now stored in secure `HttpOnly` cookie via [`RefreshTokenCookieSettings`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Presentation/Contracts/Authentication/RefreshTokenCookieSettings.cs); JSON response returns `(UserId, Email, AccessToken)`.<br>- Refresh endpoint (`POST /api/auth/refresh`) extracts refresh token directly from `Request.Cookies`.<br>- Swagger UI configured with Bearer token authentication. |
| **MediatR Pipeline Behaviors** | ✅ **Complete** | - [`LoggingBehavior<,>`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/LoggingBehavior.cs) logs incoming and handled requests.<br>- [`ValidationBehavior<,>`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Application/Common/Behaviors/ValidationBehavior.cs) executes FluentValidation validators before handlers. |
| **Validation Pipeline** | ✅ **Complete** | - Request DTOs (e.g. [`CreateStudentRequest`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/StudentManagement.Presentation/Contracts/Students/CreateStudentRequest.cs)) utilize Data Annotations (`[Required]`, `[MaxLength]`, `[EmailAddress]`).<br>- `[ApiController]` automatically validates incoming models via `ModelStateInvalidFilter`, returning standard `400 Bad Request` prior to action execution. |
| **CORS Policy** | ✅ **Complete (Credentials-Ready)** | - Policy `"FrontendPolicy"` registered in `Program.cs` with `.AllowCredentials()` for cookie transport across allowed frontend origins. |
| **Logging Configuration** | ✅ **Clarified** | - `LogLevel` configured in `appsettings.json` and `appsettings.Development.json`. `"Microsoft.AspNetCore": "Warning"` can be changed to `"Information"` for detailed HTTP request pipeline traces. |
| **Global Exception Handling** | ⏳ **Pending** | - `// To be done: Add global exception middleware` noted in `Program.cs`. Needed to convert uncaught domain and validation exceptions into standardized RFC 7807 `ProblemDetails`. |

---

### 2.2 Known Backend Fixes & Improvements

1. **`RefreshCommandHandler.cs` Expiration Date Bug**:
   - In `RefreshCommandHandler.Handle()`, line 83 returns `storedToken.ExpiresAtUtc` instead of `newRefreshToken.ExpiresAtUtc`. This must be updated to ensure the rotated refresh token cookie receives the fresh 7-day expiration instead of the old token's expiration date.
2. **`RefreshTokenCookieSettings.cs` Path & SameSite**:
   - Ensure `Path = "/"` (rather than case-sensitive `"/api/auth"`) so cookies match all controller casing variations and logout paths.
   - For cross-origin frontend setups on HTTPS, set `SameSiteMode.None` and `Secure = true`.
3. **`AuthController.Logout` Cookie Clearing**:
   - `Logout` endpoint should clear the refresh token cookie via `Response.Cookies.Delete(RefreshTokenCookieSettings.CookieName)` in addition to revoking it in the database.

---

### 2.3 Frontend State

| Area | Status | Details |
|---|---|---|
| **Client Application** | ⏳ **0% (Ready to Begin)** | No frontend directory initialized yet. Full API contract and integration guide documented in [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md). Requires `credentials: 'include'` / `withCredentials: true` for cookie handling. |

---

## 3. Detailed MVP Feature Checklist

### 3.1 Backend Features

| ID | Feature Description | Status | Reference Files |
|---|---|---|---|
| **B-1.1** | Fix bug in `Skill.cs` (`SetName(name)`) | ✅ Done | `StudentManagement.Domain/Entities/Skill/Skill.cs` |
| **B-1.2** | Enable CORS in `Program.cs` with `.AllowCredentials()` | ✅ Done | `StudentManagement.Presentation/Program.cs` |
| **B-1.3** | Global Exception Handling Middleware (`ProblemDetails`) | ⏳ Pending | `StudentManagement.Presentation/Program.cs` |
| **B-1.4** | MediatR `LoggingBehavior` & `ValidationBehavior` | ✅ Done | `Application/Common/Behaviors/` |
| **B-2.1** | `GET /api/skills` (List catalog skills) | ✅ Done | `SkillsController.cs`, `GetAllSkillsQueryHandler.cs` |
| **B-2.2** | `GET /api/skills/{id}` (Single skill details) | ✅ Done | `SkillsController.cs`, `GetSkillByIdQueryHandler.cs` |
| **B-2.3** | `POST /api/skills` (Create skill) | ✅ Done | `SkillsController.cs`, `CreateSkillCommandHandler.cs` |
| **B-2.4** | `PUT /api/skills/{id}` (Update skill) | ✅ Done | `SkillsController.cs`, `UpdateSkillCommandHandler.cs` |
| **B-2.5** | `PATCH /api/skills/{id}/status` (Toggle active/inactive) | ✅ Done | `SkillsController.cs`, `ChangeSkillStatusCommandHandler.cs` |
| **B-3.1** | `GET /api/students/{id}/skills` (List student's skills) | ✅ Done | `StudentsController.cs`, `GetAllStudentSkillsQueryHandler.cs` |
| **B-3.2** | `POST /api/students/{id}/skills` (Assign skill + proficiency) | ✅ Done | `StudentsController.cs`, `AssignSkillToStudentCommandHandler.cs` |
| **B-3.3** | `PUT /api/students/{id}/skills/{skillId}` (Update proficiency) | ✅ Done | `StudentsController.cs`, `UpdateProficiencyLevelCommandHandler.cs` |
| **B-3.4** | `DELETE /api/students/{id}/skills/{skillId}` (Remove skill) | ✅ Done | `StudentsController.cs`, `DeleteStudentSkillCommandHandler.cs` |
| **B-4.1** | Include assigned skills in `GET /api/students/{id}` response | ✅ Done | `GetStudentByIdQueryHandler.cs` |
| **B-4.2** | Add `searchTerm` & `isActive` filters in `GET /api/students` | ✅ Done | `GetAllStudentsQueryHandler.cs`, `StudentRepository.cs` |
| **B-Sec.1**| User Registration (`POST /api/auth/register`) with Cookie | ✅ Done | `AuthController.cs`, `RegisterCommandHandler.cs` |
| **B-Sec.2**| User Login (`POST /api/auth/login`) with Cookie | ✅ Done | `AuthController.cs`, `LoginCommandHandler.cs` |
| **B-Sec.3**| Cookie-based Refresh Token Rotation (`POST /api/auth/refresh`)| ✅ Done | `AuthController.cs`, `RefreshCommandHandler.cs` |
| **B-Sec.4**| Logout / Revoke Token (`POST /api/auth/logout`) | ✅ Done | `AuthController.cs`, `RevokeRefreshTokenCommandHandler.cs` |

---

### 3.2 Frontend MVP Features (Immediate Next Phase)

The frontend client will consume the backend API according to [`API_DOCUMENTATION_FOR_FRONTEND.md`](file:///c:/ITI/StudentManagementApp/StudentMnagementApp/API_DOCUMENTATION_FOR_FRONTEND.md):

#### F-0: Frontend Project Infrastructure
- [ ] Initialize SPA (Vite + React / Angular with TypeScript).
- [ ] Setup UI component library / Tailwind CSS.
- [ ] Configure HTTP client (Axios / Fetch) with `baseURL` and `withCredentials: true` / `credentials: 'include'`.
- [ ] Configure JWT Bearer request interceptor (`Authorization: Bearer <accessToken>`).
- [ ] Configure Axios response interceptor for automatic `/api/auth/refresh` (cookie-based) on `401 Unauthorized`.
- [ ] Setup auth state / context (stores user profile, access token in memory).

#### F-1: Authentication Screens (`/login`, `/register`)
- [ ] **Login Screen**: Email & password inputs, error alerts, redirect to `/students`.
- [ ] **Register Screen**: Email & password validation matching Identity policy.

#### F-2: Student Directory Screen (`/students`)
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

#### F-3: Student Details & Skill Profile Screen (`/students/:id`)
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

#### F-4: Skill Catalog Screen (`/skills`)
- [ ] **Catalog Table**:
  - Skill Name, Description, Status, Actions.
- [ ] **Create Skill Modal**:
  - Name (required), Description (optional).
- [ ] **Edit Skill Modal**:
  - Update Name & Description.
- [ ] **Toggle Skill Status**:
  - Activate / Deactivate.

---

## 4. MVP API Contract Overview

| Method | Endpoint | Auth | Transport / Payload | Status |
|---|---|---|---|---|
| **POST** | `/api/auth/register` | ❌ Public | Body: `{ email, password }`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` | ✅ Live |
| **POST** | `/api/auth/login` | ❌ Public | Body: `{ email, password }`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` | ✅ Live |
| **POST** | `/api/auth/refresh` | ❌ Public | Cookie: `refreshToken`<br>Returns: JSON `(userId, email, accessToken)` + `Set-Cookie: refreshToken` (rotated) | ✅ Live |
| **POST** | `/api/auth/logout` | ❌ Public | Body: `{ refreshToken }` (or Cookie)<br>Revokes token family | ✅ Live |
| **GET** | `/api/skills` | ❌ Public | Query catalog skills | ✅ Live |
| **GET** | `/api/skills/{id}` | ❌ Public | Get skill by ID | ✅ Live |
| **POST** | `/api/skills` | ❌ Public | Create skill | ✅ Live |
| **PUT** | `/api/skills/{id}` | ❌ Public | Update skill | ✅ Live |
| **PATCH** | `/api/skills/{id}/status` | ❌ Public | Toggle active/inactive skill | ✅ Live |
| **GET** | `/api/students?searchTerm=&isActive=` | 🔒 Bearer | List students with skills + search/filter | ✅ Live |
| **GET** | `/api/students/{id}` | 🔒 Bearer | Get student profile with assigned skills | ✅ Live |
| **POST** | `/api/students` | 🔒 Bearer | Create new student (auto-validated 400 on error) | ✅ Live |
| **PUT** | `/api/students/{id}` | 🔒 Bearer | Update student profile | ✅ Live |
| **PATCH** | `/api/students/{id}/status` | 🔒 Bearer | Toggle active/inactive student | ✅ Live |
| **GET** | `/api/students/{id}/skills` | 🔒 Bearer | Get skills of a student | ✅ Live |
| **POST** | `/api/students/{id}/skills` | 🔒 Bearer | Assign skill to student (proficiency 1–4) | ✅ Live |
| **PUT** | `/api/students/{id}/skills/{skillId}` | 🔒 Bearer | Update skill proficiency | ✅ Live |
| **DELETE** | `/api/students/{id}/skills/{skillId}` | 🔒 Bearer | Remove skill from student | ✅ Live |

---

## 5. Post-MVP Roadmap (Future Phases)

```
MVP (Phase 1) ─────────────────► Phase 2 (UX & Scale) ─────────────► Phase 3 (Intelligence & Enterprise)
• Students CRUD (Done)          • Dashboard & Analytics           • Skill Matcher / Talent Search
• Skill Catalog (Done)          • Pagination & Server Sorting     • Role-Based Access (Admin/Mentor/Student)
• Skill Assignment (Done)       • Skill Categories (Tracks)       • Student Self-Service Portal
• Auth & HttpOnly Cookie (Done) • Audit Logs (CreatedAt/By)       • Export to PDF / Excel CV
• Global Exception Middleware   • Batch Operations                • Notification Webhooks
• Frontend Client SPA (Next)
```

### Phase 2: User Experience & Scale
1. **Dashboard & Analytics Screen (`/dashboard`)**:
   - Metrics: Total students, active percentage, top skills distribution chart.
2. **Server-Side Pagination & Sorting**:
   - Replace unbounded lists with `PagedResult<T>` (`pageIndex`, `pageSize`, `totalPages`, `totalCount`).
   - Add column sorting (`sortBy`, `sortOrder`).
3. **Skill Categories / Specialization Tracks**:
   - Group skills by category (e.g. Frontend, Backend, Cloud, DevOps, Database).
4. **Audit Logging**:
   - Add `CreatedAtUtc`, `ModifiedAtUtc`, and auditing user references across entities.

### Phase 3: Strategic & Enterprise Capabilities
1. **Talent Matcher / Skill Search (`/talent-matcher`)**:
   - Search students matching combinations of skills & minimum proficiency thresholds (e.g., `C# >= Advanced` AND `SQL Server >= Intermediate`).
2. **Fine-Grained Role-Based Access Control (RBAC)**:
   - Enforce distinct policies for `Admin`, `Instructor`, and `Student` across endpoints.
3. **Student Self-Service Portal**:
   - Allow students to view their profile and request skill endorsements.
4. **Resume & CV Export**:
   - Export student skill profiles directly to PDF/Word.

---

## 6. Immediate Next Steps / Action Items

1. **Backend Polishing (Remaining ~4%)**:
   - **Fix token expiration in `RefreshCommandHandler.cs`**: Return `newRefreshToken.ExpiresAtUtc` so the cookie expiration date is refreshed.
   - **Add Global Exception Middleware**: Catch `ValidationException`, `ArgumentException`, and `KeyNotFoundException` to return RFC 7807 `ProblemDetails` with HTTP 400/404/500 instead of crashing.
   - **Update `Logout`**: Ensure `Response.Cookies.Delete(RefreshTokenCookieSettings.CookieName)` is called.
2. **Frontend Initialization (Immediate Priority)**:
   - Initialize the SPA project in a `client/` or `frontend/` directory (Vite + React / Angular).
   - Configure Axios/Fetch instance with `withCredentials: true` to handle `HttpOnly` refresh token cookies.
   - Implement Auth screens, Student Directory, Student Profile, and Skill Catalog screens.
3. **End-to-End Verification**:
   - Verify complete user flow: Register -> Login (Receive Cookie) -> Access Student Endpoints (Bearer) -> Expire Access Token -> Auto-refresh via Cookie -> Logout (Cookie cleared).
