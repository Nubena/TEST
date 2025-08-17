using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finwe.Models
{
    /// <summary>
    ///     Représente un utilisateur dans le système.
    /// </summary>
    [Table("USER")]
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique de l'utilisateur.
        /// </summary>
        [Key]
        [Column("IDT_USER")]
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom de l'utilisateur.
        /// </summary>
        [Required]
        [MaxLength(20)]
        [Column("USERNAME")]
        public string Username { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le mot de passe haché de l'utilisateur.
        /// </summary>
        [Required]
        [Column("PASSWORD_HASH")]
        public byte[] PasswordHash { get; set; } = default!;

        /// <summary>
        ///     Obtient ou définit le sel utilisé pour le hachage du mot de passe de l'utilisateur.
        /// </summary>
        [Required]
        [Column("PASSWORD_SALT")]
        public byte[] PasswordSalt { get; set; } = default!;

        /// <summary>
        ///     Obtient ou définit une valeur indiquant si l'utilisateur est administrateur.
        /// </summary>
        [Column("IS_ADMIN")]
        public bool IsAdmin { get; set; }
    }
}
