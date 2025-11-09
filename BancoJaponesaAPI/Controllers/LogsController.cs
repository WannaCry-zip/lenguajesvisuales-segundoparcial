using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BancoJaponesaAPI.Data;
using BancoJaponesaAPI.Models;

namespace BancoJaponesaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly BancoJaponesaContext _context;

        public LogsController(BancoJaponesaContext context)
        {
            _context = context;
        }

        // GET: api/Logs
        [HttpGet]
        public async Task<ActionResult> ObtenerLogs(
            [FromQuery] string? tipoLog = null,
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null,
            [FromQuery] int pagina = 1,
            [FromQuery] int registrosPorPagina = 50)
        {
            try
            {
                var query = _context.LogsApi.AsQueryable();

                // Filtros
                if (!string.IsNullOrEmpty(tipoLog))
                {
                    query = query.Where(l => l.TipoLog == tipoLog);
                }

                if (fechaDesde.HasValue)
                {
                    query = query.Where(l => l.DateTime >= fechaDesde.Value);
                }

                if (fechaHasta.HasValue)
                {
                    query = query.Where(l => l.DateTime <= fechaHasta.Value);
                }

                // Paginación
                var totalRegistros = await query.CountAsync();
                var logs = await query
                    .OrderByDescending(l => l.DateTime)
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .Select(l => new
                    {
                        l.IdLog,
                        l.DateTime,
                        l.TipoLog,
                        l.UrlEndpoint,
                        l.MetodoHttp,
                        l.DireccionIp,
                        l.StatusCode,
                        detalleResumido = l.Detalle != null && l.Detalle.Length > 100
                            ? l.Detalle.Substring(0, 100) + "..."
                            : l.Detalle
                    })
                    .ToListAsync();

                return Ok(new
                {
                    totalRegistros,
                    pagina,
                    registrosPorPagina,
                    totalPaginas = (int)Math.Ceiling(totalRegistros / (double)registrosPorPagina),
                    logs
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener los logs", detalle = ex.Message });
            }
        }

        // GET: api/Logs/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerLogDetalle(int id)
        {
            var log = await _context.LogsApi.FindAsync(id);

            if (log == null)
            {
                return NotFound(new { error = "Log no encontrado" });
            }

            return Ok(log);
        }

        // GET: api/Logs/estadisticas
        [HttpGet("estadisticas")]
        public async Task<ActionResult> ObtenerEstadisticas(
            [FromQuery] DateTime? fechaDesde = null,
            [FromQuery] DateTime? fechaHasta = null)
        {
            try
            {
                var query = _context.LogsApi.AsQueryable();

                if (fechaDesde.HasValue)
                {
                    query = query.Where(l => l.DateTime >= fechaDesde.Value);
                }

                if (fechaHasta.HasValue)
                {
                    query = query.Where(l => l.DateTime <= fechaHasta.Value);
                }

                var estadisticas = new
                {
                    totalLogs = await query.CountAsync(),
                    porTipo = await query
                        .GroupBy(l => l.TipoLog)
                        .Select(g => new { tipo = g.Key, cantidad = g.Count() })
                        .ToListAsync(),
                    porMetodo = await query
                        .GroupBy(l => l.MetodoHttp)
                        .Select(g => new { metodo = g.Key, cantidad = g.Count() })
                        .ToListAsync(),
                    porStatusCode = await query
                        .Where(l => l.StatusCode != null)
                        .GroupBy(l => l.StatusCode)
                        .Select(g => new { statusCode = g.Key, cantidad = g.Count() })
                        .ToListAsync(),
                    endpointsMasUsados = await query
                        .GroupBy(l => l.UrlEndpoint)
                        .Select(g => new { endpoint = g.Key, cantidad = g.Count() })
                        .OrderByDescending(x => x.cantidad)
                        .Take(10)
                        .ToListAsync()
                };

                return Ok(estadisticas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al obtener estadísticas", detalle = ex.Message });
            }
        }

        // DELETE: api/Logs/limpiar
        [HttpDelete("limpiar")]
        public async Task<ActionResult> LimpiarLogs([FromQuery] DateTime? fechaHasta = null)
        {
            try
            {
                var query = _context.LogsApi.AsQueryable();

                if (fechaHasta.HasValue)
                {
                    query = query.Where(l => l.DateTime <= fechaHasta.Value);
                }
                else
                {
                    // Por defecto, eliminar logs de más de 30 días
                    var fecha = DateTime.Now.AddDays(-30);
                    query = query.Where(l => l.DateTime <= fecha);
                }

                var registrosEliminados = await query.CountAsync();
                _context.LogsApi.RemoveRange(query);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Logs eliminados exitosamente",
                    registrosEliminados
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al limpiar logs", detalle = ex.Message });
            }
        }
    }
}