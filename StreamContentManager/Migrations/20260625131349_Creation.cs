using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StreamContentManager.Migrations
{
    /// <inheritdoc />
    public partial class Creation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContentItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AgeRating = table.Column<string>(type: "TEXT", nullable: false),
                    Genre = table.Column<string>(type: "TEXT", nullable: false),
                    ContentType = table.Column<string>(name: "Content Type", type: "TEXT", maxLength: 13, nullable: false),
                    Author = table.Column<string>(type: "TEXT", nullable: true),
                    Narrator = table.Column<string>(type: "TEXT", nullable: true),
                    DurationMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    Director = table.Column<string>(type: "TEXT", nullable: true),
                    Movie_DurationMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    Artist = table.Column<string>(type: "TEXT", nullable: true),
                    TrackCount = table.Column<int>(type: "INTEGER", nullable: true),
                    RecordLabel = table.Column<string>(type: "TEXT", nullable: true),
                    EpisodesCount = table.Column<int>(type: "INTEGER", nullable: true),
                    SeasonsCount = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ContentItems",
                columns: new[] { "Id", "AgeRating", "Content Type", "Description", "Director", "Movie_DurationMinutes", "Genre", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, "PG-13", "Movie", "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.", "Christopher Nolan", 148, "Sci-Fi", new DateTime(2010, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inception" },
                    { 2, "PG-13", "Movie", "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological tests.", "Christopher Nolan", 152, "Action", new DateTime(2008, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Dark Knight" }
                });

            migrationBuilder.InsertData(
                table: "ContentItems",
                columns: new[] { "Id", "AgeRating", "Content Type", "Description", "EpisodesCount", "Genre", "ReleaseDate", "SeasonsCount", "Title" },
                values: new object[,]
                {
                    { 3, "TV-MA", "Series", "A chemistry teacher diagnosed with inoperable lung cancer turns to manufacturing and selling methamphetamine with a former student.", 62, "Drama", new DateTime(2008, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Breaking Bad" },
                    { 4, "TV-14", "Series", "When a young boy vanishes, a small town uncovers a mystery involving secret experiments, terrifying supernatural forces and one strange little girl.", 34, "Fantasy", new DateTime(2016, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Stranger Things" }
                });

            migrationBuilder.InsertData(
                table: "ContentItems",
                columns: new[] { "Id", "AgeRating", "Artist", "Content Type", "Description", "Genre", "RecordLabel", "ReleaseDate", "Title", "TrackCount" },
                values: new object[,]
                {
                    { 5, "G", "The Beatles", "MusicAlbum", "The eleventh studio album by the English rock band the Beatles, notable for its complex song structures and innovative production.", "Rock", "Apple Records", new DateTime(1969, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Abbey Road", 17 },
                    { 6, "G", "Daft Punk", "MusicAlbum", "A celebration of late 1970s and early 1980s American music, particularly from Los Angeles, featuring live orchestration.", "Electronic", "Columbia Records", new DateTime(2013, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Random Access Memories", 13 }
                });

            migrationBuilder.InsertData(
                table: "ContentItems",
                columns: new[] { "Id", "AgeRating", "Author", "Content Type", "Description", "DurationMinutes", "Genre", "Narrator", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 7, "G", "James Clear", "AudioBook", "No matter your goals, Atomic Habits offers a proven framework for improving every day from one of the world's leading experts.", 320, "Self-Help", "James Clear", new DateTime(2018, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Atomic Habits" },
                    { 8, "PG", "Andy Weir", "AudioBook", "Ryland Grace is the sole survivor on a desperate, last-chance mission to save humanity and the earth itself from an extinction-level event.", 960, "Sci-Fi", "Ray Porter", new DateTime(2021, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Project Hail Mary" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentItems");
        }
    }
}
