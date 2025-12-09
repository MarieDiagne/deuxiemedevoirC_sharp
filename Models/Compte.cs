namespace Models
{
    

public class Compte
{
    public int Id { get; set; }
    public string NumeroCompte { get; set; }
    public string Titulaire { get; set; }
    public string Type { get; set; } // Epargne, Courant, Business
    public decimal SoldeActuel { get; set; }
    public DateTime DateCreation { get; set; }
    public string Statut { get; set; } // "Bloqué (90j)", "Actif"
    public DateTime DateDeblocage { get; set; }
    
    public virtual ICollection<Transaction> Transactions { get; set; }=new List<Transaction>();
}
}