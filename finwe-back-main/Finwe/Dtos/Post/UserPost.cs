using System.ComponentModel.DataAnnotations;

namespace Finwe.Dtos.Post
{
    /// <summary>
    ///     Représente un utilisateur à créer.
    /// </summary>
    public class UserPost
    {
        /// <summary>
        ///     Obtient ou définit le nom de l'utilisateur.
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Username { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le mot de passe de l'utilisateur.
        /// </summary>
        [Required]
        [MaxLength(30)]
        public string Password { get; set; } = null!;
    }
}
