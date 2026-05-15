using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormCategorias : Form
{
    private readonly int _almacenId;
    private readonly ICategoriaService _service;
    private readonly DataGridView _grid = new();
    private readonly TextBox _nombre = new();
    private readonly TextBox _descripcion = new();
    private CategoriaDTO? _selected;

    public FormCategorias(IServiceProvider serviceProvider, int almacenId)
    {
        _almacenId = almacenId;
        _service = serviceProvider.GetRequiredService<ICategoriaService>();
        BuildUi();
        Load += async (_, _) => await LoadDataAsync();
    }

    private void BuildUi()
    {
        Text = "Categorias";
        Size = new Size(720, 420);
        StartPosition = FormStartPosition.CenterParent;
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var form = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown, AutoSize = true };
        form.Controls.Add(new Label { Text = "Nombre" });
        form.Controls.Add(_nombre);
        form.Controls.Add(new Label { Text = "Descripcion" });
        form.Controls.Add(_descripcion);
        form.Controls.Add(Button("Nueva", async () => await CreateAsync()));
        form.Controls.Add(Button("Actualizar", async () => await UpdateAsync()));
        form.Controls.Add(Button("Eliminar", async () => await DeleteAsync()));
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.CellClick += (_, e) => SelectRow(e.RowIndex);
        root.Controls.Add(form, 0, 0);
        root.Controls.Add(_grid, 1, 0);
        Controls.Add(root);
    }

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, Width = 130 };
        button.Click += async (_, _) => await RunSafeAsync(action);
        return button;
    }

    private async Task LoadDataAsync() => _grid.DataSource = await _service.GetByAlmacenAsync(_almacenId);

    private async Task CreateAsync()
    {
        await _service.CreateAsync(new CategoriaDTO { AlmacenId = _almacenId, Nombre = _nombre.Text, Descripcion = _descripcion.Text });
        Clear();
        await LoadDataAsync();
    }

    private async Task UpdateAsync()
    {
        if (_selected is null) return;
        await _service.UpdateAsync(_selected.Id, new CategoriaDTO { AlmacenId = _almacenId, Nombre = _nombre.Text, Descripcion = _descripcion.Text });
        Clear();
        await LoadDataAsync();
    }

    private async Task DeleteAsync()
    {
        if (_selected is null) return;
        await _service.DeleteAsync(_selected.Id);
        Clear();
        await LoadDataAsync();
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex < 0 || _grid.Rows[rowIndex].DataBoundItem is not CategoriaDTO categoria) return;
        _selected = categoria;
        _nombre.Text = categoria.Nombre;
        _descripcion.Text = categoria.Descripcion;
    }

    private void Clear()
    {
        _selected = null;
        _nombre.Clear();
        _descripcion.Clear();
    }

    private static async Task RunSafeAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
