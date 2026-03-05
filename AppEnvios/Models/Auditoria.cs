using System.ComponentModel.DataAnnotations;

namespace AppEnvios.Models
{
    public class Auditoria
    {
        [Key]
        public int AuditoriaId { get; set; }

        [Required]
        public string Tabla { get; set; } 

        [Required]
        public int RegistroId { get; set; } 

        [Required]
        public string Accion { get; set; }  

        [Required]
        public string Usuario { get; set; } 

        public DateTime Fecha { get; set; } = DateTime.Now;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string UsuarioCreacion { get; set; }

        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }
    }
}
