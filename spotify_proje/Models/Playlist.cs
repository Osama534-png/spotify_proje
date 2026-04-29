using System;
using System.Collections.Generic;

namespace spotify_proje.Models
{
    public class Playlist
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int AdminId { get; set; }
        public DateTime CreatedAt { get; set; }

        public Admin Admin { get; set; }
        public IList<PlaylistSong> PlaylistSongs { get; set; }
    }
}