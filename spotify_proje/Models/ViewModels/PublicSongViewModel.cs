using Microsoft.AspNetCore.Mvc;

namespace spotify_proje.Models.ViewModels
{
    public class PublicSongViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string Duration { get; set; }
        public string CoverImagePath { get; set; }
        public string FilePath { get; set; }
        public string YoutubeLink { get; set; }
       
        public int LikeCount { get; set; }
    }

}
