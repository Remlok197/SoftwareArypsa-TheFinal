namespace WebappArypsa.Backend.Services;

using WebappArypsa.Shared;

public interface IMovimientosService
    {
    Task<List<Movimientos>> ObtenerTodosAsync();

    // Acciones Transaccionales (RF-14 a RF-18)
    Task RegistrarIngresoAlmacenAsync(int idLote, int idUsuario, string notas);
    Task RegistrarEmbarqueAsync(int idLote, int idUsuario, string notas);
    Task RegistrarReingresoAsync(int idLote, int idUsuario, string notas);
    Task RegistrarCancelacionAsync(int idLote, int idUsuario, string notas);
    Task RegistrarRevalidacionAsync(int idLote, int idUsuario, string notas);
}
