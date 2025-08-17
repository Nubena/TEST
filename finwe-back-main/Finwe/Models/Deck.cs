using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente un deck dans le système.
    /// </summary>
    [Table("DECK")]
    [Index(nameof(Name), nameof(UserId), IsUnique = true)]
    public class Deck
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du deck.
        /// </summary>
        [Key]
        [Column("IDT_DECK")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du héro auquel le deck est associé.
        /// </summary>
        [Required]
        [Column("IDT_HERO")]
        public int HeroId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant de l'utilisateur auquel le deck est associé.
        /// </summary>
        [Required]
        [Column("IDT_USER")]
        public int UserId { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du deck.
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Column("NAME")]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit la description du deck.
        /// </summary>
        [MaxLength(500)]
        [Column("DESCRIPTION")]
        public string? Description { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'utilisateur auquel le deck est associé.
        /// </summary>
        public User User { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le héro auquel le deck est associé.
        /// </summary>
        public Hero Hero { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit la collection de matchs associés à ce deck.
        /// </summary>
        public ICollection<Match> Matches { get; set; } = [];
    }
}
