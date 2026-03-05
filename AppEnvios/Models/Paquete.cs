using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppEnvios.Models
{
    public class Paquete
    {
        [Key]
        public int PaqueteId { get; set; }


        [Required]
        public int EnvioId { get; set; }

        [ForeignKey("EnvioId")]
        public Envio Envio { get; set; }

        public decimal Peso { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string UsuarioCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }


    }
}
