using examencsharp.Models;
public interface IEtudiantService
{
    Etudiant GetEtudiantByMatricule(string matricule);
    void CreerEtudiant(string matricule, string nom, string prenom);
    void UpdateEtudiant(Etudiant etudiant);
}