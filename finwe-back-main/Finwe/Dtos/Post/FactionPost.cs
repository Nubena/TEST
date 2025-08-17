using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour créer une faction.
    /// </summary>
    public class FactionPost
    {
        /// <summary>
        ///     Obtient ou définit le nom de la faction.
        /// </summary>
        [MaxLength(50)]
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
