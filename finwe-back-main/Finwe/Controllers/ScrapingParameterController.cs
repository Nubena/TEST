using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Enums;
using Finwe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer le scraping.
/// </summary>
[ApiController]
[Route("scraping-parameters")]
public class ScrapingParameterController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="ScrapingParameterController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public ScrapingParameterController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    ///     Récupère les paramétrages de scraping.
    /// </summary>
    /// <returns>Retourne la liste des paramétrages de scraping.</returns>
    [HttpGet("scraping-parameters")]
    //[Authorize]
    public ActionResult<ScrapingParameterDto> GetScrapingParameters([FromQuery] ETypeScraping typeScraping)
        => Ok(_context.ScrapingParameters.Where(x => x.Type == typeScraping)
            .Select(x => new ScrapingParameterDto()
            {
                Id = x.Id,
                ImageUrlNode = x.ImageUrlNode,
                NameNode = x.NameNode,
                ScrapingUrl = x.ScrapingUrl,
                GameId = x.GameId
            }));

    /// <summary>
    ///     Créer un paramètre de scraping.
    /// </summary>
    /// <param name="scrapingParameter">Les informations du paramètre de scraping à créer.</param>
    /// <returns>Retourne le paramètre de scraping créé.</returns>
    [HttpPost]
    //[Authorize]
    public ActionResult<ScrapingParameterDto> CreateScrapingParameter([FromBody] ScrapingParameterPost scrapingParameter)
    {
        if (_context.ScrapingParameters.Any(x => x.Type == scrapingParameter.Type && x.GameId == scrapingParameter.GameId) ||
            !_context.Games.Any(x => x.Id == scrapingParameter.GameId))
        {
            return BadRequest();
        }
        else
        {
            var createdScrapingParameter = _context.ScrapingParameters.Add(
                new ScrapingParameter
                {
                    GameId = scrapingParameter.GameId,
                    ScrapingUrl = scrapingParameter.ScrapingUrl,
                    NameNode = scrapingParameter.NameNode,
                    ImageUrlNode = scrapingParameter.ImageUrlNode,
                    Type = scrapingParameter.Type
                });
            _context.SaveChanges();

            return new ScrapingParameterDto
            {
                Id = createdScrapingParameter.Entity.Id,
                ScrapingUrl = scrapingParameter.ScrapingUrl,
                NameNode = scrapingParameter.NameNode,
                ImageUrlNode = scrapingParameter.ImageUrlNode,
                Type = scrapingParameter.Type,
                GameId = scrapingParameter.GameId
            };
        }
    }
}
