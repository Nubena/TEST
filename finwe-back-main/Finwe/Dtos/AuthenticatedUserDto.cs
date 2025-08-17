namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un utilisateur authentifié.
    /// </summary>
    public class AuthenticatedUserDto
    {
        /// <summary>
        ///     Obtient ou définit l'utilisateur.
        /// </summary>
        public UserDto User { get; set; } = null!;

        /// <summary>
        ///     Obtient ou définit le jeton d'authentification de l'utilisateur.
        /// </summary>
        public string Token { get; set; } = null!;
    }
}
