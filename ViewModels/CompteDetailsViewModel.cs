using Models;
namespace gestionCompte.ViewModels{
public class CompteDetailsViewModel
{
    public Compte Compte { get; set; }
    public List<Transaction> Transactions { get; set; }
    public decimal TotalDepots { get; set; }
    public decimal TotalRetraits { get; set; }
    public int NombreTransactions { get; set; }
    public DateTime DerniereTransaction { get; set; }
    
    // Pour la pagination
    public int PageActuelle { get; set; }
    public int TotalPages { get; set; }
    public string FiltreType { get; set; }
}
}