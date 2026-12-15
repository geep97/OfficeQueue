using System.ComponentModel.DataAnnotations;

namespace OfficeQueue.Models;

public enum SessionStatus { Scheduled, Open, Paused, Closed, Cancelled }

public class Session
{
    public int Id { get; set; }
    public int LecturerId { get; set; }
    public Lecturer Lecturer { get; set; } = null!;
    public int? OfficeHoursId { get; set; }
    public OfficeHours? OfficeHours { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int SlotMinutes { get; set; } = 15;
    [MaxLength(100)] public string? Location { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    public List<Visit> Visits { get; set; } = [];
}