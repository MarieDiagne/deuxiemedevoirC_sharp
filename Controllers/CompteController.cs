using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Data;
using gestionCompte.ViewModels;
using Services;

public class CompteController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int ITEMS_PAR_PAGE = 5;

    public CompteController(ApplicationDbContext context)
    {
        _context = context;
        
        // Générer les données au démarrage
        var seeder = new DataSeeder(_context);
        seeder.SeedData();
    }

    // GET: Compte/Details
    public IActionResult Details()
    {
        return View();
    }

    // POST: Compte/RechercherCompte
    [HttpPost]
    public IActionResult RechercherCompte(string numeroCompte)
    {
        if (string.IsNullOrEmpty(numeroCompte))
        {
            TempData["Error"] = "Veuillez saisir un numéro de compte";
            return RedirectToAction("Details");
        }

        var compte = _context.Comptes
            .Include(c => c.Transactions)
            .FirstOrDefault(c => c.NumeroCompte == numeroCompte);

        if (compte == null)
        {
            TempData["Error"] = "Compte introuvable";
            return RedirectToAction("Details");
        }

        return RedirectToAction("AfficherDetails", new { numeroCompte });
    }

    // GET: Compte/AfficherDetails
    public IActionResult AfficherDetails(string numeroCompte, int page = 1, string filtre = "")
    {
        var compte = _context.Comptes
            .Include(c => c.Transactions)
            .FirstOrDefault(c => c.NumeroCompte == numeroCompte);

        if (compte == null)
        {
            return RedirectToAction("Details");
        }

        var transactions = compte.Transactions.AsQueryable();

        // Appliquer le filtre
        if (!string.IsNullOrEmpty(filtre))
        {
            transactions = transactions.Where(t => t.Type == filtre);
        }

        // Ordonner par date décroissante
        var transactionsOrdered = transactions.OrderByDescending(t => t.Date).ToList();

        // Calculer les statistiques
        var totalDepots = compte.Transactions
            .Where(t => t.Type == "Dépôt")
            .Sum(t => t.Montant);

        var totalRetraits = Math.Abs(compte.Transactions
            .Where(t => t.Type == "Retrait")
            .Sum(t => t.Montant));

        var derniereTransaction = compte.Transactions
            .OrderByDescending(t => t.Date)
            .FirstOrDefault()?.Date ?? DateTime.Now;

        // Pagination
        var totalItems = transactionsOrdered.Count;
        var totalPages = (int)Math.Ceiling(totalItems / (double)ITEMS_PAR_PAGE);
        var transactionsPaginees = transactionsOrdered
            .Skip((page - 1) * ITEMS_PAR_PAGE)
            .Take(ITEMS_PAR_PAGE)
            .ToList();

        var viewModel = new CompteDetailsViewModel
        {
            Compte = compte,
            Transactions = transactionsPaginees,
            TotalDepots = totalDepots,
            TotalRetraits = totalRetraits,
            NombreTransactions = compte.Transactions.Count,
            DerniereTransaction = derniereTransaction,
            PageActuelle = page,
            TotalPages = totalPages,
            FiltreType = filtre
        };

        return View(viewModel);
    }
}