using System.ComponentModel.DataAnnotations;

namespace Music_Management.Models;

public class Singer
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên nghệ sĩ không được để trống")]
    public string Name { get; set; } = string.Empty;

    public string Biography { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;

    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}