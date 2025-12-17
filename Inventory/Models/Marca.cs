using System.ComponentModel.DataAnnotations;

namespace Inventory.Models
{
    public class Marca
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la marca es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
