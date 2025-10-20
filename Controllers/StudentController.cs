using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.EnrolledCourses = await _context.Enrollments
                .Where(e => e.StudentId == student.Id)
                .CountAsync();

            ViewBag.TotalGrades = await _context.Grades
                .Where(g => g.StudentId == student.Id)
                .CountAsync();

            ViewBag.AttendancePercentage = await CalculateAttendancePercentage(student.Id);

            return View();
        }

        public async Task<IActionResult> MyCourses()
        {
            if (HttpContext.Session.GetString("Role") != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            var enrollments = await _context.Enrollments
                .Where(e => e.StudentId == student.Id)
                .Include(e => e.Course)
                .ThenInclude(c => c.Teacher)
                .ThenInclude(t => t.User)
                .ToListAsync();

            return View(enrollments);
        }

        public async Task<IActionResult> MyGrades()
        {
            if (HttpContext.Session.GetString("Role") != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            var grades = await _context.Grades
                .Where(g => g.StudentId == student.Id)
                .Include(g => g.Course)
                .OrderByDescending(g => g.DateRecorded)
                .ToListAsync();

            return View(grades);
        }

        public async Task<IActionResult> MyAttendance()
        {
            if (HttpContext.Session.GetString("Role") != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            var attendance = await _context.Attendances
                .Where(a => a.StudentId == student.Id)
                .Include(a => a.Course)
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return View(attendance);
        }

        public async Task<IActionResult> Profile()
        {
            if (HttpContext.Session.GetString("Role") != "Student")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var student = await _context.Students
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .ThenInclude(c => c.Teacher)
                .ThenInclude(t => t.User)
                .Include(s => s.Grades)
                .FirstOrDefaultAsync(s => s.UserId == userId);

            return View(student);
        }

        private async Task<double> CalculateAttendancePercentage(int studentId)
        {
            var totalClasses = await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .CountAsync();

            if (totalClasses == 0) return 0;

            var presentClasses = await _context.Attendances
                .Where(a => a.StudentId == studentId && a.IsPresent)
                .CountAsync();

            return Math.Round((double)presentClasses / totalClasses * 100, 2);
        }
    }
}