using Microsoft.EntityFrameworkCore;
using ApprovisionnementApp.Web.Models;

namespace ApprovisionnementApp.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Approvisionnement> Approvisionnements { get; set; }
        public DbSet<ApprovisionnementItem> ApprovisionnementItems { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Article> Articles { get; set; }
    }
}
