# Student Management System

A modern, comprehensive Student Management System built with ASP.NET Core MVC and SQLite database. The system provides separate interfaces for Administrators, Teachers, and Students with role-based access control.

## Features

### 🔐 Authentication & Authorization
- Role-based login system (Admin, Teacher, Student)
- Session management
- Secure password authentication

### 👨‍💼 Admin Features
- **Dashboard**: Overview of system statistics
- **Student Management**: Create, view, and manage student records
- **Teacher Management**: Create, view, and manage teacher profiles
- **Course Management**: Create and assign courses to teachers
- **User Management**: Complete CRUD operations for all users

### 👨‍🏫 Teacher Features
- **Dashboard**: Personal teaching statistics
- **Course Management**: View assigned courses and enrolled students
- **Attendance Tracking**: Mark and manage student attendance
- **Grade Management**: Record and manage student grades
- **Student Progress**: Monitor individual student performance

### 👨‍🎓 Student Features
- **Dashboard**: Personal academic overview
- **Course Enrollment**: View enrolled courses and course details
- **Grade Tracking**: View all grades and performance analytics
- **Attendance Records**: Track personal attendance history
- **Profile Management**: View and manage personal information

## Technology Stack

- **Backend**: ASP.NET Core 8.0 MVC
- **Database**: SQLite with Entity Framework Core
- **Frontend**: Bootstrap 5.3, Font Awesome 6.0
- **Authentication**: Session-based authentication
- **Architecture**: MVC Pattern with Repository Pattern

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Any modern web browser

### Installation & Setup

1. **Clone or Download the Project**
   ```bash
   cd StudentManagementSystem
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the Application**
   ```bash
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access the Application**
   - Open your browser and navigate to: `https://localhost:5001` or `http://localhost:5000`
   - The application will automatically create the database and seed sample data

## Default Login Credentials

### Administrator Access
- **Username**: admin@gmail.com
- **Password**: 123

### Teacher & Student Access
- Teacher and Student accounts are created by the Administrator
- Use the username and password provided by the admin to access Teacher and Student dashboards
- Contact your administrator for login credentials

## Database Schema

The system uses the following main entities:

- **Users**: Base user authentication and profile information
- **Students**: Student-specific information and academic records
- **Teachers**: Teacher profiles and department information
- **Courses**: Course catalog and curriculum management
- **Enrollments**: Student-course relationships
- **Grades**: Academic performance tracking
- **Attendance**: Class attendance records

## Key Functionalities

### For Administrators
1. **User Management**: Create and manage all user accounts
2. **Academic Setup**: Configure courses, assign teachers
3. **System Monitoring**: View comprehensive system statistics
4. **Data Management**: Complete CRUD operations on all entities

### For Teachers
1. **Class Management**: View assigned courses and students
2. **Attendance Tracking**: Daily attendance marking with remarks
3. **Assessment**: Record grades for various assignment types
4. **Progress Monitoring**: Track student performance trends

### For Students
1. **Academic Overview**: Personal dashboard with key metrics
2. **Course Information**: Detailed view of enrolled courses
3. **Performance Tracking**: Comprehensive grade analysis
4. **Attendance History**: Personal attendance records and statistics

## Modern UI Features

- **Responsive Design**: Mobile-friendly interface
- **Modern Styling**: Clean, professional appearance
- **Interactive Elements**: Hover effects and smooth transitions
- **Data Visualization**: Progress bars, statistics cards, and charts
- **Intuitive Navigation**: Role-based sidebar navigation
- **Accessibility**: Screen reader friendly and keyboard navigation

## Security Features

- **Role-Based Access Control**: Strict permission management
- **Session Management**: Secure user sessions
- **Input Validation**: Server-side and client-side validation
- **SQL Injection Prevention**: Entity Framework protection
- **XSS Protection**: Razor view engine security

## File Structure

```
StudentManagementSystem/
├── Controllers/           # MVC Controllers
│   ├── AdminController.cs
│   ├── AuthController.cs
│   ├── HomeController.cs
│   ├── StudentController.cs
│   └── TeacherController.cs
├── Data/                 # Database Context and Seeding
│   ├── ApplicationDbContext.cs
│   └── SampleDataSeeder.cs
├── Models/               # Entity Models
│   ├── User.cs
│   ├── Student.cs
│   ├── Teacher.cs
│   ├── Course.cs
│   ├── Enrollment.cs
│   ├── Grade.cs
│   └── Attendance.cs
├── Views/                # Razor Views
│   ├── Admin/
│   ├── Auth/
│   ├── Student/
│   ├── Teacher/
│   └── Shared/
└── wwwroot/              # Static Files
```

## Customization

The system is designed to be easily customizable:

1. **Styling**: Modify CSS variables in the layout file
2. **Database**: Extend models and add migrations
3. **Features**: Add new controllers and views
4. **Business Logic**: Implement additional services

## Troubleshooting

### Common Issues

1. **Database Connection**: Ensure SQLite is properly installed
2. **Port Conflicts**: Change ports in `launchSettings.json`
3. **Build Errors**: Run `dotnet clean` and `dotnet restore`

### Support

For technical support or feature requests, please refer to the documentation or contact the development team.

## License

This project is developed for collage project.
---
