# Student & Skill Management API Documentation for Frontend

> **Generated / Updated**: December 7, 2026  
> **Backend Architecture**: ASP.NET Core Web API (.NET 10, Clean Architecture + CQRS + MediatR)  
> **Server Base URL**:  
> - HTTPS: `https://localhost:7044`  
> - HTTP: `http://localhost:5118`  
> - Swagger UI: `https://localhost:7044/swagger` (or `http://localhost:5118/swagger`)  

---

## 1. Project Overview & Integration Notes

### 1.1 CORS & Cookie Credentials Status
- **CORS is enabled** on the backend with policy `"FrontendPolicy"` allowing any header, any method, and credentials (`.AllowCredentials()`).
- **Currently configured allowed origin** in [`Program.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Program.cs#L29-L40): `http://localhost:5118`.
  - ⚠️ **Frontend Setup Note**: Before connecting an external SPA dev server (e.g., Vite `http://localhost:5173`, React `http://localhost:3000`, Angular `http://localhost:4200`), add its origin to `.WithOrigins(...)` in `Program.cs`.
- Frontend clients **MUST** include credentials (`withCredentials: true` in Axios, or `credentials: 'include'` in Fetch) on auth requests so the browser stores and sends the `HttpOnly` refresh token cookie.

### 1.2 Authentication & Role-Based Authorization (RBAC)
- **Authentication system is live** under `/api/auth` (ASP.NET Core Identity + JWT Bearer Access Token + `HttpOnly` Cookie Refresh Token).
- **Roles**: Two roles are seeded automatically on startup ([`RoleSeeder.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Infrastructure/Identity/RoleSeeder.cs)): `"Admin"` and `"Student"` (along with a seeded default Admin user).
  - Users created via `POST /api/auth/register` are automatically assigned the **`Student`** role and linked to a newly created `Student` profile record (`Student.UserId`).
  - JWT access tokens include `ClaimTypes.NameIdentifier`, `ClaimTypes.Email`, `jti`, and `ClaimTypes.Role` claims.
- **Endpoint Access Matrix**:
  - **`AuthController` (`/api/auth`)**: Public (no Bearer token required).
  - **`SkillsController` (`/api/skills`)**:
    - `GET /api/skills` and `GET /api/skills/{id}` are **Public**.
    - `POST /api/skills`, `PUT /api/skills/{id}`, and `PATCH /api/skills/{id}/status` require **`Admin`** role (`[Authorize(Roles = "Admin")]`).
  - **`StudentsController` (`/api/students` and `/api/students/{studentId}/skills`)**:
    - All endpoints require authentication (`[Authorize]`) **and** the **`Admin`** role (`[Authorize(Roles = "Admin")]`).
    - Returns `401 Unauthorized` if the Bearer token is missing, expired, or invalid.
    - Returns `403 Forbidden` if the authenticated user does not have the `Admin` role.
  - **`MyProfileController` (`/api/me`)**:
    - Student self-service endpoints (`GET /api/me`, `PUT /api/me`, `GET /api/me/skills`, `POST /api/me/skills`, `PUT /api/me/skills/{skillId}`, `DELETE /api/me/skills/{skillId}`).
    - All endpoints require authentication **and** the **`Student`** role (`[Authorize(Roles = "Student")]`).
    - Returns `401 Unauthorized` if unauthenticated, or `403 Forbidden` if the authenticated user does not have the `Student` role.

### 1.3 Token Lifetime & Cookie Details
- **Access Token**: JWT format returned in the JSON response body, validity: **60 minutes** (`ClockSkew = TimeSpan.Zero`).
- **Refresh Token**: Opaque URL-safe string delivered via **`HttpOnly` Cookie** (`refreshToken`), validity: **7 days**.
- **Current Cookie Options** ([`RefreshTokenCookieSettings.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Contracts/Authentication/RefreshTokenCookieSettings.cs)):
  - `Name`: `refreshToken`
  - `HttpOnly`: `true`
  - `Secure`: `false`
  - `SameSite`: `Lax`
  - `Path`: `/api/Auth`
  - ⚠️ **Case-Sensitivity Note**: Because `Path` is set to `/api/Auth`, ensure frontend calls or reverse proxies handle cookie path matching consistently (or update `Path = "/"` and `SameSite = SameSiteMode.None; Secure = true` for cross-origin HTTPS SPAs).
- **Refresh Token Rotation**: Each call to `POST /api/auth/refresh` reads the `refreshToken` cookie, revokes the old token, issues a new access token in the JSON body, and sets a fresh rotated refresh token (with a new 7-day expiration) in the `Set-Cookie` response header.
- **Reuse Detection / Revocation**: If an already-revoked refresh token is submitted, the server revokes the entire token family and returns `401 Unauthorized`.

### 1.4 Validation & Standardized Error Responses (`ProblemDetails`)
- **Model / Data Annotation Validation** (`[ApiController]`): Invalid request bodies return `400 Bad Request` (`ValidationProblemDetails`).
- **Global Exception Handling** ([`GlobalExceptionMiddleware.cs`](file:///d:/Faculty/ITI/Military/StudentMnagementApp/StudentManagement.Presentation/Middleware/GlobalExceptionMiddleware.cs)):
  All unhandled exceptions are converted into RFC 9110 / RFC 7807 `application/problem+json` responses with `status`, `title`, `type`, `instance`, and `traceId` (plus `errors` for validation failures, and `detail` for client-safe domain errors):
  - **`400 Bad Request` (`ValidationException`)** — FluentValidation failures (`CreateStudentCommand`, `AssignMySkillCommand`, `UpdateMySkillCommand`, `DeleteMySkillCommand`):
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
      "title": "One or more validation errors occurred.",
      "status": 400,
      "instance": "/api/students",
      "traceId": "...",
      "errors": {
        "FirstName": ["'First Name' must not be empty."]
      }
    }
    ```
  - **`400 Bad Request` (`ArgumentException`, `ArgumentOutOfRangeException`, `BadHttpRequestException`)** — Domain argument/enum invariant violations:
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
      "title": "Invalid request.",
      "status": 400,
      "detail": "Email address is invalid. (Parameter 'email')",
      "instance": "/api/students",
      "traceId": "..."
    }
    ```
  - **`401 Unauthorized` (`UnauthorizedAccessException`)** — Missing authenticated user claim (`ICurrentUser.UserId`).
  - **`404 Not Found` (`KeyNotFoundException`)** — Missing student, skill, or student-skill assignment:
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
      "title": "Resource not found.",
      "status": 404,
      "detail": "Student not found.",
      "instance": "/api/students/...",
      "traceId": "..."
    }
    ```
  - **`409 Conflict` (`InvalidOperationException`)** — Business state or uniqueness conflicts (e.g., duplicate skill name, already assigned skill, updating an inactive student/skill, assigning to/from an inactive student/skill):
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
      "title": "Operation conflict.",
      "status": 409,
      "detail": "A skill with this name already exists.",
      "instance": "/api/skills",
      "traceId": "..."
    }
    ```
  - **`500 Internal Server Error`** — Unexpected exceptions (`detail` is only included in `Development`).

### 1.5 Recommended Frontend Auth Workflow
```
[Login / Register withCredentials: true]
           │
           ├──> Returns JSON: { userId, email, accessToken }
           └──> Browser automatically stores HttpOnly Cookie: refreshToken
           │
           ▼
Store `accessToken` in memory / client state (read role claims to route Admin vs Student views)
           │
           ▼
Attach `Authorization: Bearer <accessToken>` to secured endpoints:
  • Admin:   /api/students, /api/skills (POST/PUT/PATCH)
  • Student: /api/me, /api/me/skills
           │
Is response 401 Unauthorized?
     ├── Yes ──> Call POST /api/auth/refresh (withCredentials: true, empty body)
     │             ├── Success (200) ──> Update accessToken in memory, retry original request
     │             └── Failure (401) ──> Clear session & redirect to /login
     └── No  ──> Continue normally (handle 403 Forbidden if user lacks required role)
```

### 1.6 Common Data Types & Enums
- **IDs**: UUID / GUID string (e.g., `"3fa85f64-5717-4562-b3fc-2c963f66afa6"`).
- **`ProficiencyLevel` Enum**:
  ```json
  1 = Beginner
  2 = Intermediate
  3 = Advanced
  4 = Expert
  ```

---

## 2. Authentication API (`/api/auth`)
> **Auth Required**: No (Public)

---

### 2.1 Register New User
Registers a new user account, creates a linked `Student` profile record in a database transaction, assigns the `Student` role, and automatically issues access and refresh tokens upon success.

- **Method**: `POST`
- **URL**: `/api/auth/register`
- **Headers**: `Content-Type: application/json`
- **Request Body**:
```json
{
  "firstName": "Sara",
  "lastName": "Hassan",
  "email": "sara.hassan@example.com",
  "password": "Password123!"
}
```
| Field | Type | Required | Notes |
|---|---|---|---|
| `firstName` | string | **Yes** | Student first name (cannot be whitespace; max 100 chars in DB) |
| `lastName` | string | **Yes** | Student last name (cannot be whitespace; max 100 chars in DB) |
| `email` | string | **Yes** | Valid email address |
| `password` | string | **Yes** | Must satisfy ASP.NET Core Identity rules (uppercase, lowercase, digit, non-alphanumeric, min 6 chars) |

- **Response `200 OK` (Registration Succeeded)**:
  - **Headers**: `Set-Cookie: refreshToken=<token>; expires=...; path=/api/Auth; samesite=lax; httponly`
  - **Body**:
```json
{
  "userId": "4c944122-bc57-410a-b3aa-ee1129f12345",
  "email": "sara.hassan@example.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```
- **Response `400 Bad Request` (Identity / Password / Registration Failure)**:
```json
{
  "errors": [
    "Passwords must have at least one non alphanumeric character.",
    "Passwords must have at least one digit ('0'-'9').",
    "Passwords must have at least one uppercase ('A'-'Z')."
  ]
}
```

---

### 2.2 Login
Authenticates an existing user and returns access and refresh tokens.

- **Method**: `POST`
- **URL**: `/api/auth/login`
- **Headers**: `Content-Type: application/json`
- **Request Body**:
```json
{
  "email": "user@example.com",
  "password": "Password123!"
}
```
| Field | Type | Required | Notes |
|---|---|---|---|
| `email` | string | **Yes** | Registered email |
| `password` | string | **Yes** | Account password |

- **Response `200 OK` (Login Succeeded)**:
  - **Headers**: `Set-Cookie: refreshToken=<token>; expires=...; path=/api/Auth; samesite=lax; httponly`
  - **Body**:
```json
{
  "userId": "4c944122-bc57-410a-b3aa-ee1129f12345",
  "email": "user@example.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```
- **Response `401 Unauthorized` (Invalid Credentials)**:
```json
{
  "message": "Invalid email or password."
}
```

---

### 2.3 Refresh Access Token
Issues a new access token and rotated refresh token using the active refresh token read from the `refreshToken` cookie.

- **Method**: `POST`
- **URL**: `/api/auth/refresh`
- **Headers**: 
  - `Accept: application/json`
  - Cookie: `refreshToken=<token>` (sent automatically when `credentials: 'include'` / `withCredentials: true`)
- **Request Body**: *(None / Empty)*

- **Response `200 OK` (Refreshed Successfully)**:
  - **Headers**: `Set-Cookie: refreshToken=<new-rotated-token>; expires=...; path=/api/Auth; samesite=lax; httponly`
  - **Body**:
```json
{
  "userId": "4c944122-bc57-410a-b3aa-ee1129f12345",
  "email": "user@example.com",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```
- **Response `401 Unauthorized` (Missing Cookie)**: Empty body (`401`).
- **Response `401 Unauthorized` (Expired / Revoked / Invalid Token)**:
```json
{
  "message": "Invalid or expired refresh token."
}
```

---

### 2.4 Logout (Revoke Refresh Token)
Reads the `refreshToken` cookie, revokes the entire refresh token family in the database, and deletes the cookie from the browser.

- **Method**: `POST`
- **URL**: `/api/auth/logout`
- **Headers**:
  - Cookie: `refreshToken=<token>` (sent automatically when `credentials: 'include'` / `withCredentials: true`)
- **Request Body**: *(None / Empty)*

- **Response `204 No Content`**: Token family revoked and `refreshToken` cookie deleted. Frontend should purge in-memory `accessToken` and user state.
- **Response `401 Unauthorized` (Missing Cookie)**: Empty body (`401`).
- **Response `401 Unauthorized` (Invalid / Already Revoked Token)**:
```json
{
  "message": "Error in revoke refresh token"
}
```

---

## 3. Skills API (`/api/skills`)
> **Read Endpoints (`GET`)**: Public  
> **Write Endpoints (`POST`, `PUT`, `PATCH`)**: Requires `Authorization: Bearer <accessToken>` with **`Admin`** role

---

### 3.1 Get All Skills
Returns a list of all skills registered in the catalog.

- **Method**: `GET`
- **URL**: `/api/skills`
- **Auth**: Public
- **Headers**: `Accept: application/json`
- **Response `200 OK`**:
```json
[
  {
    "id": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
    "name": "C# / .NET",
    "description": "Object-oriented programming and web development with .NET Core",
    "isActive": true
  },
  {
    "id": "7b8d1e21-5a33-4f90-87ef-32b0d0a5127e",
    "name": "Angular",
    "description": "Frontend SPA framework",
    "isActive": true
  }
]
```

---

### 3.2 Get Skill By ID
Retrieves details for a single skill.

- **Method**: `GET`
- **URL**: `/api/skills/{id}`
- **Auth**: Public
- **URL Parameters**: `id` (GUID)
- **Response `200 OK`**:
```json
{
  "id": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
  "name": "C# / .NET",
  "description": "Object-oriented programming and web development with .NET Core",
  "isActive": true
}
```
- **Response `404 Not Found`**: Returned if the ID does not exist.

---

### 3.3 Create Skill
Registers a new skill in the catalog.

- **Method**: `POST`
- **URL**: `/api/skills`
- **Auth**: Bearer Token (**Admin** role required)
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **Request Body**:
```json
{
  "name": "React",
  "description": "Component-based UI development"
}
```
| Field | Type | Required | Max Length | Notes |
|---|---|---|---|---|
| `name` | string | **Yes** | 100 | Skill name (must be unique) |
| `description` | string | No | 500 | Optional description |

- **Response `201 Created`**:
```json
{
  "id": "3b29c91f-0e12-4217-91a5-e325170dcb01"
}
```
- **Response Header**: `Location: /api/skills/{new-id}`
- **Response `400 Bad Request`**: Data annotation or domain argument validation error.
- **Response `401 Unauthorized` / `403 Forbidden`**: Missing/invalid token or caller is not an `Admin`.
- **Response `409 Conflict`**: Skill name already exists (`"A skill with this name already exists."`).

---

### 3.4 Update Skill
Updates an existing active skill's name and description.

- **Method**: `PUT`
- **URL**: `/api/skills/{id}`
- **Auth**: Bearer Token (**Admin** role required)
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `id` (GUID)
- **Request Body**:
```json
{
  "name": "React.js",
  "description": "Modern frontend development with React & hooks"
}
```
- **Response `204 No Content`**: Update succeeded.
- **Response `400 Bad Request`**: Data annotation or domain argument validation error.
- **Response `401 Unauthorized` / `403 Forbidden`**: Missing/invalid token or caller is not an `Admin`.
- **Response `404 Not Found`**: Skill not found.
- **Response `409 Conflict`**: Duplicate skill name or skill is inactive (`"An inactive skill cannot be updated"`).

---

### 3.5 Change Skill Status (Activate / Deactivate)
Toggles skill status. Inactive skills cannot be newly assigned to students or updated.

- **Method**: `PATCH`
- **URL**: `/api/skills/{id}/status`
- **Auth**: Bearer Token (**Admin** role required)
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `id` (GUID)
- **Request Body**:
```json
{
  "isActive": false
}
```
- **Response `204 No Content`**: Status changed successfully.
- **Response `401 Unauthorized` / `403 Forbidden`**: Missing/invalid token or caller is not an `Admin`.
- **Response `404 Not Found`**: Skill not found.

---

## 4. Students API (`/api/students`)
> **Auth Required**: Yes — `Authorization: Bearer <accessToken>` (**`Admin`** role required on all endpoints)

---

### 4.1 Get All Students (With Search & Filter)
Returns students list, each including their assigned skills and proficiency levels.

- **Method**: `GET`
- **URL**: `/api/students`
- **Headers**: `Authorization: Bearer <accessToken>`
- **Query Parameters**:
  - `searchTerm` *(optional, string)*: Filters by First Name, Last Name, or Email.
  - `isActive` *(optional, boolean)*: Filters by active status (`true` or `false`).
- **Example URL**: `/api/students?searchTerm=ahmed&isActive=true`
- **Response `200 OK`**:
```json
[
  {
    "id": "b3e05a8f-22a4-473d-9d11-3e4cb45df749",
    "firstName": "Ahmed",
    "lastName": "Ali",
    "email": "ahmed.ali@example.com",
    "isActive": true,
    "skills": [
      {
        "skillId": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
        "skillName": "C# / .NET",
        "proficiencyLevel": 3,
        "proficiencyLevelName": "Advanced"
      },
      {
        "skillId": "7b8d1e21-5a33-4f90-87ef-32b0d0a5127e",
        "skillName": "Angular",
        "proficiencyLevel": 2,
        "proficiencyLevelName": "Intermediate"
      }
    ]
  }
]
```
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.

---

### 4.2 Get Student By ID
Returns detailed profile for a specific student, including all their assigned skills.

- **Method**: `GET`
- **URL**: `/api/students/{id}`
- **Headers**: `Authorization: Bearer <accessToken>`
- **URL Parameters**: `id` (GUID)
- **Response `200 OK`**:
```json
{
  "id": "b3e05a8f-22a4-473d-9d11-3e4cb45df749",
  "firstName": "Ahmed",
  "lastName": "Ali",
  "email": "ahmed.ali@example.com",
  "isActive": true,
  "skills": [
    {
      "skillId": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
      "skillName": "C# / .NET",
      "proficiencyLevel": 3,
      "proficiencyLevelName": "Advanced"
    }
  ]
}
```
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Student does not exist.

---

### 4.3 Create Student
Enrolls a new student. Initial status defaults to `true` (Active).

- **Method**: `POST`
- **URL**: `/api/students`
- **Headers**: 
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **Request Body**:
```json
{
  "firstName": "Sara",
  "lastName": "Hassan",
  "email": "sara.hassan@example.com"
}
```
| Field | Type | Required | Max Length | Notes |
|---|---|---|---|---|
| `firstName` | string | **Yes** | 50 (validator) / 100 (DTO) | Cannot be empty/whitespace; `CreateStudentCommandValidator` enforces max 50 |
| `lastName` | string | **Yes** | 50 (validator) / 100 (DTO) | Cannot be empty/whitespace; `CreateStudentCommandValidator` enforces max 50 |
| `email` | string | **Yes** | 255 | Must be valid email address format |

- **Response `201 Created`**:
```json
{
  "id": "6d1234ef-5678-90ab-cdef-1234567890ab"
}
```
- **Response Header**: `Location: /api/students/{new-id}`
- **Response `400 Bad Request`**: Data annotation, FluentValidation, or domain argument error.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.

---

### 4.4 Update Student Profile
Updates personal information for an active student.

- **Method**: `PUT`
- **URL**: `/api/students/{id}`
- **Headers**: 
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `id` (GUID)
- **Request Body**:
```json
{
  "firstName": "Sara",
  "lastName": "Mohamed",
  "email": "sara.mohamed@example.com"
}
```
- **Response `204 No Content`**: Profile updated successfully.
- **Response `400 Bad Request`**: Request DTO or domain argument validation failed.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Student not found.
- **Response `409 Conflict`**: Student is inactive (`"An inactive student cannot update their profile."`).

---

### 4.5 Change Student Status (Activate / Deactivate)
Toggles a student between active and inactive.

- **Method**: `PATCH`
- **URL**: `/api/students/{id}/status`
- **Headers**: 
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `id` (GUID)
- **Request Body**:
```json
{
  "isActive": false
}
```
- **Response `204 No Content`**: Status changed successfully.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Student not found.

---

## 5. Student Skills Sub-Resource API (`/api/students/{studentId}/skills`)
> **Auth Required**: Yes — `Authorization: Bearer <accessToken>` (**`Admin`** role required on all endpoints)

---

### 5.1 Get All Skills for a Student
- **Method**: `GET`
- **URL**: `/api/students/{studentId}/skills`
- **Headers**: `Authorization: Bearer <accessToken>`
- **URL Parameters**: `studentId` (GUID)
- **Response `200 OK`**:
```json
[
  {
    "skillId": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
    "skillName": "C# / .NET",
    "proficiencyLevel": 3,
    "proficiencyLevelName": "Advanced"
  }
]
```
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.

---

### 5.2 Assign Skill to Student
Assigns an active skill from the catalog to an active student with a chosen proficiency level.

- **Method**: `POST`
- **URL**: `/api/students/{studentId}/skills`
- **Headers**: 
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `studentId` (GUID)
- **Request Body**:
```json
{
  "skillId": "7b8d1e21-5a33-4f90-87ef-32b0d0a5127e",
  "proficiency": 2
}
```
| Field | Type | Required | Values | Notes |
|---|---|---|---|---|
| `skillId` | string (GUID) | **Yes** | Existing active skill ID | Cannot be empty |
| `proficiency` | integer | **Yes** | `1`, `2`, `3`, `4` | `1`=Beginner, `2`=Intermediate, `3`=Advanced, `4`=Expert |

- **Response `204 No Content`**: Assigned successfully.
- **Response `400 Bad Request`**: Malformed JSON / invalid enum or argument value.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Student or Skill not found.
- **Response `409 Conflict`**: Student is inactive, Skill is inactive, or skill is already assigned.

---

### 5.3 Update Student Skill Proficiency Level
Updates the proficiency level of an already assigned skill.

- **Method**: `PUT`
- **URL**: `/api/students/{studentId}/skills/{skillId}`
- **Headers**: 
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**:
  - `studentId` (GUID)
  - `skillId` (GUID)
- **Request Body**:
```json
{
  "proficiency": 3
}
```
- **Response `204 No Content`**: Updated successfully.
- **Response `400 Bad Request`**: Malformed JSON / invalid enum or proficiency value.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Student not found or skill is not assigned to the student.

---

### 5.4 Remove Skill from Student
Removes an assigned skill from the student's profile.

- **Method**: `DELETE`
- **URL**: `/api/students/{studentId}/skills/{skillId}`
- **Headers**: `Authorization: Bearer <accessToken>`
- **URL Parameters**:
  - `studentId` (GUID)
  - `skillId` (GUID)
- **Response `204 No Content`**: Removed successfully.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Admin` role.
- **Response `404 Not Found`**: Skill is not assigned to the student.

---

## 6. Student Self-Service API (`/api/me`)
> **Auth Required**: Yes — `Authorization: Bearer <accessToken>` (**`Student`** role required on all endpoints)  
> Resolves the authenticated user via JWT `ClaimTypes.NameIdentifier` (`ICurrentUser.UserId`) and looks up the linked `Student` record (`Student.UserId`).

---

### 6.1 Get My Profile
Returns the authenticated student's own profile and assigned skills.

- **Method**: `GET`
- **URL**: `/api/me`
- **Headers**: `Authorization: Bearer <accessToken>`
- **Response `200 OK`**:
```json
{
  "id": "b3e05a8f-22a4-473d-9d11-3e4cb45df749",
  "firstName": "Sara",
  "lastName": "Hassan",
  "email": "sara.hassan@example.com",
  "isActive": true,
  "skills": [
    {
      "skillId": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
      "skillName": "C# / .NET",
      "proficiencyLevel": 3,
      "proficiencyLevelName": "Advanced"
    }
  ]
}
```
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.
- **Response `404 Not Found`**: No `Student` profile is linked to the authenticated user.

---

### 6.2 Update My Profile
Updates the authenticated active student's first name and last name (email cannot be changed here).

- **Method**: `PUT`
- **URL**: `/api/me`
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **Request Body**:
```json
{
  "firstName": "Sara",
  "lastName": "Mohamed"
}
```
| Field | Type | Required | Max Length | Notes |
|---|---|---|---|---|
| `firstName` | string | **Yes** | 100 | Cannot be empty/whitespace |
| `lastName` | string | **Yes** | 100 | Cannot be empty/whitespace |

- **Response `204 No Content`**: Profile updated successfully.
- **Response `400 Bad Request`**: Data annotation or domain argument validation failed.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.
- **Response `404 Not Found`**: No `Student` profile is linked to the authenticated user.
- **Response `409 Conflict`**: Student account is inactive (`"An inactive student cannot update their profile."`).

---

### 6.3 Get My Skills
Returns the authenticated student's assigned skills and proficiency levels.

- **Method**: `GET`
- **URL**: `/api/me/skills`
- **Headers**: `Authorization: Bearer <accessToken>`
- **Response `200 OK`**:
```json
[
  {
    "skillId": "e6f42b32-9cb7-4a0e-9472-88f55da2841f",
    "skillName": "C# / .NET",
    "proficiencyLevel": 3,
    "proficiencyLevelName": "Advanced"
  }
]
```
*(Returns `[]` if no `Student` profile is linked or no skills are assigned.)*
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.

---

### 6.4 Assign Skill to Myself
Allows the authenticated active student to assign an active skill from the catalog to their own profile.

- **Method**: `POST`
- **URL**: `/api/me/skills`
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **Request Body**:
```json
{
  "skillId": "7b8d1e21-5a33-4f90-87ef-32b0d0a5127e",
  "proficiency": 2
}
```
| Field | Type | Required | Values | Notes |
|---|---|---|---|---|
| `skillId` | string (GUID) | **Yes** | Existing active skill ID | Validated via `AssignMySkillCommandValidator` (`NotEmpty`) |
| `proficiency` | integer | **Yes** | `1`, `2`, `3`, `4` | Validated via `IsInEnum()` (`1`=Beginner .. `4`=Expert) |

- **Response `204 No Content`**: Skill assigned successfully.
- **Response `400 Bad Request`**: FluentValidation or JSON binding error.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.
- **Response `404 Not Found`**: Student/Skill missing or inactive, or skill already assigned.

---

### 6.5 Update My Skill Proficiency
Updates the proficiency level of one of the authenticated active student's assigned skills.

- **Method**: `PUT`
- **URL**: `/api/me/skills/{skillId}`
- **Headers**:
  - `Content-Type: application/json`
  - `Authorization: Bearer <accessToken>`
- **URL Parameters**: `skillId` (GUID)
- **Request Body**:
```json
{
  "proficiencyLevel": 3
}
```
| Field | Type | Required | Values | Notes |
|---|---|---|---|---|
| `proficiencyLevel` | integer | **Yes** | `1`, `2`, `3`, `4` | Note: property name is `proficiencyLevel` (different from `/api/students/{id}/skills` which uses `proficiency`) |

- **Response `204 No Content`**: Proficiency updated successfully.
- **Response `400 Bad Request`**: FluentValidation (`UpdateMySkillCommandValidator`) or JSON binding error.
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.
- **Response `404 Not Found`**: Student missing/inactive or skill not assigned to the student.

---

### 6.6 Remove Skill from Myself
Removes an assigned skill from the authenticated active student's profile.

- **Method**: `DELETE`
- **URL**: `/api/me/skills/{skillId}`
- **Headers**: `Authorization: Bearer <accessToken>`
- **URL Parameters**: `skillId` (GUID)
- **Response `204 No Content`**: Skill removed successfully.
- **Response `400 Bad Request`**: FluentValidation error (`DeleteMySkillCommandValidator`).
- **Response `401 Unauthorized` / `403 Forbidden`**: Bearer token missing/invalid or caller lacks `Student` role.
- **Response `404 Not Found`**: Student missing/inactive or skill not assigned to the student.

---

## 7. Summary Endpoint Cheat Sheet for Frontend

| Method | Endpoint | Auth | Purpose |
|---|---|---|---|
| **`POST`** | `/api/auth/register` | ❌ Public | Register user + linked student (`Student` role) + issue tokens |
| **`POST`** | `/api/auth/login` | ❌ Public | Login + get access token & `HttpOnly` refresh cookie |
| **`POST`** | `/api/auth/refresh` | ❌ Public (Cookie) | Rotate refresh cookie + issue new access token |
| **`POST`** | `/api/auth/logout` | ❌ Public (Cookie) | Revoke refresh token family & clear cookie (no body) |
| **`GET`** | `/api/skills` | ❌ Public | List all skills |
| **`GET`** | `/api/skills/{id}` | ❌ Public | Get single skill details |
| **`POST`** | `/api/skills` | 🔒 Bearer (`Admin`) | Create a new skill |
| **`PUT`** | `/api/skills/{id}` | 🔒 Bearer (`Admin`) | Update skill |
| **`PATCH`** | `/api/skills/{id}/status` | 🔒 Bearer (`Admin`) | Toggle active/inactive skill |
| **`GET`** | `/api/students?searchTerm=&isActive=` | 🔒 Bearer (`Admin`) | List students + search & filter |
| **`POST`** | `/api/students` | 🔒 Bearer (`Admin`) | Create new student |
| **`GET`** | `/api/students/{id}` | 🔒 Bearer (`Admin`) | Get student details + their skills |
| **`PUT`** | `/api/students/{id}` | 🔒 Bearer (`Admin`) | Update student profile |
| **`PATCH`** | `/api/students/{id}/status` | 🔒 Bearer (`Admin`) | Toggle active/inactive student |
| **`GET`** | `/api/students/{studentId}/skills` | 🔒 Bearer (`Admin`) | List skills assigned to a student |
| **`POST`** | `/api/students/{studentId}/skills` | 🔒 Bearer (`Admin`) | Assign skill with proficiency (1–4) |
| **`PUT`** | `/api/students/{studentId}/skills/{skillId}` | 🔒 Bearer (`Admin`) | Update skill proficiency (1–4) |
| **`DELETE`** | `/api/students/{studentId}/skills/{skillId}` | 🔒 Bearer (`Admin`) | Remove skill from student |
| **`GET`** | `/api/me` | 🔒 Bearer (`Student`) | Get authenticated student's own profile & skills |
| **`PUT`** | `/api/me` | 🔒 Bearer (`Student`) | Update authenticated student's first & last name |
| **`GET`** | `/api/me/skills` | 🔒 Bearer (`Student`) | List authenticated student's assigned skills |
| **`POST`** | `/api/me/skills` | 🔒 Bearer (`Student`) | Assign skill (`proficiency`: 1–4) to authenticated student |
| **`PUT`** | `/api/me/skills/{skillId}` | 🔒 Bearer (`Student`) | Update authenticated student's skill (`proficiencyLevel`: 1–4) |
| **`DELETE`** | `/api/me/skills/{skillId}` | 🔒 Bearer (`Student`) | Remove skill from authenticated student |
