namespace WebappArypsa.Backend.Services;

using Microsoft.EntityFrameworkCore;
using WebappArypsa.Shared;
using WebappArypsa.Backend.Data;

    public class PartesService : IPartesService
    {
        private readonly AppDbContext _context;
        public PartesService(AppDbContext context) { _context = context; }

        public async Task<List<Partes>> ObtenerTodosAsync()
        {
            // RF-02: Traemos todas (incluidas borradas para gestión administrativa)
            return await _context.Partes.ToListAsync();
        }

        public async Task<Partes?> ObtenerPorIdAsync(int id)
        {
            return await _context.Partes.FindAsync(id);
        }

        public async Task<bool> ExisteNumeroParteAsync(string numero, int idExcluir)
        {
            // RF-01: Busca si hay otra parte con el mismo número (excluyendo la propia si se edita)
            return await _context.Partes
                .AnyAsync(p => p.Numero == numero && p.Id != idExcluir && !p.EstatusBorrado);
        }

        public async Task<bool> TieneLotesAsociadosAsync(int idParte)
        {
            // RF-05: Revisa si existen lotes activos vinculados a esta parte
            return await _context.Lotes
                .AnyAsync(l => l.IdParte == idParte && !l.EstatusBorrado);
        }

        public async Task GuardarParteAsync(Partes parte)
        {
            if (parte.Id == 0)
            {
                // RF-01: Alta nueva (Vigencia activa por defecto ya viene en la clase)
                _context.Partes.Add(parte);
            }
            else
            {
                // RF-04: Modificación
                var parteExistente = await _context.Partes.FindAsync(parte.Id);
                if (parteExistente != null)
                {
                    // Solo actualizamos Descripción y Vigencia (RF-04)
                    // El Número NO se toca aquí
                    parteExistente.Descripcion = parte.Descripcion;
                    parteExistente.Vigente = parte.Vigente;

                    _context.Partes.Update(parteExistente);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task EliminarParteAsync(int id)
        {
            // RF-05: Borrado lógico
            var parte = await _context.Partes.FindAsync(id);
            if (parte != null)
            {
                parte.EstatusBorrado = !parte.EstatusBorrado;
                await _context.SaveChangesAsync();
            }
        }
    }