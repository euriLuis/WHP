# 🏭 SISTEMA DE GESTIÓN DE INVENTARIOS - PARTE 2

## Continuación: Servicios Restantes, UI y Testing

---

## FASE 4: APPLICATION LAYER (Continuación)

### 📌 Services - TransferenciaService

**Archivo:** `InventarioApp.Application/Services/TransferenciaService.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Application.Services
{
    public interface ITransferenciaService
    {
        Task<TransferenciaDTO> CreateAsync(TransferenciaDTO dto);
        Task<TransferenciaDTO> ReceiveAsync(int id);
        Task<TransferenciaDTO> RejectAsync(int id);
        Task<List<TransferenciaDTO>> GetPendientesAsync();
        Task<List<TransferenciaDTO>> GetByAlmacenOrigenAsync(int almacenOrigen);
        Task<List<TransferenciaDTO>> GetByAlmacenDestinoAsync(int almacenDestino);
        Task<List<TransferenciaDTO>> GetByFechaAsync(DateTime fecha);
        Task<TransferenciaDTO> GetByIdAsync(int id);
    }

    public class TransferenciaService : ITransferenciaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMovimientoService _movimientoService;
        private readonly IProductoService _productoService;

        public TransferenciaService(IUnitOfWork unitOfWork, IMovimientoService movimientoService, IProductoService productoService)
        {
            _unitOfWork = unitOfWork;
            _movimientoService = movimientoService;
            _productoService = productoService;
        }

        public async Task<TransferenciaDTO> CreateAsync(TransferenciaDTO dto)
        {
            // Validar almacenes
            var almacenOrigen = await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenOrigen);
            var almacenDestino = await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenDestino);
            if (almacenOrigen == null || almacenDestino == null)
                throw new KeyNotFoundException("Almacenes inválidos");

            // Validar producto
            var producto = await _unitOfWork.Productos.GetByIdAsync(dto.ProductoId);
            if (producto == null || producto.Stock < dto.Cantidad)
                throw new InvalidOperationException("Stock insuficiente");

            var transferencia = new Transferencia
            {
                AlmacenOrigen = dto.AlmacenOrigen,
                AlmacenDestino = dto.AlmacenDestino,
                ProductoId = dto.ProductoId,
                Cantidad = dto.Cantidad,
                PrecioUnitario = dto.PrecioUnitario,
                MontoTotal = dto.Cantidad * dto.PrecioUnitario,
                Fecha = DateTime.Now,
                Estado = EstadoTransferencia.Pendiente,
                Observaciones = dto.Observaciones
            };

            await _unitOfWork.Transferencias.AddAsync(transferencia);
            await _unitOfWork.SaveChangesAsync();

            return await MapToDTOAsync(transferencia);
        }

        public async Task<TransferenciaDTO> ReceiveAsync(int id)
        {
            var transferencia = await _unitOfWork.Transferencias.GetByIdAsync(id);
            if (transferencia == null)
                throw new KeyNotFoundException($"Transferencia {id} no encontrada");

            if (transferencia.Estado != EstadoTransferencia.Pendiente)
                throw new InvalidOperationException("Solo se pueden recibir transferencias pendientes");

            // Registrar salida en almacén origen (ya se dedujo stock al crear)
            var movimientoSalida = new MovimientoDTO
            {
                AlmacenId = transferencia.AlmacenOrigen,
                ProductoId = transferencia.ProductoId,
                TipoMovimiento = (int)TipoMovimiento.Salida,
                Cantidad = transferencia.Cantidad,
                Motivo = $"Transferencia a {await GetAlmacenNombreAsync(transferencia.AlmacenDestino)}"
            };
            await _movimientoService.CreateAsync(movimientoSalida);

            // Registrar entrada en almacén destino
            var movimientoEntrada = new MovimientoDTO
            {
                AlmacenId = transferencia.AlmacenDestino,
                ProductoId = transferencia.ProductoId,
                TipoMovimiento = (int)TipoMovimiento.Entrada,
                Cantidad = transferencia.Cantidad,
                Motivo = $"Transferencia desde {await GetAlmacenNombreAsync(transferencia.AlmacenOrigen)}"
            };
            await _movimientoService.CreateAsync(movimientoEntrada);

            transferencia.Estado = EstadoTransferencia.Recibida;
            transferencia.FechaRecepcion = DateTime.Now;

            _unitOfWork.Transferencias.Update(transferencia);
            await _unitOfWork.SaveChangesAsync();

            return await MapToDTOAsync(transferencia);
        }

        public async Task<TransferenciaDTO> RejectAsync(int id)
        {
            var transferencia = await _unitOfWork.Transferencias.GetByIdAsync(id);
            if (transferencia == null)
                throw new KeyNotFoundException($"Transferencia {id} no encontrada");

            // Devolver stock al origen
            await _productoService.AumentarStockAsync(transferencia.ProductoId, transferencia.Cantidad);

            transferencia.Estado = EstadoTransferencia.Rechazada;
            _unitOfWork.Transferencias.Update(transferencia);
            await _unitOfWork.SaveChangesAsync();

            return await MapToDTOAsync(transferencia);
        }

        public async Task<List<TransferenciaDTO>> GetPendientesAsync()
        {
            var transferencias = await _unitOfWork.Transferencias.GetPendientesAsync();
            var tasks = transferencias.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<TransferenciaDTO>> GetByAlmacenOrigenAsync(int almacenOrigen)
        {
            var transferencias = await _unitOfWork.Transferencias.GetByAlmacenOrigenAsync(almacenOrigen);
            var tasks = transferencias.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<TransferenciaDTO>> GetByAlmacenDestinoAsync(int almacenDestino)
        {
            var transferencias = await _unitOfWork.Transferencias.GetByAlmacenDestinoAsync(almacenDestino);
            var tasks = transferencias.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<TransferenciaDTO>> GetByFechaAsync(DateTime fecha)
        {
            var transferencias = await _unitOfWork.Transferencias.GetByFechaAsync(fecha);
            var tasks = transferencias.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<TransferenciaDTO> GetByIdAsync(int id)
        {
            var transferencia = await _unitOfWork.Transferencias.GetByIdAsync(id);
            return transferencia == null ? null : await MapToDTOAsync(transferencia);
        }

        private async Task<string> GetAlmacenNombreAsync(int almacenId)
        {
            var almacen = await _unitOfWork.Almacenes.GetByIdAsync(almacenId);
            return almacen?.Nombre ?? "Desconocido";
        }

        private async Task<TransferenciaDTO> MapToDTOAsync(Transferencia transferencia)
        {
            var almacenOrigen = await _unitOfWork.Almacenes.GetByIdAsync(transferencia.AlmacenOrigen);
            var almacenDestino = await _unitOfWork.Almacenes.GetByIdAsync(transferencia.AlmacenDestino);
            var producto = await _unitOfWork.Productos.GetByIdAsync(transferencia.ProductoId);

            return new TransferenciaDTO
            {
                Id = transferencia.Id,
                AlmacenOrigen = transferencia.AlmacenOrigen,
                AlmacenDestino = transferencia.AlmacenDestino,
                ProductoId = transferencia.ProductoId,
                Cantidad = transferencia.Cantidad,
                PrecioUnitario = transferencia.PrecioUnitario,
                MontoTotal = transferencia.MontoTotal,
                Fecha = transferencia.Fecha,
                FechaRecepcion = transferencia.FechaRecepcion,
                Estado = (int)transferencia.Estado,
                Observaciones = transferencia.Observaciones,
                AlmacenOrigenNombre = almacenOrigen?.Nombre ?? "N/A",
                AlmacenDestinoNombre = almacenDestino?.Nombre ?? "N/A",
                ProductoNombre = producto?.Nombre ?? "N/A"
            };
        }
    }
}
```

