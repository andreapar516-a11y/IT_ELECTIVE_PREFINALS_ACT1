using System.ComponentModel.DataAnnotations;

namespace Authentication.Data
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Course code is required.")]
        [MaxLength(20, ErrorMessage = "Course code cannot exceed 20 characters.")]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required.")]
        [MaxLength(150, ErrorMessage = "Course name cannot exceed 150 characters.")]
        public string CourseName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Units must be between 1 and 10.")]
        public int Units { get; set; }
    }
}