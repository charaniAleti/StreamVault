using System.ComponentModel.DataAnnotations;

namespace StreamContentManager.Models
{
    public class Movie :ContentItem
    {
        [Required(ErrorMessage ="Director is required")]
        public string Director { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }

        public override string ContentType => "Movie";

    }
}
