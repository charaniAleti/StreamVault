
using Microsoft.EntityFrameworkCore;
using StreamContentManager.Models;

namespace StreamContentManager.Data
{
    public class StreamContentDbContext :DbContext
    {
        public StreamContentDbContext(DbContextOptions<StreamContentDbContext> options) : base(options) { }

        public DbSet<ContentItem> ContentItems {  get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<Movie> Movies { get;set;  }
        public DbSet<MusicAlbum> MusicAlbums { get; set; }
        public DbSet<AudioBook> AudioBooks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ContentItem>()
                .HasDiscriminator<string>("Content Type");

            modelBuilder.Entity<Movie>().HasData(
                new Movie {
                    Id = 1,
                    Title = "Inception",
                    Description = "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.",
                    ReleaseDate = new DateTime(2010, 7, 16),
                    AgeRating = "PG-13",
                    Genre = "Sci-Fi",
                    Director = "Christopher Nolan",
                    DurationMinutes = 148
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Dark Knight",
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological tests.",
                    ReleaseDate = new DateTime(2008, 7, 18),
                    AgeRating = "PG-13",
                    Genre = "Action",
                    Director = "Christopher Nolan",
                    DurationMinutes = 152
                }
                );
            modelBuilder.Entity<Series>().HasData(
                new Series {
                    Id = 3, 
                    Title = "Breaking Bad",
                    Description = "A chemistry teacher diagnosed with inoperable lung cancer turns to manufacturing and selling methamphetamine with a former student.",
                    ReleaseDate = new DateTime(2008, 1, 20),
                    AgeRating = "TV-MA",
                    Genre = "Drama",
                    SeasonsCount = 5,
                    EpisodesCount = 62
                },
               new Series
               {
                   Id = 4,
                   Title = "Stranger Things",
                   Description = "When a young boy vanishes, a small town uncovers a mystery involving secret experiments, terrifying supernatural forces and one strange little girl.",
                   ReleaseDate = new DateTime(2016, 7, 15),
                   AgeRating = "TV-14",
                   Genre = "Fantasy",
                   SeasonsCount = 4,
                   EpisodesCount = 34
               }
               );
            modelBuilder.Entity<MusicAlbum>().HasData(
                new MusicAlbum {
                    Id = 5,
                    Title = "Abbey Road",
                    Description = "The eleventh studio album by the English rock band the Beatles, notable for its complex song structures and innovative production.",
                    ReleaseDate = new DateTime(1969, 9, 26),
                    AgeRating = "G",
                    Genre = "Rock",
                    Artist = "The Beatles",
                    RecordLabel = "Apple Records",
                    TrackCount = 17
                },
                new MusicAlbum
                {
                    Id = 6,
                    Title = "Random Access Memories",
                    Description = "A celebration of late 1970s and early 1980s American music, particularly from Los Angeles, featuring live orchestration.",
                    ReleaseDate = new DateTime(2013, 5, 17),
                    AgeRating = "G",
                    Genre = "Electronic",
                    Artist = "Daft Punk",
                    RecordLabel = "Columbia Records",
                    TrackCount = 13
                }
                );
            modelBuilder.Entity<AudioBook>().HasData(
                new AudioBook {
                    Id = 7,
                    Title = "Atomic Habits",
                    Description = "No matter your goals, Atomic Habits offers a proven framework for improving every day from one of the world's leading experts.",
                    ReleaseDate = new DateTime(2018, 10, 16),
                    AgeRating = "G",
                    Genre = "Self-Help",
                    Author = "James Clear",
                    Narrator = "James Clear",
                    DurationMinutes = 320
                },
                 new AudioBook
                 {
                     Id = 8,
                     Title = "Project Hail Mary",
                     Description = "Ryland Grace is the sole survivor on a desperate, last-chance mission to save humanity and the earth itself from an extinction-level event.",
                     ReleaseDate = new DateTime(2021, 5, 4),
                     AgeRating = "PG",
                     Genre = "Sci-Fi",
                     Author = "Andy Weir",
                     Narrator = "Ray Porter",
                     DurationMinutes = 960
                 }
                );

        }

    }
}
