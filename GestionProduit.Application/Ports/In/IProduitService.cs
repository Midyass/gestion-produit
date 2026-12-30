using GestionProduit.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProduit.Application.Ports.In
{
    public interface IProduitService
    {
    public IEnumerable<Produit> GetAllProduits();
    public void AjouterProduit(Produit produit);

    }
}
