using GestionProduit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Application.Ports.Out
{
    public interface IProduitRepository
    {

        public void Ajouter(Produit produit);
        public IEnumerable<Produit> GetAll();

    }
}
