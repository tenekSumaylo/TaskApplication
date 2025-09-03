using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace TaskApp.Models
{
    public class TaskModel
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "A title is required")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public bool IsDone { get; set; }
        public DateOnly? DueDate { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Max length is 50... Cannot go any further")]
        public string Category { get; set; } = "N/A";

        [DefaultValue(0)]
        public int EstimateHours { get; set; } = 0;
    }
}
