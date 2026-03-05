using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AppEnvios.Models
{
    public class Envio
    {
        [Key]
        public int EnvioId { get; set; }


        [Required]
        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public Cliente Cliente { get; set; }


        [Required]
        public int DestinatarioId { get; set; }

        [ForeignKey("DestinatarioId")]
        public Destinatario Destinatario { get; set; }


        [Required]
        public int EstadoId { get; set; }

        [ForeignKey("EstadoId")]
        public EstadoEnvio Estado { get; set; }


        public decimal MontoComision { get; set; }

        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        public DateTime? FechaEntrega { get; set; }

        [Required]
        public decimal Costo { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string UsuarioCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }

    }
}
