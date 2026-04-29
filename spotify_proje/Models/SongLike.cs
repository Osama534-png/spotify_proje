using Microsoft.AspNetCore.Mvc;

namespace spotify_proje.Models
{
    public class SongLike
    {
        public int Id { get; set; }
        public int SongId { get; set; }
        public DateTime LikedAt { get; set; }
        public string BrowserId { get; set; } // Cookie ile atanır
    }
}
