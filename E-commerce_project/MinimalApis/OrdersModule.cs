using Carter;
using E_commerce_project.Data;
using E_commerce_project.models.classes;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace E_commerce_project.MinimalApis
{
    public class OrdersModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/orders", (ApplicationDbContext db) =>
            {
                var orders = db.Orders
                    .Include(o => o.Items).ThenInclude(i => i.ProductItem)
                    .Include(o => o.OrderUser)
                    .ToList();
                return Results.Json(orders);
            });

            app.MapGet("/api/orders/{id}", (Guid id, ApplicationDbContext db) =>
            {
                var order = db.Orders
                    .Include(o => o.Items).ThenInclude(i => i.ProductItem)
                    .Include(o => o.OrderUser)
                    .FirstOrDefault(o => o.Id == id);
                return order == null ? Results.NotFound() : Results.Json(order);
            });

            app.MapPost("/api/orders", (Order order, ApplicationDbContext db) =>
            {
                if (order == null) return Results.BadRequest();
                if (order.Id == Guid.Empty) order.Id = Guid.NewGuid();
                if (order.Items != null)
                {
                    foreach (var it in order.Items)
                    {
                        if (it.Id == Guid.Empty) it.Id = Guid.NewGuid();
                    }
                }
                db.Orders.Add(order);
                db.SaveChanges();
                return Results.Created($"/api/orders/{order.Id}", order);
            });

            app.MapPut("/api/orders/{id}", (Guid id, Order updated, ApplicationDbContext db) =>
            {
                if (updated == null || id != updated.Id) return Results.BadRequest();
                var existing = db.Orders
                    .Include(o => o.Items)
                    .FirstOrDefault(o => o.Id == id);
                if (existing == null) return Results.NotFound();
                existing.OrderUser = updated.OrderUser ?? existing.OrderUser;
                existing.Items.Clear();
                if (updated.Items != null)
                {
                    foreach (var it in updated.Items)
                    {
                        if (it.Id == Guid.Empty) it.Id = Guid.NewGuid();
                        existing.Items.Add(it);
                    }
                }
                db.SaveChanges();
                return Results.NoContent();
            });

            app.MapDelete("/api/orders/{id}", (Guid id, ApplicationDbContext db) =>
            {
                var existing = db.Orders.Find(id);
                if (existing == null) return Results.NotFound();
                db.Orders.Remove(existing);
                db.SaveChanges();
                return Results.NoContent();
            });
        }
    }
}
