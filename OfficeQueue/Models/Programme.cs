using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models
{
    public class Programme
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public required string Name { get; set; }
        [MaxLength(100)]
        public required string AwardName { get; set; }

        [MaxLength(50)]

        public string? ShortCode { get; set; }

        public List<ProgrammeStream> Streams { get; set; } = [];


    }
}
