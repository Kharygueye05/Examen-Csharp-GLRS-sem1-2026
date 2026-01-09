using Microsoft.AspNetCore.Mvc;
using examencsharp.Services;

namespace GestionInscription.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly IInscriptionService _inscriptionService;
        
        public InscriptionController(IInscriptionService inscriptionService)
        {
            _inscriptionService = inscriptionService;
        }
        
        public IActionResult Index()
        {
            var classes=_inscriptionService.GetAllClasses();
            var anneeEnCours=_inscriptionService.GetAnneeEnCours();
            
            ViewBag.Classes=classes;
            ViewBag.AnneeEnCours=anneeEnCours;
            return View();
        }
        
        [HttpPost]
        public IActionResult Index(string matricule, string nom, string prenom, decimal montant, int classeId)
        {
            try
            {
                _inscriptionService.CreerInscription(matricule, nom, prenom, montant, classeId);
                
                TempData["Message"]="Inscription réussie";
                TempData["Type"]="success";
                
                return RedirectToAction("List", new { classeId = classeId });
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Erreur: " + ex.Message;
                TempData["Type"] = "error";
                return RedirectToAction("Index");
            }
        }
        
        public IActionResult List(int classeId)
        {
            var inscriptions = _inscriptionService.GetInscriptionsByClasse(classeId);
            var classes = _inscriptionService.GetAllClasses();
            var classe = classes.FirstOrDefault(c => c.Id == classeId);
            var anneeEnCours = _inscriptionService.GetAnneeEnCours();
            
            ViewBag.Inscriptions = inscriptions;
            ViewBag.Classe = classe;
            ViewBag.Classes = classes;
            ViewBag.AnneeEnCours = anneeEnCours;
            
            return View();
        }
    }
}