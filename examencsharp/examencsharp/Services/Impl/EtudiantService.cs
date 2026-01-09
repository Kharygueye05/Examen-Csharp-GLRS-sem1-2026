using examencsharp.Data;
using examencsharp.Models;
namespace examencsharp.Services.Impl;

public class EtudiantService : IEtudiantService
{
    private readonly AppDbContext _context;
    
    public EtudiantService(AppDbContext context)
    {
        _context = context;
    }
    
    public Etudiant GetEtudiantByMatricule(string matricule)
    {
        return _context.Etudiants.FirstOrDefault(e => e.Matricule == matricule);
    }
    
    public void CreerEtudiant(string matricule, string nom, string prenom)
    {
        var etudiant = new Etudiant
        {
            Matricule = matricule,
            Nom = nom,
            Prenom = prenom
        };
        
        _context.Etudiants.Add(etudiant);
        _context.SaveChanges();
    }
    
    public void UpdateEtudiant(Etudiant etudiant)
    {
        _context.Etudiants.Update(etudiant);
        _context.SaveChanges();
    }
}