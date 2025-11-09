using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BancoJaponesaAPI.Data;
using BancoJaponesaAPI.Models;
using System.IO.Compression;

namespace BancoJaponesaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArchivosController : ControllerBase
    {
        private readonly BancoJaponesaContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ArchivosController> _logger;

        public ArchivosController(BancoJaponesaContext context, IWebHostEnvironment env, ILogger<ArchivosController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // POST: api/Archivos/cargar
        [HttpPost("cargar")]
        [RequestSizeLimit(100_000_000)] // 100 MB
        public async Task<ActionResult> CargarArchivosZip([FromForm] string ciCliente, [FromForm] IFormFile archivoZip)
        {
            try
            {
                // Validar que el cliente existe
                var cliente = await _context.Clientes.FindAsync(ciCliente);
                if (cliente == null)
                {
                    return NotFound(new { error = "Cliente no encontrado" });
                }

                // Validar que sea un archivo ZIP
                if (archivoZip == null || !archivoZip.FileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { error = "Debe proporcionar un archivo ZIP válido" });
                }

                var archivosGuardados = new List<ArchivoCliente>();
                var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempPath);

                try
                {
                    // Guardar el ZIP temporalmente
                    var zipPath = Path.Combine(tempPath, archivoZip.FileName);
                    using (var stream = new FileStream(zipPath, FileMode.Create))
                    {
                        await archivoZip.CopyToAsync(stream);
                    }

                    // Descomprimir el archivo
                    var extractPath = Path.Combine(tempPath, "extracted");
                    ZipFile.ExtractToDirectory(zipPath, extractPath);

                    // Crear carpeta de destino para el cliente
                    var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads", "archivos", ciCliente);
                    Directory.CreateDirectory(uploadsFolder);

                    // Procesar cada archivo extraído
                    var archivos = Directory.GetFiles(extractPath, "*.*", SearchOption.AllDirectories);

                    foreach (var archivo in archivos)
                    {
                        var fileInfo = new FileInfo(archivo);
                        var nombreArchivo = $"{Guid.NewGuid()}_{fileInfo.Name}";
                        var rutaDestino = Path.Combine(uploadsFolder, nombreArchivo);

                        // Copiar archivo al destino final
                        System.IO.File.Copy(archivo, rutaDestino, true);

                        // Registrar en la base de datos
                        var archivoCliente = new ArchivoCliente
                        {
                            CICliente = ciCliente,
                            NombreArchivo = fileInfo.Name,
                            UrlArchivo = $"/uploads/archivos/{ciCliente}/{nombreArchivo}",
                            TipoArchivo = fileInfo.Extension,
                            TamanoBytes = fileInfo.Length,
                            FechaCarga = DateTime.Now
                        };

                        _context.ArchivosCliente.Add(archivoCliente);
                        archivosGuardados.Add(archivoCliente);
                    }

                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        mensaje = "Archivos cargados exitosamente",
                        cantidadArchivos = archivosGuardados.Count,
                        archivos = archivosGuardados.Select(a => new
                        {
                            a.IdArchivo,
                            a.NombreArchivo,
                            a.UrlArchivo,
                            a.TipoArchivo,
                            tamaño = $"{a.TamanoBytes / 1024.0:F2} KB"
                        })
                    });
                }
                finally
                {
                    // Limpiar archivos temporales
                    if (Directory.Exists(tempPath))
                    {
                        Directory.Delete(tempPath, true);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar archivos");
                return StatusCode(500, new { error = "Error al cargar los archivos", detalle = ex.Message });
            }
        }

        // GET: api/Archivos/cliente/{ci}
        [HttpGet("cliente/{ci}")]
        public async Task<ActionResult> ObtenerArchivosPorCliente(string ci)
        {
            var archivos = await _context.ArchivosCliente
                .Where(a => a.CICliente == ci)
                .Select(a => new
                {
                    a.IdArchivo,
                    a.NombreArchivo,
                    a.UrlArchivo,
                    a.TipoArchivo,
                    tamaño = $"{a.TamanoBytes / 1024.0:F2} KB",
                    a.FechaCarga
                })
                .ToListAsync();

            if (!archivos.Any())
            {
                return NotFound(new { mensaje = "No se encontraron archivos para este cliente" });
            }

            return Ok(new
            {
                ciCliente = ci,
                cantidadArchivos = archivos.Count,
                archivos
            });
        }

        // GET: api/Archivos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerArchivo(int id)
        {
            var archivo = await _context.ArchivosCliente.FindAsync(id);

            if (archivo == null)
            {
                return NotFound(new { error = "Archivo no encontrado" });
            }

            return Ok(new
            {
                archivo.IdArchivo,
                archivo.CICliente,
                archivo.NombreArchivo,
                archivo.UrlArchivo,
                archivo.TipoArchivo,
                tamaño = $"{archivo.TamanoBytes / 1024.0:F2} KB",
                archivo.FechaCarga
            });
        }

        // DELETE: api/Archivos/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarArchivo(int id)
        {
            var archivo = await _context.ArchivosCliente.FindAsync(id);

            if (archivo == null)
            {
                return NotFound(new { error = "Archivo no encontrado" });
            }

            try
            {
                // Eliminar el archivo físico
                var rutaCompleta = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, archivo.UrlArchivo.TrimStart('/'));
                if (System.IO.File.Exists(rutaCompleta))
                {
                    System.IO.File.Delete(rutaCompleta);
                }

                // Eliminar el registro de la base de datos
                _context.ArchivosCliente.Remove(archivo);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Archivo eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar archivo");
                return StatusCode(500, new { error = "Error al eliminar el archivo", detalle = ex.Message });
            }
        }
    }
}
