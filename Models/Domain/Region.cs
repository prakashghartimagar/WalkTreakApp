using static System.Net.WebRequestMethods;

namespace WebApplication2.Models.Domain
{
	public class Region
	{
		public Guid RegionId { get; set; }

		public string RegionName { get; set; } = null!;
		public string RegionCode { get; set; } = null!;
		public string RegionImageUrl { get; set; } = null!;

		public virtual ICollection<Walks> Walks { get; set; } = new List<Walks>();
	}


}
