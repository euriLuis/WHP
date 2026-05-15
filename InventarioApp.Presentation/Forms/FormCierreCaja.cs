using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormCierreCaja : Form
{
    private readonly int _almacenId;
    private readonly ICierreCajaService _cierreService;
    private readonly IProductoService _productoService;
    private readonly DateTimePicker _fecha = new() { Width = 140 };
    private readonly NumericUpDown _efectivo = new() { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Width = 140 };
    private readonly TextBox _observaciones = new() { Width = 260 };
    private readonly Label _estado = new() { AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
    private readonly ComboBox _productoDeuda = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _cantidadDeuda = new() { Minimum = 1, Maximum = 1000000, Width = 90 };
    private readonly TextBox _cliente = new() { Width = 180 };
    private readonly DataGridView _deudas = new();
    private CierreCajaDTO? _cierre;

    public FormCierreCaja(IServiceProvider serviceProvider, int almacenId)
    {
        _almacenId = almacenId;
        _cierreService = serviceProvider.GetRequiredService<ICierreCajaService>();
        _productoService = serviceProvider.GetRequiredService<IProductoService>();
        BuildUi();
        Load += async (_, _) => await InitializeAsync();
    }

    private void BuildUi()
    {
        Text = "Cierre de caja";
        Size = new Size(920, 520);
        StartPosition = FormStartPosition.CenterParent;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 4 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var top = new FlowLayoutPanel { Dock = DockStyle.Fill };
        top.Controls.Add(new Label { Text = "Fecha", Padding = new Padding(0, 8, 0, 0) });
        top.Controls.Add(_fecha);
        top.Controls.Add(Button("Crear/Abrir", async () => await OpenOrCreateAsync()));
        top.Controls.Add(_estado);

        var close = new FlowLayoutPanel { Dock = DockStyle.Fill };
        close.Controls.Add(new Label { Text = "Efectivo", Padding = new Padding(0, 8, 0, 0) });
        close.Controls.Add(_efectivo);
        close.Controls.Add(new Label { Text = "Observaciones", Padding = new Padding(8, 8, 0, 0) });
        close.Controls.Add(_observaciones);
        close.Controls.Add(Button("Cerrar caja", async () => await CloseAsync()));

        var debt = new FlowLayoutPanel { Dock = DockStyle.Fill };
        debt.Controls.Add(new Label { Text = "Producto deuda", Padding = new Padding(0, 8, 0, 0) });
        debt.Controls.Add(_productoDeuda);
        debt.Controls.Add(new Label { Text = "Cant.", Padding = new Padding(8, 8, 0, 0) });
        debt.Controls.Add(_cantidadDeuda);
        debt.Controls.Add(new Label { Text = "Cliente", Padding = new Padding(8, 8, 0, 0) });
        debt.Controls.Add(_cliente);
        debt.Controls.Add(Button("Agregar deuda", async () => await AddDebtAsync()));

        _deudas.Dock = DockStyle.Fill;
        _deudas.ReadOnly = true;
        _deudas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        root.Controls.Add(top, 0, 0);
        root.Controls.Add(close, 0, 1);
        root.Controls.Add(debt, 0, 2);
        root.Controls.Add(_deudas, 0, 3);
        Controls.Add(root);
    }

    private async Task InitializeAsync()
    {
        _productoDeuda.DataSource = await _productoService.GetByAlmacenAsync(_almacenId);
        _productoDeuda.DisplayMember = nameof(ProductoDTO.Nombre);
        _productoDeuda.ValueMember = nameof(ProductoDTO.Id);
        await LoadCurrentAsync();
    }

    private async Task OpenOrCreateAsync()
    {
        _cierre = await _cierreService.GetByAlmacenAndFechaAsync(_almacenId, _fecha.Value)
            ?? await _cierreService.CreateAsync(_almacenId, _fecha.Value);
        Bind();
    }

    private async Task LoadCurrentAsync()
    {
        _cierre = await _cierreService.GetByAlmacenAndFechaAsync(_almacenId, _fecha.Value);
        Bind();
    }

    private async Task CloseAsync()
    {
        if (_cierre is null)
            await OpenOrCreateAsync();
        if (_cierre is null)
            return;
        _cierre = await _cierreService.CloseCajaAsync(_cierre.Id, _efectivo.Value, _observaciones.Text);
        Bind();
    }

    private async Task AddDebtAsync()
    {
        if (_cierre is null)
            await OpenOrCreateAsync();
        if (_cierre is null)
            return;
        _cierre = await _cierreService.AddDeudaAsync(
            _cierre.Id,
            _productoDeuda.SelectedValue is int productId ? productId : 0,
            (int)_cantidadDeuda.Value,
            _cliente.Text);
        _cliente.Clear();
        Bind();
    }

    private void Bind()
    {
        if (_cierre is null)
        {
            _estado.Text = "Sin cierre para esta fecha";
            _deudas.DataSource = null;
            return;
        }

        _estado.Text = $"Calculado: {_cierre.RecaudacionCalculada:C2} | Efectivo: {_cierre.EfectivoRecogido:C2} | Diferencia: {_cierre.Diferencia:C2} | Estado: {_cierre.Estado}";
        _efectivo.Value = Math.Min(_efectivo.Maximum, Math.Max(_efectivo.Minimum, _cierre.EfectivoRecogido));
        _observaciones.Text = _cierre.Observaciones;
        _deudas.DataSource = null;
        _deudas.DataSource = _cierre.Deudas;
    }

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, Margin = new Padding(10, 0, 0, 0) };
        button.Click += async (_, _) => await RunSafeAsync(action);
        return button;
    }

    private static async Task RunSafeAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
