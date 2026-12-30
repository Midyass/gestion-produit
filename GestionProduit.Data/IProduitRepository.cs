using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Data
{
    public interface IProduitRepository
    {

        public void Ajouter(Produit produit);
        public IEnumerable<Produit> GetAll();

    }
}