### 📌 Services - InventarioPorVariacionService

**Archivo:** `InventarioApp.Application/Services/InventarioPorVariacionService.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Application.Services
{
    public interface IInventarioPorVariacionService
    {
        Task<InventarioPorVariacionDTO> GetOrCreateAsync(int almacenId, int productoId, DateTime fecha);
        Task<InventarioPorVariacionDTO> UpdateAsync(int almacenId, int productoId, DateTime fecha, int? stockFinal);
        Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
        Task<InventarioPorVariacionDTO> CalculateAsync(int almacenId, int productoId, DateTime fecha);
    }

    public class InventarioPorVariacionService : IInventarioPorVariacionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventarioPorVariacionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InventarioPorVariacionDTO> GetOrCreateAsync(int almacenId, int productoId, DateTime fecha)
        {
            var ipv = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha);
            
            if (ipv == null)
            {
                ipv = await CalculateAsync(almacenId, productoId, fecha);
            }

            return MapToDTO(ipv);
        }

        public async Task<InventarioPorVariacionDTO> UpdateAsync(int almacenId, int productoId, DateTime fecha, int? stockFinal)
        {
            var ipv = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha);
            
            if (ipv == null)
            {
                ipv = await CalculateAsync(almacenId, productoId, fecha);
            }

            if (stockFinal.HasValue)
            {
                ipv.StockFinal = stockFinal.Value;
            }

            _unitOfWork.InventariosPorVariacion.Update(ipv);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(ipv);
        }

        public async Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var inventarios = await _unitOfWork.InventariosPorVariacion.GetByAlmacenAndFechaAsync(almacenId, fecha);
            return inventarios.Select(MapToDTO).ToList();
        }

        public async Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var inventarios = await _unitOfWork.InventariosPorVariacion.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin);
            return inventarios.Select(MapToDTO).ToList();
        }

        public async Task<InventarioPorVariacionDTO> CalculateAsync(int almacenId, int productoId, DateTime fecha)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(productoId);
            if (producto == null)
                throw new KeyNotFoundException($"Producto {productoId} no encontrado");

            // Obtener movimientos del día
            var movimientos = await _unitOfWork.Movimientos.GetByAlmacenAndFechaAsync(almacenId, fecha);
            var movimientosProducto = movimientos.Where(m => m.ProductoId == productoId).ToList();

            // Calcular totales
            var entradas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Entrada).Sum(m => m.Cantidad);
            var salidas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Salida).Sum(m => m.Cantidad);
            var mermas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Merma).Sum(m => m.Cantidad);

            // Stock inicial = stock final del día anterior
            var stockInicial = producto.Stock - entradas + salidas + mermas;

            // Recaudación = Salidas * PrecioVenta
            var recaudacion = salidas * producto.PrecioVenta;

            var ipv = new InventarioPorVariacion
            {
                AlmacenId = almacenId,
                ProductoId = productoId,
                Fecha = fecha.Date,
                StockInicial = Math.Max(0, stockInicial),
                Entradas = entradas,
                Salidas = salidas,
                Mermas = mermas,
                Recaudacion = recaudacion
            };

            // Verificar si ya existe para hoy
            var existente = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha);
            if (existente != null)
            {
                existente.Entradas = entradas;
                existente.Salidas = salidas;
                existente.Mermas = mermas;
                existente.Recaudacion = recaudacion;
                _unitOfWork.InventariosPorVariacion.Update(existente);
                return existente;
            }

            await _unitOfWork.InventariosPorVariacion.AddAsync(ipv);
            await _unitOfWork.SaveChangesAsync();

            return ipv;
        }

        private InventarioPorVariacionDTO MapToDTO(InventarioPorVariacion ipv)
        {
            return new InventarioPorVariacionDTO
            {
                Id = ipv.Id,
                AlmacenId = ipv.AlmacenId,
                ProductoId = ipv.ProductoId,
                Fecha = ipv.Fecha,
                StockInicial = ipv.StockInicial,
                Entradas = ipv.Entradas,
                Salidas = ipv.Salidas,
                Mermas = ipv.Mermas,
                StockFinal = ipv.StockFinal,
                Recaudacion = ipv.Recaudacion,
                ProductoNombre = ipv.Producto?.Nombre ?? "N/A"
            };
        }
    }
}
```

