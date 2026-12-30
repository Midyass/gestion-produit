using GestionProduit.Application.Ports.Out;
using GestionProduit.Domain.Entities;
using GestionProduit.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Infrastructure.Repositories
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
