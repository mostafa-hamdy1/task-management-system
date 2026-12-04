using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Mvc.Models;

public class TaskViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}
