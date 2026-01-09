namespace examencsharp.Models;
public class Inscription
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Montant { get; set; }
    
    public int EtudiantId { get; set; }
    public int AnneeScolaireId { get; set; }
    public int ClasseId { get; set; }

    public Etudiant Etudiant { get; set; }
    public AnneeScolaire AnneeScolaire { get; set; }
    public Classe Classe { get; set; }
}