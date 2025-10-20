using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            ViewBag.TotalStudents = await _context.Students.CountAsync();
            ViewBag.TotalTeachers = await _context.Teachers.CountAsync();
            ViewBag.TotalCourses = await _context.Courses.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            return View();
        }

        public async Task<IActionResult> Students()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var students = await _context.Students
                .Include(s => s.User)
                .ToListAsync();
            return View(students);
        }

        public async Task<IActionResult> Teachers()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();
            return View(teachers);
        }

        public async Task<IActionResult> Courses()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var courses = await _context.Courses
                .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
                .Include(c => c.Enrollments)
                .ToListAsync();
            return View(courses);
        }

        public IActionResult CreateStudent()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(string Email, string Password, string FirstName, string LastName, 
            string StudentId, string Class, string Section, DateTime DateOfBirth, string? Phone, string? Address)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                // Check if email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
                if (existingUser != null)
                {
                    TempData["Error"] = "Email address already exists. Please use a different email.";
                    return View();
                }

                // Check if student ID already exists
                var existingStudent = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == StudentId);
                if (existingStudent != null)
                {
                    TempData["Error"] = "Student ID already exists. Please use a different Student ID.";
                    return View();
                }

                // Create user account
                var user = new User
                {
                    Username = Email, // Use email as username
                    Email = Email,
                    Password = Password,
                    FirstName = FirstName,
                    LastName = LastName,
                    Role = "Student",
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Create student record
                var student = new Student
                {
                    StudentId = StudentId,
                    UserId = user.Id,
                    Class = Class,
                    Section = Section,
                    DateOfBirth = DateOfBirth,
                    Phone = Phone ?? "",
                    Address = Address ?? "",
                    EnrollmentDate = DateTime.Now
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Student account created successfully! Login: {Email}";
                return RedirectToAction("Students");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while creating the student account. Please try again.";
                return View();
            }
        }

        public IActionResult CreateTeacher()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateTeacher(string Email, string Password, string FirstName, string LastName,
            string TeacherId, string Department, string Qualification, string Phone)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                // Check if email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
                if (existingUser != null)
                {
                    TempData["Error"] = "Email address already exists. Please use a different email.";
                    return View();
                }

                // Check if teacher ID already exists
                var existingTeacher = await _context.Teachers.FirstOrDefaultAsync(t => t.TeacherId == TeacherId);
                if (existingTeacher != null)
                {
                    TempData["Error"] = "Teacher ID already exists. Please use a different Teacher ID.";
                    return View();
                }

                // Create user account
                var user = new User
                {
                    Username = Email, // Use email as username
                    Email = Email,
                    Password = Password,
                    FirstName = FirstName,
                    LastName = LastName,
                    Role = "Teacher",
                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Create teacher record
                var teacher = new Teacher
                {
                    TeacherId = TeacherId,
                    UserId = user.Id,
                    Department = Department,
                    Qualification = Qualification,
                    Phone = Phone,
                    JoinDate = DateTime.Now
                };

                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Teacher account created successfully! Login: {Email}";
                return RedirectToAction("Teachers");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while creating the teacher account. Please try again.";
                return View();
            }
        }

        public async Task<IActionResult> CreateCourse()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            ViewBag.Teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse(string CourseCode, string CourseName, string Description, int Credits, int TeacherId)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var existingCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == CourseCode);
                if (existingCourse != null)
                {
                    TempData["Error"] = "Course code already exists. Please use a different course code.";
                    ViewBag.Teachers = await _context.Teachers.Include(t => t.User).ToListAsync();
                    return View();
                }

                var course = new Course
                {
                    CourseCode = CourseCode,
                    CourseName = CourseName,
                    Description = Description,
                    Credits = Credits,
                    TeacherId = TeacherId
                };

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Course '{CourseName}' created successfully!";
                return RedirectToAction("Courses");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while creating the course. Please try again.";
                ViewBag.Teachers = await _context.Teachers.Include(t => t.User).ToListAsync();
                return View();
            }
        }

        // Student Management Actions
        public async Task<IActionResult> EditStudent(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> EditStudent(int id, string Email, string FirstName, string LastName,
            string StudentId, string Class, string Section, DateTime DateOfBirth, string? Phone, string? Address)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (student == null)
                    return NotFound();

                // Check if email already exists for other users
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == Email && u.Id != student.UserId);
                if (existingUser != null)
                {
                    TempData["Error"] = "Email address already exists. Please use a different email.";
                    return View(student);
                }

                // Check if student ID already exists for other students
                var existingStudent = await _context.Students
                    .FirstOrDefaultAsync(s => s.StudentId == StudentId && s.Id != id);
                if (existingStudent != null)
                {
                    TempData["Error"] = "Student ID already exists. Please use a different Student ID.";
                    return View(student);
                }

                // Update user information
                student.User.Email = Email;
                student.User.Username = Email;
                student.User.FirstName = FirstName;
                student.User.LastName = LastName;

                // Update student information
                student.StudentId = StudentId;
                student.Class = Class;
                student.Section = Section;
                student.DateOfBirth = DateOfBirth;
                student.Phone = Phone ?? "";
                student.Address = Address ?? "";

                await _context.SaveChangesAsync();

                TempData["Success"] = "Student information updated successfully!";
                return RedirectToAction("Students");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while updating the student information. Please try again.";
                return View();
            }
        }

        public async Task<IActionResult> ViewStudent(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            return View(student);
        }

        public async Task<IActionResult> DeleteStudent(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var student = await _context.Students
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (student != null)
                {
                    _context.Students.Remove(student);
                    _context.Users.Remove(student.User);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Student deleted successfully!";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete student. Please remove enrollments first.";
            }

            return RedirectToAction("Students");
        }

        // Teacher Management Actions
        public async Task<IActionResult> EditTeacher(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            return View(teacher);
        }

        [HttpPost]
        public async Task<IActionResult> EditTeacher(int id, string Email, string FirstName, string LastName,
            string TeacherId, string Department, string Qualification, string Phone)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var teacher = await _context.Teachers
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (teacher == null)
                    return NotFound();

                // Check if email already exists for other users
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == Email && u.Id != teacher.UserId);
                if (existingUser != null)
                {
                    TempData["Error"] = "Email address already exists. Please use a different email.";
                    return View(teacher);
                }

                // Check if teacher ID already exists for other teachers
                var existingTeacher = await _context.Teachers
                    .FirstOrDefaultAsync(t => t.TeacherId == TeacherId && t.Id != id);
                if (existingTeacher != null)
                {
                    TempData["Error"] = "Teacher ID already exists. Please use a different Teacher ID.";
                    return View(teacher);
                }

                // Update user information
                teacher.User.Email = Email;
                teacher.User.Username = Email;
                teacher.User.FirstName = FirstName;
                teacher.User.LastName = LastName;

                // Update teacher information
                teacher.TeacherId = TeacherId;
                teacher.Department = Department;
                teacher.Qualification = Qualification;
                teacher.Phone = Phone;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Teacher information updated successfully!";
                return RedirectToAction("Teachers");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while updating the teacher information. Please try again.";
                return View();
            }
        }

        public async Task<IActionResult> ViewTeacher(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var teacher = await _context.Teachers
                .Include(t => t.User)
                .Include(t => t.Courses)
                .FirstOrDefaultAsync(t => t.Id == id);

            return View(teacher);
        }

        public async Task<IActionResult> DeleteTeacher(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var teacher = await _context.Teachers
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (teacher != null)
                {
                    _context.Teachers.Remove(teacher);
                    _context.Users.Remove(teacher.User);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Teacher deleted successfully!";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete teacher. Please reassign courses first.";
            }

            return RedirectToAction("Teachers");
        }

        // Course Management Actions
        public async Task<IActionResult> EditCourse(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            ViewBag.Teachers = await _context.Teachers
                .Include(t => t.User)
                .ToListAsync();

            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> EditCourse(int id, string CourseCode, string CourseName, string Description, int Credits, int TeacherId)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
                if (course == null)
                    return NotFound();

                // Check if course code already exists for other courses
                var existingCourse = await _context.Courses
                    .FirstOrDefaultAsync(c => c.CourseCode == CourseCode && c.Id != id);
                if (existingCourse != null)
                {
                    TempData["Error"] = "Course code already exists. Please use a different course code.";
                    ViewBag.Teachers = await _context.Teachers.Include(t => t.User).ToListAsync();
                    return View(course);
                }

                // Update course information
                course.CourseCode = CourseCode;
                course.CourseName = CourseName;
                course.Description = Description;
                course.Credits = Credits;
                course.TeacherId = TeacherId;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Course information updated successfully!";
                return RedirectToAction("Courses");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while updating the course information. Please try again.";
                ViewBag.Teachers = await _context.Teachers.Include(t => t.User).ToListAsync();
                return View();
            }
        }

        public async Task<IActionResult> ViewCourse(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var course = await _context.Courses
                .Include(c => c.Teacher)
                .ThenInclude(t => t.User)
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .ThenInclude(s => s.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            return View(course);
        }

        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
                if (course != null)
                {
                    _context.Courses.Remove(course);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Course deleted successfully!";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Cannot delete course. Please remove enrollments first.";
            }

            return RedirectToAction("Courses");
        }

        // Enrollment Management
        public async Task<IActionResult> ManageEnrollments()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .ThenInclude(s => s.User)
                .Include(e => e.Course)
                .ToListAsync();

            ViewBag.Students = await _context.Students.Include(s => s.User).ToListAsync();
            ViewBag.Courses = await _context.Courses.ToListAsync();

            return View(enrollments);
        }

        [HttpPost]
        public async Task<IActionResult> EnrollStudent(int studentId, int courseId)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var existingEnrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

                if (existingEnrollment == null)
                {
                    var enrollment = new Enrollment
                    {
                        StudentId = studentId,
                        CourseId = courseId,
                        Status = "Active",
                        EnrollmentDate = DateTime.Now
                    };

                    _context.Enrollments.Add(enrollment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Student enrolled successfully!";
                }
                else
                {
                    TempData["Error"] = "Student is already enrolled in this course.";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while enrolling the student.";
            }

            return RedirectToAction("ManageEnrollments");
        }

        [HttpPost]
        public async Task<IActionResult> CancelEnrollment(int enrollmentId)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Auth");

            try
            {
                var enrollment = await _context.Enrollments.FirstOrDefaultAsync(e => e.Id == enrollmentId);
                if (enrollment != null)
                {
                    _context.Enrollments.Remove(enrollment);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Enrollment cancelled successfully!";
                }
                else
                {
                    TempData["Error"] = "Enrollment not found.";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while cancelling the enrollment.";
            }

            return RedirectToAction("ManageEnrollments");
        }
    }
}