using System.ComponentModel.DataAnnotations.Schema;

namespace ApprovisionnementApp.Web.Models
{
    public class ApprovisionnementItem
    {
        public int Id { get; set; }
        public int ApprovisionnementId { get; set; }
        public Approvisionnement Approvisionnement { get; set; }

        public int ArticleId { get; set; }
        public Article Article { get; set; }

        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }

        [NotMapped]
        public decimal Montant => Quantite * PrixUnitaire;
    }
}
