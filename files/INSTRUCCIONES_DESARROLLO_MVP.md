# 🏭 SISTEMA DE GESTIÓN DE INVENTARIOS MULTI-ALMACÉN

## Instrucciones Detalladas para Implementación - MVP

**Proyecto:** Sistema de Gestión de Inventarios  
**Lenguaje:** C#  
**Framework:** .NET Framework 4.8+ / .NET 6+  
**BD:** SQLite  
**Patrón:** Arquitectura de Capas (Presentation → Application → Domain → Infrastructure)  
**Última Actualización:** 2026

---

## 📋 TABLA DE CONTENIDOS

1. [Configuración Inicial](#configuración-inicial)
2. [Fase 1: Estructura del Proyecto](#fase-1-estructura-del-proyecto)
3. [Fase 2: Entidades de Dominio](#fase-2-entidades-de-dominio)
4. [Fase 3: Data Access Layer (DAL)](#fase-3-data-access-layer)
5. [Fase 4: Application Layer (Servicios)](#fase-4-application-layer)
6. [Fase 5: Presentation Layer (UI)](#fase-5-presentation-layer)
7. [Fase 6: Testing](#fase-6-testing)
8. [Verificación Final](#verificación-final)

---

## CONFIGURACIÓN INICIAL

### ✅ Requisitos Previos

```bash
# Verificar que está instalado:
- Visual Studio 2022 o superior
- .NET Framework 4.8+ o .NET 6 SDK
- NuGet Package Manager

# Verificar versiones:
dotnet --version
```

### 📁 Crear la Solución

```bash
# En el directorio del proyecto
dotnet new sln -n InventarioApp

# Crear proyectos (en orden de dependencias)
dotnet new classlib -n InventarioApp.Domain
dotnet new classlib -n InventarioApp.Infrastructure
dotnet new classlib -n InventarioApp.Application
dotnet new winforms -n InventarioApp.Presentation
dotnet new nunit -n InventarioApp.Tests

# Agregar a la solución
dotnet sln InventarioApp.sln add InventarioApp.Domain/InventarioApp.Domain.csproj
dotnet sln InventarioApp.sln add InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj
dotnet sln InventarioApp.sln add InventarioApp.Application/InventarioApp.Application.csproj
dotnet sln InventarioApp.sln add InventarioApp.Presentation/InventarioApp.Presentation.csproj
dotnet sln InventarioApp.sln add InventarioApp.Tests/InventarioApp.Tests.csproj
```

### 📦 Instalar NuGet Packages

**En Infrastructure:**
```bash
dotnet add InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj package Microsoft.EntityFrameworkCore
dotnet add InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Tools
```

**En Application:**
```bash
dotnet add InventarioApp.Application/InventarioApp.Application.csproj package AutoMapper
dotnet add InventarioApp.Application/InventarioApp.Application.csproj package Microsoft.Extensions.DependencyInjection
```

### 🔗 Agregar Referencias de Proyectos

```bash
# Infrastructure depende de Domain
dotnet add InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj reference InventarioApp.Domain/InventarioApp.Domain.csproj

# Application depende de Domain e Infrastructure
dotnet add InventarioApp.Application/InventarioApp.Application.csproj reference InventarioApp.Domain/InventarioApp.Domain.csproj
dotnet add InventarioApp.Application/InventarioApp.Application.csproj reference InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj

# Presentation depende de Application
dotnet add InventarioApp.Presentation/InventarioApp.Presentation.csproj reference InventarioApp.Application/InventarioApp.Application.csproj

# Tests dependen de todos
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj reference InventarioApp.Domain/InventarioApp.Domain.csproj
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj reference InventarioApp.Application/InventarioApp.Application.csproj
dotnet add InventarioApp.Tests/InventarioApp.Tests.csproj reference InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj
```

### ✔️ Verificación Paso 1

```bash
# Compilar la solución
dotnet build InventarioApp.sln

# Resultado esperado: Build succeeded (0 errores)
```

---

## FASE 1: ESTRUCTURA DEL PROYECTO

### Crear Estructura de Carpetas

```
InventarioApp.Domain/
├── Entities/
├── Enums/
└── [Classes aquí]

InventarioApp.Infrastructure/
├── Data/
│   ├── Repositories/
│   └── Migrations/
└── Configurations/

InventarioApp.Application/
├── Services/
├── DTOs/
└── Validators/

InventarioApp.Presentation/
├── Forms/
├── Controls/
└── Program.cs

InventarioApp.Tests/
└── [Test files]
```

### ✔️ Verificación Paso 2

```bash
# Estructura correcta creada
ls -la InventarioApp.Domain/Entities/
ls -la InventarioApp.Infrastructure/Data/Repositories/
ls -la InventarioApp.Application/Services/
ls -la InventarioApp.Presentation/Forms/
```

---

## FASE 2: ENTIDADES DE DOMINIO

### 📌 Crear Base Entity

**Archivo:** `InventarioApp.Domain/Entities/BaseEntity.cs`

```csharp
using System;

namespace InventarioApp.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaActualizacion { get; set; }
    }
}
```

### 📌 Enums

**Archivo:** `InventarioApp.Domain/Enums/TipoMovimiento.cs`

```csharp
namespace InventarioApp.Domain.Enums
{
    public enum TipoMovimiento
    {
        Entrada = 1,
        Salida = 2,
        Merma = 3
    }
}
```

**Archivo:** `InventarioApp.Domain/Enums/EstadoTransferencia.cs`

```csharp
namespace InventarioApp.Domain.Enums
{
    public enum EstadoTransferencia
    {
        Pendiente = 0,
        Recibida = 1,
        Rechazada = 2
    }
}
```

**Archivo:** `InventarioApp.Domain/Enums/EstadoCierreCaja.cs`

```csharp
namespace InventarioApp.Domain.Enums
{
    public enum EstadoCierreCaja
    {
        Abierto = 0,
        Cerrado = 1,
        Cancelado = 2
    }
}
```

### 📌 Entity: Almacen

**Archivo:** `InventarioApp.Domain/Entities/Almacen.cs`

```csharp
using System;
using System.Collections.Generic;

namespace InventarioApp.Domain.Entities
{
    public class Almacen : BaseEntity
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public bool EsActivo { get; set; } = true;
        
        // Relaciones
        public virtual ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
        public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
        public virtual ICollection<InventarioPorVariacion> Inventarios { get; set; } = new List<InventarioPorVariacion>();
        public virtual ICollection<CierreCaja> CierresCaja { get; set; } = new List<CierreCaja>();
    }
}
```

### 📌 Entity: Categoria

**Archivo:** `InventarioApp.Domain/Entities/Categoria.cs`

```csharp
using System.Collections.Generic;

namespace InventarioApp.Domain.Entities
{
    public class Categoria : BaseEntity
    {
        public int AlmacenId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsActivo { get; set; } = true;

        // Relaciones
        public virtual Almacen Almacen { get; set; }
        public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
```

### 📌 Entity: Producto

**Archivo:** `InventarioApp.Domain/Entities/Producto.cs`

```csharp
using System.Collections.Generic;

namespace InventarioApp.Domain.Entities
{
    public class Producto : BaseEntity
    {
        public int AlmacenId { get; set; }
        public int CategoriaId { get; set; }
        public string Codigo { get; set; }
        public string CodigoBarras { get; set; } // Nullable para MVP
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; } = 0;
        public int StockMinimo { get; set; } = 0;
        public bool EsActivo { get; set; } = true;

        // Relaciones
        public virtual Almacen Almacen { get; set; }
        public virtual Categoria Categoria { get; set; }
        public virtual ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
        public virtual ICollection<InventarioPorVariacion> Inventarios { get; set; } = new List<InventarioPorVariacion>();
    }
}
```

### 📌 Entity: Movimiento

**Archivo:** `InventarioApp.Domain/Entities/Movimiento.cs`

```csharp
using InventarioApp.Domain.Enums;
using System;

namespace InventarioApp.Domain.Entities
{
    public class Movimiento : BaseEntity
    {
        public int AlmacenId { get; set; }
        public int ProductoId { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public int Cantidad { get; set; }
        public string Motivo { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string Usuario { get; set; } = "Sistema";

        // Relaciones
        public virtual Almacen Almacen { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
```

### 📌 Entity: Transferencia

**Archivo:** `InventarioApp.Domain/Entities/Transferencia.cs`

```csharp
using InventarioApp.Domain.Enums;
using System;

namespace InventarioApp.Domain.Entities
{
    public class Transferencia : BaseEntity
    {
        public int AlmacenOrigen { get; set; }
        public int AlmacenDestino { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal MontoTotal { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public DateTime? FechaRecepcion { get; set; }
        public EstadoTransferencia Estado { get; set; } = EstadoTransferencia.Pendiente;
        public string Observaciones { get; set; }

        // Relaciones
        public virtual Almacen AlmacenOrigenNav { get; set; }
        public virtual Almacen AlmacenDestinoNav { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
```

### 📌 Entity: InventarioPorVariacion

**Archivo:** `InventarioApp.Domain/Entities/InventarioPorVariacion.cs`

```csharp
using System;

namespace InventarioApp.Domain.Entities
{
    public class InventarioPorVariacion : BaseEntity
    {
        public int AlmacenId { get; set; }
        public int ProductoId { get; set; }
        public DateTime Fecha { get; set; }
        public int StockInicial { get; set; }
        public int Entradas { get; set; } = 0;
        public int Salidas { get; set; } = 0;
        public int Mermas { get; set; } = 0;
        public int? StockFinal { get; set; }
        public decimal Recaudacion { get; set; } = 0;

        // Relaciones
        public virtual Almacen Almacen { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
```

### 📌 Entity: CierreCaja (NEW - Para almacén mostrador)

**Archivo:** `InventarioApp.Domain/Entities/CierreCaja.cs`

```csharp
using InventarioApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace InventarioApp.Domain.Entities
{
    public class CierreCaja : BaseEntity
    {
        public int AlmacenId { get; set; }
        public DateTime FechaCierre { get; set; }
        public decimal RecaudacionCalculada { get; set; } // Salidas * PrecioVenta
        public decimal EfectivoRecogido { get; set; }
        public decimal Diferencia { get; set; } // RecaudacionCalculada - EfectivoRecogido
        public string Observaciones { get; set; }
        public EstadoCierreCaja Estado { get; set; } = EstadoCierreCaja.Abierto;

        // Relaciones
        public virtual Almacen Almacen { get; set; }
        public virtual ICollection<DeudaCierreCaja> Deudas { get; set; } = new List<DeudaCierreCaja>();
    }
}
```

### 📌 Entity: DeudaCierreCaja (NEW - Para registro de deudas)

**Archivo:** `InventarioApp.Domain/Entities/DeudaCierreCaja.cs`

```csharp
using System;

namespace InventarioApp.Domain.Entities
{
    public class DeudaCierreCaja : BaseEntity
    {
        public int CierreCajaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal MontoTotal { get; set; }
        public string ClienteNombre { get; set; } // Nombre del cliente o dueño
        public string Observaciones { get; set; }

        // Relaciones
        public virtual CierreCaja CierreCaja { get; set; }
        public virtual Producto Producto { get; set; }
    }
}
```

### ✔️ Verificación Paso 3

```bash
# Compilar para verificar que todas las entidades están correctas
dotnet build InventarioApp.Domain/InventarioApp.Domain.csproj

# Resultado esperado: Build succeeded
```

---

## FASE 3: DATA ACCESS LAYER

### 📌 DbContext

**Archivo:** `InventarioApp.Infrastructure/Data/InventarioDbContext.cs`

```csharp
using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace InventarioApp.Infrastructure.Data
{
    public class InventarioDbContext : DbContext
    {
        public InventarioDbContext(DbContextOptions<InventarioDbContext> options) : base(options)
        {
        }

        public DbSet<Almacen> Almacenes { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Movimiento> Movimientos { get; set; }
        public DbSet<Transferencia> Transferencias { get; set; }
        public DbSet<InventarioPorVariacion> InventariosPorVariacion { get; set; }
        public DbSet<CierreCaja> CierresCaja { get; set; }
        public DbSet<DeudaCierreCaja> DeudasCierreCaja { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Almacen
            modelBuilder.Entity<Almacen>()
                .HasKey(a => a.Id);
            modelBuilder.Entity<Almacen>()
                .HasIndex(a => a.Nombre).IsUnique();

            // Categoria
            modelBuilder.Entity<Categoria>()
                .HasKey(c => c.Id);
            modelBuilder.Entity<Categoria>()
                .HasOne(c => c.Almacen)
                .WithMany(a => a.Categorias)
                .HasForeignKey(c => c.AlmacenId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Categoria>()
                .HasIndex(c => new { c.AlmacenId, c.Nombre }).IsUnique();

            // Producto
            modelBuilder.Entity<Producto>()
                .HasKey(p => p.Id);
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Almacen)
                .WithMany(a => a.Productos)
                .HasForeignKey(p => p.AlmacenId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Producto>()
                .HasIndex(p => new { p.AlmacenId, p.Codigo }).IsUnique();
            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioCosto)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioVenta)
                .HasPrecision(18, 2);

            // Movimiento
            modelBuilder.Entity<Movimiento>()
                .HasKey(m => m.Id);
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Almacen)
                .WithMany(a => a.Movimientos)
                .HasForeignKey(m => m.AlmacenId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Movimiento>()
                .HasOne(m => m.Producto)
                .WithMany(p => p.Movimientos)
                .HasForeignKey(m => m.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => m.Fecha);
            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => m.TipoMovimiento);
            modelBuilder.Entity<Movimiento>()
                .HasIndex(m => new { m.AlmacenId, m.Fecha });

            // Transferencia
            modelBuilder.Entity<Transferencia>()
                .HasKey(t => t.Id);
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.AlmacenOrigenNav)
                .WithMany()
                .HasForeignKey(t => t.AlmacenOrigen)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.AlmacenDestinoNav)
                .WithMany()
                .HasForeignKey(t => t.AlmacenDestino)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Transferencia>()
                .HasOne(t => t.Producto)
                .WithMany()
                .HasForeignKey(t => t.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Transferencia>()
                .Property(t => t.PrecioUnitario)
                .HasPrecision(18, 2);
            modelBuilder.Entity<Transferencia>()
                .Property(t => t.MontoTotal)
                .HasPrecision(18, 2);

            // InventarioPorVariacion
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasKey(ipv => ipv.Id);
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasOne(ipv => ipv.Almacen)
                .WithMany(a => a.Inventarios)
                .HasForeignKey(ipv => ipv.AlmacenId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasOne(ipv => ipv.Producto)
                .WithMany(p => p.Inventarios)
                .HasForeignKey(ipv => ipv.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasIndex(ipv => new { ipv.AlmacenId, ipv.ProductoId, ipv.Fecha }).IsUnique();
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasIndex(ipv => ipv.Fecha);
            modelBuilder.Entity<InventarioPorVariacion>()
                .HasIndex(ipv => new { ipv.AlmacenId, ipv.Fecha });

            // CierreCaja
            modelBuilder.Entity<CierreCaja>()
                .HasKey(cc => cc.Id);
            modelBuilder.Entity<CierreCaja>()
                .HasOne(cc => cc.Almacen)
                .WithMany(a => a.CierresCaja)
                .HasForeignKey(cc => cc.AlmacenId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CierreCaja>()
                .Property(cc => cc.RecaudacionCalculada)
                .HasPrecision(18, 2);
            modelBuilder.Entity<CierreCaja>()
                .Property(cc => cc.EfectivoRecogido)
                .HasPrecision(18, 2);
            modelBuilder.Entity<CierreCaja>()
                .Property(cc => cc.Diferencia)
                .HasPrecision(18, 2);

            // DeudaCierreCaja
            modelBuilder.Entity<DeudaCierreCaja>()
                .HasKey(dcc => dcc.Id);
            modelBuilder.Entity<DeudaCierreCaja>()
                .HasOne(dcc => dcc.CierreCaja)
                .WithMany(cc => cc.Deudas)
                .HasForeignKey(dcc => dcc.CierreCajaId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DeudaCierreCaja>()
                .HasOne(dcc => dcc.Producto)
                .WithMany()
                .HasForeignKey(dcc => dcc.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<DeudaCierreCaja>()
                .Property(dcc => dcc.MontoTotal)
                .HasPrecision(18, 2);
        }
    }
}
```

### 📌 Interface IRepository (Genérica)

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/IRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IRepository<T> where T : class
    {
        // Create
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);

        // Read
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

        // Update
        T Update(T entity);
        Task<T> UpdateAsync(T entity);

        // Delete
        void Delete(T entity);
        Task DeleteAsync(T entity);
        void DeleteRange(IEnumerable<T> entities);

        // Save
        Task<int> SaveChangesAsync();

        // Pagination
        Task<(IEnumerable<T> items, int total)> GetPagedAsync(
            Expression<Func<T, bool>> predicate,
            int pageNumber,
            int pageSize);
    }
}
```

### 📌 BaseRepository Implementation

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/BaseRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly InventarioDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(InventarioDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            return entities;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }

        public T Update(T entity)
        {
            _dbSet.Update(entity);
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<(IEnumerable<T> items, int total)> GetPagedAsync(
            Expression<Func<T, bool>> predicate,
            int pageNumber,
            int pageSize)
        {
            var query = _dbSet.AsNoTracking().Where(predicate);
            var total = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }
    }
}
```

### 📌 Specialized Repositories

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/AlmacenRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IAlmacenRepository : IRepository<Almacen>
    {
        Task<Almacen> GetByNombreAsync(string nombre);
        Task<IEnumerable<Almacen>> GetAllActiveAsync();
    }

    public class AlmacenRepository : BaseRepository<Almacen>, IAlmacenRepository
    {
        public AlmacenRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<Almacen> GetByNombreAsync(string nombre)
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(a => a.Nombre == nombre);
        }

        public async Task<IEnumerable<Almacen>> GetAllActiveAsync()
        {
            return await _dbSet.AsNoTracking()
                .Where(a => a.EsActivo)
                .ToListAsync();
        }
    }
}
```

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/ProductoRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IProductoRepository : IRepository<Producto>
    {
        Task<Producto> GetByCodigoAsync(int almacenId, string codigo);
        Task<IEnumerable<Producto>> GetByAlmacenAsync(int almacenId);
        Task<IEnumerable<Producto>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId);
        Task<IEnumerable<Producto>> GetByCategoriaAsync(int categoriaId);
        Task<IEnumerable<Producto>> SearchAsync(int almacenId, string searchTerm);
        Task<IEnumerable<Producto>> GetLowStockAsync(int almacenId);
    }

    public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
    {
        public ProductoRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<Producto> GetByCodigoAsync(int almacenId, string codigo)
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(p => p.AlmacenId == almacenId && p.Codigo == codigo);
        }

        public async Task<IEnumerable<Producto>> GetByAlmacenAsync(int almacenId)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.AlmacenId == almacenId && p.EsActivo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.AlmacenId == almacenId && p.CategoriaId == categoriaId && p.EsActivo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetByCategoriaAsync(int categoriaId)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.CategoriaId == categoriaId && p.EsActivo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> SearchAsync(int almacenId, string searchTerm)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.AlmacenId == almacenId && p.EsActivo && (
                    p.Codigo.Contains(searchTerm) ||
                    p.Nombre.Contains(searchTerm)))
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Producto>> GetLowStockAsync(int almacenId)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.AlmacenId == almacenId && p.EsActivo && p.Stock <= p.StockMinimo)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }
    }
}
```

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/MovimientoRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IMovimientoRepository : IRepository<Movimiento>
    {
        Task<IEnumerable<Movimiento>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<IEnumerable<Movimiento>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<Movimiento>> GetByAlmacenAndTipoAsync(int almacenId, TipoMovimiento tipo);
        Task<IEnumerable<Movimiento>> GetByProductoAsync(int productoId);
        Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha);
    }

    public class MovimientoRepository : BaseRepository<Movimiento>, IMovimientoRepository
    {
        public MovimientoRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Movimiento>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var fechaInicio = fecha.Date;
            var fechaFin = fechaInicio.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(m => m.AlmacenId == almacenId && m.Fecha >= fechaInicio && m.Fecha < fechaFin)
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movimiento>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var inicio = fechaInicio.Date;
            var fin = fechaFin.Date.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(m => m.AlmacenId == almacenId && m.Fecha >= inicio && m.Fecha < fin)
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movimiento>> GetByAlmacenAndTipoAsync(int almacenId, TipoMovimiento tipo)
        {
            return await _dbSet.AsNoTracking()
                .Where(m => m.AlmacenId == almacenId && m.TipoMovimiento == tipo)
                .Include(m => m.Producto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movimiento>> GetByProductoAsync(int productoId)
        {
            return await _dbSet.AsNoTracking()
                .Where(m => m.ProductoId == productoId)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        public async Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha)
        {
            var fechaInicio = fecha.Date;
            var fechaFin = fechaInicio.AddDays(1);

            var movimientos = await _dbSet.AsNoTracking()
                .Where(m => m.AlmacenId == almacenId &&
                           m.TipoMovimiento == TipoMovimiento.Salida &&
                           m.Fecha >= fechaInicio && m.Fecha < fechaFin)
                .Include(m => m.Producto)
                .ToListAsync();

            return movimientos.Sum(m => m.Cantidad * m.Producto.PrecioVenta);
        }
    }
}
```

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/TransferenciaRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface ITransferenciaRepository : IRepository<Transferencia>
    {
        Task<IEnumerable<Transferencia>> GetPendientesAsync();
        Task<IEnumerable<Transferencia>> GetByAlmacenOrigenAsync(int almacenOrigen);
        Task<IEnumerable<Transferencia>> GetByAlmacenDestinoAsync(int almacenDestino);
        Task<IEnumerable<Transferencia>> GetByFechaAsync(DateTime fecha);
    }

    public class TransferenciaRepository : BaseRepository<Transferencia>, ITransferenciaRepository
    {
        public TransferenciaRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Transferencia>> GetPendientesAsync()
        {
            return await _dbSet.AsNoTracking()
                .Where(t => t.Estado == EstadoTransferencia.Pendiente)
                .Include(t => t.AlmacenOrigenNav)
                .Include(t => t.AlmacenDestinoNav)
                .Include(t => t.Producto)
                .OrderByDescending(t => t.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transferencia>> GetByAlmacenOrigenAsync(int almacenOrigen)
        {
            return await _dbSet.AsNoTracking()
                .Where(t => t.AlmacenOrigen == almacenOrigen)
                .Include(t => t.AlmacenDestinoNav)
                .Include(t => t.Producto)
                .OrderByDescending(t => t.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transferencia>> GetByAlmacenDestinoAsync(int almacenDestino)
        {
            return await _dbSet.AsNoTracking()
                .Where(t => t.AlmacenDestino == almacenDestino)
                .Include(t => t.AlmacenOrigenNav)
                .Include(t => t.Producto)
                .OrderByDescending(t => t.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transferencia>> GetByFechaAsync(DateTime fecha)
        {
            var fechaInicio = fecha.Date;
            var fechaFin = fechaInicio.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(t => t.Fecha >= fechaInicio && t.Fecha < fechaFin)
                .Include(t => t.AlmacenOrigenNav)
                .Include(t => t.AlmacenDestinoNav)
                .Include(t => t.Producto)
                .ToListAsync();
        }
    }
}
```

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/InventarioPorVariacionRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IInventarioPorVariacionRepository : IRepository<InventarioPorVariacion>
    {
        Task<InventarioPorVariacion> GetByAlmacenProductoFechaAsync(int almacenId, int productoId, DateTime fecha);
        Task<IEnumerable<InventarioPorVariacion>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<IEnumerable<InventarioPorVariacion>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<InventarioPorVariacion>> GetByProductoAsync(int productoId);
    }

    public class InventarioPorVariacionRepository : BaseRepository<InventarioPorVariacion>, IInventarioPorVariacionRepository
    {
        public InventarioPorVariacionRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<InventarioPorVariacion> GetByAlmacenProductoFechaAsync(int almacenId, int productoId, DateTime fecha)
        {
            return await _dbSet.AsNoTracking()
                .FirstOrDefaultAsync(ipv => ipv.AlmacenId == almacenId && ipv.ProductoId == productoId && ipv.Fecha.Date == fecha.Date);
        }

        public async Task<IEnumerable<InventarioPorVariacion>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var fechaInicio = fecha.Date;
            var fechaFin = fechaInicio.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(ipv => ipv.AlmacenId == almacenId && ipv.Fecha >= fechaInicio && ipv.Fecha < fechaFin)
                .Include(ipv => ipv.Producto)
                .ToListAsync();
        }

        public async Task<IEnumerable<InventarioPorVariacion>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var inicio = fechaInicio.Date;
            var fin = fechaFin.Date.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(ipv => ipv.AlmacenId == almacenId && ipv.Fecha >= inicio && ipv.Fecha < fin)
                .Include(ipv => ipv.Producto)
                .ToListAsync();
        }

        public async Task<IEnumerable<InventarioPorVariacion>> GetByProductoAsync(int productoId)
        {
            return await _dbSet.AsNoTracking()
                .Where(ipv => ipv.ProductoId == productoId)
                .OrderByDescending(ipv => ipv.Fecha)
                .ToListAsync();
        }
    }
}
```

**Archivo:** `InventarioApp.Infrastructure/Data/Repositories/CierreCajaRepository.cs`

```csharp
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface ICierreCajaRepository : IRepository<CierreCaja>
    {
        Task<CierreCaja> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<IEnumerable<CierreCaja>> GetByAlmacenAsync(int almacenId);
        Task<IEnumerable<CierreCaja>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
        Task<IEnumerable<CierreCaja>> GetCerradosAsync();
    }

    public class CierreCajaRepository : BaseRepository<CierreCaja>, ICierreCajaRepository
    {
        public CierreCajaRepository(InventarioDbContext context) : base(context)
        {
        }

        public async Task<CierreCaja> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var fechaInicio = fecha.Date;
            var fechaFin = fechaInicio.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Include(cc => cc.Deudas)
                .FirstOrDefaultAsync(cc => cc.AlmacenId == almacenId && 
                                          cc.FechaCierre >= fechaInicio && 
                                          cc.FechaCierre < fechaFin);
        }

        public async Task<IEnumerable<CierreCaja>> GetByAlmacenAsync(int almacenId)
        {
            return await _dbSet.AsNoTracking()
                .Where(cc => cc.AlmacenId == almacenId)
                .Include(cc => cc.Deudas)
                .OrderByDescending(cc => cc.FechaCierre)
                .ToListAsync();
        }

        public async Task<IEnumerable<CierreCaja>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var inicio = fechaInicio.Date;
            var fin = fechaFin.Date.AddDays(1);

            return await _dbSet.AsNoTracking()
                .Where(cc => cc.AlmacenId == almacenId && cc.FechaCierre >= inicio && cc.FechaCierre < fin)
                .Include(cc => cc.Deudas)
                .OrderByDescending(cc => cc.FechaCierre)
                .ToListAsync();
        }

        public async Task<IEnumerable<CierreCaja>> GetCerradosAsync()
        {
            return await _dbSet.AsNoTracking()
                .Where(cc => cc.Estado == EstadoCierreCaja.Cerrado)
                .OrderByDescending(cc => cc.FechaCierre)
                .ToListAsync();
        }
    }
}
```

### 📌 Unit of Work Pattern

**Archivo:** `InventarioApp.Infrastructure/Data/UnitOfWork.cs`

```csharp
using System;
using System.Threading.Tasks;

