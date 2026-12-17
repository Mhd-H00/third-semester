# CoursePlan API

[![CoursePlan CI](https://github.com/Mhd-H00/third-semester/actions/workflows/courseplan-ci.yml/badge.svg?branch=main)](https://github.com/Mhd-H00/third-semester/actions/workflows/courseplan-ci.yml)


## Continuous Integration & Automation

CoursePlan uses GitHub Actions to automate the software
build and testing process.

### Automated workflow

- .NET 10 SDK installation
- Dependency restoration
- Automated application compilation
- Unit and integration testing
- Automatic reporting of results

### Process Optimization

The CI pipeline uses path-based filtering to prevent
unnecessary executions when unrelated projects in the
repository are modified.

This reduces unnecessary resource consumption and
improves the efficiency of the development workflow.

### Initial CI Results

- Execution time: 36 seconds
- Total tests: 16
- Passed tests: 16
- Failed tests: 0
- Build warnings: 0
- Build errors: 0

## 1. Project Overview

CoursePlan is a REST API for managing courses and course registrations. This project was developed as part of my Advanced Backend Programming exam at Gokstad Akademiet.

The main purpose of the application is to help course organizers manage courses, participants and available places.

The application has three user roles:

- Participant
- Instructor
- Administrator

Each role has different permissions and responsibilities.

The project focuses on backend development, database management, security, validation and automated testing.

The application does not have a separate frontend. Swagger is used to view and test the API endpoints.

## 2. Main Features

### Participant

- Create a personal account.
- Log in and receive a JWT access token.
- View published upcoming courses.
- View course details and available places.
- Register for a course.
- View personal registrations.
- Cancel personal registrations.
- Register again after cancelling a registration.

### Instructor

- Log in to the system.
- Create new courses.
- Update their own courses.
- Delete their own courses if there are no active registrations.
- Manage course capacity, dates and location.
- Set registration deadlines.
- Manage course status.

Instructors cannot update or delete courses owned by other instructors.

### Administrator

- View all users.
- View all courses.
- View course registrations.
- Manually register participants.
- Register participants after the registration deadline.
- Cancel participant registrations.
- Export participant lists to Excel.

Administrators must provide a reason when creating a manual registration.

## 3. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | REST API development |
| Entity Framework Core | Database access |
| MySQL 8 | Relational database |
| Docker | Running MySQL locally |
| JWT | User authentication |
| ASP.NET Core Identity PasswordHasher | Secure password hashing |
| Swagger / OpenAPI | API documentation and testing |
| ClosedXML | Excel file generation |
| xUnit | Automated testing |
| JetBrains Rider | Development environment |
| MySQL Workbench | Database management |
| PowerShell | Commands and manual API testing |

## 4. Project Structure

```text
CoursePlan/
├── CoursePlan.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Enums/
│   ├── Exceptions/
│   ├── HealthChecks/
│   ├── Interfaces/
│   ├── Middleware/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Settings/
│   ├── Program.cs
│   └── appsettings.json
│
├── CoursePlan.Tests/
│   ├── IntegrationTests/
│   │   ├── CourseApiTests.cs
│   │   ├── CustomWebApplicationFactory.cs
│   │   └── TestCourseService.cs
│   └── UnitTests/
│       ├── CourseServiceTests.cs
│       └── JwtServiceTests.cs
│
└── README.md
```

The solution contains two main projects.

### CoursePlan.Api

Contains the API, database models, business logic, authentication, authorization and other application features.

### CoursePlan.Tests

Contains the automated unit tests and integration tests.

## 5. Application Architecture

The application uses a layered architecture. This means that different parts of the application have different responsibilities.

```text
Client / Swagger
        |
        v
   Controllers
        |
        v
 Service Interfaces
        |
        v
     Services
        |
        v
 Entity Framework Core
        |
        v
      MySQL
```

### Controllers

Controllers receive HTTP requests, call the correct service and return HTTP responses.

### Interfaces

Interfaces define the methods that services must implement.

They make it easier to replace services during testing.

### Services

Services contain the main business logic of the application.

For example, the registration service checks if a course has available places before creating a registration.

### DTOs

DTO stands for Data Transfer Object.

Request DTOs define the information that the API receives.

Response DTOs define the information that the API returns.

I used separate request and response DTOs to control the information shared with clients and to protect sensitive data.

### Models

Models represent the entities stored in the database.

### Dependency Injection

Dependency injection is used to connect controllers with services and other application components.

This makes the application easier to maintain, extend and test.

## 6. Why I Chose REST

I chose REST because it is a mandatory requirement of the exam.

REST provides a clear way to communicate with the application using standard HTTP methods.

| HTTP Method | Purpose |
|---|---|
| GET | Read information |
| POST | Create information |
| PUT | Update information |
| DELETE | Delete or cancel information |

REST also works well with Swagger, JWT authentication and standard HTTP status codes.

It provides a simple and understandable structure for the CoursePlan application.

## 7. Database Design

The application uses MySQL with Entity Framework Core.

### Code First Approach

I chose the Code First approach because it allows me to define the database structure using C# models.

Entity Framework Core migrations are then used to create and update the database.

This makes it easier to manage database changes during development.

### Database Tables

The database contains three main tables.

| Table | Description |
|---|---|
| users | Stores user accounts, roles and password hashes. |
| courses | Stores course information, ownership and capacity. |
| registrations | Stores participant registrations and cancellation information. |

### Database Relationships

- One instructor can own many courses.
- Each course belongs to one instructor.
- One course can have many registrations.
- One participant can have many registrations.
- Each registration belongs to one participant and one course.
- Each registration also records the user who created it.

A participant and a course have a many-to-many relationship through the registrations table.

### Entity Relationship Diagram

The following diagram shows the database tables and
the relationships between users, courses and registrations.

![CoursePlan ER Diagram](docs/ER-Diagram.png)


### Database Constraints

The database uses primary keys, foreign keys and unique indexes to protect the data.

The following rules are supported by database constraints:

- Email addresses must be unique.
- Course codes must be unique.
- A participant cannot have more than one active registration for the same course.
- Registrations must reference existing users and courses.

## 8. Getting Started

### Prerequisites

The following tools are needed to run the project:

- .NET 10 SDK
- MySQL 8
- Docker, if MySQL is running in a container
- Entity Framework Core CLI
- JetBrains Rider, Visual Studio or another suitable development environment

MySQL Workbench is optional but can be useful for viewing and managing the database.

### Step 1: Open the Project

Extract the submitted ZIP file.

Open the CoursePlan solution in your development environment.

Open a terminal in the main CoursePlan directory.

### Step 2: Restore NuGet Packages

Run the following command:

```powershell
dotnet restore
```

### Step 3: Prepare the MySQL Database

If a MySQL server is already available, it can be used for the project.

Otherwise, a new MySQL Docker container can be created using the following command:

```powershell
docker run --name courseplan-mysql -e MYSQL_ROOT_PASSWORD=YOUR_MYSQL_PASSWORD -e MYSQL_DATABASE=course_plan -p 127.0.0.1:3306:3306 -d mysql:8.0.33
```

Replace `YOUR_MYSQL_PASSWORD` with your own development database password.

Do not create a second container on port 3306 if another MySQL server is already using that port.

To check running Docker containers:

```powershell
docker ps
```

### Step 4: Configure the Database Connection

The database connection string is stored using .NET User Secrets.

Run:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=course_plan;User=root;Password=YOUR_MYSQL_PASSWORD;" --project CoursePlan.Api
```

Replace `YOUR_MYSQL_PASSWORD` with your own MySQL password.

### Step 5: Generate a JWT Secret Key

Generate a secure JWT secret key using PowerShell:

```powershell
$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
$rng.Dispose()
```

Save the generated key using User Secrets:

```powershell
dotnet user-secrets set "Jwt:Key" "$key" --project CoursePlan.Api
```

The database password and JWT secret key are not stored directly in the source code.

### Step 6: Install Entity Framework Core CLI

If the Entity Framework Core CLI is not installed, run:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
```

### Step 7: Apply Database Migrations

Run:

```powershell
dotnet ef database update --project CoursePlan.Api --startup-project CoursePlan.Api
```

This creates the database tables and relationships.

The database server must be running before applying migrations.

### Step 8: Add Test Data

The application includes a database seeder with example users, courses and registrations.

Run:

```powershell
dotnet run --project CoursePlan.Api --launch-profile https -- --seed
```

The seeder adds test data when the application tables are empty.

It does not overwrite existing data.

### Step 9: Configure HTTPS

Trust the local development certificate if necessary:

```powershell
dotnet dev-certs https --trust
```

### Step 10: Build the Application

Run:

```powershell
dotnet build
```

### Step 11: Start the API

Run:

```powershell
dotnet run --project CoursePlan.Api --launch-profile https
```

Open Swagger in a web browser:

https://localhost:7002/swagger/index.html

Swagger provides an overview of the API endpoints and allows users to send requests directly to the application.

## 9. Test Accounts

The database seeder creates the following example accounts.

| Name | Email | Role |
|---|---|---|
| Alex Morgan | admin@example.com | Administrator |
| Ida Hansen | ida@example.com | Instructor |
| Omar Ali | omar@example.com | Instructor |
| Nora Berg | nora@example.com | Participant |
| Emil Olsen | emil@example.com | Participant |
| Sara Nilsen | sara@example.com | Participant |
| Jonas Lund | jonas@example.com | Participant |

All seeded accounts use the following development password:

```text
CoursePlan123!
```

These accounts are only intended for local development, testing and demonstration.

They should not be used in a production environment.

## 10. Test Courses

The database seeder includes the following example courses.

| Course Code | Course Title | Status |
|---|---|---|
| PY-101 | Introduction to Python | Published |
| SQL-101 | Introduction to SQL | Published |
| API-201 | REST API with ASP.NET Core | Draft |
| GIT-101 | Git and GitHub | Cancelled |
| DOC-101 | Docker for Developers | Published |
| SEC-201 | Web Application Security | Published |

The test data includes different situations, such as:

- A published course with available places.
- A fully booked course.
- A draft course.
- A cancelled course.
- A course that has already started.
- A course with an expired registration deadline.
- Active and cancelled registrations.

These situations make it easier to test different business rules.

The course dates are stored in UTC. Some test courses will become past courses over time.

## 11. Authentication and Authorization

The application uses JWT authentication.

JWT stands for JSON Web Token.

When a user logs in with a correct email address and password, the application returns a JWT access token.

The token is used to access protected API endpoints.

### How to Authenticate in Swagger

1. Open the login endpoint.
2. Enter a valid email address and password.
3. Execute the request.
4. Copy the token from the response.
5. Click the Authorize button in Swagger.
6. Paste the token.
7. Click Authorize.

The JWT access token is valid for 60 minutes with the default configuration.

### Password Security

Passwords are hashed using ASP.NET Core Identity PasswordHasher.

Plain text passwords are never stored in the database.

Password hashing helps protect user passwords if the database is accessed by an unauthorized person.

### Role-Based Authorization

The application uses three roles:

- Participant
- Instructor
- Administrator

Public user registration always creates a Participant account.

Users cannot give themselves the Instructor or Administrator role during public registration.

### Ownership Control

Role-based authorization is not enough on its own.

For example, two users may both have the Instructor role, but they should not be allowed to edit each other's courses.

The application checks both the user's role and ownership of the resource.

CourseOwner and RegistrationOwner are ownership conditions, not separate user roles.

## 12. API Endpoints

The application contains 11 mandatory API endpoints and six additional Administrator endpoints.

### Authentication Endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/auth/register | Public |
| POST | /api/auth/login | Public |

### Course Endpoints

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/courses | Public |
| GET | /api/courses/{courseId} | Public |
| POST | /api/courses | Instructor |
| PUT | /api/courses/{courseId} | Course owner |
| DELETE | /api/courses/{courseId} | Course owner |

### Registration Endpoints

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/courses/{courseId}/registrations | Participant |
| GET | /api/registrations/mine | Participant |
| DELETE | /api/registrations/{registrationId} | Registration owner |

### Administrator Endpoints

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/admin/users | Administrator |
| GET | /api/admin/courses | Administrator |
| GET | /api/admin/courses/{courseId}/registrations | Administrator |
| POST | /api/admin/courses/{courseId}/registrations | Administrator |
| DELETE | /api/admin/registrations/{registrationId} | Administrator |
| GET | /api/admin/courses/{courseId}/export | Administrator |

### Health Check Endpoint

| Method | Endpoint | Access |
|---|---|---|
| GET | /health | Public |

## 13. Business Rules

### Course Rules

- A course must have a title and location.
- Course capacity must be at least one.
- The end date must be after the start date.
- The registration deadline cannot be after the course starts.
- Every course must have a unique course code.
- Instructors can only update or delete their own courses.
- Courses with active registrations cannot be deleted.
- Course capacity cannot be reduced below the number of active registrations.

### Registration Rules

- Participants can only register for published courses.
- Participants cannot register for courses that have already started.
- Participants cannot register after the registration deadline.
- Participants cannot register for fully booked courses.
- Participants cannot have two active registrations for the same course.
- Participants can only cancel their own registrations.
- Cancelling a registration releases an available place.
- Participants can register again after cancellation if the course is still open and has available places.

### Administrator Registration Rules

Administrators can manually register participants after the registration deadline.

However, administrators cannot register participants for:

- Fully booked courses.
- Courses that have already started.
- Draft courses.
- Cancelled courses.

Administrators cannot create duplicate active registrations.

A reason must be provided for every manual registration.

## 14. Concurrency Protection

One important challenge in this project was preventing overbooking.

For example, imagine that a course has only one available place and two participants try to register at the same time.

Without concurrency protection, both participants could receive a registration, even though there is only one place available.

I used database transactions and row locking to solve this problem.

The application uses:

```sql
SELECT ... FOR UPDATE
```

This locks the course row during the registration process.

The first request checks the available places and creates the registration.

The second request must wait until the first transaction is finished. It then checks the updated number of registrations.

If there are no available places left, the second request is rejected.

The same locking method is used for online registrations, manual registrations and other operations that change course capacity or registration availability.

A unique database index also helps prevent duplicate active registrations.

I manually tested this functionality by sending two simultaneous HTTP requests using PowerShell.

One request returned HTTP 201 Created, and the other returned HTTP 409 Conflict.

## 15. Validation and Error Handling

The application uses two main types of validation.

### DTO Validation

DTO validation checks incoming request data.

Examples include:

- Required fields.
- Valid email addresses.
- Password length.
- Maximum text length.
- Valid course capacity.

### Business Rule Validation

Business rule validation checks whether an operation is allowed.

Examples include:

- Course ownership.
- Available course places.
- Duplicate registrations.
- Course status.
- Registration deadlines.

### Global Exception Handling

The application uses a global exception handler to manage application errors.

ProblemDetails is used to return understandable and consistent error information.

Unexpected server errors do not expose internal exception details or stack traces to the client.

### HTTP Status Codes

| Status Code | Meaning |
|---|---|
| 200 OK | The request completed successfully. |
| 201 Created | A new resource was created. |
| 204 No Content | An operation completed without a response body. |
| 400 Bad Request | The request contains invalid data. |
| 401 Unauthorized | Authentication is missing or invalid. |
| 403 Forbidden | The user does not have permission. |
| 404 Not Found | The requested resource does not exist. |
| 409 Conflict | The request conflicts with a business rule. |
| 429 Too Many Requests | The request limit has been reached. |
| 500 Internal Server Error | An unexpected server error occurred. |
| 503 Service Unavailable | The health check reports an unavailable service. |

## 16. Structured Logging

The application uses structured logging through `ILogger`.

Logging is useful for understanding application behaviour and finding problems.

The application logs important operations, such as:

- User registration.
- User login.
- Course creation.
- Course updates and deletion.
- Participant registration.
- Registration cancellation.
- Administrator actions.
- Excel exports.
- Application errors.
- Database health check failures.

Sensitive information, such as passwords, JWT tokens and secret keys, must not be included in application logs.

## 17. Rate Limiting

Rate limiting is implemented on the login endpoint.

The application allows five login requests per minute from each IP address.

When the limit is reached, the application returns:

```text
429 Too Many Requests
```

I chose the login endpoint because it is important to reduce repeated login attempts and password guessing.

Rate limiting provides additional security, but it does not replace strong passwords or other security measures.

## 18. Health Check

The application provides a public health check endpoint.

```http
GET /health
```

It can be accessed directly in a browser:

https://localhost:7002/health

The health check uses Entity Framework Core to check whether the application can connect to MySQL.

When the database is available, the response is:

```text
200 OK
Healthy
```

When the database is unavailable, the expected response is:

```text
503 Service Unavailable
Unhealthy
```

The health check does not expose database passwords or internal exception details.

This feature makes it easier to check whether the application and database connection are working.

## 19. Personal Improvements

I added two main improvements to make the application more useful in a real situation.

### Improvement 1: Unique Course Codes

I added a unique course code to every course.

Examples:

```text
PY-101
SQL-101
API-201
SEC-201
```

I chose this improvement because different courses can have similar names.

A unique course code makes courses easier to identify and manage.

Course codes are also used in the Excel export filenames.

### Improvement 2: Administrator Role and Excel Export

I added an Administrator role because course organizers may need more control over courses and registrations.

For example, a participant may contact the administration after the registration deadline and ask to join a course.

An Administrator can manually register the participant if the course has available places and has not started.

The application records:

- The participant.
- The course.
- The registration date.
- The registration method.
- The Administrator who created the registration.
- The reason for the manual registration.

There are two registration methods:

| Method | Description |
|---|---|
| Online | The participant registers personally. |
| Manual | An Administrator registers the participant. |

### Excel Export

Administrators can export active course registrations to an Excel file.

The Excel file is generated using the ClosedXML library.

The file includes:

- Course code.
- Course title.
- Instructor name.
- Course location.
- Course start and end dates.
- Course capacity.
- Number of active registrations.
- Number of available places.
- Participant names.
- Participant email addresses.
- Registration dates.
- Registration methods.

Cancelled registrations, password hashes and internal override reasons are not included in the Excel file.

An example filename is:

```text
PY-101_Participants.xlsx
```

I added this feature because course organizers may need a participant list that can be shared with an instructor before a course starts.

The Excel file is generated in memory and returned as a downloadable file.

## 20. Automated Testing

The application uses xUnit for automated testing.

The test project contains unit tests and integration tests.

### Unit Tests

Unit tests check individual parts of the application.

The JWT unit tests check:

- Valid JWT token generation and validation.
- Rejection of a JWT token when a different signing key is used.

The course service unit tests check:

- Zero course capacity.
- Negative course capacity.
- Empty course title.
- Course title containing only spaces.
- Empty course location.
- Course location containing only spaces.
- Course end date before the start date.
- Registration deadline after the course starts.

The unit tests do not require a running MySQL database.

### Integration Tests

Integration tests check how different parts of the application work together.

I used WebApplicationFactory to start an application test server and send HTTP requests.

The integration tests check:

| Test | Expected Status |
|---|---|
| View published courses | 200 OK |
| View an existing course | 200 OK |
| Request a course that does not exist | 404 Not Found |
| Create a course without authentication | 401 Unauthorized |
| Access Administrator users without authentication | 401 Unauthorized |
| Register with invalid user information | 400 Bad Request |

The integration tests use a test course service and separate test configuration.

They do not need access to the existing MySQL database.

These tests focus on the API request pipeline, authorization, validation and HTTP responses.

### Test Overview

| Test Type | Number of Test Cases |
|---|---:|
| JWT unit tests | 2 |
| Course validation unit tests | 8 |
| Integration tests | 6 |
| Total | 16 |

### Running the Tests

Run all automated tests:

```powershell
dotnet test
```

Run the tests with more detailed output:

```powershell
dotnet test --logger "console;verbosity=normal"
```

Run only unit tests:

```powershell
dotnet test --filter "FullyQualifiedName~UnitTests"
```

Run only integration tests:

```powershell
dotnet test --filter "FullyQualifiedName~IntegrationTests"
```

## 21. Manual Testing

In addition to automated testing, I used Swagger, PowerShell and MySQL Workbench to test the application.

The manual tests included:

- Creating a Participant account.
- Logging in with correct and incorrect credentials.
- Checking password hashes in the database.
- Accessing protected endpoints without authentication.
- Checking user roles and permissions.
- Creating and updating courses.
- Preventing instructors from editing courses owned by other instructors.
- Preventing duplicate course codes.
- Registering participants for courses.
- Preventing duplicate active registrations.
- Preventing registrations for fully booked courses.
- Preventing registrations for started, draft and cancelled courses.
- Cancelling registrations.
- Checking that cancellation releases an available place.
- Registering again after cancellation.
- Preventing deletion of courses with active registrations.
- Sending simultaneous registration requests.
- Checking Administrator permissions.
- Testing manual registration after the registration deadline.
- Checking the login rate limit.
- Checking the health endpoint with an available database.

Manual testing helped me understand how the application behaves in different situations.

## 22. Known Limitations and Future Improvements

The current application is designed for local development and demonstration.

There are several features that could be added in the future.

### Web Frontend

The current application uses Swagger to communicate with the API.

A web frontend could make the application easier to use for participants, instructors and administrators.

### Email Notifications

The application could send automatic emails when:

- A participant registers for a course.
- A registration is cancelled.
- A course is updated.
- A course is cancelled.
- A course is about to start.

### Waiting List

A waiting list could allow participants to join a queue when a course is fully booked.

If another participant cancels a registration, a person on the waiting list could be notified.

### Password Reset

Users currently do not have a password reset feature.

This could be added to help users recover their accounts.

### Refresh Tokens

Refresh tokens could improve the login experience by allowing users to receive new access tokens without logging in again every time.

### More Automated Database Tests

The current integration tests focus on the API request pipeline and use a test service.

Future tests could use a separate temporary MySQL database to automatically test database operations, transactions and concurrency.

### Improved Administrator Audit History

The application records who creates a manual registration and the reason for it.

A separate audit history could provide more detailed information about Administrator actions and changes.

### Automatic Excel Reports

The Administrator currently downloads the Excel participant list manually.

A future improvement could automatically generate and send participant lists to instructors before a course starts.

### GraphQL

Another possible improvement is to add GraphQL alongside the existing REST API.

GraphQL would allow clients to request only the information they need.

For example, a client could request only the course code, course title and number of available places instead of receiving all course information.

Because the application already uses a separate service layer, much of the existing business logic could be reused.

I chose REST for the current implementation because REST is a mandatory requirement of the exam.

GraphQL could be an additional API option in the future without replacing the existing REST endpoints.

### Deployment

The application currently runs locally.

A future improvement could be to deploy the application to a secure hosting environment, where authorized users can access it online.

Before deployment, the application would need production security configuration, secure database access and proper secret management.

## 23. Use of Artificial Intelligence

I used ChatGPT as a supporting tool during the development of this project.

AI helped me with:

- Planning the project structure.
- Understanding ASP.NET Core.
- Understanding Entity Framework Core.
- Creating code suggestions.
- Understanding authentication and authorization.
- Understanding database relationships.
- Finding and fixing errors.
- Creating automated test scenarios.
- Improving the documentation.

I worked with the project step by step using JetBrains Rider, Swagger, PowerShell and MySQL Workbench.

### How AI Influenced the Project

AI helped me understand different technical solutions and organize the development process.

It also helped me understand why the application should use separate controllers, services, interfaces, DTOs and database models.

The project was not developed through one single AI request. It was developed in different stages, with building, testing and changes during the process.

### My Own Contributions

I wanted to make the application more useful for real course administration.

I decided to add unique course codes and an Administrator role with manual registrations and Excel export.

The idea was to support situations where participants need help from the administration after a registration deadline.

I also wanted course organizers to have an easy way to prepare participant lists for instructors.

### Challenges When Using AI

AI suggestions were not always correct.

For example, the first integration test configuration caused the test server to fail because the JWT secret key was missing during startup.

The problem was that the test configuration was applied too late.

I used the error messages to understand the problem and received help from AI to correct the test factory configuration.

Another important challenge was preventing overbooking when two participants tried to register at the same time.

AI helped me understand database transactions and row locking.

I then tested this functionality using simultaneous HTTP requests.

A more detailed reflection on my use of artificial intelligence

is available in [AI-Reflection.md](docs/AI-Reflection.md).

### What I Learned

I learned that AI can be useful for explanations, planning and problem-solving.

However, AI-generated code must still be reviewed, tested and understood.

An AI suggestion is not automatically correct just because it looks correct.

I also learned that error messages are important for understanding and solving technical problems.

I am responsible for the final code, documentation and technical decisions included in this project.

## 24. Conclusion

CoursePlan is a backend application for managing courses and participant registrations.

The project helped me improve my understanding of:

- REST APIs.
- HTTP methods and status codes.
- Relational databases.
- Entity Framework Core.
- Authentication and authorization.
- Password security.
- Dependency injection.
- DTOs.
- Validation and error handling.
- Database transactions.
- Concurrency protection.
- Automated testing.

One of the most important things I learned was how different parts of a backend application work together.

I also learned why security and database integrity are important when an application is used by multiple users.

The personal improvements make the application more useful for course organizers and administrators.

The application provides a foundation that can be extended with more features in the future.
