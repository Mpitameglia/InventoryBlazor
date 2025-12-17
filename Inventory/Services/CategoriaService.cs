using Inventory.Data;
using Inventory.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Services
{
    public class CategoriaService
    {
        private readonly InventoryContext _context;

        public CategoriaService(InventoryContext context)
        {
            _context = context;
        }

        // Obtener todas las categorías
        public async Task<List<Categoria>> GetAllCategoriasAsync()
        {
            return await _context.Categorias.ToListAsync();
        }
        
        // Puedes añadir métodos Add, Update, Delete si es necesario para el ejercicio
        public async Task AddCategoriaAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
        }
    }
}
