using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les jeux.
/// </summary>
[ApiController]
[Route("games")]
public class GameController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="GameController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    public GameController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    ///     Récupère les jeux.
    /// </summary>
    /// <returns>Retourne la liste des jeux.</returns>
    [HttpGet]
    public ActionResult<GameDto> Get()
        => Ok(_context.Games.Select(x => new GameDto()
            {
                Id = x.Id,
                Name = x.Name,
                HasHeroes = x.HasHeroes,
                HasFactions = x.HasFactions
            }));


    /// <summary>
    ///     Créer un jeu.
    /// </summary>
    /// <param name="game">Les informations du jeu à créer.</param>
    /// <returns>Le jeu créé.</returns>
    [HttpPost]
    //[Authorize]
    public ActionResult<GameDto> Create([FromBody] GamePost game)
    {
        if (_context.Games.Any(x => x.Name == game.Name))
        {
            return BadRequest();
        }
        else
        {
            var createdGame = _context.Games.Add(new Game
            {
                Name = game.Name,
                HasHeroes = game.HasHeroes,
                HasFactions = game.HasFactions
            });
            _context.SaveChanges();

            return new GameDto
            {
                Id = createdGame.Entity.Id,
                Name = game.Name,
                HasHeroes = game.HasHeroes,
                HasFactions = game.HasFactions
            };
        }
    }
}
