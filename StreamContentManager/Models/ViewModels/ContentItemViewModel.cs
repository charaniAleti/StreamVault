using System.ComponentModel.DataAnnotations;

namespace StreamContentManager.Models.ViewModels
{
    public class ContentItemViewModel
    {
        public int Id { get; set; } // Keeps track of records during Edit mode
        

        [Required(ErrorMessage = "Please select a content type.")]
        public string SelectedType { get; set; } = string.Empty;


        // --- COMMON PROPERTIEs ---
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a release date.")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Required(ErrorMessage = "Age rating is required.")]
        public string AgeRating { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; } = string.Empty;



        // 1. Movie Specifics
        [Range(1, 1000, ErrorMessage = "Movie duration must be a positive number of minutes.")]
        public int? Movie_DurationMinutes { get; set; }

        public string? Movie_Director { get; set; } = string.Empty;


        // 2. Series Specifics
        [Range(1, 100, ErrorMessage = "Series must have at least 1 season.")]
        public int? Series_SeasonsCount { get; set; }

        [Range(1, 5000, ErrorMessage = "Series must have at least 1 episode.")]
        public int? Series_EpisodesCount { get; set; }


        // 3. Audiobook Specifics
        public string? Audiobook_Author { get; set; } = string.Empty;

        public string? Audiobook_Narrator { get; set; } = string.Empty;

        [Range(1, 5000, ErrorMessage = "Audiobook duration must be a positive number of minutes.")]
        public int? Audiobook_DurationMinutes { get; set; }


        // 4. Music Album Specifics
        public string? Music_Artist { get; set; } = string.Empty;

        [Range(1, 100, ErrorMessage = "Album must contain at least 1 track.")]
        public int? Music_TrackCount { get; set; }

        public string? Music_RecordLabel { get; set; } = string.Empty;
    }
}
