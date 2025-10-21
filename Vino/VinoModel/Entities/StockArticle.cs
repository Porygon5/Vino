using System.ComponentModel.DataAnnotations.Schema;

namespace VinoModel.Entities
{
    public class StockArticle
    {
        public int Id { get; set; }
        public int QuantiteActuelle { get; set; }
        public int QuantiteReservee { get; set; }
        public int QuantiteCommandee { get; set; }
        public int QuantiteMinimum { get; set; }
        public bool ReapprovisationAuto { get; set; }
        public DateTime DateDernierInventaire { get; set; }

        [ForeignKey(nameof(Article))]
        public int ArticleId { get; set; }
        public Article? Article { get; set; }
    }
}
