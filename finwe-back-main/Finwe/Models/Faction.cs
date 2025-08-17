using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente une faction dans le système.
    /// </summary>
    [Table("FACTION")]
    [Index(nameof(Name), nameof(GameId), IsUnique = true)]
    public class Faction
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique de la faction.
        /// </summary>
        [Key]
        [Column("IDT_FACTION")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu auquel la faction est associée.
        /// </summary>
        [Column("IDT_GAME")]
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom de la faction.
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Column("NAME")]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le lien vers l'image de la faction.
        /// </summary>
        [Column("IMAGE_LINK")]
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit le jeu auquel la faction est associée.
        /// </summary>
        public Game Game { get; set; } = null!;
    }
}
