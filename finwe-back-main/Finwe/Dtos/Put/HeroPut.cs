namespace Finwe.Dtos.Put
{
    /// <summary>
    ///     Représente un DTO pour modifier un héro.
    /// </summary>
    public class HeroPut
    {
        /// <summary>
        ///     Obtient ou définit le lien vers l'image du héro.
        /// </summary>
        public string? ImageLink { get; set; }

        /// <summary>
        ///     Obtient ou définit l'identifiant de la faction du héro.
        /// </summary>
        public int? FactionId { get; set; }
    }
}
