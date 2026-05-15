using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormReportes : Form
{
    private readonly int _almacenId;
    private readonly IProductoService _productoService;
    private readonly IMovimientoService _movimientoService;
    private readonly DateTimePicker _fecha = new() { Width = 140 };
    private readonly Label _recaudacion = new() { AutoSize = true, Padding = new Padding(12, 8, 0, 0) };
    private readonly DataGridView _grid = new();

    public FormReportes(IServiceProvider serviceProvider, int almacenId)
    {
        _almacenId = almacenId;
        _productoService = serviceProvider.GetRequiredService<IProductoService>();
        _movimientoService = serviceProvider.GetRequiredService<IMovimientoService>();
        BuildUi();
        Load += async (_, _) => await LoadMovimientosAsync();
    }

    private void BuildUi()
    {
        Text = "Reportes";
        Size = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill };
        toolbar.Controls.Add(new Label { Text = "Fecha", Padding = new Padding(0, 8, 0, 0) });
        toolbar.Controls.Add(_fecha);
        toolbar.Controls.Add(Button("Movimientos", async () => await LoadMovimientosAsync()));
        toolbar.Controls.Add(Button("Stock bajo", async () => await LoadLowStockAsync()));
        toolbar.Controls.Add(_recaudacion);
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(_grid, 0, 1);
        Controls.Add(root);
    }

    private async Task LoadMovimientosAsync()
    {
        _grid.DataSource = await _movimientoService.GetByAlmacenAndFechaAsync(_almacenId, _fecha.Value);
        var total = await _movimientoService.GetRecaudacionDiariaAsync(_almacenId, _fecha.Value);
        _recaudacion.Text = $"Recaudacion: {total:C2}";
    }

    private async Task LoadLowStockAsync()
    {
        _grid.DataSource = await _productoService.GetLowStockAsync(_almacenId);
        _recaudacion.Text = "Productos con stock bajo";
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
