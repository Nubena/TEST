namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un DTO pour récupérer les informations d'un utilisateur.
    /// </summary>
    public class UserDto
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant unique de l'utilisateur.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///     Obtient ou définit le nom de l'utilisateur.
        /// </summary>
        public string Username { get; set; } = null!;
    }
}
