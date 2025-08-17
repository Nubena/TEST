using Finwe.Enums;

namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour les paramètres de faction lors du scraping.
    /// </summary>
    public class ScrapingParameterDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique des paramètres de scraping.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit l'url de base du scraping.
        /// </summary>
        public string ScrapingUrl { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir le nom.
        /// </summary>
        public string NameNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit l'endroit de scraping pour obtenir l'url de l'image.
        /// </summary>
        public string ImageUrlNode { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le type de paramètre de scraping.
        /// </summary>
        public ETypeScraping Type { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu associé.
        /// </summary>
        public int GameId { get; set; }
    }
}
