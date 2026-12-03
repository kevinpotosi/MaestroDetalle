using SQLite;

namespace MaestroDetalle.Models;

// Tabla MAESTRO
[Table("Clientes")]
public class Cliente
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefono { get; set; } = string.Empty;

    // No se guarda en la BDD; solo se usa para mostrar cuántos pedidos tiene
    [Ignore]
    public int TotalPedidos { get; set; }
}
