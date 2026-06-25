using System.ComponentModel.DataAnnotations;

namespace StreamContentManager.Models
{
    public class MusicAlbum : ContentItem
    {
        [Required(ErrorMessage ="Artist name is required")]
        public string Artist { get; set; } = string.Empty;
        public  int TrackCount { get; set; }

        public string RecordLabel {  get; set; }= string.Empty;

        public override string ContentType => "Music Album";
    }
}
