using MenuApi.Entities;
using Microsoft.AspNetCore.Identity;

namespace MenuApi.Data;

public static class DbSeeder
{
    public static void Seed(MenuContext context)
    {
        if (context.Users.Any()) return;

        var owner = new User
        {
            RestaurantName = "La Esquina",
            Email = "dueno@laesquina.com",
            FirstName = "Juan",
            LastName = "Perez",
            Address = "Av. Pellegrini 1500, Rosario",
            PhoneNumber = "3415551234",
            ImageUrl = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?w=800"
        };
        owner.Password = new PasswordHasher<User>().HashPassword(owner, "1234");

        var burgers = new Category
        {
            Name = "Hamburguesas",
            Description = "Hechas con carne 100% vacuna.",
            ImageUrl = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=800",
            User = owner
        };
        var drinks = new Category
        {
            Name = "Bebidas",
            Description = "Tragos, gaseosas y cervezas.",
            ImageUrl = "https://images.unsplash.com/photo-1544145945-f90425340c7e?w=800",
            User = owner
        };

        context.Products.AddRange(
            new Product { Name = "Clasica", Description = "Carne, queso, lechuga y tomate.", Price = 9000, Featured = true, Category = burgers, User = owner },
            new Product { Name = "Doble cheddar", Description = "Doble carne y doble cheddar.", Price = 12000, Discount = 15, Category = burgers, User = owner },
            new Product { Name = "Cerveza tirada", Description = "Pinta de rubia.", Price = 4000, HasHappyHour = true, Category = drinks, User = owner },
            new Product { Name = "Limonada", Description = "Con menta y jengibre.", Price = 3500, Category = drinks, User = owner }
        );

        context.SaveChanges();
    }
}
