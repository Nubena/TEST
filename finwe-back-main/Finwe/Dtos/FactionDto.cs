namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'une faction.
    /// </summary>
    public class FactionDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique de la faction.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom de la faction.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le lien vers l'image de la faction.
        /// </summary>
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu auquel la faction est associée.
        /// </summary>
        public int GameId { get; set; }
    }
}
