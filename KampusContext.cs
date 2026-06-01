using Microsoft.EntityFrameworkCore;
using MiracOruc_Sinav.Models;

namespace MiracOruc_Sinav {
    public class KampusContext : DbContext {
        public KampusContext(DbContextOptions<KampusContext> options) : base(options) { }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
    }
}
