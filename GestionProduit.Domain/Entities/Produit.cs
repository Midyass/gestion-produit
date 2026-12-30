using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Domain.Entities
{
    public class Produit
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public decimal Prix { get; set; } 
    }
}
