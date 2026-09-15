using Carter;
using E_commerce_project.Data;
using E_commerce_project.models.classes;
using Microsoft.AspNetCore.Routing;

namespace E_commerce_project.MinimalApis
{
    public class ProductsModule : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/api/products", (ApplicationDbContext db) => Results.Json(db.Products.ToList()));

            app.MapGet("/api/products/{id}", (Guid id, ApplicationDbContext db) =>
                {
                    var product = db.Products.Find(id);
                    return product == null ? Results.NotFound() : Results.Json(product);
                });

            app.MapPost("/api/products", (Product product, ApplicationDbContext db) =>
            {
                if (product == null) return Results.BadRequest();
                db.Products.Add(product);
                db.SaveChanges();
                return Results.Created($"/api/products/{product.Id}", product);
            });

            app.MapPut("/api/products/{id}", (Guid id, Product updated, ApplicationDbContext db) =>
            {
                if (updated == null || id != updated.Id) return Results.BadRequest();
                var existing = db.Products.Find(id);
                if (existing == null) return Results.NotFound();
                existing.Name = updated.Name;
                existing.Price = updated.Price;
                db.SaveChanges();
                return Results.NoContent();
            });

            app.MapDelete("/api/products/{id}", (Guid id, ApplicationDbContext db) =>
            {
                var existing = db.Products.Find(id);
                if (existing == null) return Results.NotFound();
                db.Products.Remove(existing);
                db.SaveChanges();
                return Results.NoContent();
            });
        }
    }
}
