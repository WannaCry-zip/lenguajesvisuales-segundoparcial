using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BancoJaponesaAPI.Models
{
    public class Cliente
    {
        [Key]
        [Required(ErrorMessage = "La CI es obligatoria")]
        [StringLength(20)]
        public string CI { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [StringLength(200)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(500)]
        public string Direccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        // Opción 1: Almacenar las fotos como varbinary en BD
        public byte[]? FotoCasa1 { get; set; }
        public byte[]? FotoCasa2 { get; set; }
        public byte[]? FotoCasa3 { get; set; }

        // Opción 2: Almacenar rutas de archivos
        [StringLength(500)]
        public string? RutaFotoCasa1 { get; set; }
        [StringLength(500)]
        public string? RutaFotoCasa2 { get; set; }
        [StringLength(500)]
        public string? RutaFotoCasa3 { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relación con archivos
        public virtual ICollection<ArchivoCliente> Archivos { get; set; } = new List<ArchivoCliente>();
    }
}