### 📌 Services - CierreCajaService

**Archivo:** `InventarioApp.Application/Services/CierreCajaService.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Application.Services
{
    public interface ICierreCajaService
    {
        Task<CierreCajaDTO> CreateAsync(int almacenId, DateTime fecha);
        Task<CierreCajaDTO> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<CierreCajaDTO> CloseCajaAsync(int id, decimal efectivoRecogido, string observaciones);
        Task<CierreCajaDTO> AddDeudaAsync(int cierreCajaId, int productoId, int cantidad, string clienteNombre);
        Task<CierreCajaDTO> RemoveDeudaAsync(int deudaId);
        Task<List<CierreCajaDTO>> GetByAlmacenAsync(int almacenId);
        Task<List<CierreCajaDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
    }

    public class CierreCajaService : ICierreCajaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CierreCajaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CierreCajaDTO> CreateAsync(int almacenId, DateTime fecha)
        {
            // Verificar si ya existe cierre para hoy
            var existente = await _unitOfWork.CierresCaja.GetByAlmacenAndFechaAsync(almacenId, fecha);
            if (existente != null)
                throw new InvalidOperationException("Ya existe un cierre de caja para esta fecha");

            // Calcular recaudación del día
            var recaudacion = await _unitOfWork.Movimientos.GetRecaudacionDiariaAsync(almacenId, fecha);

            var cierreCaja = new CierreCaja
            {
                AlmacenId = almacenId,
                FechaCierre = fecha.Date,
                RecaudacionCalculada = recaudacion,
                Estado = EstadoCierreCaja.Abierto
            };

            await _unitOfWork.CierresCaja.AddAsync(cierreCaja);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(cierreCaja);
        }

        public async Task<CierreCajaDTO> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var cierreCaja = await _unitOfWork.CierresCaja.GetByAlmacenAndFechaAsync(almacenId, fecha);
            return cierreCaja == null ? null : MapToDTO(cierreCaja);
        }

        public async Task<CierreCajaDTO> CloseCajaAsync(int id, decimal efectivoRecogido, string observaciones)
        {
            var cierreCaja = await _unitOfWork.CierresCaja.GetByIdAsync(id);
            if (cierreCaja == null)
                throw new KeyNotFoundException($"Cierre de caja {id} no encontrado");

            if (cierreCaja.Estado != EstadoCierreCaja.Abierto)
                throw new InvalidOperationException("Solo se pueden cerrar cajas abiertas");

            cierreCaja.EfectivoRecogido = efectivoRecogido;
            cierreCaja.Diferencia = cierreCaja.RecaudacionCalculada - efectivoRecogido;
            cierreCaja.Observaciones = observaciones;
            cierreCaja.Estado = EstadoCierreCaja.Cerrado;

            _unitOfWork.CierresCaja.Update(cierreCaja);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(cierreCaja);
        }

        public async Task<CierreCajaDTO> AddDeudaAsync(int cierreCajaId, int productoId, int cantidad, string clienteNombre)
        {
            var cierreCaja = await _unitOfWork.CierresCaja.GetByIdAsync(cierreCajaId);
            if (cierreCaja == null)
                throw new KeyNotFoundException($"Cierre de caja {cierreCajaId} no encontrado");

            var producto = await _unitOfWork.Productos.GetByIdAsync(productoId);
            if (producto == null)
                throw new KeyNotFoundException($"Producto {productoId} no encontrado");

            var montoTotal = cantidad * producto.PrecioVenta;

            var deuda = new DeudaCierreCaja
            {
                CierreCajaId = cierreCajaId,
                ProductoId = productoId,
                Cantidad = cantidad,
                MontoTotal = montoTotal,
                ClienteNombre = clienteNombre
            };

            cierreCaja.Deudas.Add(deuda);
            _unitOfWork.CierresCaja.Update(cierreCaja);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(cierreCaja);
        }

        public async Task<CierreCajaDTO> RemoveDeudaAsync(int deudaId)
        {
            var deuda = await _unitOfWork.CierresCaja.FirstOrDefaultAsync(cc => cc.Deudas.Any(d => d.Id == deudaId));
            if (deuda == null)
                throw new KeyNotFoundException("Deuda no encontrada");

            var deudaRemove = deuda.Deudas.FirstOrDefault(d => d.Id == deudaId);
            if (deudaRemove != null)
            {
                deuda.Deudas.Remove(deudaRemove);
                _unitOfWork.CierresCaja.Update(deuda);
                await _unitOfWork.SaveChangesAsync();
            }

            return MapToDTO(deuda);
        }

        public async Task<List<CierreCajaDTO>> GetByAlmacenAsync(int almacenId)
        {
            var cierres = await _unitOfWork.CierresCaja.GetByAlmacenAsync(almacenId);
            return cierres.Select(MapToDTO).ToList();
        }

        public async Task<List<CierreCajaDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var cierres = await _unitOfWork.CierresCaja.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin);
            return cierres.Select(MapToDTO).ToList();
        }

        private CierreCajaDTO MapToDTO(CierreCaja cierreCaja)
        {
            return new CierreCajaDTO
            {
                Id = cierreCaja.Id,
                AlmacenId = cierreCaja.AlmacenId,
                FechaCierre = cierreCaja.FechaCierre,
                RecaudacionCalculada = cierreCaja.RecaudacionCalculada,
                EfectivoRecogido = cierreCaja.EfectivoRecogido,
                Diferencia = cierreCaja.Diferencia,
                Observaciones = cierreCaja.Observaciones,
                Estado = (int)cierreCaja.Estado,
                Deudas = cierreCaja.Deudas.Select(d => new DeudaCierreCajaDTO
                {
                    Id = d.Id,
                    CierreCajaId = d.CierreCajaId,
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    MontoTotal = d.MontoTotal,
                    ClienteNombre = d.ClienteNombre,
                    Observaciones = d.Observaciones,
                    ProductoNombre = d.Producto?.Nombre ?? "N/A"
                }).ToList()
            };
        }
    }
}
```

