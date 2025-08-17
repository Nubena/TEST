using Finwe.Models;
using HtmlAgilityPack;
using System.Web;

namespace Finwe.Services
{
    /// <summary>
    ///     Représente le service de scraping.
    /// </summary>
    public static class ScrapingService
    {
        /// <summary>
        ///     Permet de démarrer le processus de scraping.
        /// </summary>
        /// <param name="scrapingParameter">Les paramètres pour le scraping.</param>
        /// <returns>Retourne la liste des noms avec le lien vers l'image.</returns>
        public static List<(string Name, string ImageUrl)> Scrape(ScrapingParameter scrapingParameter)
        {
            var web = new HtmlWeb();
            var doc = web.Load(scrapingParameter.ScrapingUrl);

            var results = new List<(string Name, string ImageUrl)>();

            // Récupère tous les <div> contenant l'image via la classe donnée
            var imageContainers = doc.DocumentNode.SelectNodes(
                $"//*[contains(@class, '{scrapingParameter.ImageUrlNode}')]"
            );

            if (imageContainers == null)
            {
                return results;
            }

            foreach (var div in imageContainers)
            {
                var imgNode = div.Name == "img" ? div : div.SelectSingleNode(".//img");
                var figcaptionNode = div.ParentNode.SelectSingleNode($".//*[contains(@class, '{scrapingParameter.NameNode}')]");

                if (imgNode != null && figcaptionNode != null)
                {
                    var src = imgNode.GetAttributeValue("src", null);
                    var name = HttpUtility.HtmlDecode(figcaptionNode.InnerText.Trim());

                    if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(src))
                    {
                        results.Add((name, src));
                    }
                }
            }

            return results;
        }
    }
}
