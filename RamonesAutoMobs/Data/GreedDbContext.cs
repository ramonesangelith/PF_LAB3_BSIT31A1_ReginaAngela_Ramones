using Microsoft.EntityFrameworkCore;
using RamonesAutoMobs.Models;


namespace RamonesAutoMobs.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options) : base(options)
        {
        }


        public DbSet<Card> Cards { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // Example seed data
            modelBuilder.Entity<Card>().HasData(
            new Card { Id = 1, Name = "Gon Freecss (Greed Island)", Rarity = Models.Rarity.Legendary, CharacterImageUrl = "/images/cards/gon.png", Description = "Starter hero card.", Power = 999, CardType = "Hero" }
            );
        }
    }
}