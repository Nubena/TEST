namespace Finwe.Filters
{
    /// <summary>
    ///     Représente un filtre pour les héros.
    /// </summary>
    public class HeroFilter
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu du héro.
        /// </summary>
        public int? GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant de la faction du héro.
        /// </summary>
        public int? FactionId { get; set; }
    }
}
