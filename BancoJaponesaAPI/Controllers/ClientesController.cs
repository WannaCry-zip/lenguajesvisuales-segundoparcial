using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BancoJaponesaAPI.Data;
using BancoJaponesaAPI.Models;

namespace BancoJaponesaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly BancoJaponesaContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(BancoJaponesaContext context, IWebHostEnvironment env, ILogger<ClientesController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> RegistrarCliente([FromForm] ClienteRegistroDto clienteDto)
        {
            try
            {
                // Validar que no exista el cliente
                if (await _context.Clientes.AnyAsync(c => c.CI == clienteDto.CI))
                {
                    return BadRequest(new { error = "Ya existe un cliente con esta CI" });
                }

                var cliente = new Cliente
                {
                    CI = clienteDto.CI,
                    Nombres = clienteDto.Nombres,
                    Direccion = clienteDto.Direccion,
                    Telefono = clienteDto.Telefono,
                    FechaRegistro = DateTime.Now
                };

                // Procesar las fotos de las casas
                if (clienteDto.FotoCasa1 != null)
                {
                    cliente.FotoCasa1 = await ConvertirArchivoABytes(clienteDto.FotoCasa1);
                    cliente.RutaFotoCasa1 = await GuardarArchivo(clienteDto.FotoCasa1, clienteDto.CI, "casa1");
                }

                if (clienteDto.FotoCasa2 != null)
                {
                    cliente.FotoCasa2 = await ConvertirArchivoABytes(clienteDto.FotoCasa2);
                    cliente.RutaFotoCasa2 = await GuardarArchivo(clienteDto.FotoCasa2, clienteDto.CI, "casa2");
                }

                if (clienteDto.FotoCasa3 != null)
                {
                    cliente.FotoCasa3 = await ConvertirArchivoABytes(clienteDto.FotoCasa3);
                    cliente.RutaFotoCasa3 = await GuardarArchivo(clienteDto.FotoCasa3, clienteDto.CI, "casa3");
                }

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(ObtenerCliente), new { ci = cliente.CI }, new
                {
                    mensaje = "Cliente registrado exitosamente",
                    cliente = new
                    {
                        cliente.CI,
                        cliente.Nombres,
                        cliente.Direccion,
                        cliente.Telefono,
                        cliente.FechaRegistro
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar cliente");
                return StatusCode(500, new { error = "Error al registrar el cliente", detalle = ex.Message });
            }
        }

        // GET: api/Clientes/{ci}
        [HttpGet("{ci}")]
        public async Task<ActionResult<Cliente>> ObtenerCliente(string ci)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Archivos)
                .FirstOrDefaultAsync(c => c.CI == ci);

            if (cliente == null)
            {
                return NotFound(new { error = "Cliente no encontrado" });
            }

            return Ok(new
            {
                cliente.CI,
                cliente.Nombres,
                cliente.Direccion,
                cliente.Telefono,
                cliente.FechaRegistro,
                cliente.RutaFotoCasa1,
                cliente.RutaFotoCasa2,
                cliente.RutaFotoCasa3,
                cantidadArchivos = cliente.Archivos.Count
            });
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> ObtenerClientes()
        {
            var clientes = await _context.Clientes
                .Select(c => new
                {
                    c.CI,
                    c.Nombres,
                    c.Direccion,
                    c.Telefono,
                    c.FechaRegistro
                })
                .ToListAsync();

            return Ok(clientes);
        }

        private async Task<byte[]> ConvertirArchivoABytes(IFormFile archivo)
        {
            using var memoryStream = new MemoryStream();
            await archivo.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        private async Task<string> GuardarArchivo(IFormFile archivo, string ci, string tipo)
        {
            try
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? _env.ContentRootPath, "uploads", "clientes", ci);
                Directory.CreateDirectory(uploadsFolder);

                var extension = Path.GetExtension(archivo.FileName);
                var nombreArchivo = $"{tipo}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                var rutaCompleta = Path.Combine(uploadsFolder, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                return $"/uploads/clientes/{ci}/{nombreArchivo}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar archivo");
                return string.Empty;
            }
        }
    }

    // DTO para el registro de cliente
    public class ClienteRegistroDto
    {
        public string CI { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public IFormFile? FotoCasa1 { get; set; }
        public IFormFile? FotoCasa2 { get; set; }
        public IFormFile? FotoCasa3 { get; set; }
    }
}
