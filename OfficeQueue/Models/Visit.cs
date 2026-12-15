using System.ComponentModel.DataAnnotations;

namespace OfficeQueue.Models;

public enum VisitKind { WalkIn, Booked }
public enum VisitStatus { Booked, Waiting, Called, Completed, NoShow, Cancelled }

public class Visit
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public Session Session { get; set; } = null!;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public VisitKind Kind { get; set; }
    public TimeOnly? SlotStart { get; set; }
    [MaxLength(200)] public string? Topic { get; set; }
    public VisitStatus Status { get; set; }
    [MaxLength(1000)] public string? LecturerNote { get; set; }
    public DateTime? JoinedAt { get; set; }
    public DateTime? CalledAt { get; set; }
    public DateTime? EndedAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}