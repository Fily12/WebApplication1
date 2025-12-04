using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApprovisionnementApp.Web.Data;
using ApprovisionnementApp.Web.Models;

namespace ApprovisionnementApp.Web.Controllers
{
    public class ApprovisionnementsController : Controller
    {
        private readonly AppDbContext _db;
        public ApprovisionnementsController(AppDbContext db) => _db = db;

        // GET: Create form
        public async Task<IActionResult> Create()
        {
            ViewBag.Fournisseurs = await _db.Fournisseurs.ToListAsync();
            ViewBag.Articles = await _db.Articles.ToListAsync();
            return View(new Approvisionnement { Date = DateTime.Today });
        }

        // POST: Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Approvisionnement model)
        {
            if (ModelState.IsValid)
            {
                // Attach items (ensure Article reference)
                foreach (var item in model.Items)
                    _db.Entry(item).State = EntityState.Added;

                _db.Approvisionnements.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index", "Home"); // ou afficher la liste
            }

            ViewBag.Fournisseurs = await _db.Fournisseurs.ToListAsync();
            ViewBag.Articles = await _db.Articles.ToListAsync();
            return View(model);
        }
    }
}
