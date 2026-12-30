using GestionProduit.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Business
{
    public class ProduitService
    {
         public readonly IProduitRepository _repository;
            
        public ProduitService(IProduitRepository  repository)
        {
            _repository = repository;
        }

        public IEnumerable<Produit> GetAll()
        {
            return _repository.GetAll();
        }
        public void Ajouter(Produit produit)
        {
            if (produit.Prix < 0) throw new ArgumentException("Le prix du produit ne peut pas être négatif.");
           

            _repository.Ajouter(produit);
        }
    }
}
