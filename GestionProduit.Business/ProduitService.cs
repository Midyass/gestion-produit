using GestionProduit.Application.Ports.In;
using GestionProduit.Application.Ports.Out;
using GestionProduit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Business
{
    public class ProduitService : IProduitService
    {
         public readonly IProduitRepository _repository;
            
        public ProduitService(IProduitRepository  repository)
        {
            _repository = repository;
        }

        public IEnumerable<Produit> GetAllProduits()
        {
            return _repository.GetAll();
        }
        public void AjouterProduit(Produit produit)
        {
            if (produit.Prix < 0) throw new ArgumentException("Le prix du produit ne peut pas être négatif.");
           

            _repository.Ajouter(produit);
        }
    }
}
