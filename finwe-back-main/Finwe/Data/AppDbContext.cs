using Finwe.Models;
using Microsoft.EntityFrameworkCore;

namespace Finwe.Data
{
    /// <summary>
    ///     Représente le contexte de la base de données de l'application.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        ///     Initialise une nouvelle instance de la classe <see cref="AppDbContext"/>.
        /// </summary>
        /// <param name="options">Les options.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>
        ///     Obtient la collection d'utilisateurs dans la base de données.
        /// </summary>
        public DbSet<User> Users => Set<User>();

        /// <summary>
        ///     Obtient la collection de factions dans la base de données.
        /// </summary>
        public DbSet<Faction> Factions => Set<Faction>();

        /// <summary>
        ///     Obtient la collection de héros dans la base de données.
        /// </summary>
        public DbSet<Hero> Heroes => Set<Hero>();

        /// <summary>
        ///     Obtient la collection de decks dans la base de données.
        /// </summary>
        public DbSet<Deck> Decks => Set<Deck>();

        /// <summary>
        ///     Obtient la collection de jeux dans la base de données.
        /// </summary>
        public DbSet<Game> Games => Set<Game>();

        /// <summary>
        ///     Obtient la collection de matchs dans la base de données.
        /// </summary>
        public DbSet<Match> Matchs => Set<Match>();

        /// <summary>
        ///     Obtient la collection des paramètres de scraping dans la base de données.
        /// </summary>
        public DbSet<ScrapingParameter> ScrapingParameters => Set<ScrapingParameter>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.Deck)
                .WithMany(d => d.Matches)
                .HasForeignKey(m => m.DeckId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Deck>()
                .HasOne(m => m.Hero)
                .WithMany(d => d.Decks)
                .HasForeignKey(m => m.HeroId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
