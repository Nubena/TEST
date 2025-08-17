using Finwe.Data;
using Finwe.Dtos;
using Finwe.Dtos.Post;
using Finwe.Models;
using Finwe.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finwe.Controllers;

/// <summary>
///     Représente un contrôleur pour gérer les utilisateurs.
/// </summary>
[ApiController]
[Route("users")]
public class UserController : ControllerBase
{
    private readonly AuthenticationService _authenticationService;
    private readonly AppDbContext _context;

    /// <summary>
    ///     Initialise une nouvelle instance de la classe <see cref="UserController"/>.
    /// </summary>
    /// <param name="context">Le contexte de Bdd.</param>
    /// <param name="authenticationService">Le service d'authentification.</param>
    public UserController(AppDbContext context, AuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
        _context = context;
    }

    /// <summary>
    ///     Récupère l'utilisateur.
    /// </summary>
    /// <returns>Retourne l'utilisateur connecté avec les informations de connexion.</returns>
    [HttpGet]
    //[Authorize]
    public ActionResult<UserDto> Get()
    {
        var username = User.Identity?.Name;
        if (username is null)
        {
            return Unauthorized();
        }

        var user = _context.Users.SingleOrDefault(u => u.Username == username);
        if (user == null)
        {
            return NotFound();
        }

        return Ok(new UserDto
        {
            Id = user.Id,
            Username = user.Username
        });
    }

    /// <summary>
    ///     Créer un utilisateur.
    /// </summary>
    /// <param name="user">Les informations de l'utilisateur à créer.</param>
    /// <returns>Retourne l'utilisateur créé.</returns>
    [HttpPost("register")]
    public ActionResult<UserDto> Register([FromBody] UserPost user)
    {
        var existingUser = _context.Users.SingleOrDefault(x => x.Username == user.Username);
        if (existingUser is not null)
        {
            return BadRequest("Le nom d'utilisateur est déjà utilisé");
        }
        else
        {
            _authenticationService.CreatePasswordHash(user.Password, out var hash, out var salt);

            var newUser = _context.Users.Add(new User
            {
                Username = user.Username,
                PasswordHash = hash,
                PasswordSalt = salt
            });
            _context.SaveChanges();

            return new UserDto
            {
                Id = newUser.Entity.Id,
                Username = user.Username
            };
        }
    }

    /// <summary>
    ///     Connecte un utilisateur.
    /// </summary>
    /// <param name="user">Les informations de l'utilisateur à connecter.</param>
    /// <returns>Retourne l'utilisateur connecté avec les informations de connexion.</returns>
    [HttpPost("connect")]
    public ActionResult<AuthenticatedUserDto> Connect([FromBody] UserPost user)
    {
        var existingUser = _context.Users.SingleOrDefault(x => x.Username == user.Username);
        if (existingUser is null || !_authenticationService.VerifyPasswordHash(user.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
        {
            return NotFound();
        }
        else
        {
            return new AuthenticatedUserDto
            {
                Token = _authenticationService.GenerateToken(existingUser.Id, existingUser.Username),
                User = new UserDto
                {
                    Id = existingUser.Id,
                    Username = user.Username
                }
            };
        }
    }
}
