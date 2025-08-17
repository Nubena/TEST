using Finwe.Enums;
using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un DTO pour les paramètres de scraping à créer.
    /// </summary>
    public class ScrapingParameterPost
    {
        /// <summary>
        ///     Obtient ou définit l'url de base du scraping.
        /// </summary>
        [Required]
        public string ScrapingUrl { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir le nom.
        /// </summary>
        [Required]
        public string NameNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir l'url de l'image.
        /// </summary>
        [Required]
        public string ImageUrlNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le type de paramètre de scraping.
        /// </summary>
        [Required]
        public ETypeScraping Type { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu.
        /// </summary>
        [Required]
        public int GameId { get; set; }
    }
}
