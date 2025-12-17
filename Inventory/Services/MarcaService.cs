using Inventory.Data;
using Inventory.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Services
{
    public class MarcaService
    {
        private readonly InventoryContext _context;
        public MarcaService(InventoryContext context) => _context = context;

        public async Task<List<Marca>> GetAllMarcasAsync() => await _context.Marcas.ToListAsync();
        public async Task AddMarcaAsync(Marca marca)
        {
            _context.Marcas.Add(marca);
            await _context.SaveChangesAsync();
        }
    }
}
