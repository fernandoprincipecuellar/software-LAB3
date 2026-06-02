using System;
using System.Linq;
using RetailPMV.Models;

namespace RetailPMV.Data
{
    // Inicializador simple de datos de ejemplo
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            try
            {
                if (context.Productos.Any()) return; // ya sembrado
            }
            catch
            {
                // En caso de que la tabla no exista aún (sin migraciones), continuamos para crear datos
            }

            // Lista de 15 productos tipo minimarket
            var productNames = new[] {
                "Agua 500ml",
                "Gaseosa 1.5L",
                "Leche 1L",
                "Pan Baguette",
                "Arroz 1kg",
                "Azúcar 1kg",
                "Aceite 1L",
                "Café 250g",
                "Galletas Pack",
                "Chocolates",
                "Yogurt 200g",
                "Queso Barra",
                "Jugo 1L",
                "Papel Higiénico 4u",
                "Detergente 1L"
            };
            var rnd = new Random(12345);
            var productos = new System.Collections.Generic.List<RetailPMV.Models.Product>();

            foreach (var name in productNames)
            {
                // asignar precio base y stocks aleatorios
                var precio = Math.Round((decimal)(rnd.NextDouble() * 90.0 + 5.0), 2);
                // stocks más realistas para evitar agotados tras la simulación
                var stockMin = rnd.Next(10, 50);
                // stock inicial alto para que las ventas simuladas no dejen todo en 0
                var stockActual = rnd.Next(150, 301);
                productos.Add(new RetailPMV.Models.Product { Nombre = name, StockActual = stockActual, StockMinimo = stockMin, Precio = precio });
            }

            context.Productos.AddRange(productos);
            context.SaveChanges();

            // Generar ventas simuladas en los últimos 60 días, al menos 300 registros
            var ventas = new System.Collections.Generic.List<RetailPMV.Models.Venta>();
            var detalles = new System.Collections.Generic.List<RetailPMV.Models.DetalleVenta>();
            int targetVentas = 320;
            int created = 0;
            var today = DateTime.Today;

            while (created < targetVentas)
            {
                // fecha aleatoria en rango 0..59 dias atras
                var daysAgo = rnd.Next(0, 60);
                var fecha = today.AddDays(-daysAgo).AddHours(rnd.Next(8, 20)).AddMinutes(rnd.Next(0, 59));

                var venta = new RetailPMV.Models.Venta { FechaVenta = fecha, Total = 0m };
                context.Ventas.Add(venta);
                context.SaveChanges(); // necesitamos id para FK

                // 1..4 items por venta
                int items = rnd.Next(1, 5);
                decimal totalVenta = 0m;
                for (int i = 0; i < items; i++)
                {
                    var prod = productos[rnd.Next(productos.Count)];
                    int cantidad = rnd.Next(1, 5);
                    // small price variation +/-10%
                    var unit = Math.Round(prod.Precio * (decimal)(1 + (rnd.NextDouble() - 0.5) * 0.2), 2);
                    var subtotal = unit * cantidad;

                    detalles.Add(new RetailPMV.Models.DetalleVenta
                    {
                        VentaId = venta.Id,
                        ProductoId = prod.Id,
                        Cantidad = cantidad,
                        PrecioUnitario = unit,
                        Subtotal = subtotal
                    });

                    totalVenta += subtotal;

                    // Reducir stock para simular ventas (no negativo)
                    prod.StockActual = Math.Max(0, prod.StockActual - cantidad);
                }

                venta.Total = Math.Round(totalVenta, 2);
                // persistimos cambios del total y stocks en lote
                context.Ventas.Update(venta);
                context.Productos.UpdateRange(productos);
                if (detalles.Count >= 100)
                {
                    context.DetalleVentas.AddRange(detalles);
                    context.SaveChanges();
                    detalles.Clear();
                }

                created++;
            }

            if (detalles.Count > 0)
            {
                context.DetalleVentas.AddRange(detalles);
            }

            context.SaveChanges();
        }
    }
}