using MaestroDetalle.Models;
using SQLite;

namespace MaestroDetalle.Data;

public class BaseDatos
{
    private static BaseDatos? _instancia;
    public static BaseDatos Instancia => _instancia ??= new BaseDatos();

    private SQLiteAsyncConnection? _db;

    // Archivo SQLite dentro de la carpeta privada de la app
    public static string RutaBaseDatos =>
        Path.Combine(FileSystem.AppDataDirectory, "maestrodetalle.db3");

    private async Task<SQLiteAsyncConnection> ObtenerConexionAsync()
    {
        if (_db != null)
            return _db;

        _db = new SQLiteAsyncConnection(
            RutaBaseDatos,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        // Crea las tablas si no existen
        await _db.CreateTableAsync<Cliente>();
        await _db.CreateTableAsync<Pedido>();

        return _db;
    }

    // ===================== CLIENTES (MAESTRO) =====================

    public async Task<List<Cliente>> ObtenerClientesAsync()
    {
        var db = await ObtenerConexionAsync();
        var clientes = await db.Table<Cliente>().OrderBy(c => c.Nombre).ToListAsync();

        foreach (var cliente in clientes)
        {
            int id = cliente.Id;
            cliente.TotalPedidos = await db.Table<Pedido>()
                                           .Where(p => p.ClienteId == id)
                                           .CountAsync();
        }

        return clientes;
    }

    public async Task<int> GuardarClienteAsync(Cliente cliente)
    {
        var db = await ObtenerConexionAsync();
        return cliente.Id == 0
            ? await db.InsertAsync(cliente)
            : await db.UpdateAsync(cliente);
    }

    public async Task EliminarClienteAsync(Cliente cliente)
    {
        var db = await ObtenerConexionAsync();
        // Primero se borran los detalles y luego el maestro
        await db.ExecuteAsync("DELETE FROM Pedidos WHERE ClienteId = ?", cliente.Id);
        await db.DeleteAsync(cliente);
    }

    // ===================== PEDIDOS (DETALLE) =====================

    public async Task<List<Pedido>> ObtenerPedidosAsync(int clienteId)
    {
        var db = await ObtenerConexionAsync();
        return await db.Table<Pedido>()
                       .Where(p => p.ClienteId == clienteId)
                       .OrderByDescending(p => p.Fecha)
                       .ToListAsync();
    }

    public async Task<int> GuardarPedidoAsync(Pedido pedido)
    {
        var db = await ObtenerConexionAsync();
        return pedido.Id == 0
            ? await db.InsertAsync(pedido)
            : await db.UpdateAsync(pedido);
    }

    public async Task<int> EliminarPedidoAsync(Pedido pedido)
    {
        var db = await ObtenerConexionAsync();
        return await db.DeleteAsync(pedido);
    }
}
