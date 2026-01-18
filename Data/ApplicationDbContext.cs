using Microsoft.EntityFrameworkCore;
using OtakuOrbit.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OtakuOrbit.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for each model (these become database tables)
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AnimeSeries> AnimeSeries { get; set; }

        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.AnimeSeries)
                .WithMany(a => a.Products)
                .HasForeignKey(p => p.AnimeSeriesId)
                .OnDelete(DeleteBehavior.SetNull);

            // ========== SEED DATA ==========

            // Seed Admin User
            modelBuilder.Entity<AdminUser>().HasData(
                new AdminUser
                {
                    Id = 1,
                    Email = "admin@otakumorbit.com",
                    Password = "admin123",
                    Name = "Administrator"
                }
            );

            // Seed Demo Customer
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Email = "customer@example.com",
                    Password = "password123",
                    FullName = "Demo Customer",
                }
            );

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Figurines", Description = "Collectible anime figurines", IconClass = "fa-solid fa-robot" },
                new Category { Id = 2, Name = "Apparel", Description = "Anime t-shirts, hoodies, and clothing", IconClass = "fa-solid fa-shirt" },
                new Category { Id = 3, Name = "Posters", Description = "Anime posters and wall scrolls", IconClass = "fa-solid fa-image" },
                new Category { Id = 4, Name = "Accessories", Description = "Anime keychains, bags, and accessories", IconClass = "fa-solid fa-glasses" },
                new Category { Id = 5, Name = "Plushies", Description = "Anime stuffed toys and plushies", IconClass = "fa-solid fa-stuffed-toy" }
            );

            // Seed AnimeSeries (10 series)
            modelBuilder.Entity<AnimeSeries>().HasData(
                new AnimeSeries { Id = 1, Title = "Naruto", Description = "Ninja adventure series", ReleaseYear = 2002, Studio = "Studio Pierrot" },
                new AnimeSeries { Id = 2, Title = "One Piece", Description = "Pirate adventure series", ReleaseYear = 1999, Studio = "Toei Animation" },
                new AnimeSeries { Id = 3, Title = "Demon Slayer", Description = "Demon hunting series", ReleaseYear = 2019, Studio = "Ufotable" },
                new AnimeSeries { Id = 4, Title = "My Hero Academia", Description = "Superhero academy series", ReleaseYear = 2016, Studio = "Bones" },
                new AnimeSeries { Id = 5, Title = "Attack on Titan", Description = "Humanity's last stand against giant humanoid creatures", ReleaseYear = 2013, Studio = "Wit Studio/MAPPA" },
                new AnimeSeries { Id = 6, Title = "Dragon Ball Z", Description = "Epic battles and power-ups in this classic shonen series", ReleaseYear = 1989, Studio = "Toei Animation" },
                new AnimeSeries { Id = 7, Title = "My Neighbor Totoro", Description = "Heartwarming Studio Ghibli film about forest spirits", ReleaseYear = 1988, Studio = "Studio Ghibli" },
                new AnimeSeries { Id = 8, Title = "Jujutsu Kaisen", Description = "Modern sorcerers battle cursed spirits", ReleaseYear = 2020, Studio = "MAPPA" },
                new AnimeSeries { Id = 9, Title = "Sailor Moon", Description = "Magical girl team battles evil in the name of the moon", ReleaseYear = 1992, Studio = "Toei Animation" },
                new AnimeSeries { Id = 10, Title = "Death Note", Description = "Psychological thriller about a notebook that kills", ReleaseYear = 2006, Studio = "Madhouse" }
            );

            // Seed Products (10 products)
            modelBuilder.Entity<Product>().HasData(
                // Product 1
                new Product
                {
                    Id = 1,
                    Name = "Naruto Uzumaki Figurine",
                    Description = "Limited edition Naruto figurine with Rasengan effect. High-quality PVC material with detailed painting.",
                    Price = 49.99m,
                    CategoryId = 1,
                    AnimeSeriesId = 1,
                    ProductType = "Figurine",
                    Size = "15cm",
                    Color = "Orange/Blue",
                    Material = "PVC",
                    Manufacturer = "Bandai",
                    StockQuantity = 50,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = true,
                    IsLimitedEdition = true,
                    CreatedDate = new DateTime(2024, 1, 15)
                },
                // Product 2
                new Product
                {
                    Id = 2,
                    Name = "One Piece Straw Hat",
                    Description = "Official replica of Monkey D. Luffy's straw hat. Perfect for cosplay or display.",
                    Price = 29.99m,
                    CategoryId = 4,
                    AnimeSeriesId = 2,
                    ProductType = "Accessory",
                    Size = "One Size",
                    Color = "Yellow",
                    Material = "Straw/Cotton",
                    Manufacturer = "Toei",
                    StockQuantity = 100,
                    ImageUrl = "/images/default-product.png",
                    CreatedDate = new DateTime(2024, 2, 1)
                },
                // Product 3
                new Product
                {
                    Id = 3,
                    Name = "Demon Slayer T-Shirt",
                    Description = "100% Cotton t-shirt with Tanjiro Kamado design. Machine washable.",
                    Price = 24.99m,
                    CategoryId = 2,
                    AnimeSeriesId = 3,
                    ProductType = "T-Shirt",
                    Size = "L",
                    Color = "Black",
                    Material = "Cotton",
                    Manufacturer = "Aniplex",
                    StockQuantity = 75,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = true,
                    CreatedDate = new DateTime(2024, 1, 20)
                },
                // Product 4
                new Product
                {
                    Id = 4,
                    Name = "My Hero Academia Poster",
                    Description = "Large format poster featuring all Class 1-A students. Glossy finish.",
                    Price = 14.99m,
                    CategoryId = 3,
                    AnimeSeriesId = 4,
                    ProductType = "Poster",
                    Size = "24x36 inches",
                    Color = "Full Color",
                    Material = "Glossy Paper",
                    Manufacturer = "Funimation",
                    StockQuantity = 200,
                    ImageUrl = "/images/default-product.png",
                    CreatedDate = new DateTime(2024, 2, 10)
                },
                // Product 5
                new Product
                {
                    Id = 5,
                    Name = "Attack on Titan Survey Corps Jacket",
                    Description = "Official replica of the Survey Corps jacket from Attack on Titan. Premium quality with embroidered wings of freedom.",
                    Price = 89.99m,
                    CategoryId = 2,
                    AnimeSeriesId = 5,
                    ProductType = "Jacket",
                    Size = "M",
                    Color = "Brown",
                    Material = "Polyester/Cotton Blend",
                    Manufacturer = "Kodansha",
                    StockQuantity = 30,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = true,
                    IsLimitedEdition = false,
                    CreatedDate = new DateTime(2024, 2, 15)
                },
                // Product 6
                new Product
                {
                    Id = 6,
                    Name = "Dragon Ball Z Goku Funko Pop",
                    Description = "Collectible Funko Pop figure of Goku in Super Saiyan form. Vinyl figure with detailed painting.",
                    Price = 19.99m,
                    CategoryId = 1,
                    AnimeSeriesId = 6,
                    ProductType = "Vinyl Figure",
                    Size = "10cm",
                    Color = "Yellow/Orange",
                    Material = "Vinyl",
                    Manufacturer = "Funko",
                    StockQuantity = 150,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = false,
                    CreatedDate = new DateTime(2024, 1, 25)
                },
                // Product 7
                new Product
                {
                    Id = 7,
                    Name = "Studio Ghibli Totoro Plushie",
                    Description = "Soft and huggable Totoro plushie from My Neighbor Totoro. High-quality plush material.",
                    Price = 34.99m,
                    CategoryId = 5,
                    AnimeSeriesId = 7,
                    ProductType = "Plush Toy",
                    Size = "Large (30cm)",
                    Color = "Grey",
                    Material = "Polyester Fiber",
                    Manufacturer = "Studio Ghibli",
                    StockQuantity = 80,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = true,
                    CreatedDate = new DateTime(2024, 2, 5)
                },
                // Product 8
                new Product
                {
                    Id = 8,
                    Name = "Jujutsu Kaisen Hoodie",
                    Description = "Unisex hoodie with Jujutsu Kaisen logo and characters. Fleece lining for warmth.",
                    Price = 44.99m,
                    CategoryId = 2,
                    AnimeSeriesId = 8,
                    ProductType = "Hoodie",
                    Size = "XL",
                    Color = "Navy Blue",
                    Material = "Cotton/Polyester",
                    Manufacturer = "MAPPA",
                    StockQuantity = 60,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = false,
                    CreatedDate = new DateTime(2024, 2, 20)
                },
                // Product 9
                new Product
                {
                    Id = 9,
                    Name = "Sailor Moon Transformation Brooch",
                    Description = "Light-up transformation brooch replica from Sailor Moon. With sound effects and LED lights.",
                    Price = 39.99m,
                    CategoryId = 4,
                    AnimeSeriesId = 9,
                    ProductType = "Jewelry",
                    Size = "One Size",
                    Color = "Gold/Pink",
                    Material = "Metal/Plastic",
                    Manufacturer = "Toei",
                    StockQuantity = 45,
                    ImageUrl = "/images/default-product.png",
                    IsLimitedEdition = true,
                    CreatedDate = new DateTime(2024, 1, 30)
                },
                // Product 10
                new Product
                {
                    Id = 10,
                    Name = "Death Note Notebook Replica",
                    Description = "Official replica of the Death Note notebook. Comes with rules sheet and Ryuk illustration.",
                    Price = 29.99m,
                    CategoryId = 4,
                    AnimeSeriesId = 10,
                    ProductType = "Notebook",
                    Size = "A5",
                    Color = "Black",
                    Material = "Leatherette/Paper",
                    Manufacturer = "Madhouse",
                    StockQuantity = 120,
                    ImageUrl = "/images/default-product.png",
                    IsFeatured = true,
                    CreatedDate = new DateTime(2024, 2, 12)
                }
            );
        }
    }
}