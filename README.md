# Retail PMV - Dashboard y Reportes Comparativos

Instrucciones de integración:

1. Copiar las carpetas `Models`, `Data`, `DTOs`, `Interfaces`, `Repositories`, `Services`, `Controllers`, `ViewModels`, `Views`, `wwwroot/js` y `Extensions` a su proyecto ASP.NET Core MVC.
2. Registrar servicios en `Program.cs` / `Startup.cs` usando el método de extensión:

```csharp
services.AddRetailServices(Configuration.GetConnectionString("DefaultConnection"));
```

3. Asegúrese de agregar `Newtonsoft.Json` si usa el helper `JsonConvert` en las vistas.

4. Ejecutar `dotnet ef migrations add InitRetail` y `dotnet ef database update` según corresponda.

Notas:

- Las consultas usan LINQ y EF Core; revise y ajuste índices y tamaño de datos según tráfico.
- Views usan Bootstrap 5 y Chart.js (CDN en la vista de reportes).
- Los badges usan clases Bootstrap para Normal/Bajo/Crítico.

Si desea, puedo crear un proyecto completo y un Dockerfile para ejecutar el PMV.```
