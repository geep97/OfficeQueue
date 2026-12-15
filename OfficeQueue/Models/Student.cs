using System.ComponentModel.DataAnnotations;

namespace OfficeQueue.Models;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    [MaxLength(20)] public required string StudentNumber { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public int ProgrammeStreamId { get; set; }
    public ProgrammeStream ProgrammeStream { get; set; } = null!;

    public List<Visit> Visits { get; set; } = [];
}