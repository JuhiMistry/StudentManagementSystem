# Student Management System - Complete Documentation

## Table of Contents
1. [Project Overview](#project-overview)
2. [System Architecture](#system-architecture)
3. [Installation Guide](#installation-guide)
4. [Database Design](#database-design)
5. [API Endpoints](#api-endpoints)
6. [User Roles & Permissions](#user-roles--permissions)
7. [Development Guidelines](#development-guidelines)
8. [Deployment](#deployment)
9. [Testing](#testing)
10. [Troubleshooting](#troubleshooting)

## Project Overview

### Description
A comprehensive Student Management System built with ASP.NET Core 8.0 MVC, featuring role-based access control for Administrators, Teachers, and Students. The system manages academic operations including course enrollment, attendance tracking, grade management, and user administration.

### Key Features
- **Multi-role Authentication**: Admin, Teacher, Student roles
- **Academic Management**: Courses, enrollments, grades, attendance
- **Real-time Dashboard**: Role-specific statistics and analytics
- **Responsive UI**: Bootstrap 5.3 with modern design
- **Data Security**: Session-based authentication with input validation

### Technology Stack
```
Backend:     ASP.NET Core 8.0 MVC
Database:    SQLite + Entity Framework Core
Frontend:    Bootstrap 5.3, Font Awesome 6.0
Security:    Session-based authentication
Pattern:     MVC with Repository Pattern
```

## System Architecture

### MVC Structure
```
Controllers/     → Handle HTTP requests and business logic
Models/          → Data entities and business models
Views/           → Razor templates for UI rendering
Data/            → Database context and data access
wwwroot/         → Static assets (CSS, JS, images)
```

### Data Flow
```
User Request → Controller → Model/Service → Database → View → Response
```

### Key Components
- **ApplicationDbContext**: Entity Framework database context
- **SampleDataSeeder**: Initial data population
- **Session Management**: User authentication state
- **Role-based Authorization**: Access control middleware

## Installation Guide

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- Git (optional)

### Setup Steps
```bash
# 1. Navigate to project directory
cd StudentManagementSystem

# 2. Restore NuGet packages
dotnet restore

# 3. Build the project
dotnet build

# 4. Run the application
dotnet run

# 5. Access application
# https://localhost:5001 or http://localhost:5000
```

### Environment Configuration
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=studentmanagement.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## Database Design

### Entity Relationships
```
User (1) ←→ (1) Student
User (1) ←→ (1) Teacher
Teacher (1) ←→ (M) Course
Course (1) ←→ (M) Enrollment ←→ (1) Student
Enrollment (1) ←→ (M) Grade
Enrollment (1) ←→ (M) Attendance
```

### Core Entities

#### User
```csharp
- Id (Primary Key)
- Username (Unique)
- Password (Hashed)
- Role (Admin/Teacher/Student)
- CreatedAt
```

#### Student
```csharp
- Id (Primary Key)
- UserId (Foreign Key)
- FirstName, LastName
- Email, Phone
- DateOfBirth
- Address
```

#### Teacher
```csharp
- Id (Primary Key)
- UserId (Foreign Key)
- FirstName, LastName
- Email, Phone
- Department
- HireDate
```

#### Course
```csharp
- Id (Primary Key)
- CourseName, CourseCode
- Description
- Credits
- TeacherId (Foreign Key)
```

## API Endpoints

### Authentication Routes
```
POST /Auth/Login          → User login
POST /Auth/Logout         → User logout
GET  /Auth/Login          → Login page
```

### Admin Routes
```
GET  /Admin/Dashboard     → Admin dashboard
GET  /Admin/Students      → Student list
POST /Admin/Students      → Create student
GET  /Admin/Teachers      → Teacher list
POST /Admin/Teachers      → Create teacher
GET  /Admin/Courses       → Course list
POST /Admin/Courses       → Create course
```

### Teacher Routes
```
GET  /Teacher/Dashboard   → Teacher dashboard
GET  /Teacher/Courses     → Assigned courses
GET  /Teacher/Attendance  → Attendance management
POST /Teacher/Attendance  → Mark attendance
GET  /Teacher/Grades      → Grade management
POST /Teacher/Grades      → Record grades
```

### Student Routes
```
GET  /Student/Dashboard   → Student dashboard
GET  /Student/Courses     → Enrolled courses
GET  /Student/Grades      → View grades
GET  /Student/Attendance  → View attendance
GET  /Student/Profile     → Profile management
```

## User Roles & Permissions

### Administrator
- **Full System Access**: All CRUD operations
- **User Management**: Create/manage all user accounts
- **Academic Setup**: Configure courses and assignments
- **System Monitoring**: View comprehensive statistics
- **Data Management**: Export/import capabilities

### Teacher
- **Course Management**: View assigned courses only
- **Student Interaction**: Access enrolled students
- **Attendance Control**: Mark and modify attendance
- **Grade Management**: Record and update grades
- **Progress Tracking**: Monitor student performance

### Student
- **Read-Only Access**: View personal academic data
- **Course Information**: Enrolled courses and details
- **Performance Tracking**: Grades and attendance history
- **Profile Management**: Update personal information

## Development Guidelines

### Code Standards
```csharp
// Controller naming
public class StudentController : Controller

// Action naming
public IActionResult GetStudentGrades(int studentId)

// Model validation
[Required]
[StringLength(50)]
public string FirstName { get; set; }
```

### Database Migrations
```bash
# Add new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

### Session Management
```csharp
// Set session
HttpContext.Session.SetString("UserId", user.Id.ToString());
HttpContext.Session.SetString("UserRole", user.Role);

// Get session
var userId = HttpContext.Session.GetString("UserId");
var userRole = HttpContext.Session.GetString("UserRole");
```

## Deployment

### Local Deployment
```bash
# Publish for production
dotnet publish -c Release -o ./publish

# Run published application
cd publish
dotnet StudentManagementSystem.dll
```

### IIS Deployment
1. Install .NET 8.0 Hosting Bundle
2. Create IIS application
3. Copy published files to wwwroot
4. Configure application pool (.NET Core)
5. Set appropriate permissions

### Docker Deployment
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY publish/ .
EXPOSE 80
ENTRYPOINT ["dotnet", "StudentManagementSystem.dll"]
```

## Testing

### Default Login Credentials

#### Administrator Access
```
Username: admin@gmail.com
Password: 123
```

#### Teacher & Student Access
- Teacher and Student accounts must be created by the Administrator
- Login using the username and password assigned by the admin
- To access Teacher/Student dashboards:
  1. Admin creates teacher/student accounts with credentials
  2. Use provided username and password to login
  3. System automatically redirects to appropriate dashboard based on role

#### Account Creation Process
1. **Admin Login**: Use admin@gmail.com / 123
2. **Create Users**: Navigate to Student/Teacher management
3. **Assign Credentials**: Set username and password for new accounts
4. **Share Credentials**: Provide login details to respective users

### Testing Scenarios
1. **Authentication**: Login with different roles
2. **CRUD Operations**: Create, read, update, delete records
3. **Role Permissions**: Access control validation
4. **Data Integrity**: Relationship constraints
5. **Session Management**: Timeout and security

## Troubleshooting

### Common Issues

#### Database Connection
```
Error: Unable to open database file
Solution: Ensure SQLite is installed and file permissions are correct
```

#### Port Conflicts
```
Error: Address already in use
Solution: Change ports in launchSettings.json
```

#### Build Errors
```
Error: Package restore failed
Solution: Run 'dotnet clean' then 'dotnet restore'
```

#### Session Issues
```
Error: Session state not available
Solution: Ensure session middleware is configured in Program.cs
```

### Performance Optimization
- Enable response caching
- Optimize database queries
- Implement lazy loading
- Use async/await patterns
- Minimize ViewBag usage

### Security Checklist
- ✅ Input validation on all forms
- ✅ SQL injection prevention (EF Core)
- ✅ XSS protection (Razor encoding)
- ✅ Session timeout configuration
- ✅ Role-based authorization
- ✅ Password hashing

### Maintenance Tasks
- Regular database backups
- Log file rotation
- Performance monitoring
- Security updates
- User account cleanup

## Support & Contact

For technical support or feature requests:
- Review this documentation
- Check troubleshooting section
- Contact development team

---

**Last Updated**: December 2024  
**Version**: 1.0  
**License**: Educational Project