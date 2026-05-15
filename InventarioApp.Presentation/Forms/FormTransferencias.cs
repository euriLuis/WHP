using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormTransferencias : Form
{
    private readonly IAlmacenService _almacenService;
    private readonly IProductoService _productoService;
    private readonly ITransferenciaService _transferenciaService;
    private readonly ComboBox _origen = new();
    private readonly ComboBox _destino = new();
    private readonly ComboBox _producto = new();
    private readonly NumericUpDown _cantidad = new() { Minimum = 1, Maximum = 1000000, Width = 120 };
    private readonly NumericUpDown _precio = new() { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Width = 120 };
    private readonly TextBox _observaciones = new() { Width = 220 };
    private readonly DataGridView _grid = new();
    private TransferenciaDTO? _selected;

    public FormTransferencias(IServiceProvider serviceProvider)
    {
        _almacenService = serviceProvider.GetRequiredService<IAlmacenService>();
        _productoService = serviceProvider.GetRequiredService<IProductoService>();
        _transferenciaService = serviceProvider.GetRequiredService<ITransferenciaService>();
        BuildUi();
        Load += async (_, _) => await InitializeAsync();
    }

    private void BuildUi()
    {
        Text = "Transferencias";
        Size = new Size(980, 540);
        StartPosition = FormStartPosition.CenterParent;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 2 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        foreach (var combo in new[] { _origen, _destino, _producto })
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Width = 190;
        }
        _origen.SelectedIndexChanged += async (_, _) => await LoadProductosAsync();

        var form = new FlowLayoutPanel { Dock = DockStyle.Fill };
        form.Controls.Add(new Label { Text = "Origen", Padding = new Padding(0, 8, 0, 0) });
        form.Controls.Add(_origen);
        form.Controls.Add(new Label { Text = "Destino", Padding = new Padding(8, 8, 0, 0) });
        form.Controls.Add(_destino);
        form.Controls.Add(new Label { Text = "Producto", Padding = new Padding(8, 8, 0, 0) });
        form.Controls.Add(_producto);
        form.Controls.Add(new Label { Text = "Cantidad", Padding = new Padding(8, 8, 0, 0) });
        form.Controls.Add(_cantidad);
        form.Controls.Add(new Label { Text = "Precio", Padding = new Padding(8, 8, 0, 0) });
        form.Controls.Add(_precio);
        form.Controls.Add(new Label { Text = "Obs.", Padding = new Padding(8, 8, 0, 0) });
        form.Controls.Add(_observaciones);
        form.Controls.Add(Button("Crear", async () => await CreateAsync()));
        form.Controls.Add(Button("Recibir", async () => await ReceiveAsync()));
        form.Controls.Add(Button("Rechazar", async () => await RejectAsync()));

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.CellClick += (_, e) => SelectRow(e.RowIndex);
        root.Controls.Add(form, 0, 0);
        root.Controls.Add(_grid, 0, 1);
        Controls.Add(root);
    }

    private async Task InitializeAsync()
    {
        var almacenes = await _almacenService.GetAllActiveAsync();
        _origen.DataSource = almacenes.ToList();
        _origen.DisplayMember = nameof(AlmacenDTO.Nombre);
        _origen.ValueMember = nameof(AlmacenDTO.Id);
        _destino.DataSource = almacenes.ToList();
        _destino.DisplayMember = nameof(AlmacenDTO.Nombre);
        _destino.ValueMember = nameof(AlmacenDTO.Id);
        await LoadProductosAsync();
        await LoadDataAsync();
    }

    private async Task LoadProductosAsync()
    {
        if (_origen.SelectedValue is int almacenId)
        {
            _producto.DataSource = await _productoService.GetByAlmacenAsync(almacenId);
            _producto.DisplayMember = nameof(ProductoDTO.Nombre);
            _producto.ValueMember = nameof(ProductoDTO.Id);
        }
    }

    private async Task LoadDataAsync() => _grid.DataSource = await _transferenciaService.GetPendientesAsync();

    private async Task CreateAsync()
    {
        await _transferenciaService.CreateAsync(new TransferenciaDTO
        {
            AlmacenOrigen = _origen.SelectedValue is int origen ? origen : 0,
            AlmacenDestino = _destino.SelectedValue is int destino ? destino : 0,
            ProductoId = _producto.SelectedValue is int producto ? producto : 0,
            Cantidad = (int)_cantidad.Value,
            PrecioUnitario = _precio.Value,
            Observaciones = _observaciones.Text
        });
        await LoadDataAsync();
    }

    private async Task ReceiveAsync()
    {
        if (_selected is null) return;
        await _transferenciaService.ReceiveAsync(_selected.Id);
        await InitializeAsync();
    }

    private async Task RejectAsync()
    {
        if (_selected is null) return;
        await _transferenciaService.RejectAsync(_selected.Id);
        await InitializeAsync();
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex >= 0 && _grid.Rows[rowIndex].DataBoundItem is TransferenciaDTO transferencia)
            _selected = transferencia;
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
