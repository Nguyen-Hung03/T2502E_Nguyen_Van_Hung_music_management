using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Music_Management.ViewModels;

public class SongFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề bài hát không được để trống")]
    [MinLength(5, ErrorMessage = "Tiêu đề bài hát phải có ít nhất 5 ký tự")]
    public string Title { get; set; } = string.Empty;

    public string Lyrics { get; set; } = string.Empty;

    [Display(Name = "Ảnh thumbnail")]
    public IFormFile? ThumbnailFile { get; set; }

    public string? ExistingThumbnailUrl { get; set; }

    [Required(ErrorMessage = "Mp3Link không được để trống")]
    [Display(Name = "Link MP3")]
    public string Mp3Link { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày phát hành")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày phát hành")]
    public DateTime ReleaseDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn Ca sĩ")]
    [Display(Name = "Ca sĩ")]
    public int SingerId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn Nhạc sĩ")]
    [Display(Name = "Nhạc sĩ")]
    public int ComposerId { get; set; }

    public IEnumerable<SelectListItem> Singers { get; set; } = Array.Empty<SelectListItem>();

    public IEnumerable<SelectListItem> Composers { get; set; } = Array.Empty<SelectListItem>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReleaseDate.Date > DateTime.Today)
        {
            yield return new ValidationResult(
                "Ngày phát hành không được lớn hơn ngày hiện tại.",
                new[] { nameof(ReleaseDate) });
        }
    }
}
