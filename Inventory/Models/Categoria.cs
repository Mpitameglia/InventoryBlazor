using System.ComponentModel.DataAnnotations;

namespace Inventory.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        // Una colección para la relación 1 a muchos (una categoría tiene muchos productos)
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
