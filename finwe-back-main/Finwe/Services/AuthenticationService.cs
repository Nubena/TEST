using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Finwe.Services
{
    /// <summary>
    ///     Le service pour gérer l'authentification.
    /// </summary>
    public class AuthenticationService
    {
        private readonly IConfiguration _config;

        /// <summary>
        ///     Initialise une nouvelle instance de la classe <see cref="AuthenticationService"/>.
        /// </summary>
        /// <param name="config">La configuration.</param>
        public AuthenticationService(IConfiguration config)
            => _config = config;

        /// <summary>
        ///     Permet de générer un JSON Web Token (JWT) pour un utilisateur donné.
        /// </summary>
        /// <param name="userId">L'identifiant de l'utilisateur.</param>
        /// <param name="username">Le nom de l'utilisateur.</param>
        /// <returns>Retourne le token généré.</returns>
        public string GenerateToken(int userId, string username)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, username),
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, username)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:ExpireMinutes"]!)),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        ///     Vérifie si le mot de passe correspond au hash et au sel stockés.
        /// </summary>
        /// <param name="password">Le mot de passe.</param>
        /// <param name="storedHash">Le hash.</param>
        /// <param name="storedSalt">Le salt.</param>
        /// <returns>Retourne une valeur indiquant s'il y a correspondance.</returns>
        public bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA512(storedSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computedHash.SequenceEqual(storedHash);
        }

        /// <summary>
        ///     Crée un hash de mot de passe à partir du mot de passe fourni, et génère un sel.
        /// </summary>
        /// <param name="password">Le mot de passe.</param>
        /// <param name="passwordHash">Le hash.</param>
        /// <param name="passwordSalt">Le salt.</param>
        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }
}
