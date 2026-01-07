using System;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Domain;
namespace Walk.api.Data
{
	public class AppDbContext : DbContext

	{

		public AppDbContext(DbContextOptions<AppDbContext> options)
		: base(options) { }

		public DbSet<Difficulty> Difficulties { get; set; }
		public DbSet<Region> Regions { get; set; }
		public DbSet<Walks> Walks { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<Walks>()
				.HasOne(w => w.Region)
				.WithMany(r => r.Walks)
				.HasForeignKey(w => w.RegionId);

			builder.Entity<Walks>()
				.HasOne(w => w.Difficulty)
				.WithMany(d => d.Walks)
				.HasForeignKey(w => w.DifficultyId);
		}
	}
}
