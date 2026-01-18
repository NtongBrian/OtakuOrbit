using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OtakuOrbit.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnimeSeries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: true),
                    Studio = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnimeSeries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    AnimeSeriesId = table.Column<int>(type: "int", nullable: true),
                    ProductType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Size = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Material = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    IsLimitedEdition = table.Column<bool>(type: "bit", nullable: false),
                    IsPreOrder = table.Column<bool>(type: "bit", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_AnimeSeries_AnimeSeriesId",
                        column: x => x.AnimeSeriesId,
                        principalTable: "AnimeSeries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AnimeSeries",
                columns: new[] { "Id", "Description", "ImageUrl", "ReleaseYear", "Studio", "Title" },
                values: new object[,]
                {
                    { 1, "Ninja adventure series", null, 2002, "Studio Pierrot", "Naruto" },
                    { 2, "Pirate adventure series", null, 1999, "Toei Animation", "One Piece" },
                    { 3, "Demon hunting series", null, 2019, "Ufotable", "Demon Slayer" },
                    { 4, "Superhero academy series", null, 2016, "Bones", "My Hero Academia" },
                    { 5, "Humanity's last stand against giant humanoid creatures", null, 2013, "Wit Studio/MAPPA", "Attack on Titan" },
                    { 6, "Epic battles and power-ups in this classic shonen series", null, 1989, "Toei Animation", "Dragon Ball Z" },
                    { 7, "Heartwarming Studio Ghibli film about forest spirits", null, 1988, "Studio Ghibli", "My Neighbor Totoro" },
                    { 8, "Modern sorcerers battle cursed spirits", null, 2020, "MAPPA", "Jujutsu Kaisen" },
                    { 9, "Magical girl team battles evil in the name of the moon", null, 1992, "Toei Animation", "Sailor Moon" },
                    { 10, "Psychological thriller about a notebook that kills", null, 2006, "Madhouse", "Death Note" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "IconClass", "Name" },
                values: new object[,]
                {
                    { 1, "Collectible anime figurines", "fa-solid fa-robot", "Figurines" },
                    { 2, "Anime t-shirts, hoodies, and clothing", "fa-solid fa-shirt", "Apparel" },
                    { 3, "Anime posters and wall scrolls", "fa-solid fa-image", "Posters" },
                    { 4, "Anime keychains, bags, and accessories", "fa-solid fa-glasses", "Accessories" },
                    { 5, "Anime stuffed toys and plushies", "fa-solid fa-stuffed-toy", "Plushies" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AnimeSeriesId", "CategoryId", "Color", "CreatedDate", "Description", "ImageUrl", "IsFeatured", "IsLimitedEdition", "IsPreOrder", "Manufacturer", "Material", "Name", "Price", "ProductType", "ReleaseDate", "Size", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 1, 1, "Orange/Blue", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Limited edition Naruto figurine with Rasengan effect. High-quality PVC material with detailed painting.", "/images/default-product.png", true, true, false, "Bandai", "PVC", "Naruto Uzumaki Figurine", 49.99m, "Figurine", null, "15cm", 50 },
                    { 2, 2, 4, "Yellow", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Official replica of Monkey D. Luffy's straw hat. Perfect for cosplay or display.", "/images/default-product.png", false, false, false, "Toei", "Straw/Cotton", "One Piece Straw Hat", 29.99m, "Accessory", null, "One Size", 100 },
                    { 3, 3, 2, "Black", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "100% Cotton t-shirt with Tanjiro Kamado design. Machine washable.", "/images/default-product.png", true, false, false, "Aniplex", "Cotton", "Demon Slayer T-Shirt", 24.99m, "T-Shirt", null, "L", 75 },
                    { 4, 4, 3, "Full Color", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Large format poster featuring all Class 1-A students. Glossy finish.", "/images/default-product.png", false, false, false, "Funimation", "Glossy Paper", "My Hero Academia Poster", 14.99m, "Poster", null, "24x36 inches", 200 },
                    { 5, 5, 2, "Brown", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Official replica of the Survey Corps jacket from Attack on Titan. Premium quality with embroidered wings of freedom.", "/images/default-product.png", true, false, false, "Kodansha", "Polyester/Cotton Blend", "Attack on Titan Survey Corps Jacket", 89.99m, "Jacket", null, "M", 30 },
                    { 6, 6, 1, "Yellow/Orange", new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Collectible Funko Pop figure of Goku in Super Saiyan form. Vinyl figure with detailed painting.", "/images/default-product.png", false, false, false, "Funko", "Vinyl", "Dragon Ball Z Goku Funko Pop", 19.99m, "Vinyl Figure", null, "10cm", 150 },
                    { 7, 7, 5, "Grey", new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Soft and huggable Totoro plushie from My Neighbor Totoro. High-quality plush material.", "/images/default-product.png", true, false, false, "Studio Ghibli", "Polyester Fiber", "Studio Ghibli Totoro Plushie", 34.99m, "Plush Toy", null, "Large (30cm)", 80 },
                    { 8, 8, 2, "Navy Blue", new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unisex hoodie with Jujutsu Kaisen logo and characters. Fleece lining for warmth.", "/images/default-product.png", false, false, false, "MAPPA", "Cotton/Polyester", "Jujutsu Kaisen Hoodie", 44.99m, "Hoodie", null, "XL", 60 },
                    { 9, 9, 4, "Gold/Pink", new DateTime(2024, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Light-up transformation brooch replica from Sailor Moon. With sound effects and LED lights.", "/images/default-product.png", false, true, false, "Toei", "Metal/Plastic", "Sailor Moon Transformation Brooch", 39.99m, "Jewelry", null, "One Size", 45 },
                    { 10, 10, 4, "Black", new DateTime(2024, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Official replica of the Death Note notebook. Comes with rules sheet and Ryuk illustration.", "/images/default-product.png", true, false, false, "Madhouse", "Leatherette/Paper", "Death Note Notebook Replica", 29.99m, "Notebook", null, "A5", 120 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_AnimeSeriesId",
                table: "Products",
                column: "AnimeSeriesId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "AnimeSeries");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
