namespace VinoModel.Entities
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty;

        public int CategorieUtilisateurId { get; set; }
        public CategorieUtilisateur? CategorieUtilisateur { get; set; }
    }
}
