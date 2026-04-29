using Microsoft.AspNetCore.Mvc;

namespace spotify_proje.Models.ViewModels
{
    public class SearchViewModel
    {
        public string Query { get; set; }
        public List<Song> Results { get; set; }
    }
}