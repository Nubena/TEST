using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente un jeu dans le système.
    /// </summary>
    [Table("GAME")]
    [Index(nameof(Name), IsUnique = true)]
    public class Game
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique du jeu.
        /// </summary>
        [Key]
        [Column("IDT_GAME")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom du jeu.
        /// </summary>
        [Required]
        [MaxLength(50)]
        [Column("NAME")]
        public string Name { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de héros.
        /// </summary>
        [Required]
        [Column("HAS_HEROES")]
        public bool HasHeroes { get; set; }

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si le jeu possède un système de factions.
        /// </summary>
        [Required]
        [Column("HAS_FACTIONS")]
        public bool HasFactions { get; set; }

        /// <summary>
        ///     Obtient ou définit la liste des factions associées au jeu.
        /// </summary>
        public List<Faction>? Factions { get; set; }
    }
}
