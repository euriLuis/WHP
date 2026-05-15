using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using InventarioApp.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormMovimientos : Form
{
    private readonly int _almacenId;
    private readonly IProductoService _productoService;
    private readonly IMovimientoService _movimientoService;
    private readonly ComboBox _producto = new();
    private readonly ComboBox _tipo = new();
    private readonly NumericUpDown _cantidad = new() { Minimum = 1, Maximum = 1000000, Width = 180 };
    private readonly TextBox _motivo = new() { Width = 280 };
    private readonly DataGridView _grid = new();

    public FormMovimientos(IServiceProvider serviceProvider, int almacenId)
    {
        _almacenId = almacenId;
        _productoService = serviceProvider.GetRequiredService<IProductoService>();
        _movimientoService = serviceProvider.GetRequiredService<IMovimientoService>();
        BuildUi();
        Load += async (_, _) => await InitializeAsync();
    }

    private void BuildUi()
    {
        Text = "Movimientos";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _tipo.DropDownStyle = ComboBoxStyle.DropDownList;
        _tipo.DataSource = Enum.GetValues<TipoMovimiento>();
        _producto.DropDownStyle = ComboBoxStyle.DropDownList;
        _producto.Width = 260;

        var form = new FlowLayoutPanel { Dock = DockStyle.Fill };
        form.Controls.Add(new Label { Text = "Producto", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        form.Controls.Add(_producto);
        form.Controls.Add(new Label { Text = "Tipo", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
        form.Controls.Add(_tipo);
        form.Controls.Add(new Label { Text = "Cantidad", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
        form.Controls.Add(_cantidad);
        form.Controls.Add(new Label { Text = "Motivo", AutoSize = true, Padding = new Padding(12, 8, 0, 0) });
        form.Controls.Add(_motivo);
        form.Controls.Add(Button("Registrar", async () => await CreateAsync()));

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        root.Controls.Add(form, 0, 0);
        root.Controls.Add(_grid, 0, 1);
        Controls.Add(root);
    }

    private async Task InitializeAsync()
    {
        _producto.DataSource = await _productoService.GetByAlmacenAsync(_almacenId);
        _producto.DisplayMember = nameof(ProductoDTO.Nombre);
        _producto.ValueMember = nameof(ProductoDTO.Id);
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        _grid.DataSource = await _movimientoService.GetByAlmacenAndFechaAsync(_almacenId, DateTime.Today);
    }

    private async Task CreateAsync()
    {
        await _movimientoService.CreateAsync(new MovimientoDTO
        {
            AlmacenId = _almacenId,
            ProductoId = _producto.SelectedValue is int id ? id : 0,
            TipoMovimiento = (int)(_tipo.SelectedItem is TipoMovimiento selected ? selected : TipoMovimiento.Entrada),
            Cantidad = (int)_cantidad.Value,
            Motivo = _motivo.Text
        });
        _motivo.Clear();
        await InitializeAsync();
    }

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, Margin = new Padding(12, 0, 0, 0) };
        button.Click += async (_, _) => await RunSafeAsync(action);
        return button;
    }

    private static async Task RunSafeAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
