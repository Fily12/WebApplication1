using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ApprovisionnementApp.Web.Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public int FournisseurId { get; set; }
        public Fournisseur Fournisseur { get; set; }

        public string Reference { get; set; }
        public string Observations { get; set; }

        public List<ApprovisionnementItem> Items { get; set; } = new();
    }
}
