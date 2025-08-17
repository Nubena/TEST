namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un deck avec différentes informations supplémentaires.
    /// </summary>
    public class FullDeckDto : DeckDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du deck.
        /// </summary>
        public DateTime? LastPlayedDate {  get; set; }

        /// <summary>
        ///     Obtient ou définit le nombre de fois que le deck a été joué.
        /// </summary>
        public int PlayedCount { get; set; } = 0;

        /// <summary>
        ///     Obtient ou définit le pourcentage du deck joué sur le total de parties.
        /// </summary>
        public decimal PercentagePlayed { get; set; }

        /// <summary>
        ///     Obtient ou définit le ratio de victoire du deck noté sur 5.
        /// </summary>
        public decimal? Winrate { get; set; }
    }
}
