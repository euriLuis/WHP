# InventarioApp

Sistema de gestion de inventarios multi-almacen para Windows, construido con C#, .NET, Windows Forms, Entity Framework Core y SQLite.

## Alcance del MVP

- Gestion de almacenes activos con borrado logico.
- Gestion de categorias por almacen.
- Gestion de productos con codigo unico por almacen, precios, stock y stock minimo.
- Registro de movimientos: entrada, salida y merma.
- Transferencias entre almacenes con flujo pendiente, recibida y rechazada.
- Reportes basicos de movimientos diarios, recaudacion diaria y stock bajo.
- Cierre de caja diario con recaudacion calculada, efectivo recogido, diferencia y deudas por cliente.
- Persistencia local en SQLite mediante `inventario.db`.

## Estructura

```text
InventarioApp.Domain/          Entidades y enums de dominio
InventarioApp.Infrastructure/  DbContext, repositorios y Unit of Work
InventarioApp.Application/     DTOs, servicios y registro de dependencias
InventarioApp.Presentation/    Aplicacion Windows Forms
InventarioApp.Tests/           Tests unitarios e integracion basica
files/                         Documentos originales del plan del MVP
```

## Requisitos

- Windows 10/11.
- .NET SDK 10 instalado.
- Visual Studio 2022 o superior recomendado para abrir la solucion.

## Licencia

Este proyecto es publico para visualizacion, revision y evaluacion, pero no es software open source. Esta publicado bajo una licencia propietaria source-available con todos los derechos de comercializacion y distribucion reservados.

No se permite usar, copiar, modificar, distribuir, revender, publicar binarios, sublicenciar ni incorporar este codigo en otros productos sin permiso escrito del titular. Ver [LICENSE](LICENSE).

## Comandos

Restaurar dependencias:

```powershell
dotnet restore InventarioApp.slnx
```

Compilar:

```powershell
dotnet build InventarioApp.slnx
```

Ejecutar tests:

```powershell
dotnet test InventarioApp.slnx
```

Ejecutar la aplicacion:

```powershell
dotnet run --project InventarioApp.Presentation/InventarioApp.Presentation.csproj
```

Publicar:

```powershell
dotnet publish InventarioApp.Presentation/InventarioApp.Presentation.csproj -c Release -o ./publish
```

El ejecutable publicado queda en:

```text
publish/InventarioApp.Presentation.exe
```

## Base de datos

La aplicacion crea automaticamente `inventario.db` junto al ejecutable. El `DbContext` incluye datos iniciales para:

- `Almacen Principal`
- `Mostrador`
- Categoria `General` para cada almacen

## Estado de validacion

Ultima validacion local:

```powershell
dotnet restore InventarioApp.slnx
dotnet build InventarioApp.slnx --no-restore
dotnet test InventarioApp.slnx --no-build
dotnet publish InventarioApp.Presentation/InventarioApp.Presentation.csproj -c Release -o ./publish
```

Resultado esperado:

- Build sin errores.
- Tests correctos.
- Publicacion generada en `publish/`.
