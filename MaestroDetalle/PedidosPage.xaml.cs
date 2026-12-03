using System.Collections.ObjectModel;
using System.Globalization;
using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle;

public partial class PedidosPage : ContentPage
{
    private readonly Cliente _cliente;
    private readonly ObservableCollection<Pedido> _pedidos = new();

    public PedidosPage(Cliente cliente)
    {
        InitializeComponent();
        _cliente = cliente;

        LblCliente.Text = $"Cliente: {cliente.Nombre}";
        LblTelefono.Text = string.IsNullOrWhiteSpace(cliente.Telefono)
            ? "Sin teléfono"
            : $"Teléfono: {cliente.Telefono}";

        ListaPedidos.ItemsSource = _pedidos;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarPedidosAsync();
    }

    private async Task CargarPedidosAsync()
    {
        _pedidos.Clear();
        foreach (var pedido in await BaseDatos.Instancia.ObtenerPedidosAsync(_cliente.Id))
            _pedidos.Add(pedido);

        double total = _pedidos.Sum(p => p.Subtotal);
        LblTotal.Text = $"Total: $ {total:N2}";
    }

    private async void OnAgregarPedido(object sender, EventArgs e)
    {
        string producto = EntProducto.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(producto))
        {
            await DisplayAlert("Validación", "Ingresa el nombre del producto.", "OK");
            return;
        }

        if (!int.TryParse(EntCantidad.Text, out int cantidad) || cantidad <= 0)
        {
            await DisplayAlert("Validación", "La cantidad debe ser un número entero mayor a 0.", "OK");
            return;
        }

        // Acepta tanto "2.50" como "2,50"
        string textoPrecio = (EntPrecio.Text ?? string.Empty).Replace(',', '.');
        if (!double.TryParse(textoPrecio, NumberStyles.Float, CultureInfo.InvariantCulture, out double precio) || precio < 0)
        {
            await DisplayAlert("Validación", "Ingresa un precio válido.", "OK");
            return;
        }

        var pedido = new Pedido
        {
            ClienteId = _cliente.Id,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = precio,
            Fecha = DateTime.Now
        };

        await BaseDatos.Instancia.GuardarPedidoAsync(pedido);

        EntProducto.Text = string.Empty;
        EntCantidad.Text = string.Empty;
        EntPrecio.Text = string.Empty;

        await CargarPedidosAsync();
    }

    private async void OnEliminarPedido(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Pedido pedido)
            return;

        bool confirmar = await DisplayAlert(
            "Eliminar pedido",
            $"¿Eliminar el pedido de {pedido.Producto}?",
            "Sí", "No");

        if (!confirmar)
            return;

        await BaseDatos.Instancia.EliminarPedidoAsync(pedido);
        await CargarPedidosAsync();
    }
}
