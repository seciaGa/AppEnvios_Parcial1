using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AppEnvios.Models
{
    public class EstadoEnvio
    {
        [Key]
        public int EstadoId { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreEstado { get; set; }


        public string Descripcion { get; set; }
    }
}
