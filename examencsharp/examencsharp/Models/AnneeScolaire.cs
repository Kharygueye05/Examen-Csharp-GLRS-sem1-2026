namespace examencsharp.Models;
public enum Statut
{
    EnCours, Cloturee
}
public class AnneeScolaire{
        public int Id { get; set; }
        public string Code { get; set; }
        public string Libelle { get; set; }
        public Statut Statut { get; set; }
}

