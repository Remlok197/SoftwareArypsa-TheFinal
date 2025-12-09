namespace WebappArypsa.Backend.Services;

using WebappArypsa.Shared;

public interface ILotesService
    {
        Task<List<Lotes>> ObtenerTodosAsync();
        Task<Lotes?> ObtenerPorIdAsync(int id);
        Task GuardarLoteAsync(Lotes lote);
        Task EliminarLoteAsync(int id);
        Task<bool> ExisteNumeroLoteAsync(string numero, int idExcluir);
    }