### 📌 Dependency Injection Setup

**Archivo:** `InventarioApp.Application/ServiceCollectionExtensions.cs`

```csharp
using InventarioApp.Application.Services;
using InventarioApp.Infrastructure.Data;
using InventarioApp.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Application
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, string connectionString)
        {
            // Database
            services.AddDbContext<InventarioDbContext>(options =>
                options.UseSqlite(connectionString));

            // Repositories & UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));

            // Services
            services.AddScoped<IAlmacenService, AlmacenService>();
            services.AddScoped<IProductoService, ProductoService>();
            services.AddScoped<IMovimientoService, MovimientoService>();
            services.AddScoped<ITransferenciaService, TransferenciaService>();
            services.AddScoped<IInventarioPorVariacionService, InventarioPorVariacionService>();
            services.AddScoped<ICierreCajaService, CierreCajaService>();

            return services;
        }
    }
}
```

### ✔️ Verificación Paso 5

```bash
# Compilar Application
dotnet build InventarioApp.Application/InventarioApp.Application.csproj

# Resultado esperado: Build succeeded
```

---

## FASE 5: PRESENTATION LAYER (UI - Windows Forms)

### 📌 Configurar DbContext en Presentation

**Archivo:** `InventarioApp.Presentation/Program.cs`

```csharp
using InventarioApp.Application;
using InventarioApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace InventarioApp.Presentation
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            // Setup dependency injection
            var services = new ServiceCollection();

            // Configurar base de datos
            var connectionString = @"Data Source=inventario.db";
            services.AddApplicationServices(connectionString);

            ServiceProvider = services.BuildServiceProvider();

            // Crear base de datos si no existe
            using (var scope = ServiceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<InventarioDbContext>();
                dbContext.Database.Migrate();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPrincipal(ServiceProvider));
        }
    }
}
```

