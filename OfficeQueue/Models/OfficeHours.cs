using System.ComponentModel.DataAnnotations;

namespace OfficeQueue.Models;

public class OfficeHours
{
    public int Id { get; set; }
    public int LecturerId { get; set; }
    public Lecturer Lecturer { get; set; } = null!;
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotMinutes { get; set; } = 15;
    [MaxLength(100)] public string? Location { get; set; }
}