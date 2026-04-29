using System;
using System.Collections.Generic;

namespace spotify_proje.Models
{
    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Artist { get; set; } = "";
        public string Album { get; set; } = "";
        public TimeSpan Duration { get; set; }

        public IList<PlaylistSong> PlaylistSongs { get; set; }
        public IList<LikedSong> LikedSongs { get; set; }

        public string FilePath { get; set; }
        public string CoverImagePath { get; set; }

        public string Genre { get; set; }
        public string YoutubeLink { get; set; }
        public string Lyrics { get; set; }
        public bool IsSaved { get; set; } = false;
    }
}