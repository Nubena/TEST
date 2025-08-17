using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente un héro dans le système.
    /// </summary>
    [Table("HERO")]
    [Index(nameof(Name), nameof(GameId), IsUnique = true)]
    public class Hero
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du héro.
        /// </summary>
        [Key]
        [Column("IDT_HERO")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu auquel le héro est associé.
        /// </summary>
        [Required]
        [Column("IDT_GAME")]
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant de la faction à laquelle le héro est associé.
        /// </summary>
        [Column("IDT_FACTION")]
        public int? FactionId { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du héro.
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Column("NAME")]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le lien vers l'image du héro.
        /// </summary>
        [Column("IMAGE_LINK")]
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit le jeu auquel le héro est associé.
        /// </summary>
        public Game Game { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit la faction auquel le héro est associé.
        /// </summary>
        public Faction? Faction { get; set; }

        /// <summary>
        ///     Obtient ou définit la collection de decks associés à ce héro.
        /// </summary>
        public ICollection<Deck> Decks { get; set; } = [];
    }
}
