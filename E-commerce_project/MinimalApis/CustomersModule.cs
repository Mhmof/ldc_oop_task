using Carter;
using E_commerce_project.Data;
using E_commerce_project.models.sup_classes;
using Microsoft.AspNetCore.Routing;

namespace E_commerce_project.MinimalApis
{
    public class CustomersModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/customers", (ApplicationDbContext db) => Results.Json(db.Customers.ToList()));

            app.MapGet("/api/customers/{id}", (Guid id, ApplicationDbContext db) =>
                {
                    var customer = db.Customers.Find(id);
                    return customer == null ? Results.NotFound() : Results.Json(customer);
                });

            app.MapPost("/api/customers", (Customer customer, ApplicationDbContext db) =>
            {
                if (customer == null) return Results.BadRequest();
                db.Customers.Add(customer);
                db.SaveChanges();
                return Results.Created($"/api/customers/{customer.Id}", customer);
            });

            app.MapPut("/api/customers/{id}", (Guid id, Customer updated, ApplicationDbContext db) =>
            {
                if (updated == null || id != updated.Id) return Results.BadRequest();
                var existing = db.Customers.Find(id);
                if (existing == null) return Results.NotFound();
                existing.Name = updated.Name;
                existing.Email = updated.Email;
                existing.ShippingAddress = updated.ShippingAddress;
                db.SaveChanges();
                return Results.NoContent();
            });

            app.MapDelete("/api/customers/{id}", (Guid id, ApplicationDbContext db) =>
            {
                var existing = db.Customers.Find(id);
                if (existing == null) return Results.NotFound();
                db.Customers.Remove(existing);
                db.SaveChanges();
                return Results.NoContent();
            });
        }
    }
}
