using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour créer un match.
    /// </summary>
    public class MatchPost
    {
        /// <summary>
        ///     Obtient ou définit le nom du deck.
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du deck du match.
        /// </summary>
        [Required]
        public int DeckId { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le match est une victoire.
        /// </summary>
        [Required]
        public bool IsVictory { get; set; }

        /// <summary>
        ///     Obtient ou définit les notes du match.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
