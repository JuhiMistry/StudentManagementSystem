namespace StudentManagementSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }
        
        public int StudentId { get; set; }
        public Student Student { get; set; }
        
        public int CourseId { get; set; }
        public Course Course { get; set; }
        
        public string AssignmentType { get; set; } // Quiz, Exam, Assignment, Project
        public string AssignmentName { get; set; }
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public DateTime DateRecorded { get; set; } = DateTime.Now;
    }
}