namespace InventarioApp.Infrastructure.Data.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAlmacenRepository Almacenes { get; }
        IProductoRepository Productos { get; }
        IMovimientoRepository Movimientos { get; }
        ITransferenciaRepository Transferencias { get; }
        IInventarioPorVariacionRepository InventariosPorVariacion { get; }
        ICierreCajaRepository CierresCaja { get; }
        Task<int> SaveChangesAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly InventarioDbContext _context;
        private IAlmacenRepository _almacenRepository;
        private IProductoRepository _productoRepository;
        private IMovimientoRepository _movimientoRepository;
        private ITransferenciaRepository _transferenciaRepository;
        private IInventarioPorVariacionRepository _inventarioPorVariacionRepository;
        private ICierreCajaRepository _cierreCajaRepository;

        public UnitOfWork(InventarioDbContext context)
        {
            _context = context;
        }

        public IAlmacenRepository Almacenes =>
            _almacenRepository ?? (_almacenRepository = new AlmacenRepository(_context));

        public IProductoRepository Productos =>
            _productoRepository ?? (_productoRepository = new ProductoRepository(_context));

        public IMovimientoRepository Movimientos =>
            _movimientoRepository ?? (_movimientoRepository = new MovimientoRepository(_context));

        public ITransferenciaRepository Transferencias =>
            _transferenciaRepository ?? (_transferenciaRepository = new TransferenciaRepository(_context));

        public IInventarioPorVariacionRepository InventariosPorVariacion =>
            _inventarioPorVariacionRepository ?? (_inventarioPorVariacionRepository = new InventarioPorVariacionRepository(_context));

        public ICierreCajaRepository CierresCaja =>
            _cierreCajaRepository ?? (_cierreCajaRepository = new CierreCajaRepository(_context));

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
```

### ✔️ Verificación Paso 4

```bash
# Compilar Infrastructure
dotnet build InventarioApp.Infrastructure/InventarioApp.Infrastructure.csproj

