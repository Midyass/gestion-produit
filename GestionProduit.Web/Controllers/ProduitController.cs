using GestionProduit.Application.Ports.In;
using GestionProduit.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GestionProduit.Web.Controllers
{
    public class ProduitController : Controller
    {
        public readonly IProduitService _service;

        public ProduitController(IProduitService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var produits = _service.GetAllProduits();
            return View(produits);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Produit produit)
        {
            if(!ModelState.IsValid)
            {
                return View(produit);
            }

            try
            {
                _service.AjouterProduit(produit);
                return RedirectToAction("Index");

            }catch(Exception ex) {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(produit);
            }

        }

        

    }
}
