using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour créer un héro.
    /// </summary>
    public class HeroPost
    {
        /// <summary>
        ///     Obtient ou définit le nom du héro.
        /// </summary>
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le lien vers l'image du héro.
        /// </summary>
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu auquel le héro est associée.
        /// </summary>
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant de la faction auquel le héro est associé.
        /// </summary>
        public int? FactionId { get; set; }
    }
}
