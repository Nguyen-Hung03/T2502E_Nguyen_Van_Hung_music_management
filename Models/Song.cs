using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Music_Management.Models;

public class Song
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Lyrics { get; set; } = string.Empty;

    public string ThumbnailUrl { get; set; } = string.Empty;

    public string Mp3Link { get; set; } = string.Empty;

    public DateTime ReleaseDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int SingerId { get; set; }
    [ForeignKey("SingerId")]
    public virtual Singer? Singer { get; set; }

    public int ComposerId { get; set; }
    [ForeignKey("ComposerId")]
    public virtual Composer? Composer { get; set; }

    // 1 = Active, 0 = Soft Deleted
    public int Status { get; set; } = 1;

}