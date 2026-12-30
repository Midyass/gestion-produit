using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Data
{
    public class ProduitRepositoryMemoire
    {
        private readonly List<Produit> _produits = new();

        public void Ajouter(Produit produit) {
            produit.Id = _produits.Count + 1;

            _produits.Add(produit);


        }

        public List<Produit> GetAll()
        {
            return _produits.ToList();
        }
    }
}
