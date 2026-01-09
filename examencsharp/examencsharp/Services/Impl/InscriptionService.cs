
using examencsharp.Data;
using examencsharp.Models;
using Microsoft.EntityFrameworkCore;
namespace examencsharp.Services.Impl
{
    public class InscriptionService : IInscriptionService
    {
        private readonly AppDbContext _context;
        
        public InscriptionService(AppDbContext context)
        {
            _context = context;
        }
        
        public void CreerInscription(string matricule, string nom, string prenom, decimal montant, int classeId)
        {
   
            var etudiantService=new EtudiantService(_context);
            var etudiant=etudiantService.GetEtudiantByMatricule(matricule);
            
            if (etudiant==null)
            {
                etudiantService.CreerEtudiant(matricule, nom, prenom);
                etudiant = etudiantService.GetEtudiantByMatricule(matricule);
            }
            else
            {
                etudiant.Nom=nom;
                etudiant.Prenom=prenom;
                etudiantService.UpdateEtudiant(etudiant);
            }
            
            var anneeEnCours=GetAnneeEnCours();
            
            var inscription = new Inscription
            {
                Date = DateTime.Now,
                Montant = montant,
                EtudiantId = etudiant.Id,
                AnneeScolaireId = anneeEnCours.Id,
                ClasseId = classeId
            };
            
            _context.Inscriptions.Add(inscription);
            _context.SaveChanges();
        }
        
        public List<Inscription> GetInscriptionsByClasse(int classeId)
        {
            var anneeEnCours = GetAnneeEnCours();
            
            return _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Where(i => i.ClasseId == classeId && i.AnneeScolaireId == anneeEnCours.Id)
                .OrderByDescending(i => i.Date)
                .ToList();
        }
        
        public List<Classe> GetAllClasses()
        {
            return _context.Classes.ToList();
        }
        
        public AnneeScolaire GetAnneeEnCours()
        {
            return _context.AnneeScolaires.FirstOrDefault(a => a.Statut == Statut.EnCours);
        }

        List<Inscription> IInscriptionService.GetInscriptionsByClasse(int classeId)
        {
            throw new NotImplementedException();
        }

        List<Classe> IInscriptionService.GetAllClasses()
        {
            throw new NotImplementedException();
        }

        AnneeScolaire IInscriptionService.GetAnneeEnCours()
        {
            throw new NotImplementedException();
        }
    }
}
