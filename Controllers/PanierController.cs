using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp1.Data;
using WebApp1.Models;


public class PanierController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PanierController(ApplicationDbContext context,
                            UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public IActionResult PanierParUser()
    {
        var currentUserId = _userManager.GetUserId(User);

        var produits = _context.Paniers
            .Include(p => p.Produit)
            .Where(p => p.UserID == currentUserId)
            .ToList();

        return View(produits);
    }
}
