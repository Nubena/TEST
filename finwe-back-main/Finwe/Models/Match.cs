using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente un match dans le système.
    /// </summary>
    [Table("MATCH")]
    public class Match
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du match.
        /// </summary>
        [Key]
        [Column("IDT_MATCH")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du deck auquel le match est associé.
        /// </summary>
        [Required]
        [Column("IDT_DECK")]
        public int DeckId { get; set; }

        /// <summary>
        ///     Obtient ou définit les notes du match.
        /// </summary>
        [MaxLength(500)]
        [Column("NOTES")]
        public string? Notes { get; set; }

        /// <summary>
        ///     Obient ou définit la date et heure du match.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le match est une victoire.
        /// </summary>
        public bool IsVictory { get; set; }

        /// <summary>
        ///     Obtient ou définit le deck auquel le match est associé.
        /// </summary>
        [ForeignKey(nameof(DeckId))]
        public Deck Deck { get; set; } = null!;
    }
}