### 📌 FormPrincipal (Ventana Principal)

**Archivo:** `InventarioApp.Presentation/Forms/FormPrincipal.cs`

```csharp
using InventarioApp.Application.Services;
using System;
using System.Windows.Forms;

namespace InventarioApp.Presentation.Forms
{
    public partial class FormPrincipal : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAlmacenService _almacenService;
        private int _almacenSeleccionado = -1;

        public FormPrincipal(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _almacenService = serviceProvider.GetService(typeof(IAlmacenService)) as IAlmacenService;
        }

        private async void FormPrincipal_Load(object sender, EventArgs e)
        {
            try
            {
                await CargarAlmacenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task CargarAlmacenes()
        {
            var almacenes = await _almacenService.GetAllActiveAsync();
            comboBoxAlmacenes.DataSource = almacenes;
            comboBoxAlmacenes.DisplayMember = "Nombre";
            comboBoxAlmacenes.ValueMember = "Id";
        }

        private void comboBoxAlmacenes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxAlmacenes.SelectedValue is int almacenId)
            {
                _almacenSeleccionado = almacenId;
                labelAlmacenSeleccionado.Text = $"Almacén: {comboBoxAlmacenes.Text}";
            }
        }

        // Botones de menú
        private void buttonAlmacenes_Click(object sender, EventArgs e)
        {
            var form = new FormAlmacenes(_serviceProvider);
            form.ShowDialog();
        }

        private void buttonProductos_Click(object sender, EventArgs e)
        {
            if (_almacenSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un almacén");
                return;
            }
            var form = new FormProductos(_serviceProvider, _almacenSeleccionado);
            form.ShowDialog();
        }

        private void buttonMovimientos_Click(object sender, EventArgs e)
        {
            if (_almacenSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un almacén");
                return;
            }
            var form = new FormMovimientos(_serviceProvider, _almacenSeleccionado);
            form.ShowDialog();
        }

        private void buttonTransferencias_Click(object sender, EventArgs e)
        {
            if (_almacenSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un almacén");
                return;
            }
            var form = new FormTransferencias(_serviceProvider, _almacenSeleccionado);
            form.ShowDialog();
        }

        private void buttonReportes_Click(object sender, EventArgs e)
        {
            if (_almacenSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un almacén");
                return;
            }
            var form = new FormReportes(_serviceProvider, _almacenSeleccionado);
            form.ShowDialog();
        }

        private void buttonCierreCaja_Click(object sender, EventArgs e)
        {
            if (_almacenSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un almacén");
                return;
            }
            var form = new FormCierreCaja(_serviceProvider, _almacenSeleccionado);
            form.ShowDialog();
        }
    }
}
```

