namespace WebappArypsa.Backend.Services;

using Microsoft.EntityFrameworkCore;
using WebappArypsa.Shared;
using WebappArypsa.Backend.Data;

    public class MovimientosService : IMovimientosService
    {
    private readonly AppDbContext _context;
    public MovimientosService(AppDbContext context) { _context = context; }

    public async Task<List<Movimientos>> ObtenerTodosAsync()
    {
        // RF-12 y RF-13: Incluimos relaciones para los filtros visuales
        return await _context.Movimientos
                             .Include(m => m.Lote)
                                 .ThenInclude(l => l.Parte) // Para ver el nombre de la parte en el historial
                             .Include(m => m.Usuario)
                             .OrderByDescending(m => m.FechaHora)
                             .ToListAsync();
    }

    // --- MÉTODO GENÉRICO PARA NO REPETIR CÓDIGO ---
    private async Task EjecutarMovimiento(int idLote, int idUsuario, string notas, string tipoMovimiento, Action<Lotes> cambiosEnLote)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Obtener Lote
            var lote = await _context.Lotes.FindAsync(idLote);
            if (lote == null) throw new Exception("Lote no encontrado");

            // 2. Aplicar cambios específicos del RF (Estado, Calidad, etc.)
            cambiosEnLote(lote);
            _context.Lotes.Update(lote);

            // 3. Crear Registro de Movimiento (RF-11)
            var movimiento = new Movimientos
            {
                IdLote = idLote,
                IdUsuario = idUsuario,
                Tipo = tipoMovimiento,
                FechaHora = DateTime.Now,
                Notas = notas
            };
            _context.Movimientos.Add(movimiento);

            // 4. Guardar todo
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw; // Re-lanza el error para que lo vea el Frontend
        }
    }

    // RF-14: Ingreso a Almacén
    public async Task RegistrarIngresoAlmacenAsync(int idLote, int idUsuario, string notas)
    {
        await EjecutarMovimiento(idLote, idUsuario, notas, "Ingreso a almacén", lote => {
            lote.Situacion = "Almacén";
            lote.Calidad = "Vigente";
            lote.UltimaAprobacion = DateTime.Now; // Inicia conteo de 15 días
        });
    }

    // RF-15: Embarque
    public async Task RegistrarEmbarqueAsync(int idLote, int idUsuario, string notas)
    {
        await EjecutarMovimiento(idLote, idUsuario, notas, "Embarque", lote => {
            lote.Situacion = "Embarque";
        });
    }

    // RF-16: Reingreso a Almacén
    public async Task RegistrarReingresoAsync(int idLote, int idUsuario, string notas)
    {
        await EjecutarMovimiento(idLote, idUsuario, notas, "Reingreso a almacén", lote => {
            lote.Situacion = "Almacén";
            lote.Calidad = "Vigente";
            lote.UltimaAprobacion = DateTime.Now;
        });
    }

    // RF-17: Cancelación
    public async Task RegistrarCancelacionAsync(int idLote, int idUsuario, string notas)
    {
        await EjecutarMovimiento(idLote, idUsuario, notas, "Cancelación", lote => {
            lote.Situacion = "Cancelado";
        });
    }

    // RF-18: Revalidación
    public async Task RegistrarRevalidacionAsync(int idLote, int idUsuario, string notas)
    {
        await EjecutarMovimiento(idLote, idUsuario, notas, "Revalidación de calidad", lote => {
            lote.Calidad = "Vigente";
            lote.UltimaAprobacion = DateTime.Now; // Reinicia contador
        });
    }
}