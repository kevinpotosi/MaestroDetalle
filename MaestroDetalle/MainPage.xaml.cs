using System.Collections.ObjectModel;
using MaestroDetalle.Data;
using MaestroDetalle.Models;

namespace MaestroDetalle;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<Cliente> _clientes = new();
    private Cliente? _clienteEditando;

    public MainPage()
    {
        InitializeComponent();
        ListaClientes.ItemsSource = _clientes;
    }

    // Se ejecuta cada vez que la pantalla aparece (también al volver del detalle)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarClientesAsync();
    }

    private async Task CargarClientesAsync()
    {
        _clientes.Clear();
        foreach (var cliente in await BaseDatos.Instancia.ObtenerClientesAsync())
            _clientes.Add(cliente);
    }

    private async void OnGuardarCliente(object sender, EventArgs e)
    {
        string nombre = EntNombre.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlert("Validación", "Ingresa el nombre del cliente.", "OK");
            return;
        }

        var cliente = _clienteEditando ?? new Cliente();
        cliente.Nombre = nombre;
        cliente.Telefono = EntTelefono.Text?.Trim() ?? string.Empty;

        await BaseDatos.Instancia.GuardarClienteAsync(cliente);

        LimpiarFormulario();
        await CargarClientesAsync();
    }

    private void OnEditarCliente(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Cliente cliente)
            return;

        _clienteEditando = cliente;
        EntNombre.Text = cliente.Nombre;
        EntTelefono.Text = cliente.Telefono;
        BtnGuardar.Text = "Actualizar cliente";
        BtnCancelar.IsVisible = true;
    }

    private void OnCancelar(object sender, EventArgs e) => LimpiarFormulario();

    private async void OnEliminarCliente(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is not Cliente cliente)
            return;

        bool confirmar = await DisplayAlert(
            "Eliminar cliente",
            $"¿Eliminar a {cliente.Nombre} y todos sus pedidos?",
            "Sí", "No");

        if (!confirmar)
            return;

        await BaseDatos.Instancia.EliminarClienteAsync(cliente);

        if (_clienteEditando?.Id == cliente.Id)
            LimpiarFormulario();

        await CargarClientesAsync();
    }

    // Navegación MAESTRO -> DETALLE
    private async void OnClienteSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Cliente cliente)
            return;

        ListaClientes.SelectedItem = null;
        await Navigation.PushAsync(new PedidosPage(cliente));
    }

    private void LimpiarFormulario()
    {
        _clienteEditando = null;
        EntNombre.Text = string.Empty;
        EntTelefono.Text = string.Empty;
        BtnGuardar.Text = "Guardar cliente";
        BtnCancelar.IsVisible = false;
    }
}
