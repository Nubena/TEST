namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un jeu.
    /// </summary>
    public class GameDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du jeu.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du jeu.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de héros.
        /// </summary>
        public bool HasHeroes { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de factions.
        /// </summary>
        public bool HasFactions { get; set; }
    }
}
