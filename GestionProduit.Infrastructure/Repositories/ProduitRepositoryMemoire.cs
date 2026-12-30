using GestionProduit.Application.Ports.Out;
using GestionProduit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Infrastructure.Repositories
{
    public class ProduitRepositoryMemoire : IProduitRepository
    {
        private readonly List<Produit> _produits = new();

        public void Ajouter(Produit produit) {
            produit.Id = _produits.Count + 1;

            _produits.Add(produit);


        }

        public IEnumerable<Produit> GetAll()
        {
            return _produits.ToList();
        }
    }
}
