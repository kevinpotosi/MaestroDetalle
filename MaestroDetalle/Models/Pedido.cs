using SQLite;

namespace MaestroDetalle.Models;

// Tabla DETALLE (relacionada con Clientes por ClienteId)
[Table("Pedidos")]
public class Pedido
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Clave foránea hacia Clientes.Id
    [Indexed, NotNull]
    public int ClienteId { get; set; }

    [NotNull, MaxLength(100)]
    public string Producto { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public double PrecioUnitario { get; set; }

    public DateTime Fecha { get; set; }

    // Calculado, no se guarda en la BDD
    [Ignore]
    public double Subtotal => Cantidad * PrecioUnitario;
}
