using Data;
using Models;
namespace Services{
public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly Random _random = new Random();

    public DataSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    public void SeedData()
    {
        // Vérifier si des données existent déjà
        if (_context.Comptes.Any())
        {
            return;
        }

        var titulaires = new[] { "Amadou Diallo", "Fatou Sall", "Moussa Kane", "Aissatou Ba", "Ousmane Ndiaye" };
        var types = new[] { "Epargne", "Courant", "Business" };
        var statuts = new[] { "Bloqué (90j)", "Actif", "Actif" };
        var descriptionsDepot = new[] { "Dépôt mensuel", "Virement salaire", "Dépôt initial", "Virement reçu" };
        var descriptionsRetrait = new[] { "Retrait guichet", "Paiement loyer", "Achat marchandise", "Retrait ATM" };

        // Créer 5 comptes
        for (int i = 0; i < 5; i++)
        {
            var dateCreation = DateTime.Now.AddMonths(-6).AddDays(_random.Next(0, 180));
            var compte = new Compte
            {
                NumeroCompte = $"C{(i + 1).ToString().PadLeft(7, '0')}",
                Titulaire = titulaires[i],
                Type = types[_random.Next(types.Length)],
                DateCreation = dateCreation,
                Statut = statuts[_random.Next(statuts.Length)],
                DateDeblocage = dateCreation.AddDays(90),
                SoldeActuel = 0,
                Transactions = new List<Transaction>()
            };

            decimal solde = 500000;

            // Créer 15 transactions pour chaque compte
            for (int j = 0; j < 15; j++)
            {
                bool isDepot = _random.NextDouble() > 0.4;
                decimal montant = _random.Next(50000, 800000);
                var dateTransaction = dateCreation.AddDays(_random.Next(1, 150));

                if (isDepot)
                {
                    solde += montant;
                }
                else
                {
                    montant = -montant;
                    solde += montant;
                }

                var transaction = new Transaction
                {
                    TransactionId = $"T{(i * 15 + j + 100).ToString().PadLeft(5, '0')}",
                    Date = dateTransaction,
                    Type = isDepot ? "Dépôt" : "Retrait",
                    Montant = montant,
                    SoldeApres = solde,
                    Description = isDepot 
                        ? descriptionsDepot[_random.Next(descriptionsDepot.Length)]
                        : descriptionsRetrait[_random.Next(descriptionsRetrait.Length)]
                };

                compte.Transactions.Add(transaction);
            }

            compte.SoldeActuel = solde;
            _context.Comptes.Add(compte);
        }

        _context.SaveChanges();
    }
}
}