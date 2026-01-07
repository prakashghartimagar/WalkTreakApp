namespace WebApplication2.Models.Domain
{
    public class Difficulty
    { 
        public Guid DifficultyId { get; set; }

        public string Name { get; set;  }

		public virtual ICollection<Walks> Walks { get; set; } = new List<Walks>();

	}
}
 