### 📌 FormAlmacenes (CRUD Almacenes)

**Archivo:** `InventarioApp.Presentation/Forms/FormAlmacenes.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InventarioApp.Presentation.Forms
{
    public partial class FormAlmacenes : Form
    {
        private readonly IAlmacenService _almacenService;
        private List<AlmacenDTO> _almacenes;
        private AlmacenDTO _almacenSeleccionado;

        public FormAlmacenes(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _almacenService = serviceProvider.GetService(typeof(IAlmacenService)) as IAlmacenService;
        }

        private async void FormAlmacenes_Load(object sender, EventArgs e)
        {
            try
            {
                await CargarAlmacenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task CargarAlmacenes()
        {
            _almacenes = await _almacenService.GetAllAsync();
            dataGridViewAlmacenes.DataSource = _almacenes;
        }

        private async void buttonNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
                {
                    MessageBox.Show("Ingrese nombre del almacén");
                    return;
                }

                var dto = new AlmacenDTO
                {
                    Nombre = textBoxNombre.Text,
                    Descripcion = textBoxDescripcion.Text,
                    Ubicacion = textBoxUbicacion.Text
                };

                await _almacenService.CreateAsync(dto);
                MessageBox.Show("Almacén creado exitosamente");
                LimpiarFormulario();
                await CargarAlmacenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void buttonActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_almacenSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un almacén");
                    return;
                }

                var dto = new AlmacenDTO
                {
                    Id = _almacenSeleccionado.Id,
                    Nombre = textBoxNombre.Text,
                    Descripcion = textBoxDescripcion.Text,
                    Ubicacion = textBoxUbicacion.Text
                };

                await _almacenService.UpdateAsync(_almacenSeleccionado.Id, dto);
                MessageBox.Show("Almacén actualizado exitosamente");
                LimpiarFormulario();
                await CargarAlmacenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void buttonEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_almacenSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un almacén");
                    return;
                }

                if (MessageBox.Show("¿Está seguro?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    await _almacenService.DeleteAsync(_almacenSeleccionado.Id);
                    MessageBox.Show("Almacén eliminado exitosamente");
                    LimpiarFormulario();
                    await CargarAlmacenes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void dataGridViewAlmacenes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _almacenSeleccionado = _almacenes[e.RowIndex];
                textBoxNombre.Text = _almacenSeleccionado.Nombre;
                textBoxDescripcion.Text = _almacenSeleccionado.Descripcion;
                textBoxUbicacion.Text = _almacenSeleccionado.Ubicacion;
            }
        }

        private void LimpiarFormulario()
        {
            textBoxNombre.Clear();
            textBoxDescripcion.Clear();
            textBoxUbicacion.Clear();
            _almacenSeleccionado = null;
        }
    }
}
```

### 📌 FormProductos (CRUD Productos)

