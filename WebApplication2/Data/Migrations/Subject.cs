using System.ComponentModel.DataAnnotations;

namespace Authentication.Data
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Subject code is required.")]
        [MaxLength(20, ErrorMessage = "Subject code cannot exceed 20 characters.")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject name is required.")]
        [MaxLength(150, ErrorMessage = "Subject name cannot exceed 150 characters.")]
        public string SubjectName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        public int Units { get; set; }
    }
}
