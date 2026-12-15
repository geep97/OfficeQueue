using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models
{
    public class College
    {
        public int Id { get; set; }

        [MaxLength(100)] 

        public required string Name { get; set; }

        public List<Faculty> Faculties { get; set; } = [];


    }
}
