using examencsharp.Models;
namespace examencsharp.Services
{
    public interface IInscriptionService
    {
        void CreerInscription(string matricule, string nom, string prenom, decimal montant, int classeId);
        List<Inscription> GetInscriptionsByClasse(int classeId);
        List<Classe> GetAllClasses();
        AnneeScolaire GetAnneeEnCours();
    }
}

