namespace Finwe.Dtos
{
    /// <summary>
    ///     Représente un rapport d'importation.
    /// </summary>
    public class ImportReport
    {
        /// <summary>
        ///     Obtient ou définit l'identifiant du jeu concerné par l'import.
        /// </summary>
        public int GameId { get; set; }

        /// <summary>
        ///     Obtient ou définit le nombre de données créées lors de l'import.
        /// </summary>
        public int NbCreated { get; set; }

        /// <summary>
        ///     Obtient ou définit le nombre de données modifiées lors de l'import.
        /// </summary>
        public int NbUpdated { get; set; }
    }
}
