using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Presentation.Forms;

public class FormPrincipal : Form
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IAlmacenService _almacenService;
    private readonly ComboBox _comboAlmacenes = new();
    private readonly Label _status = new();
    private List<AlmacenDTO> _almacenes = new();

    public FormPrincipal(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _almacenService = serviceProvider.GetRequiredService<IAlmacenService>();
        BuildUi();
        Load += async (_, _) => await LoadAlmacenesAsync();
    }

    private void BuildUi()
    {
        Text = "Inventario Multi-Almacen";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(780, 480);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 4, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        root.Controls.Add(new Label
        {
            Text = "Sistema de Gestion de Inventarios Multi-Almacen",
            Dock = DockStyle.Fill,
            Font = new Font(Font.FontFamily, 16, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var selector = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        selector.Controls.Add(new Label { Text = "Almacen de trabajo", AutoSize = true, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0, 8, 8, 0) });
        _comboAlmacenes.DropDownStyle = ComboBoxStyle.DropDownList;
        _comboAlmacenes.Width = 280;
        selector.Controls.Add(_comboAlmacenes);
        var refresh = new Button { Text = "Actualizar", Width = 100 };
        refresh.Click += async (_, _) => await LoadAlmacenesAsync();
        selector.Controls.Add(refresh);
        root.Controls.Add(selector, 0, 1);

        var menu = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3 };
        for (var i = 0; i < 3; i++)
            menu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        for (var i = 0; i < 3; i++)
            menu.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

        AddMenuButton(menu, "Almacenes", 0, 0, () => new FormAlmacenes(_serviceProvider).ShowDialog(this));
        AddMenuButton(menu, "Categorias", 1, 0, () => OpenWithAlmacen(id => new FormCategorias(_serviceProvider, id).ShowDialog(this)));
        AddMenuButton(menu, "Productos", 2, 0, () => OpenWithAlmacen(id => new FormProductos(_serviceProvider, id).ShowDialog(this)));
        AddMenuButton(menu, "Movimientos", 0, 1, () => OpenWithAlmacen(id => new FormMovimientos(_serviceProvider, id).ShowDialog(this)));
        AddMenuButton(menu, "Transferencias", 1, 1, () => new FormTransferencias(_serviceProvider).ShowDialog(this));
        AddMenuButton(menu, "Reportes", 2, 1, () => OpenWithAlmacen(id => new FormReportes(_serviceProvider, id).ShowDialog(this)));
        AddMenuButton(menu, "Cierre de caja", 0, 2, () => OpenWithAlmacen(id => new FormCierreCaja(_serviceProvider, id).ShowDialog(this)));
        root.Controls.Add(menu, 0, 2);

        _status.Dock = DockStyle.Fill;
        _status.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_status, 0, 3);
        Controls.Add(root);
    }

    private static void AddMenuButton(TableLayoutPanel menu, string text, int column, int row, Action action)
    {
        var baseFont = SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont;
        var button = new Button { Text = text, Dock = DockStyle.Fill, Margin = new Padding(8), Font = new Font(baseFont.FontFamily, 11, FontStyle.Bold) };
        button.Click += (_, _) => action();
        menu.Controls.Add(button, column, row);
    }

    private async Task LoadAlmacenesAsync()
    {
        _almacenes = await _almacenService.GetAllActiveAsync();
        _comboAlmacenes.DataSource = null;
        _comboAlmacenes.DataSource = _almacenes;
        _comboAlmacenes.DisplayMember = nameof(AlmacenDTO.Nombre);
        _comboAlmacenes.ValueMember = nameof(AlmacenDTO.Id);
        _status.Text = _almacenes.Count == 0 ? "Cree un almacen para comenzar." : $"Almacenes activos: {_almacenes.Count}";
    }

    private int? SelectedAlmacenId()
    {
        return _comboAlmacenes.SelectedItem is AlmacenDTO almacen ? almacen.Id : null;
    }

    private void OpenWithAlmacen(Action<int> open)
    {
        var almacenId = SelectedAlmacenId();
        if (almacenId is null)
        {
            MessageBox.Show(this, "Seleccione un almacen.", "Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        open(almacenId.Value);
    }
}
