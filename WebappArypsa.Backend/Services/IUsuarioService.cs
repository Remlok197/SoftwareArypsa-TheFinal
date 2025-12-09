namespace WebappArypsa.Backend.Services;
using WebappArypsa.Shared;

    public interface IUsuarioService
    {
    Task<List<Usuarios>> ObtenerTodosAsync();
    Task<Usuarios?> ObtenerPorIdAsync(int id);
    Task GuardarUsuarioAsync(Usuarios usuario);
    Task EliminarUsuarioAsync(int id);
    }

