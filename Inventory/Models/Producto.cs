using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Necesario para [Column]

namespace Inventory.Models
{
    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder los 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 100000.00, ErrorMessage = "El precio debe ser mayor a cero.")]
        [Column(TypeName = "decimal(18, 2)")] // Mapea a un tipo decimal en SQL Server
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        // Clave Foránea (Foreign Key)
        public int CategoriaId { get; set; }

        // Propiedad de Navegación para EF Core
        [ForeignKey("CategoriaId")]
        public Categoria Categoria { get; set; } = default!;
        // Agregar estas propiedades a la clase Producto
        public int MarcaId { get; set; }
        [ForeignKey("MarcaId")]
        public Marca Marca { get; set; } = default!;

    }
}
