namespace WebappArypsa.Backend.Services;

using WebappArypsa.Shared;

public interface IPartesService
    {
        Task<List<Partes>> ObtenerTodosAsync();
        Task<Partes?> ObtenerPorIdAsync(int id);
        Task GuardarParteAsync(Partes parte);
        Task EliminarParteAsync(int id); // Toggle lógico
        Task<bool> ExisteNumeroParteAsync(string numero, int idExcluir);
        Task<bool> TieneLotesAsociadosAsync(int idParte);
    }
