using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormProductos : Form
{
    private readonly int _almacenId;
    private readonly IProductoService _productoService;
    private readonly ICategoriaService _categoriaService;
    private readonly DataGridView _grid = new();
    private readonly ComboBox _categoria = new();
    private readonly TextBox _codigo = new();
    private readonly TextBox _codigoBarras = new();
    private readonly TextBox _nombre = new();
    private readonly TextBox _descripcion = new();
    private readonly NumericUpDown _costo = NumberBox(0, 1000000);
    private readonly NumericUpDown _venta = NumberBox(0, 1000000);
    private readonly NumericUpDown _stock = NumberBox(0, 1000000);
    private readonly NumericUpDown _stockMinimo = NumberBox(0, 1000000);
    private ProductoDTO? _selected;

    public FormProductos(IServiceProvider serviceProvider, int almacenId)
    {
        _almacenId = almacenId;
        _productoService = serviceProvider.GetRequiredService<IProductoService>();
        _categoriaService = serviceProvider.GetRequiredService<ICategoriaService>();
        BuildUi();
        Load += async (_, _) => await InitializeAsync();
    }

    private void BuildUi()
    {
        Text = "Productos";
        Size = new Size(980, 560);
        StartPosition = FormStartPosition.CenterParent;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var form = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };
        AddField(form, "Categoria", _categoria);
        AddField(form, "Codigo", _codigo);
        AddField(form, "Codigo de barras", _codigoBarras);
        AddField(form, "Nombre", _nombre);
        AddField(form, "Descripcion", _descripcion);
        AddField(form, "Precio costo", _costo);
        AddField(form, "Precio venta", _venta);
        AddField(form, "Stock inicial", _stock);
        AddField(form, "Stock minimo", _stockMinimo);
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.Add(Button("Nuevo", async () => await CreateAsync()));
        buttons.Controls.Add(Button("Actualizar", async () => await UpdateAsync()));
        buttons.Controls.Add(Button("Eliminar", async () => await DeleteAsync()));
        form.Controls.Add(buttons);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.CellClick += (_, e) => SelectRow(e.RowIndex);

        root.Controls.Add(form, 0, 0);
        root.Controls.Add(_grid, 1, 0);
        Controls.Add(root);
    }

    private async Task InitializeAsync()
    {
        var categorias = await _categoriaService.GetByAlmacenAsync(_almacenId);
        _categoria.DataSource = categorias;
        _categoria.DisplayMember = nameof(CategoriaDTO.Nombre);
        _categoria.ValueMember = nameof(CategoriaDTO.Id);
        await LoadDataAsync();
    }

    private async Task LoadDataAsync() => _grid.DataSource = await _productoService.GetByAlmacenAsync(_almacenId);

    private async Task CreateAsync()
    {
        await _productoService.CreateAsync(BuildDto(includeStock: true));
        Clear();
        await LoadDataAsync();
    }

    private async Task UpdateAsync()
    {
        if (_selected is null) return;
        await _productoService.UpdateAsync(_selected.Id, BuildDto(includeStock: false));
        Clear();
        await LoadDataAsync();
    }

    private async Task DeleteAsync()
    {
        if (_selected is null) return;
        await _productoService.DeleteAsync(_selected.Id);
        Clear();
        await LoadDataAsync();
    }

    private ProductoDTO BuildDto(bool includeStock)
    {
        return new ProductoDTO
        {
            AlmacenId = _almacenId,
            CategoriaId = _categoria.SelectedValue is int id ? id : 0,
            Codigo = _codigo.Text,
            CodigoBarras = _codigoBarras.Text,
            Nombre = _nombre.Text,
            Descripcion = _descripcion.Text,
            PrecioCosto = _costo.Value,
            PrecioVenta = _venta.Value,
            Stock = includeStock ? (int)_stock.Value : _selected?.Stock ?? 0,
            StockMinimo = (int)_stockMinimo.Value
        };
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex < 0 || _grid.Rows[rowIndex].DataBoundItem is not ProductoDTO producto) return;
        _selected = producto;
        _categoria.SelectedValue = producto.CategoriaId;
        _codigo.Text = producto.Codigo;
        _codigoBarras.Text = producto.CodigoBarras ?? string.Empty;
        _nombre.Text = producto.Nombre;
        _descripcion.Text = producto.Descripcion;
        _costo.Value = producto.PrecioCosto;
        _venta.Value = producto.PrecioVenta;
        _stock.Value = producto.Stock;
        _stockMinimo.Value = producto.StockMinimo;
        _codigo.Enabled = false;
        _stock.Enabled = false;
    }

    private void Clear()
    {
        _selected = null;
        foreach (var control in new TextBox[] { _codigo, _codigoBarras, _nombre, _descripcion })
            control.Clear();
        _costo.Value = 0;
        _venta.Value = 0;
        _stock.Value = 0;
        _stockMinimo.Value = 0;
        _codigo.Enabled = true;
        _stock.Enabled = true;
    }

    private static void AddField(TableLayoutPanel form, string label, Control control)
    {
        control.Width = 260;
        form.Controls.Add(new Label { Text = label, AutoSize = true });
        form.Controls.Add(control);
    }

    private static NumericUpDown NumberBox(decimal min, decimal max) => new() { Minimum = min, Maximum = max, DecimalPlaces = 2, Width = 260 };

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += async (_, _) => await RunSafeAsync(action);
        return button;
    }

    private static async Task RunSafeAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
