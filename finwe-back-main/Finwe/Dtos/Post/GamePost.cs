using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour créer un jeu.
    /// </summary>
    public class GamePost
    {
        /// <summary>
        ///     Obtient ou définit le nom du jeu.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de héros.
        /// </summary>
        [Required]
        public bool HasHeroes { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de factions.
        /// </summary>
        [Required]
        public bool HasFactions { get; set; }
    }
}
