using System;

namespace spotify_proje.Models
{
    public class LikedSong
    {
        public int Id { get; set; }
        public int AdminId { get; set; }
        public Admin Admin { get; set; }

        public int SongId { get; set; }
        public Song Song { get; set; }

        public DateTime LikedAt { get; set; }
    }
}