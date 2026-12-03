
using Microsoft.EntityFrameworkCore;
using ProjetoCadastroMVC.Models;

namespace ProjetoCadastroMVC.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options) { }

        public DbSet<Animal> Animais { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
