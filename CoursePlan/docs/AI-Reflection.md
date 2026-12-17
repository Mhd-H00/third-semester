# Reflection on the Use of Artificial Intelligence

## 1. Introduction

During the development of my CoursePlan project, I used ChatGPT as a supporting tool.

My goal was to develop a working REST API while improving my understanding of advanced backend programming.

I used AI throughout different stages of the project, including planning, coding, testing, debugging and documentation.

## 2. How I Used AI

I used ChatGPT to help me with:

- Understanding the exam requirements.
- Planning the project structure.
- Understanding ASP.NET Core and Entity Framework Core.
- Creating C# code.
- Configuring MySQL and database relationships.
- Understanding JWT authentication.
- Implementing role-based authorization and ownership control.
- Understanding error messages.
- Finding and fixing technical problems.
- Creating unit tests and integration tests.
- Writing project documentation in English.

English is not my first language. AI also helped me improve my technical English and explain programming concepts in a simple way.

## 3. How I Worked

I developed the project step by step instead of asking AI to generate the entire project in one response.

After receiving code suggestions, I added the code to my project in JetBrains Rider.

I used the terminal to build and run the application. I also used Swagger to test API endpoints and MySQL Workbench to inspect the database.

When I received an error, I shared the error message with AI to help me understand the problem and find a possible solution.

This process helped me work through different parts of the application and understand how they connect.

## 4. My Own Ideas and Decisions

I wanted to make the application more useful for real course organizers.

I decided to add two main improvements to the original exam requirements.

### Unique Course Codes

My first idea was to add a unique code to each course.

I wanted course organizers to be able to identify courses easily, especially when different courses have similar titles.

### Administrator Role

My second idea was to add an Administrator role.

In a real situation, a participant may contact the course administration after the registration deadline and ask if it is still possible to join a course.

I wanted the Administrator to be able to register this participant manually.

However, the Administrator must still respect course capacity and cannot register someone for a course that has already started.

I also wanted the system to record who created the manual registration and the reason for it.

### Excel Export

As part of the Administrator functionality, I wanted to give course organizers the possibility to download a participant list as an Excel file.

This list can be shared with the instructor before the course starts.

AI helped me turn these ideas into technical solutions.

## 5. Challenges During Development

### Authentication and Authorization

One challenge was understanding the difference between authentication, authorization and ownership.

Authentication checks who the user is.

Authorization checks what the user is allowed to do.

Ownership checks whether the user owns the resource they want to change or delete.

AI helped me understand these differences and implement the required security checks.

### Preventing Overbooking

Another important challenge was preventing two participants from taking the last available place at the same time.

AI helped me understand database transactions and row locking.

I used these methods in the application to protect course capacity.

I manually tested the solution by sending two simultaneous registration requests using PowerShell.

One request was successful, and the other was rejected because the course was fully booked.

This helped me understand why checking course capacity alone is not enough when multiple users send requests at the same time.

### Integration Testing

During automated testing, all ten unit tests passed, but the six integration tests failed.

The error message was:

`JWT secret key is missing.`

The original test configuration suggested by AI did not provide the JWT secret key early enough during application startup.

After reviewing the error, AI suggested changing the test factory configuration.

This was an example of why AI-generated code needs to be tested and reviewed.

## 6. Limitations of AI

AI was useful during development, but its suggestions were not always correct.

Sometimes the suggested code needed changes before it could work with my project.

AI also does not automatically know the current state of my local application or database.

I needed to provide error messages, screenshots and test results to help identify problems.

I learned that I cannot assume that code is correct just because AI generates it.

Building, testing and reviewing the code are important parts of the development process.

## 7. How AI Influenced the Final Solution

AI helped me organize the application using controllers, interfaces, services, DTOs and database models.

It also supported the implementation of authentication, authorization, validation, error handling, logging, health checks and automated testing.

My own ideas about course codes, manual registrations and Excel export influenced the additional functionality in the final application.

AI helped me understand possible solutions and implement these features.

## 8. What I Learned

During this project, I improved my understanding of:

- REST APIs and HTTP methods.
- HTTP status codes.
- MySQL and relational databases.
- Entity Framework Core.
- Database migrations.
- JWT authentication.
- Password hashing.
- User roles and ownership.
- Dependency injection.
- Request and response DTOs.
- Database transactions and concurrency.
- Unit testing and integration testing.
- Error handling and debugging.

I also learned that a backend application is not only about making endpoints work. Security, data integrity, testing and documentation are also important.

## 9. Conclusion

AI was an important supporting tool during the development of CoursePlan.

It helped me understand technical concepts, generate code suggestions, solve problems and improve my documentation.

However, AI does not replace my own understanding of the application.

I am responsible for reviewing, testing and understanding the code that I submit.

I also understand that I must be able to explain my technical decisions and demonstrate how the application works.