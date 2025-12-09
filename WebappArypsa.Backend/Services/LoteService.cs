namespace WebappArypsa.Backend.Services;

using Microsoft.EntityFrameworkCore;
using WebappArypsa.Shared;
using WebappArypsa.Backend.Data;

    public class LotesService : ILotesService
    {
        private readonly AppDbContext _context;
        public LotesService(AppDbContext context) { _context = context; }

        public async Task<List<Lotes>> ObtenerTodosAsync()
        {
            // Include es vital para mostrar "Nombre de Parte" en la tabla de Lotes
            return await _context.Lotes
                                 .Include(l => l.Parte)
                                 .ToListAsync();
        }

        public async Task<Lotes?> ObtenerPorIdAsync(int id)
        {
            return await _context.Lotes.Include(l => l.Parte).FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task GuardarLoteAsync(Lotes lote)
        {
            if (lote.Id == 0)
            {
                // RF-06: ALTA
                // Valores por defecto obligatorios según reglas
                lote.Situacion = "Registrado";
                lote.Calidad = "Vigente";
                lote.UltimaAprobacion = lote.FechaRegistro; // Inicialmente es la misma fecha

                _context.Lotes.Add(lote);
            }
            else
            {
                // RF-09: MODIFICAR
                var loteExistente = await _context.Lotes.FindAsync(lote.Id);
                if (loteExistente != null)
                {
                    // Solo se permite editar estos 3 campos
                    loteExistente.IdParte = lote.IdParte;
                    loteExistente.Cantidad = lote.Cantidad;
                    loteExistente.FechaRegistro = lote.FechaRegistro;

                    // NO actualizamos Situacion ni Calidad aquí (eso se hace en otros módulos)
                    _context.Lotes.Update(loteExistente);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task EliminarLoteAsync(int id)
        {
            var lote = await _context.Lotes.FindAsync(id);
            if (lote != null)
            {
                lote.EstatusBorrado = !lote.EstatusBorrado; // Toggle
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteNumeroLoteAsync(string numero, int idExcluir)
        {
            return await _context.Lotes
                .AnyAsync(l => l.Numero == numero && l.Id != idExcluir && !l.EstatusBorrado);
        }
    }