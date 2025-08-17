namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un match.
    /// </summary>
    public class FullMatchDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du match.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit la date et l'heure du match.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le match est une victoire.
        /// </summary>
        public bool IsVictory { get; set; }

        /// <summary>
        ///     Obtient ou définit les notes du match.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        ///     Obtient ou définit le deck du match.
        /// </summary>
        public DeckDto Deck { get; set; } = null!;
    }
}