**Archivo:** `InventarioApp.Presentation/Forms/FormProductos.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InventarioApp.Presentation.Forms
{
    public partial class FormProductos : Form
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;
        private readonly int _almacenId;
        private List<ProductoDTO> _productos;
        private ProductoDTO _productoSeleccionado;

        public FormProductos(IServiceProvider serviceProvider, int almacenId)
        {
            InitializeComponent();
            _almacenId = almacenId;
            _productoService = serviceProvider.GetService(typeof(IProductoService)) as IProductoService;
            _categoriaService = serviceProvider.GetService(typeof(ICategoriaService)) as ICategoriaService;
        }

        private async void FormProductos_Load(object sender, EventArgs e)
        {
            try
            {
                await CargarCategorias();
                await CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task CargarCategorias()
        {
            var categorias = await _categoriaService.GetByAlmacenAsync(_almacenId);
            comboBoxCategoria.DataSource = categorias;
            comboBoxCategoria.DisplayMember = "Nombre";
            comboBoxCategoria.ValueMember = "Id";
        }

        private async System.Threading.Tasks.Task CargarProductos()
        {
            _productos = await _productoService.GetByAlmacenAsync(_almacenId);
            dataGridViewProductos.DataSource = _productos;
        }

        private async void buttonNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxCodigo.Text) || string.IsNullOrWhiteSpace(textBoxNombre.Text))
                {
                    MessageBox.Show("Ingrese código y nombre del producto");
                    return;
                }

                var dto = new ProductoDTO
                {
                    AlmacenId = _almacenId,
                    CategoriaId = (int)comboBoxCategoria.SelectedValue,
                    Codigo = textBoxCodigo.Text,
                    CodigoBarras = textBoxCodigoBarras.Text,
                    Nombre = textBoxNombre.Text,
                    Descripcion = textBoxDescripcion.Text,
                    PrecioCosto = decimal.TryParse(textBoxPrecioCosto.Text, out var pc) ? pc : 0,
                    PrecioVenta = decimal.TryParse(textBoxPrecioVenta.Text, out var pv) ? pv : 0,
                    StockMinimo = int.TryParse(textBoxStockMinimo.Text, out var sm) ? sm : 0
                };

                await _productoService.CreateAsync(dto);
                MessageBox.Show("Producto creado exitosamente");
                LimpiarFormulario();
                await CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void buttonActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_productoSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }

                var dto = new ProductoDTO
                {
                    Id = _productoSeleccionado.Id,
                    AlmacenId = _almacenId,
                    CategoriaId = (int)comboBoxCategoria.SelectedValue,
                    Codigo = _productoSeleccionado.Codigo,
                    CodigoBarras = textBoxCodigoBarras.Text,
                    Nombre = textBoxNombre.Text,
                    Descripcion = textBoxDescripcion.Text,
                    PrecioCosto = decimal.TryParse(textBoxPrecioCosto.Text, out var pc) ? pc : 0,
                    PrecioVenta = decimal.TryParse(textBoxPrecioVenta.Text, out var pv) ? pv : 0,
                    StockMinimo = int.TryParse(textBoxStockMinimo.Text, out var sm) ? sm : 0
                };

                await _productoService.UpdateAsync(_productoSeleccionado.Id, dto);
                MessageBox.Show("Producto actualizado exitosamente");
                LimpiarFormulario();
                await CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void buttonEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_productoSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un producto");
                    return;
                }

                if (MessageBox.Show("¿Está seguro?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    await _productoService.DeleteAsync(_productoSeleccionado.Id);
                    MessageBox.Show("Producto eliminado exitosamente");
                    LimpiarFormulario();
                    await CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void dataGridViewProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _productoSeleccionado = _productos[e.RowIndex];
                textBoxCodigo.Text = _productoSeleccionado.Codigo;
                textBoxCodigoBarras.Text = _productoSeleccionado.CodigoBarras;
                textBoxNombre.Text = _productoSeleccionado.Nombre;
                textBoxDescripcion.Text = _productoSeleccionado.Descripcion;
                textBoxPrecioCosto.Text = _productoSeleccionado.PrecioCosto.ToString("F2");
                textBoxPrecioVenta.Text = _productoSeleccionado.PrecioVenta.ToString("F2");
                textBoxStockMinimo.Text = _productoSeleccionado.StockMinimo.ToString();
                labelStock.Text = $"Stock actual: {_productoSeleccionado.Stock}";
            }
        }

        private void LimpiarFormulario()
        {
            textBoxCodigo.Clear();
            textBoxCodigoBarras.Clear();
            textBoxNombre.Clear();
            textBoxDescripcion.Clear();
            textBoxPrecioCosto.Clear();
            textBoxPrecioVenta.Clear();
            textBoxStockMinimo.Clear();
            labelStock.Text = "Stock actual: 0";
            _productoSeleccionado = null;
        }
    }
}
```

### ✔️ Verificación Paso 6

```bash
# Compilar Presentation
dotnet build InventarioApp.Presentation/InventarioApp.Presentation.csproj

# Resultado esperado: Build succeeded

# Ejecutar la aplicación
dotnet run --project InventarioApp.Presentation/InventarioApp.Presentation.csproj
```

---

## FASE 6: TESTING

### 📌 Unit Tests - AlmacenServiceTests

