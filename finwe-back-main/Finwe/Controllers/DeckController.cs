using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Dtos.Put;
using Finwe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les decks.
/// </summary>
[ApiController]
[Route("decks")]
public class DeckController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="DeckController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public DeckController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    ///     Récupère les decks d'un utilisateur.
    /// </summary>
    /// <param name="gameId">L'identifiant du jeu.</param>
    /// <param name="userId">L'identifiant de l'utilisateur.</param>
    /// <param name="heroIds">Les identifiants des héros (optionnel).</param>
    /// <returns>Retourne la liste des decks.</returns>
    [HttpGet]
    //[Authorize]
    public ActionResult<FullDeckDto[]> Get([FromQuery][Required] int userId, [FromQuery][Required] int gameId, [FromQuery] int[]? heroIds)
    {
        var totalMatches = heroIds.IsNullOrEmpty() ? 
            _context.Matchs.Count(m => m.Deck.UserId == userId && m.Deck.Hero.GameId == gameId) :
            _context.Matchs.Count(m => m.Deck.UserId == userId && m.Deck.Hero.GameId == gameId && heroIds!.Contains(m.Deck.Hero.Id));

        var request = _context.Decks
            .Where(d => d.UserId == userId && d.Hero.GameId == gameId);

        if (!heroIds.IsNullOrEmpty())
        {
            request = request.Where(x => heroIds!.Contains(x.Hero.Id));
        }

        var result = request
            .Select(deck => new
            {
                Deck = deck,
                deck.Hero,
                deck.Hero.Faction,
                MatchCount = deck.Matches.Count,
                VictoryCount = deck.Matches.Count(m => m.IsVictory),
                LastPlayedDate = deck.Matches.Max(m => (DateTime)m.Date)
            })
            .Select(x => new FullDeckDto
            {
                Id = x.Deck.Id,
                Name = x.Deck.Name,
                Description = x.Deck.Description,
                LastPlayedDate = x.LastPlayedDate,
                PlayedCount = x.MatchCount,
                PercentagePlayed = totalMatches == 0
                    ? 0
                    : Math.Round((decimal)x.MatchCount / totalMatches * 100, 2),
                Winrate = x.MatchCount == 0
                    ? 0
                    : Math.Round((decimal)x.VictoryCount / x.MatchCount * 5, 2),
                Hero = new HeroDto
                {
                    Id = x.Hero.Id,
                    Name = x.Hero.Name,
                    GameId = x.Hero.GameId,
                    ImageLink = x.Hero.ImageLink,
                    Faction = x.Faction == null ? null : new FactionDto
                    {
                        Id = x.Faction.Id,
                        ImageLink = x.Faction.ImageLink,
                        Name = x.Faction.Name,
                        GameId = x.Faction.GameId
                    }
                }
            })
            .ToArray();

        return Ok(result);
    }

    /// <summary>
    ///     Créer un deck.
    /// </summary>
    /// <param name="deck">Les informations du deck à créer.</param>
    /// <returns>Retourne la deck créée.</returns>
    [HttpPost]
    //[Authorize]
    public ActionResult<DeckDto> Create([FromBody] DeckPost deck)
    {
        var existingDeck = _context.Decks
            .Include(x => x.Hero)
            .ThenInclude(x => x.Faction)
            .SingleOrDefault(x => x.Name == deck.Name && x.UserId == deck.UserId);

        if (existingDeck is not null)
        {
            return BadRequest("Un deck existe déjà avec ce nom.");
        }

        var existingHero = _context.Heroes.Find(deck.HeroId);

        if (existingHero is null)
        {
            return BadRequest("Le héro spécifié n'existe pas.");
        }

        var createdDeck = _context.Decks.Add(new Deck
        {
            Name = deck.Name,
            UserId = deck.UserId,
            HeroId = deck.HeroId,
            Description = deck.Description
        });
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    ///     Créer un deck.
    /// </summary>
    /// <param name="deckId">L'identifiant du deck à modifier.</param>
    /// <param name="deck">Les informations du deck à modifier.</param>
    /// <returns>Retourne la deck modifié.</returns>
    [HttpPut("{id:int}")]
    //[Authorize]
    public ActionResult<DeckDto> Update([FromRoute] int id, [FromBody] DeckPut deck)
    {
        var existingDeck = _context.Decks
            .Include(x => x.Hero)
            .ThenInclude(x => x.Faction)
            .SingleOrDefault(x => x.Id == id && x.UserId == deck.UserId);

        if (existingDeck is null)
        {
            return BadRequest("Le deck à modifier n'existe pas.");
        }
        else
        {
            if (existingDeck.Name != deck.Name && _context.Decks.SingleOrDefault(x => x.Name == deck.Name && x.UserId == deck.UserId) is not null)
            {
                return BadRequest("Un deck existe déjà avec le nom demandé");
            }
        }

        if (deck.HeroId != existingDeck.HeroId)
        {
            var existingHero = _context.Heroes.Find(deck.HeroId);

            if (existingHero is null)
            {
                return BadRequest("Le héro spécifié n'existe pas.");
            }
        }

        existingDeck.HeroId = deck.HeroId;
        existingDeck.Name = deck.Name;
        existingDeck.Description = deck.Description;

        _context.Decks.Update(existingDeck);
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    ///     Supprime un deck.
    /// </summary>
    /// <param name="id">L'identifiant du deck à supprimer.</param>
    /// <returns>Retourne une réponse vide.</returns>
    [HttpDelete("{id:int}")]
    //[Authorize]
    public ActionResult Delete([FromRoute] int id)
    {
        var deck = _context.Decks.Find(id);
        if (deck is null)
        {
            return NotFound("Le deck spécifié n'existe pas.");
        }
        _context.Decks.Remove(deck);
        _context.SaveChanges();

        return NoContent();
    }
}
