using System.ComponentModel.DataAnnotations;

namespace StreamContentManager.Models
{
    public class Series : ContentItem
    {
        [Range(1,20, ErrorMessage ="There should be atleast 1 episode")]
        public int EpisodesCount { get; set; }
        [Range(1, 20, ErrorMessage = "There should be atleast 1 Season")]
        public int SeasonsCount { get; set; }

        public override string ContentType => "Series";
    }
}