**Archivo:** `InventarioApp.Tests/Services/AlmacenServiceTests.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data.Repositories;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Tests.Services
{
    [TestFixture]
    public class AlmacenServiceTests
    {
        private Mock<IUnitOfWork> _mockUnitOfWork;
        private Mock<IAlmacenRepository> _mockAlmacenRepository;
        private AlmacenService _service;

        [SetUp]
        public void Setup()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockAlmacenRepository = new Mock<IAlmacenRepository>();
            _mockUnitOfWork.Setup(u => u.Almacenes).Returns(_mockAlmacenRepository.Object);
            _service = new AlmacenService(_mockUnitOfWork.Object);
        }

        [Test]
        public async Task CreateAsync_ValidAlmacen_ShouldReturnDTO()
        {
            // Arrange
            var dto = new AlmacenDTO { Nombre = "Almacén 1", Descripcion = "Test", Ubicacion = "Local" };
            _mockAlmacenRepository.Setup(r => r.GetByNombreAsync(It.IsAny<string>())).ReturnsAsync((Almacen)null);
            _mockAlmacenRepository.Setup(r => r.AddAsync(It.IsAny<Almacen>())).ReturnsAsync(new Almacen { Id = 1, Nombre = "Almacén 1" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            // Act
            var result = await _service.CreateAsync(dto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Almacén 1", result.Nombre);
        }

        [Test]
        public async Task GetAllActiveAsync_ShouldReturnActiveAlmacenes()
        {
            // Arrange
            var almacenes = new List<Almacen>
            {
                new Almacen { Id = 1, Nombre = "Almacén 1", EsActivo = true },
                new Almacen { Id = 2, Nombre = "Almacén 2", EsActivo = true }
            };
            _mockAlmacenRepository.Setup(r => r.GetAllActiveAsync()).ReturnsAsync(almacenes);

            // Act
            var result = await _service.GetAllActiveAsync();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.All(a => a.EsActivo));
        }
    }
}
```

### 📌 Integration Tests

**Archivo:** `InventarioApp.Tests/Integration/DatabaseIntegrationTests.cs`

```csharp
using InventarioApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Threading.Tasks;

namespace InventarioApp.Tests.Integration
{
    [TestFixture]
    public class DatabaseIntegrationTests
    {
        private InventarioDbContext _dbContext;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<InventarioDbContext>()
                .UseInMemoryDatabase("InventarioTestDb")
                .Options;
            _dbContext = new InventarioDbContext(options);
            _dbContext.Database.EnsureCreated();
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Database.EnsureDeleted();
            _dbContext.Dispose();
        }

        [Test]
        public async Task CreateAlmacen_ShouldPersistToDatabase()
        {
            // Arrange
            var almacen = new InventarioApp.Domain.Entities.Almacen
            {
                Nombre = "Test Almacén",
                Descripcion = "Test",
                Ubicacion = "Test Location"
            };

            // Act
            _dbContext.Add(almacen);
            await _dbContext.SaveChangesAsync();

            // Assert
            var almacenBD = await _dbContext.Almacenes.FindAsync(almacen.Id);
            Assert.IsNotNull(almacenBD);
            Assert.AreEqual("Test Almacén", almacenBD.Nombre);
        }
    }
}
```

### ✔️ Verificación Paso 7

```bash
# Instalar dependencias de testing
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj package NUnit
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj package Moq
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj package Microsoft.EntityFrameworkCore.InMemory

# Ejecutar tests
dotnet test InventarioApp.Tests/InventarioApp.Tests.csproj

# Resultado esperado: All tests passed
```

---

## VERIFICACIÓN FINAL

### ✅ Checklist de Completitud

- [ ] Solución compila sin errores
- [ ] Base de datos SQLite se crea automáticamente
- [ ] Entidades de dominio definidas correctamente
- [ ] Repositories implementados con consultas optimizadas
- [ ] Services ejecutan lógica de negocio correctamente
- [ ] DTOs mapean correctamente desde entidades
- [ ] Formularios Windows Forms carguen datos
- [ ] CRUD básico funciona para Almacenes
- [ ] CRUD básico funciona para Productos
- [ ] Movimientos se registran correctamente
- [ ] Stock se actualiza automáticamente
- [ ] Transferencias funcionan bidireccionales
- [ ] IPV calcula correctamente
- [ ] Cierre de caja captura deudas
- [ ] Tests unitarios pasan
- [ ] Tests de integración pasan

### 📊 Compilación Final

```bash
# Compilar toda la solución
dotnet build InventarioApp.sln

# Ejecutar todos los tests
dotnet test InventarioApp.sln

# Publicar la aplicación
dotnet publish InventarioApp.Presentation -c Release -o ./publish
```

---

## 🎯 PRÓXIMOS PASOS (POST MVP)

1. **Módulos Financieros**: Estados financieros por período
2. **Código de Barras**: Scanner integration con base de datos
3. **Reportes Avanzados**: Excel export, gráficos analíticos
4. **Múltiples Usuarios**: Roles y permisos
5. **API REST**: Para conexión con POS futuro
6. **Sincronización en Nube**: Backup automático

---

**Documento completo. ¡Listo para implementar!** ✨
