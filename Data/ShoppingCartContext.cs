using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ShoppingCartWebForm.Models;

namespace ShoppingCartWebForm.Data
{
    public class ShoppingCartContext : DbContext
    {
        private static readonly InMemoryDatabaseRoot DatabaseRoot = new InMemoryDatabaseRoot();
        private static readonly object SeedLock = new object();

        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // El root estatico hace que la base en memoria viva durante toda la ejecucion de la app.
                optionsBuilder.UseInMemoryDatabase("ShoppingCartWebFormDb", DatabaseRoot);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId);
        }

        public static void Initialize()
        {
            lock (SeedLock)
            {
                using (var context = new ShoppingCartContext())
                {
                    context.Database.EnsureCreated();

                    if (context.Products.Any())
                    {
                        return;
                    }

                    context.Products.AddRange(CrearProductosIniciales());
                    context.SaveChanges();
                }
            }
        }

        private static IEnumerable<Product> CrearProductosIniciales()
        {
            return new List<Product>
            {
                new Product
                {
                    Name = "Auriculares Urbanos",
                    Description = "Sonido claro, almohadillas comodas y bateria para una jornada completa.",
                    Price = 59.90m,
                    Stock = 18,
                    Category = "Audio",
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                },
                new Product
                {
                    Name = "Mochila Ejecutiva",
                    Description = "Compartimentos protegidos, tela resistente y diseno sobrio para moverse ligero.",
                    Price = 74.50m,
                    Stock = 12,
                    Category = "Accesorios",
                    ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                },
                new Product
                {
                    Name = "Termo de Acero",
                    Description = "Mantiene bebidas frias o calientes y cabe bien en escritorios, autos y mochilas.",
                    Price = 24.99m,
                    Stock = 25,
                    Category = "Hogar",
                    ImageUrl = "https://images.unsplash.com/photo-1602143407151-7111542de6e8?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                },
                new Product
                {
                    Name = "Teclado Mecanico",
                    Description = "Teclas suaves, respuesta rapida y acabado compacto para trabajar o jugar mejor.",
                    Price = 89.00m,
                    Stock = 10,
                    Category = "Tecnologia",
                    ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                },
                new Product
                {
                    Name = "Lampara de Escritorio",
                    Description = "Luz calida regulable, base firme y estilo limpio para cualquier espacio de trabajo.",
                    Price = 39.75m,
                    Stock = 16,
                    Category = "Hogar",
                    ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                },
                new Product
                {
                    Name = "Libreta Premium",
                    Description = "Papel grueso, portada rigida y paginas listas para ideas, planes y bocetos.",
                    Price = 14.25m,
                    Stock = 30,
                    Category = "Papeleria",
                    ImageUrl = "https://images.unsplash.com/photo-1517842645767-c639042777db?auto=format&fit=crop&w=900&q=80",
                    IsActive = true
                }
            };
        }
    }
}
