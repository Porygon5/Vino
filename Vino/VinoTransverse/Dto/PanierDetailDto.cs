using System;

namespace VinoTransverse.Dto
{
    public class PanierDetailDto
    {
        public int Id { get; set; }
        public int UtilisateurId { get; set; }
        public int ArticleId { get; set; }
        public int Quantite { get; set; }
        public ArticleDto? Article { get; set; }
    }
}
