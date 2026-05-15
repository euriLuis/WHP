using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormAlmacenes : Form
{
    private readonly IAlmacenService _service;
    private readonly DataGridView _grid = new();
    private readonly TextBox _nombre = new();
    private readonly TextBox _descripcion = new();
    private readonly TextBox _ubicacion = new();
    private AlmacenDTO? _selected;

    public FormAlmacenes(IServiceProvider serviceProvider)
    {
        _service = serviceProvider.GetRequiredService<IAlmacenService>();
        BuildUi();
        Load += async (_, _) => await LoadDataAsync();
    }

    private void BuildUi()
    {
        Text = "Almacenes";
        Size = new Size(780, 460);
        StartPosition = FormStartPosition.CenterParent;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var form = new TableLayoutPanel { Dock = DockStyle.Top, RowCount = 7, ColumnCount = 1, AutoSize = true };
        form.Controls.Add(new Label { Text = "Nombre" });
        form.Controls.Add(_nombre);
        form.Controls.Add(new Label { Text = "Descripcion" });
        form.Controls.Add(_descripcion);
        form.Controls.Add(new Label { Text = "Ubicacion" });
        form.Controls.Add(_ubicacion);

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

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += async (_, _) => await RunSafeAsync(action);
        return button;
    }

    private async Task LoadDataAsync()
    {
        _grid.DataSource = await _service.GetAllAsync();
    }

    private async Task CreateAsync()
    {
        await _service.CreateAsync(new AlmacenDTO { Nombre = _nombre.Text, Descripcion = _descripcion.Text, Ubicacion = _ubicacion.Text });
        Clear();
        await LoadDataAsync();
    }

    private async Task UpdateAsync()
    {
        if (_selected is null)
            return;
        await _service.UpdateAsync(_selected.Id, new AlmacenDTO { Nombre = _nombre.Text, Descripcion = _descripcion.Text, Ubicacion = _ubicacion.Text });
        Clear();
        await LoadDataAsync();
    }

    private async Task DeleteAsync()
    {
        if (_selected is null)
            return;
        await _service.DeleteAsync(_selected.Id);
        Clear();
        await LoadDataAsync();
    }

    private void SelectRow(int rowIndex)
    {
        if (rowIndex < 0 || _grid.Rows[rowIndex].DataBoundItem is not AlmacenDTO almacen)
            return;
        _selected = almacen;
        _nombre.Text = almacen.Nombre;
        _descripcion.Text = almacen.Descripcion;
        _ubicacion.Text = almacen.Ubicacion;
    }

    private void Clear()
    {
        _selected = null;
        _nombre.Clear();
        _descripcion.Clear();
        _ubicacion.Clear();
    }

    private static async Task RunSafeAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
