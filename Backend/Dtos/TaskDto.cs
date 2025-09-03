using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace TaskApp.Dtos
{
    public record TaskRequest([Required] string Title, DateOnly? DueDate, [MaxLength(50,
        ErrorMessage = "Max length is 50 characters....")] string Category, [Optional][DefaultValue(0)] int EstimatedHours, [Required] bool IsDone = false);
    public record TaskResponse([Required] int Id, [Required] string Title, DateOnly? DueDate, [Required][MaxLength(50, 
        ErrorMessage = "Max length is 50 characters....")] string Category, [Optional][DefaultValue(0)] int EstimatedHours, [Required] bool IsDone = false);   
}
