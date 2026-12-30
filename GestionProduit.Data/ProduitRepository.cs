using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Data
{
    public class ProduitRepository : IProduitRepository
    {
        public readonly ApplicationDbContext _context;

        public ProduitRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public IEnumerable<Produit> GetAll()
        {
            return _context.Produits;
        }

        public void Ajouter(Produit produit)
        {
            _context.Produits.Add(produit);
            _context.SaveChanges();
        }
    }
}
