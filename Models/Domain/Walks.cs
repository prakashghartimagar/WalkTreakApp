using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models.Domain
{
    public class Walks
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; } = default;

        public double LengthInKm { get; set; }

        public string? WalkImageUrl { get; set; }

        public Guid RegionId { get; set; }

        [ForeignKey("RegionId")]
        public virtual Region Region { get; set; } 

        public Guid DifficultyId { get; set; }

        [ForeignKey("DifficultyId")]
        public virtual Difficulty Difficulty { get; set; }
    }
}
