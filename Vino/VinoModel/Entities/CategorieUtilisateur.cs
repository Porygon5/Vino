namespace VinoModel.Entities
{
    public class CategorieUtilisateur
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;
        public List<Utilisateur>? Utilisateurs { get; set; }   
    }

}

