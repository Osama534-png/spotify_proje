using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
namespace spotify_proje.Models.ViewModels
{
    public class AddSongViewModel
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public TimeSpan Duration { get; set; }
        public IFormFile Mp3File { get; set; } // Sadece bu kalsın
        public IFormFile CoverImage { get; set; }
        public string YoutubeLink { get; set; }
        public string Lyrics { get; set; }



    }
}