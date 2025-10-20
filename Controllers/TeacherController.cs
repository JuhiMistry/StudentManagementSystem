using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class TeacherController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeacherController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var teacher = await _context.Teachers
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.MyCourses = await _context.Courses
                .Where(c => c.TeacherId == teacher.Id)
                .CountAsync();

            ViewBag.TotalStudents = await _context.Enrollments
                .Where(e => e.Course.TeacherId == teacher.Id)
                .Select(e => e.StudentId)
                .Distinct()
                .CountAsync();

            return View();
        }

        public async Task<IActionResult> MyCourses()
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            var courses = await _context.Courses
                .Where(c => c.TeacherId == teacher.Id)
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .ThenInclude(s => s.User)
                .ToListAsync();

            return View(courses);
        }

        public async Task<IActionResult> Students(int courseId)
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var students = await _context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.Student)
                .ThenInclude(s => s.User)
                .Include(e => e.Course)
                .ToListAsync();

            return View(students);
        }

        public async Task<IActionResult> Attendance(int courseId)
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var course = await _context.Courses
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .ThenInclude(s => s.User)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            ViewBag.Course = course;
            ViewBag.Today = DateTime.Today;

            var todayAttendance = await _context.Attendances
                .Where(a => a.CourseId == courseId && a.Date.Date == DateTime.Today)
                .ToListAsync();

            ViewBag.TodayAttendance = todayAttendance;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MarkAttendance(int courseId, int studentId, bool isPresent)
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);

            var existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.CourseId == courseId && a.StudentId == studentId && a.Date.Date == DateTime.Today);

            if (existingAttendance != null)
            {
                existingAttendance.IsPresent = isPresent;
            }
            else
            {
                var attendance = new Attendance
                {
                    CourseId = courseId,
                    StudentId = studentId,
                    TeacherId = teacher.Id,
                    Date = DateTime.Today,
                    IsPresent = isPresent
                };
                _context.Attendances.Add(attendance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Attendance", new { courseId });
        }

        public async Task<IActionResult> Grades(int courseId)
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            var grades = await _context.Grades
                .Where(g => g.CourseId == courseId)
                .Include(g => g.Student)
                .ThenInclude(s => s.User)
                .Include(g => g.Course)
                .ToListAsync();

            ViewBag.CourseId = courseId;
            ViewBag.Students = await _context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.Student)
                .ThenInclude(s => s.User)
                .ToListAsync();

            return View(grades);
        }

        [HttpPost]
        public async Task<IActionResult> AddGrade(Grade grade)
        {
            if (HttpContext.Session.GetString("Role") != "Teacher")
                return RedirectToAction("Login", "Auth");

            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return RedirectToAction("Grades", new { courseId = grade.CourseId });
        }
    }
}