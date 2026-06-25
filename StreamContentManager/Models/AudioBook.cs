using System.ComponentModel.DataAnnotations;

namespace StreamContentManager.Models
{
    public class AudioBook : ContentItem
    {
        [Required(ErrorMessage ="Author name is required")]
        public string Author {  get; set; }= string.Empty;
        [Required(ErrorMessage ="Narrator name is required")]
        public string Narrator { get; set; }=string.Empty;

        public int DurationMinutes {  get; set; }

        public override string ContentType => "Audiobook";
    
    }
}
