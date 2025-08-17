using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Dtos.Put;
using Finwe.Enums;
using Finwe.Models;
using Finwe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les factions.
/// </summary>
[ApiController]
[Route("factions")]
public class FactionController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="FactionController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public FactionController(AppDbContext context)
        => _context = context;

    /// <summary>
    ///     Récupère les factions.
    /// </summary>
    /// <returns>Retourne la liste des factions.</returns>
    [HttpGet]
    public ActionResult<FactionDto> Get([FromQuery][Required] int gameId)
        => Ok(_context.Factions.Where(x => x.GameId == gameId).OrderBy(x => x.Name).Select(x => new FactionDto()
            {
                Id = x.Id,
                Name = x.Name,
                ImageLink = x.ImageLink,
                GameId = x.GameId
            }).ToList());

    /// <summary>
    ///     Récupère les paramétrages de scraping des factions.
    /// </summary>
    /// <returns>Retourne la liste des paramétrages de scraping des factions.</returns>
    [HttpGet("scraping-parameters")]
    //[Authorize]
    public ActionResult<ScrapingParameterDto> GetScrapingParameters()
        => Ok(_context.ScrapingParameters.Where(x => x.Type == Enums.ETypeScraping.Faction)
            .Select(x => new ScrapingParameterDto()
            {
                Id = x.Id,
                ImageUrlNode = x.ImageUrlNode,
                NameNode = x.NameNode,
                ScrapingUrl = x.ScrapingUrl,
                GameId = x.GameId
            }).ToList());

    /// <summary>
    ///     Créer une faction manuellement.
    /// </summary>
    /// <param name="faction">Les informations de la faction à créer.</param>
    /// <returns>Retourne la faction créée.</returns>
    [HttpPost]
    //[Authorize]
    public ActionResult<FactionDto> Create([FromBody] FactionPost faction)
    {
        var existingFaction = _context.Factions.SingleOrDefault(x => x.Name == faction.Name);

        if (existingFaction is not null)
        {
            return BadRequest("Une faction portant le même nom existe déjà.");
        }

        var game = _context.Games.SingleOrDefault(x => x.Id == faction.GameId);

        if (game is null)
        {
            return BadRequest("Le jeu spécifié n'existe pas.");
        }
        else if (!game.HasFactions)
        {
            return BadRequest("Le jeu ne gère pas de factions.");
        }

        var createdFaction = _context.Factions.Add(new Faction
        {
            Name = faction.Name,
            ImageLink = faction.ImageLink,
            GameId = faction.GameId
        });
        _context.SaveChanges();

        return new FactionDto
        {
            Id = createdFaction.Entity.Id,
            Name = faction.Name,
            ImageLink = faction.ImageLink,
            GameId = faction.GameId
        };
    }

    /// <summary>
    ///     Importe les factions des jeux demandés.
    /// </summary>
    /// <param name="gameIds">Les jeux pour lesquels importer les factions.</param>
    /// <param name="forceImagesToUpdate">Une valeur indiquant si l'on souhaite récupérer les images.</param>
    /// <returns>Retourne le nombre de nouvelles factions créées.</returns>
    [HttpPost("import")]
    //[Authorize]
    public ActionResult<ICollection<ImportReport>> Import([FromQuery] ICollection<int>? gameIds, [FromQuery] bool forceImagesToUpdate)
    {
        var importReports = new List<ImportReport>();
        var query = _context.ScrapingParameters.Where(x => x.Type == ETypeScraping.Faction).AsQueryable();
        var nbUpdatedFactions = 0;

        if (gameIds is not null && gameIds.Count > 0)
        {
            query = query.Where(x => gameIds.Contains(x.GameId));
        }

        var scrapingParameters = query.ToList();

        foreach (var scrapingParameter in scrapingParameters)
        {
            var scrapedFactions = ScrapingService.Scrape(scrapingParameter);
            var existingFactions = _context.Factions
                .Where(x => x.GameId == scrapingParameter.GameId).ToList();

            var newFactions = scrapedFactions.Where(scrapedFaction =>
            {
                return !existingFactions.Any(existingFaction =>
                    existingFaction.Name == scrapedFaction.Name &&
                    existingFaction.GameId == scrapingParameter.GameId);
            }).ToList();

            foreach (var (Name, ImageUrl) in newFactions)
            {
                _context.Factions.Add(new Faction
                {
                    Name = Name,
                    ImageLink = ImageUrl,
                    GameId = scrapingParameter.GameId
                });
            }

            if (forceImagesToUpdate)
            {
                // Mise à jour des héros existants
                var existingFactionsToUpdate = scrapedFactions.Where(scrapedFaction =>
                {
                    return existingFactions.Any(existingFaction =>
                        existingFaction.Name == scrapedFaction.Name &&
                        existingFaction.GameId == scrapingParameter.GameId &&
                        existingFaction.ImageLink != scrapedFaction.ImageUrl);
                }).ToList();

                foreach (var (Name, ImageUrl) in existingFactionsToUpdate)
                {
                    var factionToUpdate = _context.Factions.Single(x => x.Name == Name && x.GameId == scrapingParameter.GameId);
                    factionToUpdate.ImageLink = ImageUrl;
                    nbUpdatedFactions++;
                    _context.Factions.Update(factionToUpdate);
                }
            }

            _context.SaveChanges();

            importReports.Add(new ImportReport
            {
                GameId = scrapingParameter.GameId,
                NbCreated = newFactions.Count
            });
        }

        return Ok(importReports);
    }

    /// <summary>
    ///     Modifie une faction existante.
    /// </summary>
    /// <param name="id">L'identifiant de la faction à modifier.</param>
    /// <param name="faction">La faction à modifier.</param>
    /// <returns>Retourne la faction modifiée.</returns>
    [HttpPut("{id:int}")]
    //[Authorize]
    public ActionResult<FactionDto> Update([FromRoute] int id, [FromBody] FactionPut faction)
    {
        var existingFaction = _context.Factions.Find(id);
        if (existingFaction is null)
        {
            return NotFound("La faction spécifiée n'existe pas.");
        }

        existingFaction.ImageLink = faction.ImageLink;
        _context.SaveChanges();

        return new FactionDto
        {
            Id = existingFaction.Id,
            Name = existingFaction.Name,
            ImageLink = existingFaction.ImageLink,
            GameId = existingFaction.GameId
        };
    }

    /// <summary>
    ///     Supprime une faction existante.
    /// </summary>
    /// <param name="id">L'identifiant de la faction à supprimer.</param>
    /// <returns>Retourne une réponse vide.</returns>
    [HttpDelete("{id:int}")]
    //[Authorize]
    public ActionResult Delete([FromRoute] int id)
    {
        var existingFaction = _context.Factions.Find(id);
        if (existingFaction is null)
        {
            return NotFound("La faction spécifiée n'existe pas.");
        }

        var heroes = _context.Heroes.Where(hero => hero.FactionId == id);
        heroes.ExecuteUpdate(x => x.SetProperty(y => y.FactionId, y => null));

        _context.Factions.Remove(existingFaction);
        _context.SaveChanges();

        return NoContent();
    }
}
