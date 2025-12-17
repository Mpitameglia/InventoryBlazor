using Microsoft.EntityFrameworkCore;
using Inventory.Models; // <-- Añadir este using

namespace Inventory.Data
{
    public class InventoryContext : DbContext
    {
        public InventoryContext(DbContextOptions<InventoryContext> options)
            : base(options)
        {
        }

        // --- Añadir estas líneas ---
        public DbSet<Producto> Productos { get; set; } = default!;
        public DbSet<Categoria> Categorias { get; set; } = default!;
        public DbSet<Marca> Marcas { get; set; } = default!;

        // --------------------------
    }
}
