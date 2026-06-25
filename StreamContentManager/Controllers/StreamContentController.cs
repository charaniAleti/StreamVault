using Microsoft.AspNetCore.Mvc;
using StreamContentManager.Data;
using StreamContentManager.Models;
using StreamContentManager.Models.ViewModels;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace StreamContentManager.Controllers
{
    public class StreamContentController : Controller
    {
        private readonly StreamContentDbContext _context;

        public StreamContentController(StreamContentDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string contentType)
        {
            // 1. ALWAYS initialize the query from the DbContext
            IQueryable<ContentItem> query = _context.ContentItems;

            // 2. Safely apply the Title/Search filter
            if (!string.IsNullOrEmpty(searchString))
            {
                string lower = searchString.ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(lower));
            }

            // 3. Apply the type filter using independent if-statements 
            // to keep the base type strictly bound to IQueryable<ContentItem>
            if (!string.IsNullOrEmpty(contentType))
            {
                if (contentType.Equals("Movie", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OfType<Movie>();
                }
                else if (contentType.Equals("Series", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OfType<Series>();
                }
                else if (contentType.Equals("Audiobook", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OfType<AudioBook>(); // Check if your model is Audiobook or AudioBook
                }
                else if (contentType.Equals("MusicAlbum", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OfType<MusicAlbum>();
                }
            }

            var items = await query.ToListAsync();
             
            return View(items);
        }
       
        // 2. CREATE PAGE (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ContentItemViewModel());
        }

      // 3. CREATE PAGE (POST)
      [HttpPost]
      [ValidateAntiForgeryToken]
      public async Task<IActionResult> Create(ContentItemViewModel model)
      {
            SanitizeValidationErrors(model);

          if (!ModelState.IsValid) return View(model);

          // Factory pattern mapping to handle inheritance cleanly
          ContentItem entity = model.SelectedType switch
          {
              "Movie" => new Movie { Director = model.Movie_Director, DurationMinutes = (int)model.Movie_DurationMinutes },
              "Series" => new Series { SeasonsCount = (int)model.Series_SeasonsCount, EpisodesCount = (int)model.Series_EpisodesCount },
              "Audiobook" => new AudioBook { Author = model.Audiobook_Author, Narrator = model.Audiobook_Narrator, DurationMinutes = (int)model.Audiobook_DurationMinutes },
              "MusicAlbum" => new MusicAlbum { Artist = model.Music_Artist, TrackCount = (int)model.Music_TrackCount, RecordLabel = model.Music_RecordLabel },
              _ => throw new InvalidOperationException("Invalid type selection")
          };

          // Map shared core metadata properties
          entity.Title = model.Title;
          entity.Description = model.Description;
          entity.Genre = model.Genre;
          entity.AgeRating = model.AgeRating;
          entity.ReleaseDate = model.ReleaseDate ?? DateTime.UtcNow;

          _context.ContentItems.Add(entity);
          await _context.SaveChangesAsync();

          return RedirectToAction(nameof(Index));
      }

      // 4. DELETE ACTION
      [HttpPost]
      public async Task<IActionResult> Delete(int id)
      {
          var item = await _context.ContentItems.FindAsync(id);
          if (item != null)
          {
              _context.ContentItems.Remove(item);
              await _context.SaveChangesAsync();
          }
          return RedirectToAction(nameof(Index));
      }
          // 1. EDIT PAGE (GET)
          [HttpGet]
          public async Task<IActionResult> Edit(int id)
          {

              var item = await _context.ContentItems.FindAsync(id);
              if (item == null) return NotFound();

              // Initialize our unified view model with core shared fields
              var model = new ContentItemViewModel
              {
                  Id = item.Id,
                  Title = item.Title,
                  Description = item.Description,
                  Genre = item.Genre,
                  AgeRating = item.AgeRating,
                  ReleaseDate = item.ReleaseDate
              };

              // Use pattern matching to determine the type and populate type-specific properties
              if (item is Movie movie)
              {
                  model.SelectedType = "Movie";
                  model.Movie_Director = movie.Director;
                  model.Movie_DurationMinutes = movie.DurationMinutes;
              }
              else if (item is Series series)
              {
                  model.SelectedType = "Series";
                  model.Series_SeasonsCount = series.SeasonsCount;
                  model.Series_EpisodesCount = series.EpisodesCount;
              }
              else if (item is AudioBook audiobook)
              {
                  model.SelectedType = "Audiobook";
                  model.Audiobook_Author = audiobook.Author;
                  model.Audiobook_Narrator = audiobook.Narrator;
                  model.Audiobook_DurationMinutes = audiobook.DurationMinutes;
              }
              else if (item is MusicAlbum album)
              {
                  model.SelectedType = "MusicAlbum";
                  model.Music_Artist = album.Artist;
                  model.Music_TrackCount = album.TrackCount;
                  model.Music_RecordLabel = album.RecordLabel;
              }

              return View(model);
          }

          // 2. EDIT PAGE (POST)
          [HttpPost]
          [ValidateAntiForgeryToken]
          public async Task<IActionResult> Edit(ContentItemViewModel model)
          {
            SanitizeValidationErrors(model);

              if (!ModelState.IsValid) return View(model);

              var entity = await _context.ContentItems.FindAsync(model.Id);
              if (entity == null) return NotFound();

     
              entity.Title = model.Title;
              entity.Description = model.Description;
              entity.Genre = model.Genre;
              entity.AgeRating = model.AgeRating;
              entity.ReleaseDate = model.ReleaseDate ?? DateTime.UtcNow;

              if (entity is Movie movie)
              {
                  movie.Director = model.Movie_Director;
                  movie.DurationMinutes = (int)model.Movie_DurationMinutes;
              }
              else if (entity is Series series)
              {
                  series.SeasonsCount = (int)model.Series_SeasonsCount;
                  series.EpisodesCount = (int)model.Series_EpisodesCount;
              }
              else if (entity is AudioBook audiobook)
              {
                  audiobook.Author = model.Audiobook_Author;
                  audiobook.Narrator = model.Audiobook_Narrator;
                  audiobook.DurationMinutes = (int)model.Audiobook_DurationMinutes;
              }
              else if (entity is MusicAlbum album)
              {
                  album.Artist = model.Music_Artist;
                  album.TrackCount = (int)model.Music_TrackCount;
                  album.RecordLabel = model.Music_RecordLabel;
              }

              _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
               await _context.SaveChangesAsync();

              return RedirectToAction(nameof(Index));
          }
      
    private void SanitizeValidationErrors(ContentItemViewModel model)
        {
            if (model.SelectedType != "Movie")
            {
                ModelState.Remove("Movie_Director");
                ModelState.Remove("Movie_DurationMinutes");
            }
            if (model.SelectedType != "Series")
            {
                ModelState.Remove("Series_SeasonsCount");
                ModelState.Remove("Series_EpisodesCount");
            }
            if (model.SelectedType != "Audiobook")
            {
                ModelState.Remove("Audiobook_Author");
                ModelState.Remove("Audiobook_Narrator");
                ModelState.Remove("Audiobook_DurationMinutes");
            }
            if (model.SelectedType != "MusicAlbum")
            {
                ModelState.Remove("Music_Artist");
                ModelState.Remove("Music_TrackCount");
                ModelState.Remove("Music_RecordLabel");
            }
        }
    }
 }
