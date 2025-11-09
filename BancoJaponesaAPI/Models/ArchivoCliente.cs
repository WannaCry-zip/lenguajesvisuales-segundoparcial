using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoJaponesaAPI.Models
{
    public class ArchivoCliente
    {
        [Key]
        public int IdArchivo { get; set; }

        [Required]
        [StringLength(20)]
        [ForeignKey("Cliente")]
        public string CICliente { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string NombreArchivo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string UrlArchivo { get; set; } = string.Empty;

        [StringLength(50)]
        public string? TipoArchivo { get; set; }

        public long TamanoBytes { get; set; }

        public DateTime FechaCarga { get; set; } = DateTime.Now;

        // Relación con Cliente
        public virtual Cliente? Cliente { get; set; }
    }
}
