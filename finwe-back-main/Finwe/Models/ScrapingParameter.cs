using Finwe.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente les paramètres de scraping.
    /// </summary>
    [Table("SCRAPING_PARAMETER")]
    [Index(nameof(GameId), nameof(Type), IsUnique = true)]
    public class ScrapingParameter
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique des paramètres de scraping.
        /// </summary>
        [Key]
        [Column("IDT_SCRAPING_HERO_PARAMETER")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu auquel les paramètres de scraping sont associés.
        /// </summary>
        [Required]
        [Column("IDT_GAME")]
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit l'url de base du scraping.
        /// </summary>
        [Required]
        [Column("SCRAPING_URL")]
        public string ScrapingUrl { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir le nom.
        /// </summary>
        [Required]
        [Column("NAME_NODE")]
        public string NameNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir l'url de l'image.
        /// </summary>
        [Required]
        [Column("IMAGE_URL_NODE")]
        public string ImageUrlNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le type de paramètre de scraping.
        /// </summary>
        [Required]
        [Column("TYPE")]
        public ETypeScraping Type { get; set; }

        /// <summary>
        ///     Obtient ou définit le jeu.
        /// </summary>
        public Game Game { get; set; } = null!;
    }
}
