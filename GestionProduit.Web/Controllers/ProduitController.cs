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

        public IActionResult Index()
        {
            var produits = _service.GetAll();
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
                _service.Ajouter(produit);
                return RedirectToAction("Index");

            }catch(Exception ex) {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(produit);
            }

        }

        

    }
}
