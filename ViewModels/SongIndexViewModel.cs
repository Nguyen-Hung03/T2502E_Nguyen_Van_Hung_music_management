using Music_Management.Models;

namespace Music_Management.ViewModels;

public class SongIndexViewModel
{
    public IEnumerable<Song> Songs { get; set; } = Array.Empty<Song>();

    public string SearchTerm { get; set; } = string.Empty;

    public int CurrentPage { get; set; }

    public int TotalPages { get; set; }
}
