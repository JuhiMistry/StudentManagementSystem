using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        public int Id { get; set; }
        
        [Required]
        public string CourseCode { get; set; }
        
        [Required]
        public string CourseName { get; set; }
        
        public string Description { get; set; }
        public int Credits { get; set; }
        
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        
        // Navigation properties
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}