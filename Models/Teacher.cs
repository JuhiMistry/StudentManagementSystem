using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        
        [Required]
        public string TeacherId { get; set; }
        
        public int UserId { get; set; }
        public User User { get; set; }
        
        public string Department { get; set; }
        public string Qualification { get; set; }
        public string Phone { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}