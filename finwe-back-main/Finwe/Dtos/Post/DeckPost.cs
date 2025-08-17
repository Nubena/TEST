using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour créer un deck.
    /// </summary>
    public class DeckPost
    {
        /// <summary>
        ///     Obtient ou définit le nom du deck.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'identifiant de l'utilisateur possédant le deck.
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du héro rattaché au deck.
        /// </summary>
        [Required]
        public int HeroId { get; set; }

        /// <summary>
        ///     Obtient ou définit la description du deck.
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
