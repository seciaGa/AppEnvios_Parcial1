using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace AppEnvios.Models
{
    public class Destinatario
    {
        [Key]
        public int DestinatarioId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public int Telefono { get; set; }

        [Required]
        public string Direccion { get; set; }

        [Required]
        public string Ciudad   { get; set; }

        [Required]
        public string Pais { get; set; }

        [Required]
        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string? UsuarioCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }


    }
}
