using AvukatMuvekkilSistemi.Models;
using System.Data.Entity;

namespace AvukatMuvekkilSistemi
{
    public class SistemContext : DbContext
    {
        public SistemContext() : base("name=AvukatMuvekkilDb")
        {
        }

        public DbSet<Müvekkil> Muvekkiller { get; set; } = null!;
        public DbSet<Avukat> Avukatlar { get; set; } = null!;
    }
}