namespace WebappArypsa.Backend.Services;

using Microsoft.EntityFrameworkCore;
using WebappArypsa.Shared;
using WebappArypsa.Backend.Data;

public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    // Inyección del DbContext en el constructor
    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Usuarios>> ObtenerTodosAsync()
    {
        // Aquí podrías poner lógica extra, ej: no traer usuarios borrados
        return await _context.Usuarios.ToListAsync();
    }

    public async Task<Usuarios?> ObtenerPorIdAsync(int id)
    {
        return await _context.Usuarios.FindAsync(id);
    }

    public async Task GuardarUsuarioAsync(Usuarios usuario)
    {
        if (usuario.Id == 0)
        {
            // CREAR: Aquí sí guardamos la contraseña inicial
            _context.Usuarios.Add(usuario);
        }
        else
        {
            // EDITAR:
            var usuarioExistente = await _context.Usuarios.FindAsync(usuario.Id);
            if (usuarioExistente != null)
            {
                // Solo actualizamos lo permitido
                usuarioExistente.Nombre = usuario.Nombre;
                usuarioExistente.Rol = usuario.Rol;

                // IMPORTANTE: NO tocamos usuarioExistente.Contrasena
                // Esto asegura que la contraseña vieja se mantenga intacta
                // hasta que hagan el "Olvido su contraseña".

                _context.Usuarios.Update(usuarioExistente);
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task EliminarUsuarioAsync(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario != null)
        {
            // LÓGICA DE INTERRUPTOR (TOGGLE):
            // Si estaba false (activo), pasa a true (borrado).
            // Si estaba true (borrado), pasa a false (activo/restaurado).
            usuario.EstatusBorrado = !usuario.EstatusBorrado;

            await _context.SaveChangesAsync();
        }
    }
}
