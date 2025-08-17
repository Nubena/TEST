using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Dtos.Put;
using Finwe.Enums;
using Finwe.Filters;
using Finwe.Models;
using Finwe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les jeux.
/// </summary>
[ApiController]
[Route("heroes")]
public class HeroController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="HeroController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public HeroController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    ///     Récupère les héros.
    /// </summary>
    /// <returns>Retourne la liste des héros.</returns>
    [HttpGet]
    //[Authorize]
    public ActionResult<HeroDto> Get([FromQuery] HeroFilter filter)
    {
        var query = _context.Heroes.Include(x => x.Faction).AsQueryable();

        if (filter is not null)
        {
            if (filter.GameId.HasValue)
            {
                query = query.Where(x => x.GameId == filter.GameId.Value);
            }

            if (filter.FactionId.HasValue)
            {
                query = query.Where(x => x.FactionId == filter.FactionId.Value);
            }
        }

        return Ok(query.OrderBy(x => x.Name).Select(x => new HeroDto()
        {
            Id = x.Id,
            Name = x.Name,
            ImageLink = x.ImageLink,
            GameId = x.GameId,
            Faction = x.Faction == null ? null : new FactionDto()
            {
                Id = x.Faction.Id,
                Name = x.Faction.Name,
                ImageLink = x.Faction.ImageLink,
                GameId = x.GameId
            }
        }).ToList());
    }

    /// <summary>
    ///     Importe les héros des jeux demandés.
    /// </summary>
    /// <param name="gameIds">Les jeux pour lesquels importer les héros.</param>
    /// <param name="forceImagesToUpdate">Une valeur indiquant si l'on souhaite récupérer les images.</param>
    /// <returns>Retourne le nombre de nouveaux héros créés.</returns>
    [HttpPost("import")]
    //[Authorize]
    public ActionResult<ICollection<ImportReport>> Import([FromQuery] ICollection<int>? gameIds, [FromQuery] bool forceImagesToUpdate)
    {
        var importReports = new List<ImportReport>();
        var query = _context.ScrapingParameters.Where(x => x.Type == ETypeScraping.Hero).AsQueryable();
        var nbUpdatedHeroes = 0;

        if (gameIds is not null && gameIds.Count > 0)
        {
            query = query.Where(x => gameIds.Contains(x.GameId));
        }

        var scrapingParameters = query.ToList();

        foreach (var scrapingParameter in scrapingParameters)
        {
            var scrapedHeroes = ScrapingService.Scrape(scrapingParameter);
            var existingHeroes = _context.Heroes
                .Where(x => x.GameId == scrapingParameter.GameId).ToList();

            // Ajout des nouveaux héros
            var newHeroes = scrapedHeroes.Where(scrapedHero =>
            {
                return !existingHeroes.Any(existingHeroe =>
                    existingHeroe.Name == scrapedHero.Name &&
                    existingHeroe.GameId == scrapingParameter.GameId);
            }).ToList();

            foreach (var (Name, ImageUrl) in newHeroes)
            {
                _context.Heroes.Add(new Hero
                {
                    Name = Name,
                    ImageLink = ImageUrl,
                    GameId = scrapingParameter.GameId
                });
            }

            if (forceImagesToUpdate)
            {
                // Mise à jour des héros existants
                var existingHeroesToUpdate = scrapedHeroes.Where(scrapedHero =>
                {
                    return existingHeroes.Any(existingHeroe =>
                        existingHeroe.Name == scrapedHero.Name &&
                        existingHeroe.GameId == scrapingParameter.GameId &&
                        existingHeroe.ImageLink != scrapedHero.ImageUrl);
                }).ToList();

                foreach (var (Name, ImageUrl) in existingHeroesToUpdate)
                {
                    var heroToUpdate = _context.Heroes.Single(x => x.Name == Name && x.GameId == scrapingParameter.GameId);
                    heroToUpdate.ImageLink = ImageUrl;
                    nbUpdatedHeroes++;
                    _context.Heroes.Update(heroToUpdate);
                }
            }
            
            _context.SaveChanges();

            importReports.Add(new ImportReport
            {
                GameId = scrapingParameter.GameId,
                NbCreated = newHeroes.Count,
                NbUpdated = nbUpdatedHeroes
            });
        }

        return Ok(importReports);
    }

    /// <summary>
    ///     Créer un héro.
    /// </summary>
    /// <param name="hero">Les informations du héro à créer.</param>
    [HttpPost]
    //[Authorize]
    public ActionResult<HeroDto> Create([FromBody] HeroPost hero)
    {
        if (_context.Heroes.Any(x => x.Name == hero.Name && x.GameId == hero.GameId))
        {
            return BadRequest("Un héro existe déjà pour ce jeu avec ce nom");
        }

        var game = _context.Games.SingleOrDefault(x => x.Id == hero.GameId);
        if (game is null)
        {
            return BadRequest("Le jeu spécifié n'existe pas.");
        }
        
        var createdHero = _context.Heroes.Add(new Hero
        {
            Name = hero.Name,
            GameId = hero.GameId,
            FactionId = hero.FactionId,
            ImageLink = hero.ImageLink
        });
        _context.SaveChanges();

        return Ok();
    }

    /// <summary>
    ///     Modifie un héro existant.
    /// </summary>
    /// <param name="id">L'identifiant du héro à modifier.</param>
    /// <param name="hero">Le héro à modifier.</param>
    /// <returns>Retourne le héro modifiée.</returns>
    [HttpPut("{id:int}")]
    //[Authorize]
    public ActionResult<HeroDto> Update([FromRoute] int id, [FromBody] HeroPut hero)
    {
        var existingHero = _context.Heroes.Find(id);
        if (existingHero is null)
        {
            return NotFound("Le héro spécifié n'existe pas.");
        }

        existingHero.ImageLink = hero.ImageLink;
        existingHero.FactionId = hero.FactionId;
        _context.SaveChanges();

        return Ok();
    }

    /// <summary>
    ///     Supprime un héro existant.
    /// </summary>
    /// <param name="id">L'identifiant du héro à supprimer.</param>
    /// <returns>Retourne une réponse vide.</returns>
    [HttpDelete("{id:int}")]
    //[Authorize]
    public ActionResult Delete([FromRoute] int id)
    {
        var existingHero = _context.Heroes.Find(id);
        if (existingHero is null)
        {
            return NotFound("Le héro spécifiée n'existe pas.");
        }

        _context.Heroes.Remove(existingHero);
        _context.SaveChanges();

        return NoContent();
    }
}
