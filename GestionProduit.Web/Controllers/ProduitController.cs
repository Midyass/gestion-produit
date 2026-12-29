using GestionProduit.Business;
using GestionProduit.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestionProduit.Web.Controllers
{
    public class ProduitController : Controller
    {
        public readonly ProduitService _service;

        public ProduitController(ProduitService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(Produit produit)
        {
            _service.Ajouter(produit);
            return RedirectToAction("Index");
        }

    }
}
