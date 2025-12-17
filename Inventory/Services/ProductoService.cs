using Inventory.Data;
using Inventory.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Inventory.Services
{
    public class ProductoService
    {
        private readonly InventoryContext _context;

        public ProductoService(InventoryContext context)
        {
            _context = context;
        }

        // Obtener todos los productos (incluyendo la categoría relacionada)
        public async Task<List<Producto>> GetAllProductosAsync()
        {
            return await _context.Productos
            .Include(p => p.Categoria) // Ya lo tenías
            .Include(p => p.Marca)     // <--- AGREGAR ESTA LÍNEA
            .ToListAsync();
        }

        // Obtener un producto por ID
        public async Task<Producto?> GetProductoByIdAsync(int id)
        {
            // Usa SingleOrDefaultAsync o FirstOrDefaultAsync
            return await _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        }

        // Agregar un nuevo producto
        public async Task AddProductoAsync(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        // Actualizar un producto existente
        public async Task UpdateProductoAsync(Producto producto)
        {
            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        // Eliminar un producto
        public async Task DeleteProductoAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }
        
    }
}