# Resultado esperado: Build succeeded

# Crear migration inicial
cd InventarioApp.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../InventarioApp.Presentation
cd ..

# Resultado esperado: Successfully created migration
```

---

## FASE 4: APPLICATION LAYER

### 📌 DTOs (Data Transfer Objects)

**Archivo:** `InventarioApp.Application/DTOs/AlmacenDTO.cs`

```csharp
using System;

namespace InventarioApp.Application.DTOs
{
    public class AlmacenDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public bool EsActivo { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/CategoriaDTO.cs`

```csharp
namespace InventarioApp.Application.DTOs
{
    public class CategoriaDTO
    {
        public int Id { get; set; }
        public int AlmacenId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsActivo { get; set; }
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/ProductoDTO.cs`

```csharp
namespace InventarioApp.Application.DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public int AlmacenId { get; set; }
        public int CategoriaId { get; set; }
        public string Codigo { get; set; }
        public string CodigoBarras { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public int StockMinimo { get; set; }
        public bool EsActivo { get; set; }
        public string CategoriaNombre { get; set; } // Para mostrar en UI
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/MovimientoDTO.cs`

```csharp
using System;

namespace InventarioApp.Application.DTOs
{
    public class MovimientoDTO
    {
        public int Id { get; set; }
        public int AlmacenId { get; set; }
        public int ProductoId { get; set; }
        public int TipoMovimiento { get; set; } // 1=Entrada, 2=Salida, 3=Merma
        public int Cantidad { get; set; }
        public string Motivo { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public string ProductoNombre { get; set; } // Para mostrar en UI
        public string TipoMovimientoNombre { get; set; }
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/TransferenciaDTO.cs`

```csharp
using System;

namespace InventarioApp.Application.DTOs
{
    public class TransferenciaDTO
    {
        public int Id { get; set; }
        public int AlmacenOrigen { get; set; }
        public int AlmacenDestino { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal MontoTotal { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? FechaRecepcion { get; set; }
        public int Estado { get; set; }
        public string Observaciones { get; set; }
        public string AlmacenOrigenNombre { get; set; }
        public string AlmacenDestinoNombre { get; set; }
        public string ProductoNombre { get; set; }
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/InventarioPorVariacionDTO.cs`

```csharp
using System;

namespace InventarioApp.Application.DTOs
{
    public class InventarioPorVariacionDTO
    {
        public int Id { get; set; }
        public int AlmacenId { get; set; }
        public int ProductoId { get; set; }
        public DateTime Fecha { get; set; }
        public int StockInicial { get; set; }
        public int Entradas { get; set; }
        public int Salidas { get; set; }
        public int Mermas { get; set; }
        public int? StockFinal { get; set; }
        public decimal Recaudacion { get; set; }
        public string ProductoNombre { get; set; }
    }
}
```

**Archivo:** `InventarioApp.Application/DTOs/CierreCajaDTO.cs`

```csharp
using System;
using System.Collections.Generic;

namespace InventarioApp.Application.DTOs
{
    public class CierreCajaDTO
    {
        public int Id { get; set; }
        public int AlmacenId { get; set; }
        public DateTime FechaCierre { get; set; }
        public decimal RecaudacionCalculada { get; set; }
        public decimal EfectivoRecogido { get; set; }
        public decimal Diferencia { get; set; }
        public string Observaciones { get; set; }
        public int Estado { get; set; }
        public List<DeudaCierreCajaDTO> Deudas { get; set; } = new List<DeudaCierreCajaDTO>();
    }

    public class DeudaCierreCajaDTO
    {
        public int Id { get; set; }
        public int CierreCajaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal MontoTotal { get; set; }
        public string ClienteNombre { get; set; }
        public string Observaciones { get; set; }
        public string ProductoNombre { get; set; }
    }
}
```

### 📌 Services - AlmacenService

**Archivo:** `InventarioApp.Application/Services/AlmacenService.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Application.Services
{
    public interface IAlmacenService
    {
        Task<AlmacenDTO> CreateAsync(AlmacenDTO dto);
        Task<AlmacenDTO> GetByIdAsync(int id);
        Task<List<AlmacenDTO>> GetAllAsync();
        Task<List<AlmacenDTO>> GetAllActiveAsync();
        Task<AlmacenDTO> UpdateAsync(int id, AlmacenDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByNameAsync(string nombre);
    }

    public class AlmacenService : IAlmacenService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AlmacenService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AlmacenDTO> CreateAsync(AlmacenDTO dto)
        {
            if (await ExistsByNameAsync(dto.Nombre))
                throw new InvalidOperationException($"Un almacén con el nombre '{dto.Nombre}' ya existe.");

            var almacen = new Almacen
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Ubicacion = dto.Ubicacion,
                EsActivo = true
            };

            await _unitOfWork.Almacenes.AddAsync(almacen);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(almacen);
        }

        public async Task<AlmacenDTO> GetByIdAsync(int id)
        {
            var almacen = await _unitOfWork.Almacenes.GetByIdAsync(id);
            return almacen == null ? null : MapToDTO(almacen);
        }

        public async Task<List<AlmacenDTO>> GetAllAsync()
        {
            var almacenes = await _unitOfWork.Almacenes.GetAllAsync();
            return almacenes.Select(MapToDTO).ToList();
        }

        public async Task<List<AlmacenDTO>> GetAllActiveAsync()
        {
            var almacenes = await _unitOfWork.Almacenes.GetAllActiveAsync();
            return almacenes.Select(MapToDTO).ToList();
        }

        public async Task<AlmacenDTO> UpdateAsync(int id, AlmacenDTO dto)
        {
            var almacen = await _unitOfWork.Almacenes.GetByIdAsync(id);
            if (almacen == null)
                throw new KeyNotFoundException($"Almacén con ID {id} no encontrado.");

            // Validar nombre único
            var existente = await _unitOfWork.Almacenes.GetByNombreAsync(dto.Nombre);
            if (existente != null && existente.Id != id)
                throw new InvalidOperationException($"El nombre '{dto.Nombre}' ya está en uso.");

            almacen.Nombre = dto.Nombre;
            almacen.Descripcion = dto.Descripcion;
            almacen.Ubicacion = dto.Ubicacion;

            _unitOfWork.Almacenes.Update(almacen);
            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(almacen);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var almacen = await _unitOfWork.Almacenes.GetByIdAsync(id);
            if (almacen == null)
                return false;

            almacen.EsActivo = false;
            _unitOfWork.Almacenes.Update(almacen);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsByNameAsync(string nombre)
        {
            var almacen = await _unitOfWork.Almacenes.GetByNombreAsync(nombre);
            return almacen != null;
        }

        private AlmacenDTO MapToDTO(Almacen almacen)
        {
            return new AlmacenDTO
            {
                Id = almacen.Id,
                Nombre = almacen.Nombre,
                Descripcion = almacen.Descripcion,
                Ubicacion = almacen.Ubicacion,
                EsActivo = almacen.EsActivo,
                FechaCreacion = almacen.FechaCreacion
            };
        }
    }
}
```

### 📌 Services - ProductoService

**Archivo:** `InventarioApp.Application/Services/ProductoService.cs`

```csharp
using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventarioApp.Application.Services
{
    public interface IProductoService
    {
        Task<ProductoDTO> CreateAsync(ProductoDTO dto);
        Task<ProductoDTO> GetByIdAsync(int id);
        Task<ProductoDTO> GetByCodigoAsync(int almacenId, string codigo);
        Task<List<ProductoDTO>> GetByAlmacenAsync(int almacenId);
        Task<List<ProductoDTO>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId);
        Task<List<ProductoDTO>> SearchAsync(int almacenId, string searchTerm);
        Task<List<ProductoDTO>> GetLowStockAsync(int almacenId);
        Task<ProductoDTO> UpdateAsync(int id, ProductoDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> AumentarStockAsync(int productoId, int cantidad);
        Task<bool> DisminuirStockAsync(int productoId, int cantidad);
    }

    public class ProductoService : IProductoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductoDTO> CreateAsync(ProductoDTO dto)
        {
            // Validar que categoria existe
            var categoria = await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenId);
            if (categoria == null)
                throw new KeyNotFoundException($"Almacén con ID {dto.AlmacenId} no encontrado.");

            // Validar código único por almacén
            var existente = await _unitOfWork.Productos.GetByCodigoAsync(dto.AlmacenId, dto.Codigo);
            if (existente != null)
                throw new InvalidOperationException($"Un producto con el código '{dto.Codigo}' ya existe en este almacén.");

            var producto = new Producto
            {
                AlmacenId = dto.AlmacenId,
                CategoriaId = dto.CategoriaId,
                Codigo = dto.Codigo,
                CodigoBarras = dto.CodigoBarras,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                PrecioCosto = dto.PrecioCosto,
                PrecioVenta = dto.PrecioVenta,
                Stock = 0,
                StockMinimo = dto.StockMinimo,
                EsActivo = true
            };

            await _unitOfWork.Productos.AddAsync(producto);
            await _unitOfWork.SaveChangesAsync();

            return await MapToDTOAsync(producto);
        }

        public async Task<ProductoDTO> GetByIdAsync(int id)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            return producto == null ? null : await MapToDTOAsync(producto);
        }

        public async Task<ProductoDTO> GetByCodigoAsync(int almacenId, string codigo)
        {
            var producto = await _unitOfWork.Productos.GetByCodigoAsync(almacenId, codigo);
            return producto == null ? null : await MapToDTOAsync(producto);
        }

        public async Task<List<ProductoDTO>> GetByAlmacenAsync(int almacenId)
        {
            var productos = await _unitOfWork.Productos.GetByAlmacenAsync(almacenId);
            var tasks = productos.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<ProductoDTO>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId)
        {
            var productos = await _unitOfWork.Productos.GetByAlmacenAndCategoriaAsync(almacenId, categoriaId);
            var tasks = productos.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<ProductoDTO>> SearchAsync(int almacenId, string searchTerm)
        {
            var productos = await _unitOfWork.Productos.SearchAsync(almacenId, searchTerm);
            var tasks = productos.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<List<ProductoDTO>> GetLowStockAsync(int almacenId)
        {
            var productos = await _unitOfWork.Productos.GetLowStockAsync(almacenId);
            var tasks = productos.Select(MapToDTOAsync);
            var dtos = await Task.WhenAll(tasks);
            return dtos.ToList();
        }

        public async Task<ProductoDTO> UpdateAsync(int id, ProductoDTO dto)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            if (producto == null)
                throw new KeyNotFoundException($"Producto con ID {id} no encontrado.");

            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.PrecioCosto = dto.PrecioCosto;
            producto.PrecioVenta = dto.PrecioVenta;
            producto.StockMinimo = dto.StockMinimo;
            producto.CodigoBarras = dto.CodigoBarras;

            _unitOfWork.Productos.Update(producto);
            await _unitOfWork.SaveChangesAsync();

            return await MapToDTOAsync(producto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(id);
            if (producto == null)
                return false;

            producto.EsActivo = false;
            _unitOfWork.Productos.Update(producto);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AumentarStockAsync(int productoId, int cantidad)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(productoId);
            if (producto == null)
                return false;

            producto.Stock += cantidad;
            _unitOfWork.Productos.Update(producto);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DisminuirStockAsync(int productoId, int cantidad)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(productoId);
            if (producto == null)
                return false;

            if (producto.Stock < cantidad)
                throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {producto.Stock}");

            producto.Stock -= cantidad;
            _unitOfWork.Productos.Update(producto);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private async Task<ProductoDTO> MapToDTOAsync(Producto producto)
        {
            var categoria = await _unitOfWork.Almacenes.GetByIdAsync(producto.CategoriaId);
            
            return new ProductoDTO
            {
                Id = producto.Id,
                AlmacenId = producto.AlmacenId,
                CategoriaId = producto.CategoriaId,
                Codigo = producto.Codigo,
                CodigoBarras = producto.CodigoBarras,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                PrecioCosto = producto.PrecioCosto,
                PrecioVenta = producto.PrecioVenta,
                Stock = producto.Stock,
                StockMinimo = producto.StockMinimo,
                EsActivo = producto.EsActivo,
                CategoriaNombre = categoria?.Nombre ?? "N/A"
            };
        }
    }
}
```

### 📌 Services - MovimientoService

**Archivo:** `InventarioApp.Application/Services/MovimientoService.cs`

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
    public interface IMovimientoService
    {
        Task<MovimientoDTO> CreateAsync(MovimientoDTO dto);
        Task<List<MovimientoDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
        Task<List<MovimientoDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
        Task<List<MovimientoDTO>> GetByTipoAsync(int almacenId, TipoMovimiento tipo);
        Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha);
        Task<List<MovimientoDTO>> GetByProductoAsync(int productoId);
    }

    public class MovimientoService : IMovimientoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IProductoService _productoService;

        public MovimientoService(IUnitOfWork unitOfWork, IProductoService productoService)
        {
            _unitOfWork = unitOfWork;
            _productoService = productoService;
        }

        public async Task<MovimientoDTO> CreateAsync(MovimientoDTO dto)
        {
            var producto = await _unitOfWork.Productos.GetByIdAsync(dto.ProductoId);
            if (producto == null)
                throw new KeyNotFoundException($"Producto con ID {dto.ProductoId} no encontrado.");

            // Validar stock para salidas
            if (dto.TipoMovimiento == (int)TipoMovimiento.Salida && producto.Stock < dto.Cantidad)
                throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {producto.Stock}");

            var movimiento = new Movimiento
            {
                AlmacenId = dto.AlmacenId,
                ProductoId = dto.ProductoId,
                TipoMovimiento = (TipoMovimiento)dto.TipoMovimiento,
                Cantidad = dto.Cantidad,
                Motivo = dto.Motivo,
                Fecha = DateTime.Now,
                Usuario = dto.Usuario ?? "Sistema"
            };

            await _unitOfWork.Movimientos.AddAsync(movimiento);

            // Actualizar stock del producto
            if (dto.TipoMovimiento == (int)TipoMovimiento.Entrada)
                await _productoService.AumentarStockAsync(dto.ProductoId, dto.Cantidad);
            else if (dto.TipoMovimiento == (int)TipoMovimiento.Salida)
                await _productoService.DisminuirStockAsync(dto.ProductoId, dto.Cantidad);
            else if (dto.TipoMovimiento == (int)TipoMovimiento.Merma)
                await _productoService.DisminuirStockAsync(dto.ProductoId, dto.Cantidad);

            await _unitOfWork.SaveChangesAsync();

            return MapToDTO(movimiento);
        }

        public async Task<List<MovimientoDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
        {
            var movimientos = await _unitOfWork.Movimientos.GetByAlmacenAndFechaAsync(almacenId, fecha);
            return movimientos.Select(MapToDTO).ToList();
        }

        public async Task<List<MovimientoDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
        {
            var movimientos = await _unitOfWork.Movimientos.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin);
            return movimientos.Select(MapToDTO).ToList();
        }

        public async Task<List<MovimientoDTO>> GetByTipoAsync(int almacenId, TipoMovimiento tipo)
        {
            var movimientos = await _unitOfWork.Movimientos.GetByAlmacenAndTipoAsync(almacenId, tipo);
            return movimientos.Select(MapToDTO).ToList();
        }

        public async Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha)
        {
            return await _unitOfWork.Movimientos.GetRecaudacionDiariaAsync(almacenId, fecha);
        }

        public async Task<List<MovimientoDTO>> GetByProductoAsync(int productoId)
        {
            var movimientos = await _unitOfWork.Movimientos.GetByProductoAsync(productoId);
            return movimientos.Select(MapToDTO).ToList();
        }

        private MovimientoDTO MapToDTO(Movimiento movimiento)
        {
            return new MovimientoDTO
            {
                Id = movimiento.Id,
                AlmacenId = movimiento.AlmacenId,
                ProductoId = movimiento.ProductoId,
                TipoMovimiento = (int)movimiento.TipoMovimiento,
                Cantidad = movimiento.Cantidad,
                Motivo = movimiento.Motivo,
                Fecha = movimiento.Fecha,
                Usuario = movimiento.Usuario,
                ProductoNombre = movimiento.Producto?.Nombre ?? "N/A",
                TipoMovimientoNombre = movimiento.TipoMovimiento.ToString()
            };
        }
    }
}
```

---

**[CONTINÚA EN SIGUIENTE PARTE - Debido al tamaño, dividiremos en 2 archivos]**

Voy a dividir el documento en 2 archivos para mantener la claridad:
