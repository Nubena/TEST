using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les matchs.
/// </summary>
[ApiController]
[Route("matches")]
public class MatchController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="MatchController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public MatchController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    ///     Récupère les matchs.
    /// </summary>
    /// <returns>Retourne la liste des matchs.</returns>
    [HttpGet]
    //[Authorize]
    public ActionResult<FullMatchDto[]> Get([FromQuery] int userId)
        => Ok(_context.Matchs.Include(x => x.Deck).ThenInclude(x => x.Hero).ThenInclude(x => x.Faction).Where(x => x.Deck.UserId == userId).Select(x => new FullMatchDto()
        {
            Id = x.Id,
            Date = x.Date,
            IsVictory = x.IsVictory,
            Notes = x.Notes,
            Deck = new DeckDto
            {
                Id = x.Deck.Id,
                Name = x.Deck.Name,
                Description = x.Deck.Description,
                Hero = new HeroDto
                {
                    Id = x.Deck.Hero.Id,
                    Name = x.Deck.Hero.Name,
                    GameId = x.Deck.Hero.GameId,
                    ImageLink = x.Deck.Hero.ImageLink,
                    Faction = x.Deck.Hero.Faction == null ? null : new FactionDto
                    {
                        Id = x.Deck.Hero.Faction.Id,
                        GameId = x.Deck.Hero.Faction.GameId,
                        ImageLink = x.Deck.Hero.Faction.ImageLink,
                        Name = x.Deck.Hero.Faction.Name
                    }
                }
            }
        }).ToList());

    /// <summary>
    ///     Créer un match.
    /// </summary>
    /// <param name="match">Les informations du match à créer.</param>
    /// <returns>Retourne la match créée.</returns>
    [HttpPost]
    //[Authorize]
    public ActionResult<MatchDto> Create([FromBody] MatchPost match)
    {
        var existingDeck = _context.Decks.Find(match.DeckId);

        if (existingDeck is null)
        {
            return BadRequest("Le deck du match n'existe pas.");
        }

        var createdDeck = _context.Matchs.Add(new Match
        {
            DeckId = match.DeckId,
            Date = match.Date,
            IsVictory = match.IsVictory,
            Notes = match.Notes
        });
        _context.SaveChanges();

        return new MatchDto
        {
            Id = createdDeck.Entity.Id,
            DeckId = match.DeckId,
            Date = match.Date,
            IsVictory = match.IsVictory,
            Notes = match.Notes
        };
    }

    /// <summary>
    ///     Modifie un match existant.
    /// </summary>
    /// <param name="id">L'identifiant du match à modifier.</param>
    /// <param name="match">Le match à modifier.</param>
    /// <returns>Retourne le match modifié.</returns>
    [HttpPut("{id:int}")]
    //[Authorize]
    public ActionResult<MatchDto> Update([FromRoute] int id, [FromBody] MatchPost match)
    {
        var existingMatch = _context.Matchs.Find(id);
        if (existingMatch is null)
        {
            return NotFound("Le match spécifié n'existe pas.");
        }

        var existingDeck = _context.Decks.Find(match.DeckId);
        if (existingDeck is null)
        {
            return BadRequest("Le deck du match n'existe pas.");
        }

        existingMatch.DeckId = match.DeckId;
        existingMatch.Date = match.Date;
        existingMatch.IsVictory = match.IsVictory;
        existingMatch.Notes = match.Notes;
        _context.SaveChanges();

        return new MatchDto
        {
            Id = existingMatch.Id,
            DeckId = existingMatch.DeckId,
            Date = existingMatch.Date,
            IsVictory = existingMatch.IsVictory,
            Notes = existingMatch.Notes
        };
    }

    /// <summary>
    ///     Supprime un match.
    /// </summary>
    /// <param name="id">L'identifiant du match à supprimer.</param>
    /// <returns>Retourne une réponse vide.</returns>
    [HttpDelete("{id:int}")]
    //[Authorize]
    public ActionResult Delete([FromRoute] int id)
    {
        var match = _context.Matchs.Find(id);
        if (match is null)
        {
            return NotFound("Le match spécifié n'existe pas.");
        }
        _context.Matchs.Remove(match);
        _context.SaveChanges();

        return NoContent();
    }
}
