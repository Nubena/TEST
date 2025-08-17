namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un deck.
    /// </summary>
    public class DeckDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du deck.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du deck.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit la description du deck.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        ///     Obtient ou définit le héro du deck.
        /// </summary>
        public HeroDto Hero { get; set; } = null!;
    }
}
