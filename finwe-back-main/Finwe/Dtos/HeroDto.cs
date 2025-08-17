namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un héro.
    /// </summary>
    public class HeroDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du héro.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du héro.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le lien vers l'image du héro.
        /// </summary>
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du héro.
        /// </summary>
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit la faction à laquelle le héro appartient, si applicable.
        /// </summary>
        public FactionDto? Faction { get; set; }
    }
}
